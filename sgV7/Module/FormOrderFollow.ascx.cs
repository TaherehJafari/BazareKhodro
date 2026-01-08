using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Globalization;
using Portal;

public partial class Module_FormOrderFollow : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void BtnConfirm_Click(object sender, EventArgs e)
    {
        PersianCalendar _pc = new PersianCalendar();

        DataSet ds = OrderFormResualt.SelectRow(new object[] { "FacNum" , txtFactorNumber.Text });
        if (ds != null)
        {
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                ViewState["Id"] = dt.Rows[0]["Id"].ToString();
                pnlFactor.Visible = false;
                pnlInfo.Visible = true;

                DateTime Date = Convert.ToDateTime(dt.Rows[0]["CreateDate"]);
                lblDate.Text = _pc.GetYear(Date).ToString() + "/" + _pc.GetMonth(Date).ToString() + "/" + _pc.GetDayOfMonth(Date).ToString();

                dvDescription.InnerHtml = dt.Rows[0]["Description"].ToString().Replace("\r\n", "<br/>");
                lblStatusDesc.Text = dt.Rows[0]["StatusDesc"].ToString();
                lblPrice.Text = !string.IsNullOrEmpty(dt.Rows[0]["Price"].ToString()) ? dt.Rows[0]["Price"].ToString() +" "+ dt.Rows[0]["PriceDesc"].ToString() : "نامشخص";
                ViewState["PriceDesc"] = dt.Rows[0]["PriceDesc"].ToString();
                lblprepareTime.Text = !string.IsNullOrEmpty(dt.Rows[0]["prepareTime"].ToString()) ? dt.Rows[0]["prepareTime"].ToString() + " روز بعد از پرداخت " : "نامشخص";

                if (dt.Rows[0]["Status"].ToString() == "2")//اگر منتظر پرداخت است
                    btnPaymnt.Visible = true;

                DataTable dtFields = ds.Tables[1];
                if (dtFields.Rows.Count > 0)
                {
                    for (int i = 0; i < dtFields.Rows.Count; i++)
                    {
                        HtmlGenericControl div = new HtmlGenericControl();
                        div.Attributes.Add("class", "dvFields");
                        Label lblTitle = new Label();
                        lblTitle.Text = dtFields.Rows[i]["FieldTitle"].ToString() + " : ";
                        Label lblFieldValue = new Label();
                        lblFieldValue.Text = dtFields.Rows[i]["FieldValue"].ToString();
                        div.Controls.Add(lblTitle);
                        div.Controls.Add(lblFieldValue);
                        dvFields.Controls.Add(div);
                    }
                }
                lblmsg.Visible = false;

            }
            else
                lblmsg.Text = "شماره فاکتور وارد شده اشتباه است";
        }
    }
    protected void btnPaymnt_Click(object sender, EventArgs e)
    {
        pnlInfo.Visible = false;
        pnlPaymnt.Visible = true;

    }
    
    protected void btnConfirmPaymnt_Click(object sender, EventArgs e)
    {    
        PersianCalendar _pc = new PersianCalendar();

        DataSet ds = OrderFormResualt.SelectRow(new object[] { "PayNum", txtpaynum.Text });
        if (ds != null)
        {
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                ViewState["OrderType"] = dt.Rows[0]["OrderType"].ToString();
                pnlPaymnt.Visible = false;

                if (dt.Rows[0]["OrderType"].ToString() == "2")
                {
                    if (grdTransfer.Rows.Count == 0)
                    {
                        pnlTransfer.Visible = true;
                        grdTransfer.DataSource = Transfer.SelectAll();
                        grdTransfer.DataBind();
                    }
                    else
                        throw (new Exception("روش ارسال کالا را انتخاب کنید"));
                }
                else
                {
                    pnlTransfer.Visible = false;
                    pnlPriceInfo.Visible = true;
                }
                DateTime Date = Convert.ToDateTime(dt.Rows[0]["CreateDate"]);
                lblPriceDate.Text = _pc.GetYear(Date).ToString() + "/" + _pc.GetMonth(Date).ToString() + "/" + _pc.GetDayOfMonth(Date).ToString();

                dvDescription.InnerHtml = dt.Rows[0]["Description"].ToString();
                lblStatusDesc.Text = dt.Rows[0]["StatusDesc"].ToString();
                lblorderPrice.Text = !string.IsNullOrEmpty(dt.Rows[0]["Price"].ToString()) ? dt.Rows[0]["Price"].ToString() + dt.Rows[0]["PriceDesc"].ToString() : "نامشخص";
                lblpreparetimePrice.Text = !string.IsNullOrEmpty(dt.Rows[0]["prepareTime"].ToString()) ? dt.Rows[0]["prepareTime"].ToString() + " روز بعد از پرداخت " : "نامشخص";
                lblAllPrice.Text = dt.Rows[0]["Price"].ToString() +" "+ ViewState["PriceDesc"];
                dvTranferPrice.Visible = false;
                ViewState["AllPrice"] = dt.Rows[0]["Price"].ToString();

                DataTable dtFields = ds.Tables[1];
                if (dtFields.Rows.Count > 0)
                {
                    for (int i = 0; i < dtFields.Rows.Count; i++)
                    {
                        HtmlGenericControl div = new HtmlGenericControl();
                        div.Attributes.Add("class", "dvFields");

                        Label lblTitle = new Label();
                        lblTitle.Text = dtFields.Rows[i]["FieldTitle"].ToString() + " : ";
                        Label lblFieldValue = new Label();
                        lblFieldValue.Text = dtFields.Rows[i]["FieldValue"].ToString();
                        div.Controls.Add(lblTitle);
                        div.Controls.Add(lblFieldValue);
                        dvFieldsPrice.Controls.Add(div);
                    }
                }
                drpPayment.DataSource = Payment.SelectBank(1);//online
                drpPayment.DataBind();
                lblmsg.Visible = false;
            }
            else
            {
                lblmsg.Visible = true;                
                lblmsg.Text = "شناسه پرداخت وارد شده اشتباه است";
            }

        }
    }

    protected void btnEndPaymnt_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = OrderFormResualt.InsertOrder(Function.GetIntegerValue(drpPayment.SelectedValue), 1, Function.GetIntegerValue(ViewState["TransferId"]), Convert.ToInt64(ViewState["AllPrice"]), Convert.ToInt32(ViewState["Id"]));
        
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                OnlinePayment(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(Dr_Save["IdOrderPayment"].ToString()),  Convert.ToInt64(ViewState["AllPrice"]));
            }
        }
    }

    #region splitMoney

    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    /// 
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

    protected void btnAddTransfer_Click(object sender, EventArgs e)
    {
        if (ViewState["OrderType"].ToString() == "2")
        {
            bool Check = false;
            for (int i = 0; i < grdTransfer.Rows.Count; i++)
            {
                RadioButton rb = (RadioButton)grdTransfer.Rows[i].Cells[0].FindControl("RadioButton1");

                if (rb != null)
                {
                    if (rb.Checked)
                    {
                        ViewState["TransferId"] = grdTransfer.DataKeys[grdTransfer.Rows[i].RowIndex].Values[0].ToString();

                        Check = true;
                        DataTable dt = Transfer.SelectRow(Convert.ToInt32(grdTransfer.DataKeys[grdTransfer.Rows[i].RowIndex].Values[0].ToString()));

                        if (dt.Rows.Count > 0)
                        {
                            dvTranferPrice.Visible = true;
                            lblTransferPrice.Text = SplitMoney(dt.Rows[0]["Price"].ToString());
                        }
                    }
                }
            }

            if (Check == false)
            {
                throw (new Exception("روش ارسال کالا را انتخاب کنید"));
            }
        }

        if (lblTransferPrice.Text != "")
        {
            ViewState["AllPrice"] = Convert.ToInt64(ViewState["AllPrice"]) + Convert.ToInt64(lblTransferPrice.Text.Replace(",", ""));
            lblAllPrice.Text = ViewState["AllPrice"].ToString() + " " + ViewState["PriceDesc"].ToString();
        }
        pnlTransfer.Visible = false;
        pnlPriceInfo.Visible = true;
    }

    #region OnlinePayment
    public void OnlinePayment(int PaymentId, int IdOrderPayment, long Price)
    {

        string domain = "PaymentPage.aspx";

        string callbackPage = "";
        DataTable dt = OrderFormResualt.SelectOrderPayment(IdOrderPayment);


        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + IdOrderPayment.ToString();

        if (dt.Rows.Count > 0)
        {
            long PriceRial = 0;
            long PriceToman = 0;
            
            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
            {
                PriceRial = Price;
                PriceToman = Convert.ToInt32(Price.ToString().Substring(0, Price.ToString().Length - 1));
            }

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
            {
                PriceToman = Price;
                PriceRial = Convert.ToInt32(Price.ToString() + "0");
            }

            switch (Convert.ToInt32(dt.Rows[0]["BankId"].ToString()))
            {

                #region bank Parsian
                case 2://بانک پارسیان
                    ///گرفتن اطلاعات بانک پارسیان
                    com.pec24.www.EShopService service = new com.pec24.www.EShopService();
                    #region InsertFish
                    long authority = 0;
                    byte status = 0;
                    service.PinPaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceRial), IdOrderPayment, callbackPage, ref authority, ref status);
                    if (status == 0)
                        Response.Redirect("https://pec.shaparak.ir/pecpaymentgateway/" + "?au=" + authority.ToString(), true);
                    ///ثبت فیش جهت شارژ پنل
                    #endregion InsertFish
                    break;

                #endregion bank Parsian


                #region Mellat
                case 1:

                    try
                    {
                        string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                        string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
                        BankMelat.PaymentGatewayImplService service1 = new BankMelat.PaymentGatewayImplService();
                        string result = "";
                        try
                        {

                            result = service1.bpPayRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()),
                               dt.Rows[0]["PinCode"].ToString(),
                              dt.Rows[0]["Password"].ToString(),
                               IdOrderPayment,
                               PriceRial,
                               date,
                               time,
                               "Data",
                               callbackPage,
                               0);
                            try
                            {
                                System.IO.File.AppendAllText(HttpContext.Current.Server.MapPath("~/log.txt"), result);
                            }
                            catch { }
                        }
                        catch (Exception ex)
                        {
                            lblError.Text = " خطا در اتصال کد   ";
                            lblError.Visible = true;
                        }


                        String[] resultArray = result.Split(',');

                        if (resultArray[0] == "0")
                        {

                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postRefId('" + resultArray[1].ToString() + "');</script> ", false);
                        }
                        else
                        {
                            lblError.Text = " خطا در اتصال کد  خطا " + resultArray[0];
                            lblError.Visible = true;
                        }

                    }
                    catch (Exception err)
                    {


                        lblError.Visible = true;
                        lblError.Text = "ملت خطا در برقراری ارتباط با بانک" + err.Message;

                    }

                    break;

                #endregion Mellat


                #region ZarinPal
                case 9:

                    try
                    {
                        System.Net.ServicePointManager.Expect100Continue = false;

                        Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                        string Authority;

                        int Status = zp.PaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman) + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString().Split('~')[0], "", "", callbackPage, out Authority);

                        if (Status == 100)
                        {
                            Response.Redirect("https://www.zarinpal.com/pg/StartPay/" + Authority);
                        }
                        else
                        {
                            lblError.Text = " خطا در اتصال کد خطا " + Status;
                            lblError.Visible = true;
                        }

                    }

                    catch (Exception err)
                    {

                        lblError.Text = " خطا در اتصال کد خطا " + err.Message;
                        lblError.Visible = true;
                    }

                    break;
                #endregion ZarinPal


                #region JahanPay
                case 10:
                    Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ servicejahan = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();

                    string statusjaha = servicejahan.requestpayment(dt.Rows[0]["PinCode"].ToString(), PriceToman.ToString(), callbackPage, IdOrderPayment.ToString(), "", "");

                    if (Convert.ToInt64(statusjaha) >= 0)
                        Response.Redirect("http://www.jahanpay.com/pay_invoice/" + statusjaha);
                    else
                    {

                        lblError.Text = " خطا در اتصال کد خطا " + statusjaha.ToString();
                        lblError.Visible = true;
                    }
                    
                    break;
                #endregion JahanPay


                //تست نشده است

                #region IranZamin
                case 11:

                    string pgwPage = "https://sep.shaparak.ir/Payment.aspx";


                    try
                    {
                        // Session["ResNum"] = fish.ToString();
                        pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + IdOrderPayment + "&MID=" + dt.Rows[0]["PinCode"].ToString()
                                    + "&RedirectURL=" + callbackPage;

                        Response.Redirect(pgwPage, true);
                    }
                    catch (Exception err)
                    {
                        lblError.Text = "خطا در برقراری ارتباط با بانک";
                        lblError.Visible = true;

                    }


                    break;
                #endregion IranZamin

            }
        }

    }
    #endregion OnlinePayment

}