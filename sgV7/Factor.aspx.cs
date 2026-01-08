using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Factor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("Login.aspx");
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != "" && Request.QueryString["Id"] != null)
            {
               
                DataTable dtSeller = Portal.SiteSetting.SelectRow();
                if (dtSeller.Rows.Count > 0)
                {
                    lblSeller.Text = dtSeller.Rows[0]["SiteName"].ToString();
                    lblSellName.Text = dtSeller.Rows[0]["Name"].ToString() + " " + dtSeller.Rows[0]["LastName"].ToString();
                    lblSellTell.Text = dtSeller.Rows[0]["Tell"].ToString();
                    lblSellPostcode.Text = dtSeller.Rows[0]["PostCode"].ToString();
                    lblSellAddress.Text = dtSeller.Rows[0]["Address"].ToString();
                }

                int Id = Convert.ToInt32(SettingSite.Decrypt(Request.QueryString["Id"]));

                DataTable dtorder = Portal.ProductOrder.SelectAllClient(null,null, new object[] { "OrderId", Id, "Id", Function.GetIntegerValue(Session["UserId"]) });
                if (dtorder.Rows.Count > 0)
                { 
                    lblDate.Text = dtorder.Rows[0]["CreatDate"].ToString();
                    lblFactorNumber.Text = dtorder.Rows[0]["Id"].ToString();
                    LblAllPrice.Text =SplitMoney(dtorder.Rows[0]["Price"].ToString()) + " " + dtorder.Rows[0]["PriceType"].ToString(); 
                }

                //bind Sabad Kala
                GridViewBasket.DataSource = OrderDetail.SelectAll(Id);
                GridViewBasket.DataBind();


                grdTransfer.DataSource = Portal.Transfer.Select(Id);
                grdTransfer.DataBind();

                
                DataTable Dt_CustomerDetail = CustomerDetail.SelectRow(Id);
                if (Dt_CustomerDetail.Rows.Count > 0)
                {

                    hfId.Value = Dt_CustomerDetail.Rows[0]["Id"].ToString();
                    txtName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Name"]);
                    txtLastName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["LastName"]);
                    
                    txtMobile.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Mobile"]);
                    txtTell.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Tell"]);
                    txtAdress.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Adress"]);
                    txtPostalCode.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["PostalCode"]);

                }
                //BindCustomer
            }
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
    #endregion splitMoney
}