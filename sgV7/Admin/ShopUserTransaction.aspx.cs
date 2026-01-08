using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ShopUserTransaction : System.Web.UI.Page
{
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        if (Money.IndexOf("-") != -1)
        {
            Money = Money.Substring(Money.IndexOf("-") + 1, Money.Length - 1);
        }
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        DataTable dtPrice = TbPublic.SelectAll(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
        Value += dtPrice.Rows[0]["Name"].ToString();
        return Value;
    }
    #endregion splitMoney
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 57))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 57);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(29))
                        Response.Redirect("NoAccess.aspx");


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
        grdShopUser.PageSize = e.CurrentPageSize;
        grdShopUser.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }    
    public void Bindgrid(bool Paging = true)
    {
        int totalPages =Portal.OrderPayment.GetCount(new object[] {"UserId",Function.GetNullString(Request.QueryString["Id"].ToString()), "Type", drpTypeOfTransaction.SelectedIndex == 0 ? Function.GetNullString(string.Empty) : drpTypeOfTransaction.SelectedValue, "TypeOfIncrease", drpTypeOfIncrease.SelectedIndex == 0 ? Function.GetNullString(string.Empty) : drpTypeOfIncrease.SelectedValue, "PayStatus", drpPayStatus.SelectedIndex == 0 ? Function.GetNullString(string.Empty) : drpPayStatus.SelectedValue });
 
        int Start = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize) - grdShopUser.PageSize;
        int End = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize);
        int Pages = totalPages % grdShopUser.PageSize == 0 ? totalPages / grdShopUser.PageSize : totalPages / grdShopUser.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = Portal.OrderPayment.SelectShopUserTransaction(Start + 1, End, Function.GetNotNullIntegerValue(Request.QueryString["Id"]), new object[] { "Type", drpTypeOfTransaction.SelectedIndex == 0 ? Function.GetNullString(string.Empty) : drpTypeOfTransaction.SelectedValue, "TypeOfIncrease", drpTypeOfIncrease.SelectedIndex == 0 ? Function.GetNullString(string.Empty) : drpTypeOfIncrease.SelectedValue, "PayStatus", drpPayStatus.SelectedIndex == 0 ? Function.GetNullString(string.Empty) : drpPayStatus.SelectedValue });
        grdShopUser.DataSource = dt;
        grdShopUser.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        if (dt.Rows.Count > 0)
            lblsumPrice.Text = dt.Rows[0]["SumPrice"].ToString();
        UpdatePanel.Update();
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
        for (int i = 0; i < grdShopUser.Rows.Count; i++)
        {
            TextBox txtPercent = (TextBox)grdShopUser.Rows[i].FindControl("txtPercent");
            DetailResualt.Append("<it><ProductId>" + Function.GetNullString(Request.QueryString["ProductId"]) + "</ProductId>");
            DetailResualt.Append("<CategoryId>" + Function.GetNullString(Request.QueryString["CategoryId"]) + "</CategoryId>");
            DetailResualt.Append("<UserId>" + grdShopUser.DataKeys[i].Values[0] + "</UserId>");
            DetailResualt.Append("<PercentageSales>" + txtPercent.Text + "</PercentageSales></it>");
        }
        DetailResualt.Append("</root>");
        DataRow Dr_Save = PercentageOfSales.InsertRow(DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(), null);
    }
    protected void grdShopUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {

            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DropDownList drpStatus = (DropDownList)row.FindControl("drpStatus");
            TextBox txtDesc = (TextBox)row.FindControl("txtDescription");

            DataRow Dr_Save = Portal.OrderPayment.Update(Convert.ToInt32(grdShopUser.DataKeys[row.RowIndex].Value), Convert.ToInt16(drpStatus.SelectedValue), txtDesc.Text);

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" id=\"EventScriptBlock\">\n";
                    myScript += "alert('ثبت با موفقیت انجام شد');";
                    myScript += "\n\n </script>";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);
                }
            }
        }
    }
    protected void grdShopUser_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            DropDownList drpStatus = (DropDownList)e.Row.FindControl("drpStatus");
            drpStatus.DataSource = TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";

            drpStatus.DataBind();

            drpStatus.SelectedValue = DataBinder.Eval(e.Row.DataItem, "PayStatus").ToString();
            if (drpStatus.SelectedValue == "1")//اگر یکی از پرداخت ها تائید شده بقیه هم غیر قعال
            {
                ViewState["PayStatus"] = "1";
                drpStatus.Enabled = false;
            }

        }
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        drpPayStatus.SelectedIndex = 0;
        drpTypeOfIncrease.SelectedIndex = 0;
        drpTypeOfTransaction.SelectedIndex = 0;
        Bindgrid();
    }
}