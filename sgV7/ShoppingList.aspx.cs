using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShoppingList : System.Web.UI.Page
{
    //------------------------صفحه لیست خریدهای هر شخص در سایت و وضعیت خرید شخص---------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                Bindgrid();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
    protected void grdProductOrder_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "FactorRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenFactor('{0}')", e.CommandArgument), true);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdProductOrder.PageSize = e.CurrentPageSize;
        grdProductOrder.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    protected void grdProductOrder_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdProductOrder.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Portal.ProductOrder.GetCountClient(new object[] { "Id", Function.GetIntegerValue(Session["UserId"].ToString()), "TrackingCode", Function.GetNullString(txtTrackingCode.Text) });
        int Start = ((grdProductOrder.PageIndex == 0 ? 1 : grdProductOrder.PageIndex) * grdProductOrder.PageSize) - grdProductOrder.PageSize;
        int End = ((grdProductOrder.PageIndex == 0 ? 1 : grdProductOrder.PageIndex) * grdProductOrder.PageSize);
        int Pages = totalPages % grdProductOrder.PageSize == 0 ? totalPages / grdProductOrder.PageSize : totalPages / grdProductOrder.PageSize + 1;
        custPager.TotalPages = Pages;
        grdProductOrder.DataSource = Portal.ProductOrder.SelectAllClient(Start , End , new object[] { "Id", Function.GetIntegerValue(Session["UserId"].ToString()), "TrackingCode", Function.GetNullString(txtTrackingCode.Text) });
        grdProductOrder.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
    }
}