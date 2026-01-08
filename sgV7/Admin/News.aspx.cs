using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Linq;
using System.Web;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public partial class Admin_NewsAdd : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] == null)
                btnBack.Visible = false;
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 1))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 1);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);

                }
            }
            Bindgrid(false);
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
        grdNews.PageSize = e.CurrentPageSize;
        grdNews.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = News.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "NewsCategoryId", Request.QueryString["Id"] });

        int Start = ((grdNews.PageIndex == 0 ? 1 : grdNews.PageIndex) * grdNews.PageSize) - grdNews.PageSize;
        int End = ((grdNews.PageIndex == 0 ? 1 : grdNews.PageIndex) * grdNews.PageSize);
        int Pages = totalPages % grdNews.PageSize == 0 ? totalPages / grdNews.PageSize : totalPages / grdNews.PageSize + 1;
        custPager.TotalPages = Pages;
        grdNews.DataSource = News.SelectAll(Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "NewsCategoryId", Request.QueryString["Id"] });
        grdNews.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void grdNews_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdNews.PageIndex = e.NewPageIndex;
        Bindgrid();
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
    protected void grdNews_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdNews.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdNews.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
            if (System.IO.File.Exists(Server.MapPath(@"~\Upload\News\Small\\" + grdNews.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\News\Small\\" + grdNews.DataKeys[i].Values[1]));
                    }
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\News\Large\\" + grdNews.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\News\Large\\" + grdNews.DataKeys[i].Values[1]));
                    }
                    News.DeleteRow(Convert.ToInt32(grdNews.DataKeys[i].Values[0]));
                    Portal.Keyword.DeleteRow(Convert.ToInt32(grdNews.DataKeys[i].Values[0]), (Int16)EnumHelper.EnumTableType.News);

                    PortalSiteMap.Remove("http://" + Request.Url.Host + GetRouteUrl("News", new { Title =Encrypt.EncodeText(grdNews.Rows[i].Cells[3].Text.ToString()), Id = grdNews.DataKeys[i].Values[0] }));

                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "Comment")
        {
              GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
              Response.Redirect("Comment.aspx?Id=" + grdNews.DataKeys[row.RowIndex].Values[0]+"&Type="+ (Int16)EnumHelper.EnumTableType.News);
            Response.End();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "NewsAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = News.DeleteRow(Convert.ToInt32(grdNews.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                Portal.Keyword.DeleteRow(Convert.ToInt32(grdNews.DataKeys[row.RowIndex].Values[0]), (Int16)EnumHelper.EnumTableType.News);


                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {

                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\News\Small\\" + grdNews.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\News\Small\\" + grdNews.DataKeys[row.RowIndex].Values[1]));
                    }

                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\News\Large\\" + grdNews.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\News\Large\\" + grdNews.DataKeys[row.RowIndex].Values[1]));
                    }
                    PortalSiteMap.Remove("http://" + Request.Url.Host + GetRouteUrl("News", new { Title =Encrypt.EncodeText(row.Cells[3].Text.ToString()), Id = grdNews.DataKeys[row.RowIndex].Values[0] }));

                    Bindgrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}