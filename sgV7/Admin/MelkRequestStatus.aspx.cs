using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_MelkRequestStatus : System.Web.UI.Page
{
    //------------------------------صفحه بررسی وضعیت ملک  درخواست داده شده---------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        //Button btn = (Button)sender;
        //string melkId = btn.CommandArgument;
        if (!IsPostBack)
        {
            DataTable dt = Portal.MelkRequest.Selectone(Convert.ToInt32(Request.QueryString["Id"]));

            lblmelkType.Text = dt.Rows[0]["MelkTypeName"].ToString();
            lblMelkAssin.Text = dt.Rows[0]["AssignmentTypeName"].ToString();

            lblLowprice.Text = dt.Rows[0]["LowPrice"].ToString() + dt.Rows[0]["UnitPriceAllName"].ToString();
            lblHighprice.Text = dt.Rows[0]["HighPrice"].ToString() + dt.Rows[0]["UnitPriceAllName"].ToString();
            lblLowPriceMortage.Text = dt.Rows[0]["LowPriceMortgage"].ToString() + dt.Rows[0]["UnitPricemortgageName"].ToString();
            lblHighPriceMortage.Text = dt.Rows[0]["HighPriceMortgage"].ToString() + dt.Rows[0]["UnitPricemortgageName"].ToString();
            lblLowPriceRent.Text = dt.Rows[0]["LowPriceRent"].ToString() + dt.Rows[0]["UnitPriceRentName"].ToString();
            lblhighPriceRent.Text = dt.Rows[0]["HighPriceRent"].ToString() + dt.Rows[0]["UnitPriceRentName"].ToString();
           
            if (dt.Rows[0]["ProvinceName"] != null)
                lblRange.Text += "استان: " + dt.Rows[0]["ProvinceName"].ToString();//-----------province
            //if (dt.Rows[0]["RegionName"] != null)
            //    lblRange.Text += "  منطقه :" + dt.Rows[0]["RegionName"].ToString();

           
           //---------------------------User Information--------------------------
            lblUserName.Text = dt.Rows[0]["Name"].ToString() +" "+ dt.Rows[0]["LastName"].ToString();
            lblUserType.Text = dt.Rows[0]["UserType"].ToString();
            lblMobile.Text = dt.Rows[0]["Mobile"].ToString() ;
            
            //-----------------------------status------------------------
            //  if (dtdetail.Rows[0]["Show"].ToString() == "0")
            {
                drpStatus.SelectedValue = dt.Rows[0]["MelkStatus"].ToString();
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        MelkRequest.UpdateShow(Convert.ToInt32(drpStatus.SelectedValue), Convert.ToInt32(Request.QueryString["Id"]));
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}