using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MyCredit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                BindgridCredit(false);
            }
            else
            {
                Response.Redirect("Login.aspx");
                // lblalert.Text = "کاربر گرامی ابتدا وارد شوید.";
            }

        }

        DataTable DT = Reagent.SelectAll(null, null, new object[] { "Id", Function.GetNullString(Session["UserId"]) });

        if (DT.Rows.Count > 0)
        {
            lblAllCredit.Text = DT.Rows[0]["Credit"].ToString();
            lblAllPayment.Text = DT.Rows[0]["SumPayment"].ToString();
            LblNoPaymnt.Text = DT.Rows[0]["Remain"].ToString();
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdCredit.PageSize = e.CurrentPageSize;
        grdCredit.PageIndex = e.CurrentPageNumber;
        BindgridCredit(false);
    }

    public void BindgridCredit(bool Paging = true)
    {
        int totalPages = ReagentPayment.GetCountClient(new object[] { "ReagentId", Function.GetNullString(Session["UserId"]), "StartDate", Function.GetNullString(txtStartDateCredit.Text), "EndDate", Function.GetNullString(txtEndDateCredit.Text) });
        int Start = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize) - grdCredit.PageSize;
        int End = ((grdCredit.PageIndex == 0 ? 1 : grdCredit.PageIndex) * grdCredit.PageSize);
        int Pages = totalPages % grdCredit.PageSize == 0 ? totalPages / grdCredit.PageSize : totalPages / grdCredit.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = ReagentPayment.SelectAllClient(Start + 1, End, new object[] { "ReagentId", Function.GetNullString(Session["UserId"]), "StartDate", Function.GetNullString(txtStartDateCredit.Text), "EndDate", Function.GetNullString(txtEndDateCredit.Text) });
        grdCredit.DataSource = dt;
        grdCredit.DataBind();
        if (dt.Rows.Count == 0)
            pnlCreditDetail.Visible = false;
        else
            pnlCreditDetail.Visible = true;
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtStartDateCredit.Text = "";
        txtEndDateCredit.Text = "";
        BindgridCredit();
    }
    protected void grdCredit_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCredit.PageIndex = e.NewPageIndex;
        BindgridCredit();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridCredit();
    }
}