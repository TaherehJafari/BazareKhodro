using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MenuSetting : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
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
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 17))
                    Response.Redirect("NoAccess.aspx");
            }
            if (Request.QueryString["RoleId"] != null)
                btnback.PostBackUrl = "~/Admin/Roles.aspx";

            if (Request.QueryString["Name"] != null)
            {
                btnback.Visible = true;
                Panel3.GroupingText = "تنظیمات منو نقش " + Request.QueryString["Name"];
            }
            Bindgrid(false);
        }
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = PageDetail.GetCount(Convert.ToInt32(Request["RoleId"]), new object[] { "PageName", txtName.Text.Trim() });
        int Start = ((grdMenu.PageIndex == 0 ? 1 : grdMenu.PageIndex) * grdMenu.PageSize) - grdMenu.PageSize;
        int End = ((grdMenu.PageIndex == 0 ? 1 : grdMenu.PageIndex) * grdMenu.PageSize);
        int Pages = totalPages % grdMenu.PageSize == 0 ? totalPages / grdMenu.PageSize : totalPages / grdMenu.PageSize + 1;
        custPager.TotalPages = Pages;

        grdMenu.DataSource = PageDetail.SelectAll(Convert.ToInt32(Request["RoleId"]), Start + 1, End, new object[] { "PageName", txtName.Text.Trim() });
        grdMenu.DataBind();

        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid(true);
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }

    protected void grdMenu_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMenu.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void grdMenu_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenSetting('{0}','{1}')", Request["RoleId"], e.CommandArgument), true);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdMenu.PageSize = e.CurrentPageSize;
        grdMenu.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
}