using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventReportGeneral : System.Web.UI.Page
{
    public Int64 SumTicketPrice = 0, SumDiscount = 0,SumTax = 0, SumTotal = 0;
    public int CountTicket = 0;
    public string PriceType = "";
    public Int64 Total = 0;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx", true);

        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 103))
                    Response.Redirect("../NoAccess.aspx");
                else
                {

                    BindDrp(Session["Admin"].ToString());

                }
            }
            else
                BindDrp(null);
            
          
        }
    }


    protected void BtnPdf_Click(object sender, EventArgs e)
    {
        string[] arrayList = { "Themes/Public/bootstrap/css/bootstrap.rtl.min.css", "/Themes/Admintheme/Styles/stylesheet.css" };


        Helper.ConvertToPdf(pnlShowReport, arrayList);
    }

    protected void BindGrid()
    {
       
        DataSet dt = Event.GetGeneralReport(Convert.ToInt32(drpCategory.Value),new object []{"HallId",((drpHall.Value=="0") ||(drpHall.Items.Count==0))?null:drpHall.Value});
        if (dt != null)
        {
            DataTable dtpublic = dt.Tables[0];
            if (dtpublic.Rows.Count > 0)
            {
                BtnPdf.Visible = true;
                lblEventTilte.Text = dtpublic.Rows[0]["EventName"].ToString();
                lblCountSans.Text = dtpublic.Rows[0]["SansCount"].ToString();
                lblCountAllChair.Text = dtpublic.Rows[0]["CountAllChair"].ToString();//
                lblSellesChair.Text = dtpublic.Rows[0]["CountSellChair"].ToString();//
                lblFreeChair.Text = dtpublic.Rows[0]["CountFreeChair"].ToString();//
            }
            DataTable dtSans = dt.Tables[1];
            if (dtSans.Rows.Count > 0)
            {
                Repeater1.DataSource = dtSans;
                Repeater1.DataBind();

                PriceType = dtSans.Rows[0]["priceType"].ToString();

                DataTable dtpayment = dt.Tables[2];
                lblcreditPatmnet.Text = long.Parse(dtpayment.Rows[0]["CreditShopingPayment"].ToString()).ToString("N0") + " " + PriceType;
                lblCashPayment.Text = long.Parse(dtpayment.Rows[0]["BuycashPayment"].ToString()).ToString("N0") + " " + PriceType;
                lblCreditCart.Text = long.Parse(dtpayment.Rows[0]["CreditCartPayment"].ToString()).ToString("N0") + " " + PriceType;
                lblUserPayment.Text = long.Parse(dtpayment.Rows[0]["TotalUser"].ToString()).ToString("N0") + " " + PriceType;
                Total = long.Parse(dtpayment.Rows[0]["CreditShopingPayment"].ToString()) + long.Parse(dtpayment.Rows[0]["BuycashPayment"].ToString()) + long.Parse(dtpayment.Rows[0]["CreditCartPayment"].ToString()) + long.Parse(dtpayment.Rows[0]["TotalUser"].ToString());
                lblTotal.Text = Total.ToString("N0");

            }
        }
    }
    private void BindDrp(object AdminId)
    {
        DataTable Dt_Category = null; 
        if(AdminId!=null)
            Dt_Category = Event.SelectAll_custom(null, null, new object[] { "UserId ", Function.GetIntegerValue(Session["Admin"].ToString()) });
        else
            Dt_Category = Event.SelectAll_custom(null, null);

        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
      

    }
    private void BindDrpHall()
    {
        DataTable Dt_Hall = null;
        if (drpCategory.Value != "0")
        {
            Dt_Hall = Hall.SelectAllHallWithEventDay(Int32.Parse(drpCategory.Value.ToString()));

            drpHall.DataSource = Dt_Hall;
            drpHall.TextField = "Name";
            drpHall.ValueField = "HallId";
            drpHall.DataBind();
            drpHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

        }
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindDrpHall();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        pnlShowReport.Visible = true;
        BindGrid();
    }
    protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Label lblEventId = (Label)e.Item.FindControl("lblEventId");
            Label lblEventDayId = (Label)e.Item.FindControl("lblEventDayId");
            DataSet dt = Event.GetGeneralReportPart2(Int32.Parse(lblEventId.Text), Int32.Parse(lblEventDayId.Text));
            DataTable dtEventDay = dt.Tables[0];
            Repeater rp = (Repeater)e.Item.FindControl("rptAdmin");
            rp.DataSource = dtEventDay;
            rp.DataBind();
            CountTicket = 0;
            SumTicketPrice = 0;
            SumDiscount = 0;
            SumTotal = 0;
            SumTax = 0;
            SumDiscount = 0;
            Total += Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[6]);
           // lblTotal.Text = Total.ToString("N0") + PriceType;
        }
    }
    protected void rptAdmin_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            PriceType=((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[3].ToString();
            CountTicket += Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[4]) + Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[9]) + Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[14]);
            SumTicketPrice += Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[5])+Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[10])+Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[15]);
            SumDiscount += Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[6])+ Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[11])+ Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[16]);
            SumTax += Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[7]) + Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[12]) + Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[17]);
            SumTotal += Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[8]) + Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[13])+ Convert.ToInt64(((System.Data.DataRowView)(e.Item.DataItem)).Row.ItemArray[18]);
          
        }
    }
}