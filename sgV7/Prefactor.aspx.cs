using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Prefactor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            if (Request["TId"] != null && Request["TId"].ToString() != string.Empty)
            {
                DataTable dt = Transfer.SelectRow(Function.GetNotNullIntegerValue(Request["TId"].ToString()));
                if (dt.Rows.Count > 0)
                    lblTransport.Text = SplitMoney(dt.Rows[0]["Price"].ToString());
            }

            DataTable dtSiteSetting = SiteSetting.SelectRow();
            lblTitle.Text = dtSiteSetting.Rows[0]["SiteName"].ToString();
            lblPostalCode.Text = dtSiteSetting.Rows[0]["PostCode"].ToString();
            lblAddress.Text = dtSiteSetting.Rows[0]["Address"].ToString();
            lblDate.Text = Function.ConvertToShamsi(DateTime.Now);
            lblWebsite.Text = Request.Url.GetLeftPart(UriPartial.Authority).ToString();
            bindProduct();
        }
    }
    public void bindProduct()
    {
        try
        {
            DataTable dtOrder = new DataTable();

            if (Session["UserId"] != null)
            {
                dtOrder = TempOrder.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));
            }
            else
            {
                SateManagment stateManagement = new SateManagment();
                string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
                if (Xml != null)
                    dtOrder = TempOrder.SelectRowCooki(Xml);
            }
            if (dtOrder.Rows.Count > 0)
            {
                Int32 sum = 0;
                for (int i = 0; i < dtOrder.Rows.Count; i++)
                {
                    sum += Convert.ToInt32(dtOrder.Rows[i]["Price"].ToString()) * Convert.ToInt32(dtOrder.Rows[i]["Count"].ToString());
                };
                lblPrice.Text = SplitMoney(sum.ToString()) + " " + dtOrder.Rows[0]["priceType"].ToString();
                lblWholePrice.Text = SplitMoney((sum + Function.GetNotNullIntegerValue(lblTransport.Text.Replace(",",""))).ToString());

                grdProductOrder.DataSource = dtOrder;
                grdProductOrder.DataBind();
            }
            else
            {
            }
        }
        catch (Exception ex) { }
    }
    protected void grdProductOrder_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }
    protected void grdProductOrder_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void grdProductOrder_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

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