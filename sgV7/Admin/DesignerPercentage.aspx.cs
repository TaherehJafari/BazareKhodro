using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_DesignerPercentage : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdShopUser.PageSize = e.CurrentPageSize;
        grdShopUser.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = PercentageOfSales.GetCount(new object[] { "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text),"Id", null });

        int Start = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize) - grdShopUser.PageSize;
        int End = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize);
        int Pages = totalPages % grdShopUser.PageSize == 0 ? totalPages / grdShopUser.PageSize : totalPages / grdShopUser.PageSize + 1;
        custPager.TotalPages = Pages;
        grdShopUser.DataSource = PercentageOfSales.SelectAll(Start + 1, End, new object[] { "ProductId", Function.GetNullString(Request.QueryString["ProductId"]), "CategoryId", Function.GetNullString(Request.QueryString["CategoryId"]), "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text) });
        grdShopUser.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtName.Text = "";
        txtLastName.Text = "";
        txtUserName.Text = "";
        Bindgrid();
    }
    protected void grdShopUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdShopUser.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        StringBuilder DetailResualt = new StringBuilder("<root>");
        for (int i=0 ;i<grdShopUser.Rows.Count;i++)
        {
            TextBox txtPercent = (TextBox)grdShopUser.Rows[i].FindControl("txtPercent");
            DetailResualt.Append("<it><ProductId>" + Function.GetNullString(Request.QueryString["ProductId"]) + "</ProductId>");
            DetailResualt.Append("<CategoryId>" + Function.GetNullString(Request.QueryString["CategoryId"]) + "</CategoryId>");
            DetailResualt.Append("<UserId>" + grdShopUser.DataKeys[i].Values[0] + "</UserId>");
            DetailResualt.Append("<PercentageSales>" + txtPercent.Text + "</PercentageSales></it>");
        }
        DetailResualt.Append("</root>");
        DataRow Dr_Save = PercentageOfSales.InsertRow(DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(),null);
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

    }
}