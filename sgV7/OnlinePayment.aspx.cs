using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class OnlinePayment : System.Web.UI.Page
{
    //--------------------------------------- صفحه پرداخت آنلاین که در منو لینک دارد و شبیه پرداخت های قبلی است---------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            DataTable dtPrice = TbPublic.SelectAll(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
            lblPriceType.Text = dtPrice.Rows[0]["Name"].ToString();
            ViewState["priceType"] = dtPrice.Rows[0]["Value"].ToString();


            if (Request.QueryString.Count > 0)
            {
                string P = Request.QueryString["pr"];
                txtPrice.Text = SplitMoney(P);
                txtPrice.Enabled = false;


                string des = Request.QueryString["des"];
                txtWhyDescription.Text = des;
                txtWhyDescription.Enabled = false;

            }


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
                BindInfoDetailPayment();
            }
        }
    }

    private DataTable GetDataTable(DataRow[] Dr)
    {
        DataTable Dt = new DataTable();
        Dt.Columns.Add("Name");
        Dt.Columns.Add("Value");
        Dt.Columns.Add("Value1");
        Dt.Columns.Add("Id");
        Dt.Columns.Add("Description");
        foreach (DataRow thisRow in Dr)
        {
            Dt.Rows.Add(thisRow.ItemArray);
        }
        Dt.AcceptChanges();
        return Dt;
    }

    public string TypePrice()
    {
        return ViewState["priceType"].ToString();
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

    public void BindInfoDetailPayment()
    {


        DataTable dt = TbPublic.SelectAll(Convert.ToInt32(rblPayment.SelectedValue), "Payment");
        lblDescPayment.Text = dt.Rows[0]["Description"].ToString();
        if (rblPayment.SelectedValue != "6")
        {
            drpPayment.DataSource = Payment.SelectBank(Convert.ToInt32(rblPayment.SelectedValue));
            drpPayment.DataBind();
        }
        txtDate.Text = PublicMethod.getDate();
    //    txtPrice.Text = SplitMoney(ViewState["Price"].ToString());

        txtNumber.Text = "";
        drpPayment.ClearSelection();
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

    #region ChangePayment
    protected void rblPayment_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindInfoDetailPayment();

    }
    #endregion ChangePayment

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = OnlinePayments.InsertRow(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(rblPayment.SelectedValue), 2, Convert.ToInt64(txtPrice.Text.Replace(",", "")), txtName.Text, txtFamily.Text, txtNationalcode.Text, txtMobile.Text, null, txtWhyDescription.Text, null,  (DateTime)PublicMethod.ConvertToMiladi(txtDate.Text), txtNumber.Text);
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save["Valid"]))
            {
                if (rblPayment.SelectedValue == "2" || rblPayment.SelectedValue == "3" || rblPayment.SelectedValue == "4" || rblPayment.SelectedValue == "5" || rblPayment.SelectedValue == "6")
                {
                    Response.Redirect("BankOnline.aspx?Id=" + EncryptDecryptQueryString.Encrypt(Dr_Save["OnlineId"].ToString()), false);
                }

                if (rblPayment.SelectedValue == "1")
                    OnlinePardakht(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(Dr_Save["OnlineId"].ToString()), Convert.ToInt64(txtPrice.Text.Replace(",", "")));
            }
            else
            {
                lblError.Visible = true;
                lblError.Text = Dr_Save["Msg"].ToString();
            }
        }
    }

    #region OnlinePayment
    public void OnlinePardakht(int PaymentId, int IdOrderPayment, long Price)
    {
        try
        {
            string domain = "BankOnline.aspx";
            string callbackPage = "";
            DataTable dt = Portal.Payment.SelectByField(PaymentId);
            callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" +  IdOrderPayment.ToString();

            if (dt.Rows.Count > 0)
            {
                long PriceRial = 0;
                long PriceToman = 0;

                if (Convert.ToInt32(ViewState["priceType"]) == 1)//واحد پولی سایت به ریال
                {
                    PriceRial = Price;
                    PriceToman = Convert.ToInt64(Price.ToString().Substring(0, Price.ToString().Length - 1));
                }

                if (Convert.ToInt32(ViewState["priceType"]) == 2)//واحد پولی سایت به تومان
                {
                    PriceToman = Price;
                    PriceRial = Convert.ToInt64(Price.ToString() + "0");
                }

                switch (Convert.ToInt32(dt.Rows[0]["BankId"].ToString()))
                {
                    #region bank Parsian
                    case 2://بانک پارسیان
                           ///گرفتن اطلاعات بانک پارسیان
                        BankParisan.SaleService bParsian = new BankParisan.SaleService();
                        BankParisan.ClientSaleRequestData requestData = new BankParisan.ClientSaleRequestData();
                        requestData.Amount = Convert.ToInt32(PriceRial);
                        requestData.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                        requestData.OrderId = IdOrderPayment;
                        requestData.CallBackUrl = callbackPage;
                        BankParisan.ClientSaleResponseData service = bParsian.SalePaymentRequest(requestData);
                        if (service.Status == 0 && service.Token > 0)
                        {
                            Response.Redirect("https://pec.shaparak.ir/NewIPG/?Token=" + service.Token.ToString());
                        }
                        else
                            throw (new Exception(" خطا در اتصال کد  خطا " + service.Status));

                        ///ثبت فیش جهت شارژ پنل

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
                                throw (new Exception("خطا در اتصال کد "));
                            
                            }


                            String[] resultArray = result.Split(',');

                            if (resultArray[0] == "0")
                            {

                                ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postRefId('" + resultArray[1].ToString() + "');</script> ", false);
                            }
                            else
                            {
                                throw (new Exception(" خطا در اتصال کد  خطا " + resultArray[0]));
                    
                            }

                        }
                        catch (Exception err)
                        {
                            throw (new Exception(" خطا بانک ملت : " + err.Message));
              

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
                                throw (new Exception(" خطا در اتصال کد خطا " + Status));
                   
                            }

                        }

                        catch (Exception err)
                        {

                            throw (new Exception(" خطا زرین پال : "+err.Message));
        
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
                            throw (new Exception(" خطا در اتصال کد خطا " + statusjaha.ToString()));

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
                            throw (new Exception("خطا در برقراری ارتباط با بانک"));

                        }


                        break;
                    #endregion IranZamin




                }
            }
        }
        catch (Exception ex)
        {
  lblError.Text = ex.Message;
            lblError.Visible = true;
            Portal.OnlinePayments.Update(IdOrderPayment, 3, ex.Message);//عدم تائید

          
        }

    }
    #endregion OnlinePayment


    //public void BindPayment()
    //{
    //    DataTable dtbank = new DataTable();
    //    dtbank = Payment.SelectBank(1);

    //    drpPayment.DataSource = dtbank;
    //    drpPayment.DataBind();
    //    drpPayment.Visible = true;
    //}
}