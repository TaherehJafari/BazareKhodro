using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FormPayment : System.Web.UI.Page
{
    //------------------------صفحه لیست تراکنش هر شخص در سایت و وضعیت خرید شخص---------------------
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
    protected void grdForm_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "FormRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPaymentForm('{0}','{1}','{2}')", Convert.ToString(grdForm.DataKeys[row.RowIndex].Values[1].ToString()), grdForm.DataKeys[row.RowIndex].Values[2].ToString(), e.CommandArgument), true);

          //  ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenForm('{0}')",e.CommandArgument), true);
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdForm.PageSize = e.CurrentPageSize;
        grdForm.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected void grdForm_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdForm.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Form_Payment.GetCountCient(Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]));

        int Start = ((grdForm.PageIndex == 0 ? 1 : grdForm.PageIndex) * grdForm.PageSize) - grdForm.PageSize;
        int End = ((grdForm.PageIndex == 0 ? 1 : grdForm.PageIndex) * grdForm.PageSize);
        int Pages = totalPages % grdForm.PageSize == 0 ? totalPages / grdForm.PageSize : totalPages / grdForm.PageSize + 1;
        custPager.TotalPages = Pages;
        grdForm.DataSource = Form_Payment.Select(Function.GetIntegerValue(Session["UserId"].ToString().Split('~')[0]));
        grdForm.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
    }
}