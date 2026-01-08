using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LevelUpgrade : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (RouteData.Values["ProductId"] != null)
            {
                DataTable dtRet = ShopUser.UpgradeToLevel(Function.GetNotNullIntegerValue(Session["UserId"].ToString().Split('~')[0]), Function.GetNotNullIntegerValue(RouteData.Values["ProductId"]));
                rptUpgrade.DataSource = dtRet;
                rptUpgrade.DataBind();

                drpPayment.DataSource = Payment.SelectBank(1);
                drpPayment.DataBind();
            }
        }
    }

    protected void rptUpgrade_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "PayPrice")
            {
                Label lblTitle = e.Item.FindControl("txtTitle") as Label;
                DataRow drRet = ShopUser.LevelUpgrade(Function.GetNotNullIntegerValue(e.CommandArgument),
                    Function.GetNotNullIntegerValue(HttpContext.Current.Session["UserId"].ToString().Split('~')[0]), Function.GetNotNullIntegerValue(drpPayment.SelectedItem.Value),
                    "تغییر سطح کاربری به " + lblTitle.Text);

                OnlinePayment(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(drRet["IdOrderPayment"].ToString()), Convert.ToInt64(drRet["Price"]));
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;            
        }
    }

    #region OnlinePayment
    public void OnlinePayment(int PaymentId, int IdOrderPayment, long Price)
    {
        string domain = "Bank.aspx";

        string callbackPage = "";
        DataTable dt = Portal.OrderPayment.UpgradeLevelOnlineSelect(IdOrderPayment, Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]));

        //Session["UserId"].ToString()
        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + IdOrderPayment.ToString() + "&ui=" + Session["UserId"].ToString().Split('~')[0];

        if (dt.Rows.Count > 0)
        {

            long PriceRial = 0;
            long PriceToman = 0;


            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
            {
                PriceRial = Price;
                PriceToman = Convert.ToInt64(Price.ToString().Substring(0, Price.ToString().Length - 1));

            }

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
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