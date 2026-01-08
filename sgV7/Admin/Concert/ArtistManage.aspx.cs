using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ArtistManage : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
          Response.Redirect("~/Admin/Login.aspx", true);
       
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
       
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 88))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 88);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }

            if (Request.QueryString["EventId"] == null)//مشاهده کلیه نوازنده گان 
            {
                BindgridAll();
                btnBack.Visible = false;
            }
            else//مشاهده نوازنده گان کنسرت
            {
                BindgridEvent(Int32.Parse(Request.QueryString["EventId"]));
                Panel1.GroupingText = "عوامل اجرایی " + Request.QueryString["Name"];
                btnBack.Visible = true;
            }
        }

    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdArtist.PageSize = e.CurrentPageSize;
        grdArtist.PageIndex = e.CurrentPageNumber;
        if (Request.QueryString["EventId"] == null)
            BindgridAll(false);
        else
            BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);

    }

    public void BindgridAll(bool Paging = true)
    {
        int totalPages = Artist.GetCount(new object[] { "Name", Function.GetNullString(txtTitle.Text) });

        int Start = ((grdArtist.PageIndex == 0 ? 1 : grdArtist.PageIndex) * grdArtist.PageSize) - grdArtist.PageSize;
        int End = ((grdArtist.PageIndex == 0 ? 1 : grdArtist.PageIndex) * grdArtist.PageSize);
        int Pages = totalPages % grdArtist.PageSize == 0 ? totalPages / grdArtist.PageSize : totalPages / grdArtist.PageSize + 1;
        custPager.TotalPages = Pages;
        grdArtist.DataSource = Artist.SelectAll(Start + 1, End, new object[] { "Name", Function.GetNullString(txtTitle.Text) });
        grdArtist.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    public void BindgridEvent(int EventId, bool Paging = true)
    {
        int totalPages = EventArtists.GetCount(new object[] { "Name", Function.GetNullString(txtTitle.Text) });

        int Start = ((grdArtist.PageIndex == 0 ? 1 : grdArtist.PageIndex) * grdArtist.PageSize) - grdArtist.PageSize;
        int End = ((grdArtist.PageIndex == 0 ? 1 : grdArtist.PageIndex) * grdArtist.PageSize);
        int Pages = totalPages % grdArtist.PageSize == 0 ? totalPages / grdArtist.PageSize : totalPages / grdArtist.PageSize + 1;
        custPager.TotalPages = Pages;
        grdArtist.DataSource = EventArtists.SelectAll(Start + 1, End, new object[] { "Name", Function.GetNullString(txtTitle.Text), "EventId", Function.GetIntegerValue(EventId) });
        grdArtist.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        if (Request.QueryString["EventId"] == null)
            BindgridAll(false);
        else
            BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdArtist_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteAllRow")
        {
            int allow = 1;
            string Message = "";
            for (int i = 0; i < grdArtist.Rows.Count; i++)
            {
                if (Request.QueryString["EventId"] != null)
                {
                    allow = Event.CheckForEditOrDel(new object[] { "EventId ", Function.GetIntegerValue(Request.QueryString["EventId"]) });//بررسی شروع زمان بلیت فروشی
                    if (allow > 0)//زمان شروع بلیت فروشی فرانرسیده
                    {
                        DataRow Dr_DeleteArtist = EventArtists.DeleteRow(Convert.ToInt32(grdArtist.DataKeys[i].Values[1]));

                        if (Dr_DeleteArtist != null)
                        {
                            Message = Dr_DeleteArtist[1].ToString();
                            BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);
                        }
                        else
                            Message = "امکان حذف نوازنده برای برنامه فوق ،به دلیل شروع بلیت فروشی وجود ندارد";
                        
                    }
                    else
                    {
                        Message = " امکان حذف نوازنده برای برنامه فوق ،به دلیل شروع بلیت فروشی وجود ندارد ";
                        break;
                    }
                }
                else
                {
                    CheckBox ch = (CheckBox)grdArtist.Rows[i].FindControl("chbDelete");
                    if (ch.Checked)
                    {
                        DataRow dr = Artist.DeleteRow(Convert.ToInt32(grdArtist.DataKeys[i].Values[0]));
                        Message = dr[1].ToString();
                    }
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            if (Request.QueryString["EventId"] == null)
                BindgridAll(false);
            else
                BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);
        }
        else if (e.CommandName == "EditRow")
        {
            //int allow = 1;
            //if (Request.QueryString["EventId"] != null)
            //    allow = Event.CheckForEditOrDel(new object[] { "EventId ", Function.GetIntegerValue(Request.QueryString["EventId"]) });
            //if (allow > 0)
            //{
                if (Request.QueryString["EventId"] == null)
                {
                    string[] info = e.CommandArgument.ToString().Split('~');
                    //allow = EventArtists.CheckAllowForDelArtist(new object[] { "ArtistId ", Function.GetIntegerValue(info[0]) });
                   // if (allow > 0)
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", info[0], "ArtistAdd.aspx"), true);
                   // else
                     //   ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "امکان ویرایش نوازنده فوق وجود ندارد"), true);
                }

                else
                {
                    string[] info = e.CommandArgument.ToString().Split('~');
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddParam('{0}','{1}','{2}')", info[0], "ArtistAdd.aspx", info[1]), true);
                }
            //}
            //else
            //{

            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " امکان ویرایش اطلاعات نوازنده برای برنامه فوق وجود ندارد "), true);
            //}
        }


        else if (e.CommandName == "DeleteRow")
        {
           GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
          
            string Message = "";
           
            int allow = 1;//بطور پیش فرض امکان حذف نوازنده وجود دارد مگر آنکه در کنسرتی استفاده شده باشد
           
            if (Request.QueryString["EventId"] != null)
            {
                allow = Event.CheckForEditOrDel(new object[] { "EventId ", Function.GetIntegerValue(Request.QueryString["EventId"]) });//بررسی شروع زمان بلیت فروشی
                if (allow > 0)//زمان شروع بلیت فروشی فرانرسیده
                {
                    DataRow Dr_DeleteArtist = EventArtists.DeleteRow(Convert.ToInt32(grdArtist.DataKeys[row.RowIndex].Values[1]));

                    if (Dr_DeleteArtist != null)
                    {
                        Message = Dr_DeleteArtist[1].ToString();
                        BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);
                    }
                    else
                        Message = "خطا : حذف انجام نشد";
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("success('{0}')", " امکان حذف نوازنده برای برنامه فوق ،به دلیل شروع بلیت فروشی وجود ندارد "), true);
                }

            }
            else
            {
                DataRow Dr_Delete = Artist.DeleteRow(Convert.ToInt32(grdArtist.DataKeys[row.RowIndex].Values[0]));
                if (Dr_Delete != null)
                {
                    Message = Dr_Delete[1].ToString();
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
                    BindgridAll(true);
                }
                else
                    Message = "خطا : حذف انجام نشد";

              
                
                //allow = EventArtists.CheckAllowForDelArtist(new object[] { "ArtistId ", Function.GetIntegerValue(grdArtist.DataKeys[row.RowIndex].Values[0]) });
                //if (allow > 0)
                //{

                //    DataRow Dr_Delete = Artist.DeleteRow(Convert.ToInt32(grdArtist.DataKeys[row.RowIndex].Values[0]));
                //    string Message = "عملیات با موفقیت انجام شد";
                //    if (Dr_Delete != null)
                //    {
                //        if (!Convert.ToBoolean(Dr_Delete[0]))
                //            Message = "خطا : حذف انجام نشد";
                //        else
                //            if (Request.QueryString["EventId"] == null)
                //                BindgridAll(false);
                //            else
                //                BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);
                //    }
                //    else
                //        Message = "خطا : حذف انجام نشد";
                //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " امکان حذف نوازنده برای برنامه فوق وجود ندارد "), true);
                //}



            }




        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["EventId"] == null)
            BindgridAll(false);
        else
            BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);
    }

    protected void grdArtist_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdArtist.PageIndex = e.NewPageIndex;
        if (Request.QueryString["EventId"] == null)
            BindgridAll(false);
        else
            BindgridEvent(Int32.Parse(Request.QueryString["EventId"]), false);
    }

}