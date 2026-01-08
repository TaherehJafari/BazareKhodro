using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MarketerRequestList : System.Web.UI.Page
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
        if (!IsPostBack)
        {
            DataTable dtStatus = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumPayStatus));
            ddlStatus.DataSource = dtStatus;
            ddlStatus.DataValueField = "Id";
            ddlStatus.DataTextField = "Desc";
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, new ListItem( "همه موارد", "-1" ));

            if (!Convert.ToBoolean(Session["IsSysAdmin"]))
                grdRequest.Columns[6].Visible = false;

            Bindgrid();
        }
    }
    public void Bindgrid()
    {
        int totalPages = Marketer.GetCount(Convert.ToInt32(Session["Admin"]), new object[] { "Status", ddlStatus.SelectedItem.Value });

        int Start = ((grdRequest.PageIndex == 0 ? 1 : grdRequest.PageIndex) * grdRequest.PageSize) - grdRequest.PageSize;
        int End = grdRequest.PageSize * (grdRequest.PageIndex + 1);
        int Pages = totalPages % grdRequest.PageSize == 0 ? totalPages / grdRequest.PageSize : totalPages / grdRequest.PageSize + 1;
        custPager.TotalPages = Pages;
        grdRequest.DataSource = Marketer.SelectRequestList(Start + 1, End, Convert.ToInt32(Session["Admin"]), new object[] { "Status", ddlStatus.SelectedItem.Value });
        grdRequest.DataBind();
        Pager p = (Pager)Pg.FindControl("custPager");
        p.BindPaging(Pages);

        UpdatePanel.Update();
    }
    protected void grdRequest_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRequest.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdRequest.PageSize = e.CurrentPageSize;
        grdRequest.PageIndex = e.CurrentPageNumber;
        Bindgrid();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdRequest_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ViewDetail")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenRequest({0})", e.CommandArgument), true);
        }
    }

    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;
    }
    #endregion
}