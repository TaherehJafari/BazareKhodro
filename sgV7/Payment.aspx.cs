using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Paymentpage : System.Web.UI.Page
{   
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (!IsPostBack)
            {
                DataTable dtPaymentType = TbPublic.SelectAll(null, null, null, null, "Payment", true);
                for (int i = 0; i < dtPaymentType.Rows.Count; i++)
                {
                    if (dtPaymentType.Rows[i]["Value"].ToString() == "4")
                        dtPaymentType.Rows.RemoveAt(i);
                }
                rblPayment.DataSource = dtPaymentType;
                rblPayment.DataBind();
            }
        }
        #region ChangePayment
        protected void rblPayment_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable Price = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price" });

            DataRow[] dtPrice = Price.Select("Value1=True");
            lblTypePrice.Text = dtPrice[0]["Name"].ToString();

            DataTable dt = TbPublic.SelectAll(Convert.ToInt32(rblPayment.SelectedValue), "Payment");
            lblDescPayment.Text = dt.Rows[0]["Description"].ToString();

            drpPayment.DataSource = Payment.SelectBank(Convert.ToInt32(rblPayment.SelectedValue));
            drpPayment.DataBind();
            txtDate.Text = PublicMethod.getDate();
           // txtPrice.Text = SplitMoney(Session["Price"].ToString());
           // lblTypePrice.Text = TypePrice();
            txtNumber.Text = "";
            drpPayment.ClearSelection();

            switch (rblPayment.SelectedValue)
            {
                case "1"://پرداخت با انلاین
                    plcPayment.Visible = true;
                    drpPayment.Visible = true;
                    pnlnotOnline.Visible = false;
                    break;
                case "2"://پرداخت با فیش

                    lblTextNumber.Text = "شماره فیش";
                    lblDate.Text = "تاریخ پرداخت";
                    plcPayment.Visible = true;
                    drpPayment.Visible = true;
                    pnlnotOnline.Visible = true;
                    break;

                case "3"://پرداخت با چک
                    lblTextNumber.Text = "شماره چک";
                    lblDate.Text = "تاریخ وصول چک";
                    plcPayment.Visible = true;
                    pnlnotOnline.Visible = true;
                    break;

                case "4"://پرداخت در مکان
                    drpPayment.Visible = false;
                    plcPayment.Visible = false;
                    pnlnotOnline.Visible = true;

                    break;
                case "5"://پرداخت کارت به کارت
                    lblTextNumber.Text = "شماره کارت";
                    lblDate.Text = "تاریخ پرداخت";
                    plcPayment.Visible = true;
                    drpPayment.Visible = true;
                    pnlnotOnline.Visible = true;

                    break;
            }

        }
        #endregion ChangePayment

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

        //public string TypePrice()
        //{
        //    return ViewState["priceType"].ToString();
        //}


        #region OnlinePayment
        public void OnlinePayment(int PaymentId,  int IdOrderPayment)
        {

            string domain = "Bank.aspx";

            string callbackPage = "";
            DataTable dt = Portal.OrderPayment.SelectRow(IdOrderPayment, Convert.ToInt32(Session["UserId"].ToString()));


            callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + IdOrderPayment.ToString() + "&ui=" + Session["UserId"].ToString().Split('~')[0];

            if (dt.Rows.Count > 0)
            {

                int PriceRial = 0;
                int PriceToman = 0;
                int p = Convert.ToInt32(txtPrice.Text.Replace(",", ""));
          
                    if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
                    {
                        PriceRial = p;
                        PriceToman = Convert.ToInt32(p.ToString().Substring(0, p.ToString().Length - 1));
                    }

                if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
                {
                    PriceToman = Convert.ToInt32(p);
                    PriceRial = Convert.ToInt32(p.ToString() + "0");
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
                        service.PinPaymentRequest(dt.Rows[0]["PinCode"].ToString(), PriceRial, IdOrderPayment, callbackPage, ref authority, ref status);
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
                        //در کنسرت به سشن فیلد دیگری اضافه شده برای همین از اسپیلیت استفاده شده

                            int Status = zp.PaymentRequest(dt.Rows[0]["PinCode"].ToString(), PriceToman, " پرداخت مبلغ " + PriceToman + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString().Split('~')[0], "", "", callbackPage, out Authority);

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


        protected void btnPaymnt_Click(object sender, EventArgs e)
        {
            try
            {
                switch (rblPayment.SelectedValue)
                {

                    case "2"://پرداخت با فیش
                        if (txtNumber.Text == "")
                            throw (new Exception("شماره فیش را وارد کنید"));
                        break;
                    case "3"://پرداخت با چک
                        if (txtNumber.Text == "")
                            throw (new Exception("شماره چک  را وارد کنید"));
                        break;

                    case "5"://پرداخت کارت به کارت
                        if (txtNumber.Text == "")
                            throw (new Exception("شماره کارت  را وارد کنید"));

                        break;

                }
            
                int Price = Convert.ToInt32(txtPrice.Text.Replace(",",""));
                if (rblPayment.SelectedValue == "2" || rblPayment.SelectedValue == "3" || rblPayment.SelectedValue == "5")
                {
                    if (txtDate.Text == "")
                        throw (new Exception("تاریخ را مشخص کنید"));
                    if (txtPrice.Text == "")
                        throw (new Exception("مبلغ را مشخص کنید"));
                    Price = Convert.ToInt32(Price);
                }

                DataRow Dr_Save = Payment.InsertpaymentOrder(Function.GetIntegerValue(drpPayment.SelectedValue), Convert.ToInt32(rblPayment.SelectedValue), txtDate.Text == "" ? DateTime.Now : (DateTime)PublicMethod.ConvertToMiladi(txtDate.Text), txtNumber.Text, Price, Convert.ToInt32(SettingSite.Decrypt(Request.QueryString["Id"])), Convert.ToInt32(Session["UserId"].ToString()));


            if (Dr_Save != null)
                {

                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        if (rblPayment.SelectedValue == "2" || rblPayment.SelectedValue == "3" || rblPayment.SelectedValue == "4" || rblPayment.SelectedValue == "5")
                        {
                            Response.Redirect("Bank.aspx?Id=" +  Convert.ToInt32(Dr_Save[1]) + "&ui=" + Session["UserId"].ToString().Split('~')[0], false);
                        }

                        if (rblPayment.SelectedValue == "1")
                            OnlinePayment(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(Dr_Save[1]));

                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }
    
}