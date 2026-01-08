using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Factor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = Portal.CustomerDetail.SelectRow(Convert.ToInt32(Request["Id"]));
        if (dt.Rows.Count > 0)
        {
            lblName.Text = dt.Rows[0]["Name"].ToString() + " " + dt.Rows[0]["LastName"].ToString();
            // lblSeller.Text = dt.Rows[0][""].ToString();
            lblTell.Text = dt.Rows[0]["Mobile"].ToString();
            lblAddress.Text = dt.Rows[0]["Adress"].ToString();
            lblDate.Text = dt.Rows[0]["CreateDate"].ToString();
            lblPostalCode.Text = dt.Rows[0]["PostalCode"].ToString();
            lblProvience.Text = dt.Rows[0]["ProvinceName"].ToString();
            lblCity.Text = dt.Rows[0]["CityName"].ToString();
        }
        //-----------------------------seller Detail=====================
        DataTable dtSeller = Portal.SiteSetting.SelectRow();
        if (dtSeller.Rows.Count > 0)
        {
            lblSeller.Text = dtSeller.Rows[0]["SiteName"].ToString();
            lblSellName.Text = dtSeller.Rows[0]["Name"].ToString() + " " + dtSeller.Rows[0]["LastName"].ToString();
            lblSellTell.Text = dtSeller.Rows[0]["Tell"].ToString();
            lblSellPostcode.Text = dtSeller.Rows[0]["PostCode"].ToString();
            lblSellAddress.Text = dtSeller.Rows[0]["Address"].ToString();
        }
        //=============================factor detail=====================

        Int32 sum = 0;
        DataTable dtorderDetail = OrderDetail.SelectAll(Function.GetNotNullIntegerValue(Request["Id"]));
        if (dtorderDetail.Rows.Count > 0)
        {
            lblCusDesc.Text = dtorderDetail.Rows[0]["CusDescription"].ToString();
            for (int i = 0; i < dtorderDetail.Rows.Count; i++)
            {
                sum += Convert.ToInt32(dtorderDetail.Rows[i]["productPrice"].ToString()) * Convert.ToInt32(dtorderDetail.Rows[i]["Quantity"].ToString());
            }
            grdOrderDetail.DataSource = dtorderDetail;
            grdOrderDetail.DataBind();
            lblsumPrice.Text = SplitMoney(sum.ToString()) + " " + dtorderDetail.Rows[0]["priceType"].ToString();
        }
    }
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

        return Value;

    }
}