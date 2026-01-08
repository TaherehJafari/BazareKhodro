using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Text;

public partial class Admin_PaymentOnlineInfo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        //PageDrop();

        if (!IsPostBack)
        {

            DataTable dtPaymentType = Portal.TbPublic.SelectAll(null, null, null, null, "Payment", true);
            if (dtPaymentType.Rows.Count > 0)
            {
                DataRow[] rw = dtPaymentType.Select("Value<>'4' and Value<>'6' ");
                rblPayment.DataSource = GetDataTable(rw);
                rblPayment.DataBind();
                rblPayment.SelectedIndex = 0;
                if (dtPaymentType.Rows.Count == 1)
                {
                    rblPayment.Visible = false;
                }
                BindData();
                BindInfoDetailPayment();
            }
        }
      
    }

    public void BindData()
    {
        DataTable dt = Portal.OnlinePayments.SelectRowUpdate(Convert.ToInt32(Request.QueryString["Id"]));
        if (dt.Rows.Count > 0)
        {
            txtName.Text = dt.Rows[0]["Name"].ToString();
            txtFamily.Text = dt.Rows[0]["Family"].ToString();

            txtNationalcode.Text = dt.Rows[0]["NationalCode"].ToString();
            txtMobile.Text = dt.Rows[0]["Mobile"].ToString();
            txtWhyDescription.Text = dt.Rows[0]["WhyDescription"].ToString();
            rblPayment.SelectedValue = dt.Rows[0]["PaymentType"].ToString();
            drpPayment.SelectedValue = rblPayment.SelectedValue = dt.Rows[0]["PaymentId"].ToString();
            txtNumber.Text = dt.Rows[0]["Number"].ToString();
            txtDate.Text = dt.Rows[0]["Shamsidate"].ToString();
            txtPrice.Text = dt.Rows[0]["Price"].ToString();
            drpStatus.SelectedValue = dt.Rows[0]["PayStatus"].ToString();
            txtDescription.Text = dt.Rows[0]["Description"].ToString();


        
        }
    
    
    }


    public void BindInfoDetailPayment()
    {


        DataTable dt = TbPublic.SelectAll(Convert.ToInt32(rblPayment.SelectedValue), "Payment");
 
        if (rblPayment.SelectedValue != "6")
        {
            drpPayment.DataSource = Payment.SelectBank(Convert.ToInt32(rblPayment.SelectedValue));
            drpPayment.DataBind();
        }
        txtDate.Text = PublicMethod.getDate();
        //    txtPrice.Text = SplitMoney(ViewState["Price"].ToString());

      
        plcPayment.Visible = false;
        drpPayment.Visible = false;
        switch (rblPayment.SelectedValue)
        {
            case "1"://پرداخت با انلاین
                plcPayment.Visible = false;
                drpPayment.Visible = true;
                break;
            case "2"://پرداخت با فیش

                lblTextNumber.Text = "شماره فیش";
                lblDate.Text = "تاریخ پرداخت";
                plcPayment.Visible = true;
                drpPayment.Visible = true;
                break;
            case "3"://پرداخت با چک
                lblTextNumber.Text = "شماره چک";
                lblDate.Text = "تاریخ وصول چک";
                plcPayment.Visible = true;
                break;

            case "4"://پرداخت در مکان
                drpPayment.Visible = false;
                plcPayment.Visible = false;
                break;
            case "5"://پرداخت کارت به کارت
                lblTextNumber.Text = "شماره کارت";
                lblDate.Text = "تاریخ پرداخت";
                plcPayment.Visible = true;
                drpPayment.Visible = true;

                break;

        }
    }
    private DataTable GetDataTable(DataRow[] Dr)
    {
        DataTable Dt = new DataTable();
        Dt.Columns.Add("Name");
        Dt.Columns.Add("Value");
        Dt.Columns.Add("Value1");
        Dt.Columns.Add("Description");
        foreach (DataRow thisRow in Dr)
        {
            Dt.Rows.Add(thisRow.ItemArray);
        }
        Dt.AcceptChanges();
        return Dt;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = OnlinePayments.InsertRow(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(rblPayment.SelectedValue),Convert.ToInt32( drpStatus.SelectedValue), Convert.ToInt64(txtPrice.Text.Replace(",", "")), txtName.Text, txtFamily.Text, txtNationalcode.Text, txtMobile.Text, txtDescription.Text, txtWhyDescription.Text, null, (DateTime)PublicMethod.ConvertToMiladi(txtDate.Text), txtNumber.Text,Convert.ToInt32(Request.QueryString["Id"]));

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
}