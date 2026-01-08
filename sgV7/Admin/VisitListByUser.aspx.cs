using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_VisitListByUser : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            ddlPageType.DataSource = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "PageKeyword" });
            ddlPageType.DataValueField = "value";
            ddlPageType.DataTextField = "Name";
            ddlPageType.DataBind();
            ddlPageType.Items.Insert(0, new ListItem("همه موارد", "-1"));

            Bindgrid(false);
        }
    }

    protected void grdUserVisit_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUserVisit.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    private void Bindgrid(bool Paging = true)
    {
        int totalPages = Statistics.GetUserVisitCount(new object[] { "Type", ddlPageType.SelectedItem.Value, "UserName", txtUserName.Text });
        int Start = ((grdUserVisit.PageIndex == 0 ? 1 : grdUserVisit.PageIndex) * grdUserVisit.PageSize) - grdUserVisit.PageSize;
        int End = ((grdUserVisit.PageIndex == 0 ? 1 : grdUserVisit.PageIndex) * grdUserVisit.PageSize);
        int Pages = totalPages % grdUserVisit.PageSize == 0 ? totalPages / grdUserVisit.PageSize : totalPages / grdUserVisit.PageSize + 1;
        custPager.TotalPages = Pages;
        grdUserVisit.DataSource = Statistics.GetUserVisitStatistic(Start, End, new object[] { "Type", ddlPageType.SelectedItem.Value, "UserName", txtUserName.Text});
        grdUserVisit.DataBind();

        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void grdUserVisit_RowCommand(object sender, GridViewCommandEventArgs e)
    {
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        ddlPageType.SelectedIndex = 0;
        ddlPageType.SelectedValue = "-1";
        txtUserName.Text = string.Empty;
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdUserVisit.PageSize = e.CurrentPageSize;
        grdUserVisit.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
}