using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ArtistRole : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 89))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 89);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            if (Request.QueryString["Id"] == null)
                btnBack.Visible = false;
            Bindgrid();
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
        grdArtistRole.PageSize = e.CurrentPageSize;
        grdArtistRole.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = ArtistRole.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text) });

        int Start = ((grdArtistRole.PageIndex == 0 ? 1 : grdArtistRole.PageIndex) * grdArtistRole.PageSize) - grdArtistRole.PageSize;
        int End = ((grdArtistRole.PageIndex == 0 ? 1 : grdArtistRole.PageIndex) * grdArtistRole.PageSize);
        int Pages = totalPages % grdArtistRole.PageSize == 0 ? totalPages / grdArtistRole.PageSize : totalPages / grdArtistRole.PageSize + 1;
        custPager.TotalPages = Pages;
        grdArtistRole.DataSource = ArtistRole.SelectAll(Start + 1, End, new object[] { "Name", Function.GetNullString(txtTitle.Text) });
        grdArtistRole.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdArtistRole_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteAllRow")
        {
            string Message = "";
            for (int i = 0; i < grdArtistRole.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdArtistRole.Rows[i].FindControl("chbDelete");
              
                if (ch.Checked)
                {
                    DataRow Dr_Delete = ArtistRole.DeleteRow(Convert.ToInt32(grdArtistRole.DataKeys[i].Values[0]));
                    if (Dr_Delete != null)
                    {
                        if (!bool.Parse(Dr_Delete[0].ToString()))
                        {
                            Message = Dr_Delete[1].ToString();
                            break;
                        }
                        else
                        {
                            Message = Dr_Delete[1].ToString();
                           // Bindgrid();
                        }
                    }
                    else
                        Message = "خطا : حذف انجام نشد";
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            Bindgrid();
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ArtistRoleAdd.aspx"), true);
        }


        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = ArtistRole.DeleteRow(Convert.ToInt32(grdArtistRole.DataKeys[row.RowIndex].Values[0]));
            string Message = "";
            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();
                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            //string Message = "عملیات با موفقیت انجام شد";
            //if (Dr_Delete != null)
            //{
            //    if (!Convert.ToBoolean(Dr_Delete[0]))
            //        Message = "خطا : حذف انجام نشد";
            //    else
            //        Bindgrid();
            //}
            //else
            //    Message = "خطا : حذف انجام نشد";

            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void grdArtistRole_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdArtistRole.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
}