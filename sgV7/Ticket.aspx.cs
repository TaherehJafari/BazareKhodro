using ir.shaparak.pna;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Patagames.Pdf.Net.Controls.WinForms;
using Portal;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Ticket : System.Web.UI.Page
{
    private string refrenceNumber = string.Empty;
    private string reservationNumber = string.Empty;
    private string transactionState = string.Empty;
    private string SamanRRN= string.Empty;
    private static string TransactionForTicket = string.Empty;
    private static string TicketId = string.Empty;
    bool isError = false;
    string errorMsg = "";
    string succeedMsg = "";
    readonly object locker = new object();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                //    PlcTicketPrint.Visible = false;
                bool delete = false;
                int IdOrderPayment = Convert.ToInt32(Request.QueryString["Id"].ToString());
                //3254;
                //
                // Response.Write(Request.QueryString["Id"].ToString());
                DataTable dt = null;
                string Description = ""; //توضیحات ثبت جهت  خرید 

                string FishId = "";
                string bankparam = "";
                ViewState["backform"] = Request.Form;
                int UserId = 0;
                try
                {

                    bool Payment = false;//چک کردن پرداخت اگر false باشد انجام نشده است

                    ///New
                    if (Session["UserId"] == null || Session["UserId"].ToString() == string.Empty)
                    {
                        if (Request["ui"] != null)
                        {
                            string[] userinfo = Request["ui"].ToString().Split('~');
                            UserId = Convert.ToInt32(userinfo[0]);
                            Session["UserId"] = UserId;
                        }
                    }
                    else
                    {
                        string[] userinfo = Session["UserId"].ToString().Split('~');
                        UserId = Convert.ToInt32(userinfo[0]);
                    }
                    ///new
                    ///for Temp228

                    dt = Portal.ConcertTicket.SelectRow(IdOrderPayment);
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            long Price = Convert.ToInt64(dt.Rows[0]["Price"].ToString());
                            long PriceRial = 0;
                            long PriceToman = 0;


                            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
                            {
                                PriceRial = Price;
                                if (Price != 0)
                                    PriceToman = Convert.ToInt32(Price.ToString().Substring(0, Price.ToString().Length - 1));

                            }

                            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
                            {
                                PriceToman = Price;
                                PriceRial = Convert.ToInt32(Price.ToString() + "0");
                            }

                            if (Session["Admin"] != null)
                            {
                                btnAdmin.Visible = true;
                                btnBack.Visible = true;
                                btnAdmin.PostBackUrl = "/Admin/Concert/EventManage.aspx";
                                btnBack.PostBackUrl = "/concert/" + dt.Rows[0]["EventId"].ToString() + "?Admin=1";
                            }
                            else
                            {
                                btnAdmin.Visible = false;
                                if (dt.Rows[0]["AccessTime"].ToString() == "0")
                                    btnBack.Visible = false;
                                else
                                {
                                    btnBack.Visible = true;
                                    btnBack.Text = "بازگشت به صغحه خرید";
                                    btnBack.PostBackUrl = "/Event/" + dt.Rows[0]["EventId"].ToString();
                                }
                            }


                            if (Convert.ToInt16(dt.Rows[0]["PayStatus"].ToString()) == 2)
                            {

                                Int16 PaymentType = Convert.ToInt16(dt.Rows[0]["TypePayment"].ToString());//روش پرداخت
                                
                                #region OnlinePayment
                                if (PaymentType == 1)//پرداخت انلاین
                                {

                                    #region  BankParsian

                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 2)//بانک پارسیان
                                    {

                                        try
                                        {


                                            if (Request.Form["Token"] != "")
                                            {

                                                BankParsianConfirm.ClientConfirmRequestData data = new BankParsianConfirm.ClientConfirmRequestData();
                                                data.Token = Convert.ToInt64(Request.Form["Token"]);
                                                data.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                                                BankParsianConfirm.ConfirmService bParsian = new BankParsianConfirm.ConfirmService();

                                                BankParsianConfirm.ClientConfirmResponseData ConfirmPayment = bParsian.ConfirmPayment(data);


                                                if (ConfirmPayment.Status == 0 && ConfirmPayment.RRN > 0)
                                                {
                                                    Payment = true;

                                                    Description = "پرداخت از بانک پارسیان:";
                                                    FishId = ConfirmPayment.RRN.ToString();
                                                }
                                                else
                                                {
                                                    try
                                                    {
                                                        ir.shaparak.pec.ClientReversalRequestData Reversal = new ir.shaparak.pec.ClientReversalRequestData();
                                                        Reversal.Token = Convert.ToInt64(Request.Form["Token"]);
                                                        Reversal.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                                                        ir.shaparak.pec.ReversalService rs = new ir.shaparak.pec.ReversalService();
                                                        ir.shaparak.pec.ClientReversalResponseData confirmReversal = rs.ReversalRequest(Reversal);
                                                        delete = true;
                                                        throw (new Exception(ConfirmPayment.Status + "  پرداخت از درگاه بانک پارسیان با مشکل مواجه شده است با خطای شماره "));
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        delete = true;
                                                        throw (new Exception(ConfirmPayment.Status + "  پرداخت از درگاه بانک پارسیان با مشکل مواجه شده است با خطای شماره "));
                                                    }
                                                }


                                            }
                                            else
                                            {
                                                delete = true;
                                                throw (new Exception("پرداخت از طرف بانک پارسیان با مشکل مواجه شده است"));
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }

                                    }

                                    #endregion  BankParsian

                                    #region  BankMellat

                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 1)
                                    {


                                        try
                                        {

                                            if (Convert.ToInt32(Request.Params["ResCode"].ToString()) == 0)
                                            {


                                                BankMelat.PaymentGatewayImplService MellatOnlinePay = new BankMelat.PaymentGatewayImplService();

                                                string verifyResult;
                                                string settleResult;
                                                string[] VerifyArray;
                                                string[] settleArray;
                                                verifyResult = MellatOnlinePay.bpVerifyRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Convert.ToInt64(dt.Rows[0]["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                                VerifyArray = verifyResult.Split(',');

                                                settleResult = MellatOnlinePay.bpSettleRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Convert.ToInt64(dt.Rows[0]["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                                settleArray = settleResult.Split(',');

                                                if (settleArray == null && settleArray == null)
                                                    throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است"));
                                                else

                                                if (settleArray != null && settleArray[0] == "0")
                                                {

                                                    Payment = true;
                                                    Description = "پرداخت از بانک ملت:";
                                                    FishId = Request.Params["SaleReferenceId"].ToString();
                                                    bankparam = Request.Params["saleOrderId"].ToString() + "," + Request.Params["saleReferenceId"].ToString();
                                                }
                                                if (settleArray[0] != "0" && VerifyArray[0] == "0")
                                                {
                                                    MellatOnlinePay.bpReversalRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Convert.ToInt64(dt.Rows[0]["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                                    delete = true;
                                                    throw (new Exception(settleArray[0].ToString() + "  پرداخت از درگاه بانک ملت با مشکل مواجه شده است با خطای شماره "));

                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(Request.Params["ResCode"].ToString()) > 0)
                                                {
                                                    delete = true;

                                                    if (Convert.ToInt32(Request.Params["ResCode"].ToString()) == 17)
                                                        throw (new Exception("كاربر از انجام تراكنش منصرف شده است"));
                                                    else
                                                        throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است"));
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }
                                    }
                                    #endregion  BankMellat

                                    #region  BankTejarat

                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 3)
                                    {


                                        try
                                        {
                                            var token = Request.Params["token"].ToString();

                                            var resultCode = Request.Params["resultCode"];

                                            var referenceId = Request.Params["referenceId"];

                                            using (var VerifyService = new VerifyBankTejart.Verify())
                                            {
                                                long res = PriceRial;
                                                bool resspef = false;
                                                if (!string.IsNullOrEmpty(resultCode) && resultCode == "100")
                                                {


                                                    VerifyService.KicccPaymentsVerification(token, dt.Rows[0]["PinCode"].ToString(), referenceId, dt.Rows[0]["Password"].ToString(), out res, out resspef);
                                                    if (res > 0)
                                                    {
                                                        //Response.Write(resspef.ToString());

                                                        //Response.Write(res.ToString());
                                                        Payment = true;


                                                        Description = "پرداخت از بانک تجارت:";



                                                        FishId = Request.Params["ReferenceId"].ToString();


                                                        //  Verification succed , your statements Goes here

                                                    }
                                                    else
                                                    {
                                                        delete = true;
                                                        throw (new Exception(res + "  پرداخت از درگاه بانک تجارت با مشکل مواجه شده است با خطای شماره "));

                                                        //  Verification Failed , your statements Goes here

                                                    }
                                                }
                                                else
                                                {
                                                    delete = true;
                                                    if (resultCode == "110")
                                                        throw (new Exception("كاربر از انجام تراكنش منصرف شده است"));
                                                    else if (resultCode == "120")
                                                        throw (new Exception("موجودی حساب کافی نمی باشد"));


                                                    else

                                                        throw (new Exception("  پرداخت از درگاه بانک تجارت با مشکل مواجه شده است "));


                                                }

                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }
                                    }
                                    #endregion  BankTejarat
                                    #region BankSaman
                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 8)
                                    {
                                        try
                                        {

                                            if (RequestUnpack())
                                            {

                                                if (transactionState.Equals("OK"))
                                                {
                                                    //lbl1.Text = "OK";

                                                    ServicePointManager.ServerCertificateValidationCallback =
                                                        delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

                                                    var refNum = Request.Params["RefNum"].ToString();
                                                    NameValueCollection n = new NameValueCollection();
                                                    n.Add("RefNum", refNum);
                                                    n.Add("TerminalNumber", dt.Rows[0]["Terminal"].ToString());
                                                    WebClient client = new WebClient();
                                                    byte[] responseArray = client.UploadValues("https://sep.shaparak.ir/verifyTxnRandomSessionkey/ipg/VerifyTransaction", n);
                                                    var result = System.Text.Encoding.UTF8.GetString(responseArray);
                                                    var results = JsonConvert.DeserializeObject<SamanOutputResult>(result);
                                                    if (results.ResultCode == 0)
                                                    {
                                                        if (results.Success)
                                                        {
                                                            if (PriceRial.ToString() == results.TransactionDetail.OrginalAmount)
                                                            {
                                                                Payment = true;
                                                                Description = " پرداخت موفق  از درگاه سامان ";
                                                                FishId = results.TransactionDetail.RRN;//;
                                                            }
                                                            else
                                                            {
                                                                delete = true;
                                                                NameValueCollection nreveres = new NameValueCollection();
                                                                n.Add("RefNum", refNum);
                                                                n.Add("TerminalNumber", dt.Rows[0]["Terminal"].ToString());
                                                                WebClient clientReverse = new WebClient();
                                                                byte[] responseArrayReverse = clientReverse.UploadValues("https://sep.shaparak.ir/verifyTxnRandomSessionkey/ipg/ReverseTransaction", nreveres);
                                                                var resultReverse = System.Text.Encoding.UTF8.GetString(responseArrayReverse);
                                                                var resultsReverse = JsonConvert.DeserializeObject<SamanOutputResult>(resultReverse);
                                                                throw (new Exception(TransactionChecking((int)resultsReverse.ResultCode)));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            delete = true;
                                                            throw (new Exception(TransactionChecking((int)results.ResultCode)));
                                                        }

                                                    }
                                                    else
                                                    {
                                                        delete = true;
                                                        throw (new Exception(TransactionChecking((int)results.ResultCode)));

                                                    }


                                                }
                                                else
                                                {
                                                    delete = true;
                                                    errorMsg = "متاسفانه بانک خريد شما را تاييد نکرده است";

                                                    if (transactionState.Equals("Canceled By User") || transactionState.Equals(string.Empty))
                                                    {
                                                        // Transaction was canceled by user

                                                        errorMsg = "تراكنش توسط خريدار كنسل شد";
                                                    }
                                                    else if (transactionState.Equals("Invalid Amount"))
                                                    {
                                                        // Amount of revers teransaction is more than teransaction
                                                        errorMsg = "مبلغ تراکنش معتبر نمی باشد";
                                                    }
                                                    else if (transactionState.Equals("Invalid Transaction"))
                                                    {
                                                        // Can not find teransaction
                                                        errorMsg = "تراکنشی یافت نشد";
                                                    }
                                                    else if (transactionState.Equals("Invalid Card Number"))
                                                    {
                                                        // Card number is wrong
                                                        errorMsg = "شماره کارت معتبر نمی باشد";
                                                    }
                                                    else if (transactionState.Equals("No Such Issuer"))
                                                    {
                                                        // Issuer can not find
                                                        errorMsg = "شماره Issuer معتبر نمی باشد";
                                                    }
                                                    else if (transactionState.Equals("Expired Card Pick Up"))
                                                    {
                                                        // The card is expired
                                                        errorMsg = "کارت بانکی منقضی شده است";
                                                    }
                                                    else if (transactionState.Equals("Allowable PIN Tries Exceeded Pick Up"))
                                                    {
                                                        // For third time user enter a wrong PIN so card become invalid
                                                        errorMsg = "بیش از 3 بار تلاش برای ورود پین کد";
                                                    }
                                                    else if (transactionState.Equals("Incorrect PIN"))
                                                    {
                                                        // Pin card is wrong
                                                        errorMsg = "پین کد معتبر نمی باشد";
                                                    }
                                                    else if (transactionState.Equals("Exceeds Withdrawal Amount Limit"))
                                                    {
                                                        // Exceeds withdrawal from amount limit
                                                        errorMsg = "بیش از برداشت از سقف مقدار";
                                                    }
                                                    else if (transactionState.Equals("Transaction Cannot Be Completed"))
                                                    {
                                                        // PIN and PAD are currect but Transaction Cannot Be Completed
                                                        errorMsg = "تراکنش نمی تواند تکمیل شود";
                                                    }
                                                    else if (transactionState.Equals("Response Received Too Late"))
                                                    {
                                                        // Timeout occur
                                                        errorMsg = "پاسخ خیلی دیر دریافت شد";
                                                    }
                                                    else if (transactionState.Equals("Suspected Fraud Pick Up"))
                                                    {
                                                        // User did not insert cvv2 & expiredate or they are wrong.
                                                        errorMsg = "مشکوک به تقلب انتخاب کنید";
                                                    }
                                                    else if (transactionState.Equals("No Sufficient Funds"))
                                                    {
                                                        // there are not suficient funds in the account
                                                        errorMsg = "عدم وجود بودجه کافی";
                                                    }
                                                    else if (transactionState.Equals("Issuer Down Slm"))
                                                    {
                                                        // The bank server is down
                                                        errorMsg = "صادر کننده Down Slm";
                                                    }
                                                    else if (transactionState.Equals("TME Error"))
                                                    {
                                                        // unknown error occur
                                                        errorMsg = "خطای TME";
                                                    }
                                                    throw (new Exception(errorMsg));
                                                }
                                            }
                                            else
                                            {
                                                delete = true;
                                                throw (new Exception(errorMsg));
                                            }


                                        }
                                        catch (Exception ex)
                                        {
                                            throw (new Exception(ex.Message));
                                        }
                                    }
                                    #endregion

                                    #region  ZarinPall

                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 9)
                                    {

                                        try
                                        {

                                            if (Request.QueryString["Status"] != "" && Request.QueryString["Status"] != null &&
                                               Request.QueryString["Authority"] != "" && Request.QueryString["Authority"] != null)
                                            {
                                                if (Request.QueryString["Status"].ToString().Equals("OK"))
                                                {


                                                    System.Net.ServicePointManager.Expect100Continue = false;
                                                    Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                                                    long RefID = 0;

                                                    //    System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "ok:" + Environment.NewLine);
                                                    int Status = zp.PaymentVerification(dt.Rows[0]["PinCode"].ToString(), Request.QueryString["Authority"].ToString(),
                                                        (int)PriceToman, out RefID);

                                                    //   System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "Status:" + Status + Environment.NewLine);
                                                    if (Status == 100)
                                                    {
                                                        Payment = true;
                                                        Description = "پرداخت اززرین پال:";
                                                        FishId = RefID.ToString();
                                                        //  Response.Write("Success!! RefId: " + RefID);
                                                    }
                                                    else
                                                    {
                                                        delete = true;
                                                        throw (new Exception(Status.ToString() + "  پرداخت از درگاه زرین پال با مشکل مواجه شده است با خطای شماره "));

                                                    }

                                                }
                                                else
                                                {
                                                    delete = true;
                                                    throw (new Exception("پرداخت از طریق زرین پال با مشکل مواجه شده است"));
                                                }
                                            }
                                            else
                                            {
                                                delete = true;
                                                throw (new Exception("پرداخت از طریق زرین پال با مشکل مواجه شده است"));
                                            }
                                        }


                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }
                                    }

                                    #endregion  ZarinPall

                                    #region  JahanPay

                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 10)
                                    {
                                        try
                                        {
                                            string JahanPayGetway = dt.Rows[0]["PinCode"].ToString().Remove(3, dt.Rows[0]["PinCode"].ToString().Length - 3);

                                            if (JahanPayGetway.ToLower() == "gtd")  //gtd pin for directGetway 
                                            {
                                                if (Request.Form["ResNum"] == null || Request.Form["RefNum"] == null || Request.Form["State"] == null)
                                                    throw (new Exception("  پرداخت از درگاه سامان با مشکل مواجه شده است  "));
                                                string data = "<?xml version='1.0'?> " +
                                                                "<document>" +
                                                                "<api>" + dt.Rows[0]["PinCode"].ToString() + "</api>" +
                                                                "<price>" + dt.Rows[0]["Price"].ToString().Remove(dt.Rows[0]["Price"].ToString().Length - 1, 1) + "</price>" +
                                                                "<au>" + IdOrderPayment.ToString() + "</au>" +
                                                                "<order_id>" + dt.Rows[0]["Id"].ToString() + "</order_id>" +
                                                                "<bank_return>" +
                                                                    "<ResNum>" + Request.Form["ResNum"].ToString() + "</ResNum>" +
                                                                    "<RefNum>" + Request.Form["RefNum"].ToString() + "</RefNum>" +
                                                                    "<State>" + Request.Form["State"].ToString() + "</State>" +
                                                                "</bank_return>" +
                                                                "</document>";

                                                using (var client = new WebClient())
                                                {
                                                    var values = new NameValueCollection
                                                    {
                                                        { "data", data },
                                                    };

                                                    byte[] result = client.UploadValues("http://jahanpay.com/directservicexml/verification", values);
                                                    var postresult = Encoding.UTF8.GetString(result);

                                                    XmlDocument xmlDoc = new XmlDocument();
                                                    xmlDoc.Load(new StringReader(postresult));
                                                    XmlNode resultNode = xmlDoc.SelectSingleNode("/document/result");
                                                    XmlNode bank_auNode = xmlDoc.SelectSingleNode("/document/bank_au");

                                                    if (resultNode.InnerText == "1")
                                                    {
                                                        Payment = true;
                                                        Description = " پرداخت از درگاه اختصاصی سامان";
                                                        FishId = bank_auNode.InnerText;
                                                    }
                                                    else if (resultNode.InnerText == "-31")
                                                        throw (new Exception("  پرداخت از درگاه اختصاصی سامان تراکنش انجام نشد "));

                                                    else
                                                        throw (new Exception(resultNode.InnerText + "  پرداخت از درگاه اختصاصی سامان با مشکل مواجه شده است با خطای شماره "));
                                                }
                                            }
                                            else//gt pin for normalGetway
                                            {
                                                Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ JPService = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();
                                                string result = null;
                                                String[] resultArray = null;
                                                result = JPService.verification(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(dt.Rows[0]["Price"].ToString().Remove(dt.Rows[0]["Price"].ToString().Length - 1, 1)).ToString(),
                                                                Request.QueryString["au"].ToString());

                                                if (result == null)
                                                    throw (new Exception(result.ToString() + "  پرداخت از درگاه جهان پی با مشکل مواجه شده است با خطای شماره "));

                                                resultArray = result.Split(',');

                                                if (result == "1")
                                                {
                                                    Payment = true;
                                                    Description = "افزایش موجودی به دلیل واریز از جهان پی:";
                                                    FishId = Request.QueryString["au"].ToString();
                                                }
                                                else
                                                    throw (new Exception(result.ToString() + "  پرداخت از درگاه جهان پی با مشکل مواجه شده است با خطای شماره "));
                                            }

                                        }
                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }

                                    }
                                    #endregion  JahanPay

                                    #region  IranZamin

                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 11)
                                    {



                                        if (!Request.Form["state"].Equals("OK"))
                                        {
                                            throw (new Exception("  پرداخت از درگاه ایران زمین با مشکل مواجه شده است  "));
                                        }
                                        else
                                        {
                                            if (Request.Form["RefNum"] != null)
                                            {
                                                IranZamin.PaymentIFBinding SamanService = new IranZamin.PaymentIFBinding();
                                                double resulted = SamanService.verifyTransaction(dt.Rows[0]["Id"].ToString(), Request.QueryString["PinCode"].ToString());
                                                if (resulted <= 0)
                                                {
                                                    throw (new Exception(resulted.ToString() + "  پرداخت از درگاه ایران زمین با مشکل مواجه شده است با خطای شماره "));
                                                }
                                                else
                                                {
                                                    Payment = true;


                                                    Description = "افزایش موجودی به دلیل واریز ازایران زمین:";




                                                    FishId = Request.Form["TRACENO"].ToString();


                                                }


                                            }
                                        }

                                    }

                                    #endregion  IranZamin

                                    #region  AghayPardakht

                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 12)
                                    {
                                        try
                                        {
                                            //Response.Write(dt.Rows[0]["Price"].ToString()+)

                                            var transid = Request.Params["transid"].ToString();

                                            NameValueCollection n = new NameValueCollection();
                                            n.Add("amount", dt.Rows[0]["Price"].ToString().Remove(dt.Rows[0]["Price"].ToString().Length - 1, 1));
                                            n.Add("transid", transid);
                                            n.Add("pin", dt.Rows[0]["PinCode"].ToString());
                                            WebClient client = new WebClient();
                                            byte[] responseArray = client.UploadValues("http://panel.aqayepardakht.ir/api/verify/", n);
                                            string result = System.Text.Encoding.UTF8.GetString(responseArray);

                                            if (result == "1")
                                            {
                                                Payment = true;
                                                Description = "پرداخت از درگاه آقای پرداخت"; //Resources.Resource.PaymentMessage;
                                                FishId = transid;
                                            }
                                            else if (result == "0")
                                            {

                                                delete = true;
                                                throw (new Exception("مشکل در پرداخت از درگاه"));//Resources.Resource.PaymentError




                                            }






                                        }
                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }

                                    }
                                    #endregion  AghayPardakht

                                    #region EghtesadNovin
                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 15) //بانک اقتصاد نوین
                                    {
                                        try
                                        {
                                            TechnoPaymentWebServiceService ipgTest = new TechnoPaymentWebServiceService();
                                            string userName = dt.Rows[0]["PinCode"].ToString(); //نام کاربری اینترنتی که به پذیرنده اختصاص داده می شود
                                            string password = dt.Rows[0]["Password"].ToString(); //کلمه عبور مربوط به نام کاربری که به پذیرنده اختصاص داده می شود

                                            var form = ViewState["backform"] as NameValueCollection;

                                            WSContext wsContext = new WSContext();

                                            wsContext.UserId = userName;
                                            wsContext.Password = password;

                                            VerifyMerchantTransParam verifyParam = new VerifyMerchantTransParam();
                                            verifyParam.WSContext = wsContext;
                                            verifyParam.Token = form["token"];
                                            verifyParam.RefNum = form["RefNum"];

                                            VerifyMerchantTransResult result = ipgTest.VerifyMerchantTrans(verifyParam);


                                            if (result.Result.Equals("erSucceed"))
                                            {

                                                Payment = true;
                                                Description = "پرداخت از بانک اقتصاد نوین:";
                                                FishId = form["CustomerRefNum"].ToString();
                                                //Receipt.Visible = true;
                                                //Receipt.Style.Remove("display");
                                                //RefNum.Text = result.RefNum;
                                                //Amount.Text = result.Amount.ToString();
                                                //CustomerRefNum.Text = form["CustomerRefNum"];
                                                //MID.Text = form["MID"];
                                                //ResNum.Text = form["ResNum"];
                                                //goodReferenceId.Text = form["goodReferenceId"];
                                            }
                                            else
                                            {
                                                delete = true;
                                                if (Request.Form["State"].ToString() == "Canceled By User")
                                                    throw (new Exception("تراکنش مورد نظر انجام نشد!" + "(انصراف کاربر از انجام تراکنش)"));
                                                else
                                                    throw (new Exception(Request.Form["State"].ToString() + "تراکنش مورد نظر انجام نشد!"));

                                                //ErrorMsg.Text = Request.Form["State"] + "تراکنش مورد نظر انجام نشد!";
                                            }

                                        }
                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }

                                    }
                                    #endregion

                                    #region Nextpay
                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 16) ///nextpay
                                    {
                                        try
                                        {


                                            ServicePointManager.Expect100Continue = true;
                                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                            WebClient client = new WebClient();
                                            client.Headers["Content-Type"] = "application/x-www-form-urlencoded";
                                            client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
                                            client.Headers["Accept-Language"] = "en-us,en;q=0.5";
                                            client.Headers["Accept-Encoding"] = "gzip,deflate";
                                            var transid = Request.Params["trans_id"].ToString();

                                            NameValueCollection n = new NameValueCollection();
                                            n.Add("api_key", dt.Rows[0]["PinCode"].ToString());
                                            n.Add("amount", dt.Rows[0]["Price"].ToString().Remove(dt.Rows[0]["Price"].ToString().Length - 1, 1));//toman
                                            n.Add("trans_id", transid);

                                            byte[] responseArray = client.UploadValues("https://nextpay.org/nx/gateway/verify", n);
                                            string result = System.Text.Encoding.UTF8.GetString(responseArray);
                                            var results = JsonConvert.DeserializeObject<nextpayOutput>(result);

                                            if (results.code == "0")
                                            {
                                                Payment = true;
                                                Description = " پرداخت موفق  از درگاه نکست پی ";
                                                FishId = transid;
                                            }
                                            else if (results.code != "0")
                                            {

                                                delete = true;
                                                if (results.code == "-4")
                                                    throw (new Exception("  پرداخت لغو شده است .  "));
                                                else
                                                    throw (new Exception("  پرداخت از درگاه  انجام نشد "));




                                            }



                                        }
                                        catch (Exception ex)
                                        {

                                            throw (new Exception(ex.Message));
                                        }

                                    }
                                    #endregion

                                    #region thawani
                                    //if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 17) ///thawani
                                    //{
                                    //    try
                                    //    {
                                    //        Task<string> task = CallWebAPIAsync(dt.Rows[0]["PinCode"].ToString(), "checkout_TrmyU9bTV7SPDZkqeZzAEe8JfRfZkCitDbP59qKk1I6iEHEwtz", Request.QueryString["Id"].ToString());
                                    //        task.Wait();
                                    //        var x = task.Result;
                                    //        if (x.Split('~')[0].ToLower() == "paid")
                                    //        {

                                    //            Payment = true;
                                    //            FishId = x.Split('~')[1];
                                    //            Description = " Payment from the Thawani, ";
                                    //        }
                                    //        else
                                    //        {
                                    //            delete = true;
                                    //            throw (new Exception(" The payment was not made through the bank portal "));
                                    //        }

                                    //    }
                                    //    catch (Exception ex)
                                    //    {

                                    //        throw (new Exception(ex.Message));
                                    //    }
                                    //}
                                    #endregion
                                    #region pasargad
                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 18)
                                    {
                                        try
                                        {
                                            if (Request.QueryString["status"].ToString().Equals(string.Empty) || Request.QueryString["invoiceId"] == null || Request.QueryString["invoiceId"].ToString().Equals(string.Empty))
                                            {
                                                delete = true;
                                                throw (new Exception("خطا در برقرار ارتباط با بانک"));

                                            }
                                            string BaseUrl = "https://pep.shaparak.ir/dorsa1";
                                            var input = new PasargadTokenInput()
                                            {
                                                username = dt.Rows[0]["PinCode"].ToString(),
                                                password = dt.Rows[0]["Password"].ToString()

                                            };
                                            var tokenResult = GetToken(BaseUrl, "/token/GetToken", input);
                                            if (tokenResult != null && tokenResult.resultCode == 0)
                                            {
                                                var PaymentInquiry = new PaymentInquiryInput()
                                                {
                                                    invoiceId = Request.QueryString["invoiceId"].ToString()
                                                };
                                                var inquiryResult = PaymentInquiryMethod(BaseUrl, "/api/payment/payment-inquiry", PaymentInquiry, tokenResult.token);
                                                if (inquiryResult.resultCode == 0 || inquiryResult.resultCode == 13031)
                                                {
                                                    InquiryClass result = inquiryResult.data;
                                                    var url = result.url;
                                                    var TransactionReferenceID = result.referenceNumber;
                                                    var inputConfirm = new PasargadConfirmInput()
                                                    {
                                                        invoice = Request.QueryString["invoiceId"].ToString(),
                                                        urlId = url

                                                    };
                                                    var VerifyResult = VerifyMethod(BaseUrl, "/api/payment/verify-transactions", inputConfirm, tokenResult.token);
                                                    if (VerifyResult != null && (VerifyResult.resultCode == 0 || VerifyResult.resultCode == 13029))
                                                    {
                                                        Payment = true;
                                                        Description = " پرداخت موفق  از درگاه پاسارگاد ";
                                                        FishId = TransactionReferenceID;
                                                    }
                                                    else
                                                    {
                                                        delete = true;
                                                        throw (new Exception(VerifyResult.resultMsg));
                                                    }
                                                }
                                                else if (inquiryResult.resultCode == 13018)
                                                {
                                                    delete = true;
                                                    throw (new Exception("پرداخت لغو شده است"));
                                                }
                                                else
                                                {
                                                    delete = true;
                                                    throw (new Exception(inquiryResult.resultMsg));
                                                }
                                            }
                                            else
                                            {
                                                delete = true;
                                                throw (new Exception(tokenResult.resultMsg));
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            throw (new Exception(ex.Message));
                                        }
                                    }
                                    #endregion

                                    #region Final Step Buy
                                    //
                                    // Payment = true; /////////////////////////////////////////////////
                                    if (Payment == true)
                                    {
                                        lock (locker)
                                        {

                                            //Resources.Resource.BankTransactionNumber شماره تراکنش بانک  Resources.Resource.Factor شماره فاکتور
                                            Description = Description + " " + " شماره تراکنش بانک " + " : " + FishId + "</br>" + "شماره فاکتور" + " : " + dt.Rows[0]["TicketId"].ToString();

                                            DataSet dsresult = Portal.ConcertTicket.Update(IdOrderPayment, 1, Description, FishId, bankparam);
                                            //DataRow dr= Portal.ConcertTicket.UpdateV2(IdOrderPayment, 1, Description, FishId, bankparam); 
                                            // DataSet dsresult = Portal.ConcertTicket.GetInfoAndUpdateSaleStatistic(IdOrderPayment);
                                            if (dsresult != null && dsresult.Tables.Count > 0)
                                            {
                                                PlcMessage.Visible = true;

                                                DataTable dtresult = dsresult.Tables[0];
                                                if (dtresult.Rows.Count > 0)
                                                {
                                                    if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
                                                        CreatePrintSection(IdOrderPayment);
                                                    if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp192Master")
                                                        divfinal.Visible = false;
                                                    //  btnDownload.NavigateUrl = "~/ShowTicket.ashx?i=" + dtresult.Rows[0]["TicketId"].ToString() + "&g=" + dtresult.Rows[0]["TrackingCode"].ToString();
                                                    int? AdminId = null;
                                                    if (Session["Admin"] != null)
                                                        AdminId = Int32.Parse(Session["Admin"].ToString());

                                                    lblMessage.Text = Description;

                                                    if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
                                                    {
                                                        RpPrintCustome.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                        RpPrintCustome.DataBind();
                                                    }
                                                    else
                                                    {
                                                        RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                        RpPrint.DataBind();
                                                    }


                                                    if (Int16.Parse(dt.Rows[0]["HowToDisplay"].ToString()) != 5)
                                                        PlcMessage.Visible = true;
                                                    farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                                                    perDate.separatorChar = '/';
                                                    perDate.displyFormat = "dn;dd;MM;YY";
                                                    if (!bool.Parse(dtresult.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                                        SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString(), dtresult.Rows[0]["TrackingCode"].ToString());
                                                    else
                                                    {
                                                        DataTable dtCustomerInfo = dsresult.Tables[1];
                                                        for (int i = 0; i < dtCustomerInfo.Rows.Count; i++)
                                                        {
                                                            SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtCustomerInfo.Rows[i]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtCustomerInfo.Rows[i]["Name"].ToString() + " " + dtCustomerInfo.Rows[i]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString(), dtresult.Rows[0]["TrackingCode"].ToString());
                                                        }
                                                    }


                                                    if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                                        SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString());
                                                }
                                            }
                                            else
                                            {
                                                lblMessage.Text = "   دریافت بلیت با مشکل مواجه شد.درصورت کسر شدن مبلغ از حسابتان با پشتیبانی تماس بگیرید.";
                                            }
                                        }
                                    }


                                    #endregion Final Step Buy

                                }
                                #endregion OnlinePayment
                                
                                else if (PaymentType == 2 || PaymentType == 3 || PaymentType == 4 || PaymentType == 5 || PaymentType ==7)//پرداخت  اعتباری
                                {

                                    Int16 PayStatus = 1;
                                    if (PaymentType == 2)
                                        Description = Resources.Resource.CreditPayment + " :" + "</br>" + Resources.Resource.Factor + " : " + dt.Rows[0]["TicketId"].ToString();
                                    else if (PaymentType == 3)
                                        Description = Resources.Resource.PaymentWithDiscountCode + " :" + "</br>" + Resources.Resource.Factor + " : " + dt.Rows[0]["TicketId"].ToString();
                                    else if (PaymentType == 4)
                                    {
                                        Description = Resources.Resource.PaymentByReceipt + " :" + "</br>" + Resources.Resource.Factor + " : " + dt.Rows[0]["TicketId"].ToString();
                                        PayStatus = 2;

                                    }
                                    else if (PaymentType == 7)
                                    {
                                        Description = "پرداخت از طریق کیف پول"+ " :" + "</br>" + Resources.Resource.Factor + " : " + dt.Rows[0]["TicketId"].ToString();
                                        PayStatus = 1;
                                    }
                                    else
                                    {
                                        Description = Resources.Resource.PaymentByOrderRegistration + " :" + "</br>" + Resources.Resource.Factor + " : " + dt.Rows[0]["TicketId"].ToString();
                                        PayStatus = 2;

                                    }
                                    lblMessage.Text = Description;


                                    DataSet dsresult = Portal.ConcertTicket.Update(IdOrderPayment, PayStatus, Description, "", "");
                                    if (dsresult != null)
                                    {
                                        DataTable dtresult = dsresult.Tables[0];

                                        if (dtresult.Rows.Count > 0)
                                        {

                                            if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
                                                CreatePrintSection(IdOrderPayment);
                                            if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp192Master")
                                                divfinal.Visible = false;
                                            //btnDownload.NavigateUrl = "~/ShowTicket.ashx?i=" + dtresult.Rows[0]["TicketId"].ToString() + "&g=" + dtresult.Rows[0]["TrackingCode"].ToString();
                                            int? AdminId = null;
                                            if (Session["Admin"] != null)
                                                AdminId = Int32.Parse(Session["Admin"].ToString());
                                            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                                            perDate.separatorChar = '/';
                                            perDate.displyFormat = "dn;dd;MM;YY";
                                            if (PaymentType == 4 || PaymentType == 5)//خرید با فیش
                                            {
                                                PlcMessage.Visible = false;
                                                plcMessageFish.Visible = true;
                                                if (dtresult.Rows[0]["DefaultMessage"].ToString() == "0")
                                                {
                                                    if (PaymentType == 4)
                                                    {
                                                        if (System.Globalization.CultureInfo.CurrentCulture.Name.ToLower() == "en-us")
                                                        {
                                                            string newLine = Environment.NewLine;
                                                            //lblMessageByFish.Text += @" <div style='padding:12px; line-height:34px;'><h4 style='color: green;'>" + " Dear art friend : " + dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString() + "</h4>";
                                                            lblMessageByFish.Text += "Your temporary reservation has been successfully completed." + "<br/>";
                                                            lblMessageByFish.Text += "The seats of your choice are reserved for " + "<b>" + dtresult.Rows[0]["ReservationCredit"].ToString() + "</b>" + " hours and then released automatically. " + "<br/>";
                                                            lblMessageByFish.Text += "Please deposit the amount of <b>" + dtresult.Rows[0]["Price"].ToString() + "</b>" + " " + "<b>" + dtresult.Rows[0]["priceType"].ToString() + " </b>" + " to the following account for final approval, and then send the bank receipt and invoice number to one of the following numbers through WhatsApp software. ";
                                                            lblMessageByFish.Text += "+96894850020" + " OR " + "+96877134020" + "<br/>";
                                                            lblMessageByFish.Text += "After payment approval,you will receive your ticket on your mail.if you didn't provide your mail,you can get your ticket from our platform";
                                                            string[] bankinfo = dtresult.Rows[0]["BankInfo"].ToString().Split('-');
                                                            lblMessageByFish.Text += "<ul  style='width:50;border: solid 1px greenyellow%' class='list-group'>";
                                                            ///for (int i = 0; i < bankinfo.Count(); i++)
                                                            //{
                                                            lblMessageByFish.Text += @"<li class='list-group-item'>" + "Muscat bank -SHAMSE DDIN HASSAN- 0317058731350012 " + "</li>";

                                                            //}
                                                            lblMessageByFish.Text += "</ul></div>";
                                                            lblMessageByFish.Text += "<br/> Thanks";
                                                        }
                                                        else
                                                        {
                                                            string newLine = Environment.NewLine;
                                                            lblMessageByFish.Text += @" <div style='padding:12px; line-height:34px;'><h4 style='color: green;'>" + " هنر دوست گرامی : " + dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString() + "</h4>";
                                                            lblMessageByFish.Text += "رزرو موقت شما با موفقیت انجام شد ." + "<br/>";
                                                            lblMessageByFish.Text += "صندلی های انتخابی شما به مدت " + "<b>" + dtresult.Rows[0]["ReservationCredit"].ToString() + "</b>" + " ساعت رزرو می باشد و بعد از آن به صورت خودکار آزاد میگردد. " + "<br/>";
                                                            lblMessageByFish.Text += " لطفا برای تائید نهایی ، مبلغ  " + "<b>" + dtresult.Rows[0]["Price"].ToString() + "</b>" + " " + "<b>" + dtresult.Rows[0]["priceType"].ToString() + " </b>" + " به " + " یکی از  حساب های زیر واریز و سپس در پنل کاربری خود ، در بخش رزروهای من ،نسبت به ثبت فیش بانکی خود اقدام کنید." + "<br/><br/>";
                                                            string[] bankinfo = dtresult.Rows[0]["BankInfo"].ToString().Split('-');
                                                            lblMessageByFish.Text += "<ul  style='width:50;border: solid 1px greenyellow%' class='list-group'>";
                                                            for (int i = 0; i < bankinfo.Count(); i++)
                                                            {
                                                                lblMessageByFish.Text += @"<li class='list-group-item'>" + bankinfo[i] + "</li>";

                                                            }
                                                            lblMessageByFish.Text += "</ul></div>";
                                                            lblMessageByFish.Text += "<br/> با سپاس";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        string newLine = Environment.NewLine;
                                                        lblMessageByFish.Text += @" <div style='padding:12px; line-height:34px;'><h4 style='color: green;'>" +  dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString() + "</h4>";
                                                        lblMessageByFish.Text += "رزرو موقت شما با موفقیت انجام شد ." + "<br/>";
                                                        //lblMessageByFish.Text += "صندلی های رزروی شما پس از تایید مدیریت ، به صورت نهایی برای شما ثبت خواهند شد.";
                                                        lblMessageByFish.Text+= @"مهلت مجاز شما جهت قطعی نمودن خرید 24 ساعت می باشد، براین اساس خواهشمند است شماره فاکتور خود را از طریق برنامه های واتس آپ یا تلگرام به شماره +905433066000 ارسال فرمایید تا هماهنگی لازم جهت پرداخت وجه و صدور بلیط با شما انجام پذیرد. 
بدیهی است در صورت پایان مهلت مقرر و عدم واریز وجه و قطعی نمودن خرید، رزرو شما ابطال خواهد گردید.";
                                                        lblMessageByFish.Text += "</div>";
                                                        lblMessageByFish.Text += "<br/> با سپاس";
                                                    }

                                                }
                                                else
                                                {

                                                    string desc = "";
                                                    if (PaymentType == 4)
                                                    {
                                                        string sbankinfo = "";
                                                        string[] bankinfo = dtresult.Rows[0]["BankInfo"].ToString().Split('-');
                                                        for (int i = 0; i < bankinfo.Count(); i++)
                                                        {
                                                            sbankinfo += bankinfo[i] + "<br/><br/>";

                                                        }

                                                        desc = dtresult.Rows[0]["MessageForAfterGetTicket"].ToString().Replace("{2}", dtresult.Rows[0]["Name"].ToString()).Replace("{3}", dtresult.Rows[0]["LastName"].ToString()).Replace("{4}", dtresult.Rows[0]["ReservationCredit"].ToString()).Replace("{5}", dtresult.Rows[0]["Price"].ToString()).Replace("{6}", dtresult.Rows[0]["priceType"].ToString()).Replace("{7}", sbankinfo);
                                                    }
                                                    else
                                                    {
                                                        desc = dtresult.Rows[0]["MessageForAfterGetTicket"].ToString().Replace("{2}", dtresult.Rows[0]["Name"].ToString()).Replace("{3}", dtresult.Rows[0]["LastName"].ToString()).Replace("{4}", dtresult.Rows[0]["ReservationCredit"].ToString()).Replace("{5}", dtresult.Rows[0]["Price"].ToString()).Replace("{6}", dtresult.Rows[0]["priceType"].ToString());
                                                    }

                                                    lblMessageByFish.Text = desc;
                                                }


                                                SendSmsForReserveByFish(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["Price"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["AdminMobile"].ToString(), Int16.Parse(dtresult.Rows[0]["ReservationCredit"].ToString()), dtresult.Rows[0]["priceType"].ToString(), dtresult.Rows[0]["BankInfo"].ToString());

                                                if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                                    SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString(), dtresult.Rows[0]["Price"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString());
                                            }
                                            else
                                            {
                                                

                                                if (Int16.Parse(dt.Rows[0]["HowToDisplay"].ToString()) != 5)
                                                    PlcMessage.Visible = true;

                                                plcMessageFish.Visible = false;
                                                if (!bool.Parse(dtresult.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                                {
                                                    SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString(), dtresult.Rows[0]["TrackingCode"].ToString());
                                                    if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                                        SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString(), dtresult.Rows[0]["Price"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString());
                                                }

                                                else
                                                {
                                                    DataTable dtCustomerInfo = dsresult.Tables[1];
                                                    for (int i = 0; i < dtCustomerInfo.Rows.Count; i++)
                                                    {
                                                        SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtCustomerInfo.Rows[i]["Mobile"].ToString(), dtresult.Rows[0]["Price"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtCustomerInfo.Rows[i]["Name"].ToString() + " " + dtCustomerInfo.Rows[i]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString(), dtresult.Rows[0]["TrackingCode"].ToString());
                                                        if (dtCustomerInfo.Rows[i]["Email"].ToString().Length > 0)
                                                            SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtCustomerInfo.Rows[i]["Email"].ToString(), dtresult.Rows[0]["Price"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString());
                                                    }
                                                }
                                                bool? IsActive = null;
                                                if (PaymentType != 2)
                                                    IsActive = true;
                                                DataTable dt2 = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), IsActive);
                                                if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
                                                {
                                                    RpPrintCustome.DataSource = dt2;
                                                    RpPrintCustome.DataBind();
                                                }
                                                else
                                                {
                                                    RpPrint.DataSource = dt2;
                                                    RpPrint.DataBind();
                                                    
                                                }


                                            }



                                        }
                                    }

                                }
                                else if (PaymentType == 6)//pay by Pos
                                {
                                    FishId = IdOrderPayment.ToString();
                                    DataTable dtResult = Event.GetOrderPaymentByPosResult(new object[] { "OrderPaymentId", IdOrderPayment.ToString() });

                                    if (!bool.Parse(dtResult.Rows[0]["IsPay"].ToString()))//پرداخت با کارن خوان انجام نشد
                                    {
                                        Description = "عدم پرداخت وجه با استفاده از کارت خوان";
                                        switch (dtResult.Rows[0]["PayResult"].ToString())
                                        {
                                            case "12":
                                                Description = "تراکنش نامعتبر است";
                                                break;
                                            case "50":
                                                Description = "عدم برقراری ارتباط با مرکز";
                                                break;
                                            case "51":
                                                Description = "موجودی کافی نمی باشد";
                                                break;
                                            case "54":
                                                Description = "تاریخ انقضای کارت سپری شده است";
                                                break;
                                            case "55":
                                                Description = "رمز کارت اشتباه است";
                                                break;
                                            case "56":
                                                Description = "رمز کارت اشتباه است";
                                                break;
                                            case "58":
                                                Description = "پایانه غیر مجاز است";
                                                break;
                                            case "61":
                                                Description = " .مبلغ تراکنش بیش از حد مجاز می باشد";
                                                break;
                                            case "65":
                                                Description = ".تعداد دفعات ورود رمز غلط بیش از حد مجاز است";
                                                break;
                                            case "99":
                                                Description = ".لغو درخواست";
                                                break;
                                        }
                                        delete = true;
                                        lblMessage.Text = Description;
                                        lblMessage.ForeColor = System.Drawing.Color.Red;
                                        Portal.ConcertTicket.Update(IdOrderPayment, 3, Description, FishId, "", delete);
                                    }
                                    else
                                    {
                                        Description = "پرداخت از طریق دستگاه کارت خوان :" + "</br>" + " شماره فاکتور : " + dt.Rows[0]["TicketId"].ToString();
                                        lblMessage.ForeColor = System.Drawing.Color.LawnGreen;
                                        Payment = true;
                                        delete = false;
                                        bankparam = IdOrderPayment.ToString() + "," + dtResult.Rows[0]["RRN"];
                                        lblMessage.Text = Description;
                                        //divSuccess.Visible = true;
                                        DataSet dsresult = Portal.ConcertTicket.Update(IdOrderPayment, 1, Description, FishId, bankparam);
                                        if (dsresult != null && dsresult.Tables.Count > 0)
                                        {
                                            PlcMessage.Visible = true;
                                            DataTable dtresult = dsresult.Tables[0];
                                            if (dtresult.Rows.Count > 0)
                                            {
                                                if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
                                                    CreatePrintSection(IdOrderPayment);
                                                if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp192Master")
                                                    divfinal.Visible = false;
                                                //  btnDownload.NavigateUrl = "~/ShowTicket.ashx?i=" + dtresult.Rows[0]["TicketId"].ToString() + "&g=" + dtresult.Rows[0]["TrackingCode"].ToString();
                                                int? AdminId = null;
                                                if (Session["Admin"] != null)
                                                    AdminId = Int32.Parse(Session["Admin"].ToString());

                                                lblMessage.Text = Description;
                                                DataTable dtprint = null;
                                                if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
                                                {
                                                    RpPrintCustome.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                    RpPrintCustome.DataBind();
                                                }
                                                else
                                                {
                                                    divDefaultPrint.Visible = false;
                                                    
                                                    // dtprint = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                    //RpPrint.DataSource = dtprint;
                                                   // RpPrint.DataBind();
                                                    //TransactionForTicket = dtresult.Rows[0]["TrackingCode"].ToString();
                                                    //TicketId = dtresult.Rows[0]["TicketId"].ToString();
                                                    // "~/" + Eval("Value1").ToString() + "?i=" + Eval("TicketId").ToString() + "&g=" + Eval("TrackingCode").ToString() %> ' runat="server"><%# Eval("Name").ToString()
                                                    //Process printjob = new Process();
                                                    //printjob.StartInfo.FileName = @"D:\File\Test.pdf"; //path of your file;
                                                    //printjob.StartInfo.Verb = "Print";
                                                    //printjob.StartInfo.CreateNoWindow = true;
                                                    //printjob.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                                                    //GetDefaultPrinter();
                                                    //printjob.Start();
                                                }


                                                if (Int16.Parse(dt.Rows[0]["HowToDisplay"].ToString()) != 5)
                                                    PlcMessage.Visible = true;
                                                farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                                                perDate.separatorChar = '/';
                                                perDate.displyFormat = "dn;dd;MM;YY";
                                                if (!bool.Parse(dtresult.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                                    SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString(), dtresult.Rows[0]["TrackingCode"].ToString());
                                                else
                                                {
                                                    DataTable dtCustomerInfo = dsresult.Tables[1];
                                                    for (int i = 0; i < dtCustomerInfo.Rows.Count; i++)
                                                    {
                                                        SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtCustomerInfo.Rows[i]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtCustomerInfo.Rows[i]["Name"].ToString() + " " + dtCustomerInfo.Rows[i]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString(), dtresult.Rows[0]["TrackingCode"].ToString());
                                                    }
                                                }


                                                if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                                    SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString());
                                                //string sJava = "newtab('"+dtprint.Rows[0]["Value1"].ToString() + "?i=" + dtprint.Rows[0]["TicketId"].ToString() + "&g=" + dtprint.Rows[0]["TrackingCode"].ToString() + "');";
                                                //ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "myjump", sJava, true);
                                            }
                                        }

                                        ////////////
                                    }
                                    // System.Threading.Thread.Sleep(1000);
                                    //Response.Redirect("/~");
                                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "RefreshWindow();", true);
                                }

                            }
                        }

                        else
                            throw (new Exception("پارامتر های ارسالی صحیح نمی باشد"));
                    }
                    else
                        throw (new Exception("پارامتر های ارسالی صحیح نمی باشد"));
                }
                catch (Exception ex)
                {
                    string MessageError = ex.Message;

                    if (FishId != "")//پرداخت کرده
                    {
                        MessageError = MessageError + "مشکل با شماره تراکنش بانک " + FishId;


                        //if (dt.Rows[0]["bankId"].ToString() == "2") //پارسیان
                        //{
                        //    ir.shaparak.pec.ClientReversalRequestData Reversal = new ir.shaparak.pec.ClientReversalRequestData();
                        //    Reversal.Token = Convert.ToInt64(Request.Form["Token"]);
                        //    Reversal.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                        //    ir.shaparak.pec.ReversalService rs = new ir.shaparak.pec.ReversalService();
                        //    ir.shaparak.pec.ClientReversalResponseData confirmReversal = rs.ReversalRequest(Reversal);
                        //    try
                        //    {
                        //        if (confirmReversal.Status == 0)//برگشت وجه موفقیت آمیز
                        //        {
                        //            delete = true;
                        //            //Portal.ConcertTicket.Update(IdOrderPayment, 4, "برگشت وجه", FishId, bankparam, delete);
                        //        }

                        //    }
                        //    catch (Exception ex2)
                        //    {
                        //        delete = true;
                        //       throw (new Exception(confirmReversal.Status + "  عدم توانایی برگشت وجه با خطای شماره "));
                        //    }
                        //}
                    }
                    Portal.ConcertTicket.Update(IdOrderPayment, 3, MessageError, FishId, bankparam, delete);
                    //Portal.OrderPayment.Update(IdOrderPayment, 3, MessageError);//عدم تائید

                    lblMessage.Text = MessageError;

                }
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = "خطا ";
        }
    }
    #region PasargadClass
    public class PasargadTokenInput
    {
        public string username { get; set; }
        public string password { get; set; }
    }
    public class PasargadTokenOutput
    {
        public string resultMsg { get; set; }
        public int resultCode { get; set; }
        public string token { get; set; }
        public string username { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }

        public List<PasargalRole> roles { get; set; }
    }
    public class PasargalRole
    {
        public string authority { get; set; }
    }
    public class PaymentInquiryInput
    {
        public string invoiceId { get; set; }
    }
    public class InquiryOutput
    {

        public string resultMsg { get; set; }
        public int resultCode { get; set; }
        public InquiryClass data { get; set; }
    }
    public class VerifyOutput
    {

        public string data { get; set; }
        public int resultCode { get; set; }
        public string resultMsg { get; set; }
    }
    public class InquiryClass
    {
        public int status { get; set; }
        public string trackId { get; set; }
        public string transactionId { get; set; }
        public int amount { get; set; }
        public string cardNumber { get; set; }
        public string invoice { get; set; }

        public string url { get; set; }
        public string referenceNumber { get; set; }
        public string requestDate { get; set; }
    }
    public class PasargadConfirmInput
    {
        public string invoice { get; set; }
        public string urlId { get; set; }

    }
    private PasargadTokenOutput GetToken(string baseUrl, string url, object inputForSign)
    {
        var clientMessage = new RestSharp.RestClient(baseUrl);
        var requestmessage = new RestRequest(url, Method.POST);
        requestmessage.AddHeader("Accept", "application/json");
        requestmessage.AddHeader("content-type", "application/json");
        string jsonContent = JsonConvert.SerializeObject(inputForSign, Newtonsoft.Json.Formatting.Indented);
        requestmessage.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
        var responsemessage = clientMessage.Execute(requestmessage);
        var content = responsemessage.Content;
        var resultsMessage = JsonConvert.DeserializeObject<PasargadTokenOutput>(content);
        return resultsMessage;


    }
    private InquiryOutput PaymentInquiryMethod(string baseUrl, string url, object inputForSign, string token)
    {
        var clientMessage = new RestSharp.RestClient(baseUrl);
        var requestmessage = new RestRequest(url, Method.POST);
        requestmessage.AddHeader("Accept", "application/json");
        requestmessage.AddHeader("content-type", "application/json");
        requestmessage.AddHeader("authorization", "Bearer " + token);
        string jsonContent = JsonConvert.SerializeObject(inputForSign, Newtonsoft.Json.Formatting.Indented);
        requestmessage.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
        var responsemessage = clientMessage.Execute(requestmessage);
        var content = responsemessage.Content; 
        var resultsMessage = JsonConvert.DeserializeObject<InquiryOutput>(content);
        return resultsMessage;
         }
    private VerifyOutput VerifyMethod(string baseUrl, string url, object inputForSign, string token)
    {
        var clientMessage = new RestSharp.RestClient(baseUrl);
        var requestmessage = new RestRequest(url, Method.POST);
        requestmessage.AddHeader("Accept", "application/json");
        requestmessage.AddHeader("content-type", "application/json");
        requestmessage.AddHeader("authorization", "Bearer " + token);
        string jsonContent = JsonConvert.SerializeObject(inputForSign, Newtonsoft.Json.Formatting.Indented);
        requestmessage.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
        var responsemessage = clientMessage.Execute(requestmessage);
        var content = responsemessage.Content;
        var resultsMessage = JsonConvert.DeserializeObject<VerifyOutput>(content);
        return resultsMessage;
        


    }
    #endregion
    private string GetDefaultPrinter()
    {
        PrinterSettings settings = new PrinterSettings();
        foreach (string printer in PrinterSettings.InstalledPrinters)
        {
            settings.PrinterName = printer;
            if (settings.IsDefaultPrinter)
                return printer;
        }
        return string.Empty;
    }
 
    public class SamanOutput
    {
        public string RRN { get; set; }
        public string RefNum { get; set; }
        public string MaskedPan { get; set; }
        public string HashedPan { get; set; }
        public string TerminalNumber { get; set; }
        public string OrginalAmount { get; set; }
        public string AffectiveAmount { get; set; }
        public string StraceDate { get; set; }
        public string StraceNo { get; set; }

    }
    public class SamanOutputResult
    {
        public SamanOutput TransactionDetail { get; set; }
        public Int32 ResultCode { get; set; }
        public string ResultDescription { get; set; }
        public bool Success { get; set; }

    }
    //static async Task<string> CallWebAPIAsync(string pincode, string sessionId, string orderId)
    //{
    //    string result = "";
    //    string SessionParam = "";
    //    string payment_status = "";
    //    var client = new HttpClient();
    //    var request = new HttpRequestMessage
    //    {
    //        Method = HttpMethod.Get,
    //        RequestUri = new Uri("https://checkout.thawani.om/api/v1/checkout/reference/" + orderId),
    //        Headers =
    //                                            {
    //                                                { "Accept", "application/json" },
    //                                                { "thawani-api-key",pincode  },
    //                                            },
    //    };

    //    using (var response = await client.SendAsync(request))
    //    {
    //        response.EnsureSuccessStatusCode();
    //        var body = await response.Content.ReadAsStringAsync();
    //        var responseBody = await response.Content.ReadAsStringAsync();
    //        // Parse the JSON response
    //        var jsonResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
    //        SessionParam = jsonResponse["data"]["session_id"].Value<string>();
    //        result = jsonResponse["data"]["payment_status"].Value<string>() + "~" + jsonResponse["data"]["invoice"].Value<string>();
    //    }

    //    //var client2 = new HttpClient();
    //    //var request2 = new HttpRequestMessage
    //    //{
    //    //    Method = HttpMethod.Get,
    //    //    RequestUri = new Uri("https://checkout.thawani.om/api/v1/checkout/session/" + SessionParam),
    //    //    Headers =
    //    //                                        {
    //    //                                            { "Accept", "application/json" },
    //    //                                            { "thawani-api-key",pincode  },
    //    //                                        },
    //    //};
    //    //using (var response = await client2.SendAsync(request2))
    //    //{
    //    //    response.EnsureSuccessStatusCode();
    //    //    var body = await response.Content.ReadAsStringAsync();
    //    //    var responseBody = await response.Content.ReadAsStringAsync();
    //    //    var jsonResponse = JsonConvert.DeserializeObject<JObject>(responseBody);
    //    //    payment_status = jsonResponse["data"]["payment_status"].Value<string>();
    //    //    result = body;
    //    //}
    //    return result;
    //}
    public class nextpayOutput
    {
        public string code { get; set; }
        public string amount { get; set; }
        public string order_id { get; set; }
        public string card_holder { get; set; }
        public string customer_phone { get; set; }
        public string Shaparak_Ref_Id { get; set; }
        public string custom { get; set; }
        public string created_at { get; set; }

    }
    private bool RequestUnpack()
    {
        if (RequestFeildIsEmpty()) return false;

        refrenceNumber = Request.Form["RefNum"].ToString();
        reservationNumber = Request.Form["ResNum"].ToString();
        transactionState = Request.Form["State"].ToString();
        SamanRRN= Request.Form["RRN"].ToString();
        return true;
    }
    private bool RequestFeildIsEmpty()
    {
        if (Request.Form["state"].ToString().Equals(string.Empty))
        {

            errorMsg = "خريد شما توسط بانک تاييد شده است اما رسيد ديجيتالي شما تاييد نگشت! مشکلي در فرايند رزرو خريد شما پيش آمده است";
            return true;
        }

        if (Request.Form["RefNum"].ToString().Equals(string.Empty) && Request.Form["state"].ToString().Equals(string.Empty))
        {

            errorMsg = "فرايند انتقال وجه با موفقيت انجام شده است اما فرايند تاييد رسيد ديجيتالي با خطا مواجه گشت";
            return true;
        }

        if (Request.Form["ResNum"].ToString().Equals(string.Empty) && Request.Form["state"].ToString().Equals(string.Empty))
        {

            errorMsg = "خطا در برقرار ارتباط با بانک";
            return true;
        }
        return false;
    }
    public void CreatePrintSection(int IdOrderPayment)
    {
        //if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
        //{
        //    divshowTicket.Visible = true;
        //    divfinal.Visible = true;
        //    // divShowResult.Visible = false;
        //    divDefaultPrint.Visible = false;

        //    DataSet datasetinfo = Portal.ConcertTicket.GetTicketForDownload(IdOrderPayment);
        //    if (datasetinfo.Tables.Count != 0)
        //    {
        //        DataTable dtinfo = datasetinfo.Tables[0];
        //        DataTable dtinfoTicket = datasetinfo.Tables[1];
        //        DataTable dtCustomers = null;
        //        if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "true")
        //            dtCustomers = datasetinfo.Tables[2];
        //        int Counter = 0;
        //        if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "0") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false"))//باانتخاب صندلی
        //            Counter = dtinfoTicket.Rows.Count;
        //        else if (((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) && ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "1") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "true")))//بدون انتخاب صندلی و چاپ به صورت گروهی
        //            Counter = 1;
        //        else
        //            Counter = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());

        //        litrticket.Text = "";
        //        string tracking = "";

        //        for (int i = 0; i < Counter; i++)
        //        {
        //            if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true"))//برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
        //                tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
        //            else
        //                tracking = dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");

        //            string qrcode = ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true") ? "1" : "0") + tracking + (
        //                                              (dtinfo.Rows[0]["IsForLessChair"].ToString() == "1" || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ?
        //                                              (dtinfo.Rows[0]["TicketId"].ToString() + ((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false") ? ("." + (i + 1).ToString()) : ""))
        //                                              : dtinfoTicket.Rows[i]["TicketChairId"].ToString());


        //            litrticket.Text += @"  <li class='select-ticket__item w-100 d-flex justify-content-between align-items-center px-0'>
        //                                <div class='select-ticket__item--receipt-icon d-md-block d-none' class='me-2'>
        //                   <img src = 'Themes/Temp228/assets/images/receipt2.svg' alt='' class='select-ticket__item--receipt-img' width='24px' height='24px'>
        //                </div>
        //                <div class='select-ticket__paper row mx-3'>
        //                   <div class='col-lg-4 col-md-6 py-3 position-relative'>
        //                      <div class='select-ticket__column-one pb-md-0 pb-3 pe-2'>
        //                         <div class='d-flex align-items-center'>
        //                            <div class='select-ticket__number d-flex justify-content-between'>
        //                               <p class='p-0'>تعداد بلیت:</p>
        //                               <span class='p-0' style='margin-left: 10px;'>" + Counter.ToString() + @"</span>

        //                            </div>
        //                            <img src = '" + "/QrCodeGen.ashx?code=" + qrcode + @"' alt ='' class='select-ticket--qr col'>
        //                            <div class='select-ticket__customer-info col' style='padding-right: 1.25rem !important;'>";
        //            if (dtinfo.Rows[0]["ReceiveCustomerInfoSeparately"].ToString().ToLower() == "false")
        //                litrticket.Text += @"<div class='select-ticket__customer-info--item d-flex flex-wrap'>
        //                                  <span class='select-ticket__customer-info--span pe-1'>نام خریدار:</span>
        //                                  <span class='select-ticket__customer-info--span-bold'>" + dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString() + @"</span>
        //                               </div>
        //                               <div class='select-ticket__customer-info--item d-flex flex-wrap mb-3'>
        //                                  <span class='select-ticket__customer-info--span pe-1'>تلفن همراه:</span>
        //                                  <span class='select-ticket__customer-info--span'>" + dtinfo.Rows[0]["Mobile"].ToString() + @"</span>
        //                               </div>";
        //            else
        //                litrticket.Text += @"<div class='select-ticket__customer-info--item d-flex flex-wrap'>
        //                                  <span class='select-ticket__customer-info--span pe-1'>نام خریدار:</span>
        //                                  <span class='select-ticket__customer-info--span-bold'>" + dtCustomers.Rows[i]["Name"].ToString() + " " + dtCustomers.Rows[i]["LastName"].ToString() + @"</span>
        //                               </div>
        //                               <div class='select-ticket__customer-info--item d-flex flex-wrap mb-3'>
        //                                  <span class='select-ticket__customer-info--span pe-1'>تلفن همراه:</span>
        //                                  <span class='select-ticket__customer-info--span'>" + dtCustomers.Rows[i]["Mobile"].ToString() + @"</span>
        //                               </div>";

        //            litrticket.Text += @"<div class='select-ticket__customer-info--item d-flex flex-wrap'>
        //                                  <span class='select-ticket__customer-info--span pe-1'>شماره فاکتور:</span>
        //                                  <span class='select-ticket__customer-info--span'>" + dtinfo.Rows[0]["TicketId"].ToString() + @"</span>
        //                               </div>
        //                               <div class='select-ticket__customer-info--item d-flex flex-wrap'>
        //                                  <span class='select-ticket__customer-info--span-bold pe-1'>شماره بلیت:</span>
        //                                  <span class='select-ticket__customer-info--span-bold'>" + ((dtinfoTicket.Rows.Count == 1 && (Counter > 1)) ?
        //                     (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0" || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false")) ? dtinfoTicket.Rows[0]["TicketChairId"].ToString() : dtinfo.Rows[0]["TicketId"].ToString() :
        //                      (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0" || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "false")) ? dtinfoTicket.Rows[i]["TicketChairId"].ToString() : dtinfo.Rows[0]["TicketId"].ToString()) + @"</span>
        //                               </div>
        //                            </div>
        //                         </div>
        //                         <div class='select-ticket__seating-position d-flex justify-content-around ms-3'>
        //                            <div class='d-flex'>
        //                               <span class='select-ticket__seating-position--text'>ردیف</span>";
        //            if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
        //            {
        //                litrticket.Text += @"<span class='select-ticket__seating-position--number'>" + dtinfoTicket.Rows[i]["Radif"].ToString() + @"</span>";
        //            }
        //            else
        //                litrticket.Text += @"<span class='select-ticket__seating-position--number'>-</span>";
        //            litrticket.Text += @" </div>
        //                            <div class='d-flex'>
        //                               <span class='select-ticket__seating-position--text'>صندلی</span>";
        //            if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
        //            {
        //                litrticket.Text += @"<span class='select-ticket__seating-position--number'>" + dtinfoTicket.Rows[i]["ChairInRadif"].ToString() + @"</span>";
        //            }
        //            else
        //                litrticket.Text += @"<span class='select-ticket__seating-position--number'>-</span>";

        //            litrticket.Text += @"</div>
        //                         </div>
        //                      </div>
        //                   </div>
        //                   <div class='col-lg-4 col-md-6 d-flex align-items-center py-3 ps-md-0 ps-3'>
        //                      <div class='select-ticket__concert-info w-100'>
        //                         <p class='select-ticket__concert-info--name mb-1'>" + dtinfo.Rows[0]["EventName"].ToString() + @"</p>
        //                         <p class='select-ticket__concert-info--item d-flex justify-content-start align-items-center mb-1'>
        //                            <img src = 'Themes/Temp228/assets/images/Location-black.svg' alt='' class='me-1' width='9.17px' height='11px'>
        //                           " + dtinfo.Rows[0]["HallAddress"].ToString() + @"
        //                         </p>
        //                         <p class='select-ticket__concert-info--item d-flex justify-content-start align-items-center mb-1'>
        //                            <img src = 'Themes/Temp228/assets/images/Calendar-black.svg' alt='' class='me-1' width='11.3px' height='12.2px'>
        //                          " + Helper.GetFarsiDate(dtinfo.Rows[0]["EventDayDate"].ToString(), false) + @"
        //                         </p>
        //                         <p class='select-ticket__concert-info--item d-flex justify-content-start align-items-center'>
        //                            <img src = 'Themes/Temp228/assets/images/Clock-black.svg' alt='' class='me-1' width='11.7px' height='11.7px'>
        //                            ساعت " + dtinfo.Rows[0]["EventDayStartTime"].ToString() + @" 
        //                         </p>
        //                         <div class='select-ticket__concert-info--total d-flex flex-wrap justify-content-between align-items-center pt-4'>";
        //            if (bool.Parse(dtinfo.Rows[0]["HasTax"].ToString()))
        //                litrticket.Text += @"<p class='select-ticket__concert-info--total-text text-start'>مبلغ کل با احتساب ۹٪ ارزش افزوده:</p>
        //                                                 <p class='select-ticket__concert-info--total-price text-end'>" + Int64.Parse(dtinfo.Rows[0]["Price"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + @"</p>   ";
        //            else
        //                litrticket.Text += @"<p class='select-ticket__concert-info--total-text text-start'>مبلغ کل :</p>
        //                                                <p class='select-ticket__concert-info--total-price text-end'>" + Int64.Parse(dtinfo.Rows[0]["PriceWithTax"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString() + @"</p>";
        //            //pPrice.Add(new Phrase(" قیمت کل : " + Int64.Parse(dtinfo.Rows[0]["PriceAll"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));
        //            //else
        //            //pPrice.Add(new Phrase(" قیمت کل با احتساب مالیات: " + Int64.Parse(dtinfo.Rows[0]["PriceWithTax"].ToString()).ToString("N0") + "  " + dtinfo.Rows[0]["priceType"].ToString(), tahomaFont));

        //            litrticket.Text += @" 
        //                         </div>
        //                      </div>
        //                   </div>
        //                   <div class='col-lg-4 d-lg-block d-none p-0 select-ticket__column-three'>
        //                      <div class='select-ticket__performer'>
        //                         <img src = '/Upload/Image/small/" + dtinfo.Rows[0]["ConcertImage"].ToString() + @"' alt='' class='select-ticket__performer--img'>
        //                         <span class='select-ticket__performer-overlay'></span>
        //                      </div>
        //                   </div>
        //                </div>
        //             </li>";
        //        }
        //    }
        //}

    }
    protected void RpPrint_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        //{
        //    RadioButtonList rd = (RadioButtonList)e.Item.FindControl("rdSetting");
        //    DataTable dt = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", DataBinder.Eval(e.Item.DataItem, "value1"), "Active", true });
        //    rd.DataSource = dt;
        //    rd.DataTextField = "Name";
        //    rd.DataValueField = "Value";
        //    rd.DataBind();
        //}
    }

    private string TransactionChecking(int i)
    {
       
        string errorMsg = "";
        switch (i)
        {

            case -1:        //TP_ERROR
                
                errorMsg = "بروز خطا درهنگام بررسي صحت رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-1";
                break;
            case -2:        //ACCOUNTS_DONT_MATCH
              
                errorMsg = "بروز خطا در هنگام تاييد رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-2";
                break;
            case -3:        //BAD_INPUT
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-3";
                break;
            case -4:        //INVALID_PASSWORD_OR_ACCOUNT
              
                errorMsg = "خطاي دروني سيستم درهنگام بررسي صحت رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-4";
                break;
            case -5:        //DATABASE_EXCEPTION
                
                errorMsg = "خطاي دروني سيستم درهنگام بررسي صحت رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-5";
                break;
            case -7:        //ERROR_STR_NULL
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-7";
                break;
            case -8:        //ERROR_STR_TOO_LONG
              
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-8";
                break;
            case -9:        //ERROR_STR_NOT_AL_NUM
               
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-9";
                break;
            case -10:   //ERROR_STR_NOT_BASE64
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-10";
                break;
            case -11:   //ERROR_STR_TOO_SHORT
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-11";
                break;
            case -12:       //ERROR_STR_NULL
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-12";
                break;
            case -13:       //ERROR IN AMOUNT OF REVERS TRANSACTION AMOUNT
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-13";
                break;
            case -14:   //INVALID TRANSACTION
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-14";
                break;
            case -15:   //RETERNED AMOUNT IS WRONG
               
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-15";
                break;
            case -16:   //INTERNAL ERROR
           
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-16";
                break;
            case -17:   // REVERS TRANSACTIN FROM OTHER BANK
             
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-17";
                break;
            case -18:   //INVALID IP
               
                errorMsg = "خطا در پردازش رسيد ديجيتالي در نتيجه خريد شما تاييد نگرييد" + "-18";
                break;

        }
        return errorMsg;
    }


    private void SendSmsToAdmin(string TrackingCode)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(20, false);

            if (dtDescription.Rows.Count > 0)
            {

                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }
                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{4}", TrackingCode).Replace("{0}", MySite).Replace("{1}", SiteName);

                DataTable dtAdminmob = Portal.User.SelectAll(null, null, new object[] { "orderId", Convert.ToInt32(Request.QueryString["Id"].ToString()) });//store user_list dar db taqyeer karde

                DataView view = new DataView(dtAdminmob);
                DataTable dtAdmin = view.ToTable(true, "Mobile");
                for (int i = 0; i < dtAdmin.Rows.Count; i++)
                {

                    if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                    {
                        string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                        NameValueCollection _NameValueCollection = new NameValueCollection();


                        _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                        _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                        _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                        _NameValueCollection.Add(Array[3], dtAdmin.Rows[0]["Mobile"].ToString());
                        _NameValueCollection.Add(Array[4], getText(desc));

                        WebClient _CLIENT = new WebClient();
                        byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                        string result = System.Text.Encoding.UTF8.GetString(response);

                        //------ثبت ارسال در دیتابیس
                        DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                        if (Dr_Save != null)
                        {
                            if (Convert.ToBoolean(Dr_Save[0]))
                            {
                                int sendId = Convert.ToInt32(Dr_Save[2]);
                                StringBuilder _Sb = new StringBuilder();
                                _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString().Split('~')[0] + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                                Send.InsertUser(_Sb.ToString(), sendId, 5);
                            }
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }
    }

    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    private void SendSms(string Factor, string TrackingCode, string Mobile, string Price, string NameConcert, string DateEvent, string Count, string Name, string IdentificationCode, string ChairSelected,string TrackingCodePrint)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(29, false);
           
            if (dtDescription.Rows.Count > 0)
            {

                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";
                string LinkAddress = MySite+ "/ShowTicket.ashx?i="+Factor+"&g="+TrackingCodePrint;
                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }


                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Factor).Replace("{3}", TrackingCode).Replace("{4}", Price).Replace("{5}", NameConcert).Replace("{6}", DateEvent).Replace("{7}", Count).Replace("{8}", Name).Replace("{9}", IdentificationCode).Replace("{10}", ChairSelected).Replace("{11}",LinkAddress);


                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            string UserId = ((Session["UserId"] != null) ? Session["UserId"].ToString().Split('~')[0] : "0");
                            string SmsId = result.ToString().Split('\r')[0];
                            _Sb.Append("<root><item><IdUser>" + UserId + "</IdUser><SmsId>" + SmsId + "</SmsId><S>0</S></item></root>");
                            Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }
    }
    private void SendSmsForReserveByFish(string Factor, string TrackingCode, string Mobile, string Price, string NameConcert, string DateEvent, string Count, string Name, string IdentificationCode, string AdminMobile, Int16 ReservationCredit, string PriceType, string Bankinfo)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(48, false);

            if (dtDescription.Rows.Count > 0)
            {

                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }


                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Factor).Replace("{3}", ReservationCredit.ToString()).Replace("{4}", Price).Replace("{5}", NameConcert).Replace("{6}", DateEvent).Replace("{7}", Count).Replace("{8}", Name).Replace("{9}", IdentificationCode).Replace("{10}", PriceType).Replace("{11}", Bankinfo);


                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            string UserId = ((Session["UserId"] != null) ? Session["UserId"].ToString().Split('~')[0] : "0");
                            string SmsId = result.ToString().Split('\r')[0];
                            _Sb.Append("<root><item><IdUser>" + UserId + "</IdUser><SmsId>" + SmsId + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }
    }

    private void SendEmail(string id, string Email, string Price, string NameConcert, string DateEvent, string Count, string Name)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(6, true);

            DataTable dt = SettingsPost.SelectRow(2);

            Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
            string MySite = "http://" + url.Authority;
            string SiteName = "";

            if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
            {
                DataTable dtsetting = SiteSetting.SelectRow();
                SiteName = dtsetting.Rows[0]["SiteName"].ToString();
            }



            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
            string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", id).Replace("{3}", Name).Replace("{4}", Price).Replace("{5}", Email).Replace("{6}", NameConcert).Replace("{7}", Count).Replace("{8}", DateEvent);

            bool statues = SendMail(dtDescription.Rows[0]["Title"].ToString(), Email, desc, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());


        }

        catch (Exception ex)
        {
        }
    }

    private bool SendMail(string MailSubject, string ToMailAddress, string Body, string MailAddressName, string MailPassword, string SMTP)
    {
        string Subj = MailSubject;
        SmtpClient smtp = new SmtpClient();
        MailMessage mal = new MailMessage();

        mal.To.Add(ToMailAddress);
        mal.Subject = MailSubject;
        mal.SubjectEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;
        mal.From = new MailAddress(MailAddressName, MailSubject);
        mal.BodyEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;

        mal.Body = Body;
        mal.Headers.Add("X-Subscribe-Email", MailAddressName);
        mal.Headers.Add("X-Abuse-Reports-To", MailAddressName);
        mal.Headers.Add("Errors-To", MailAddressName);
        mal.Headers.Add("List-Owner", MailAddressName);
        // mailMessage.Headers.Add("signed-by", "abbaskash@gmail.com");
        //mal.Headers.Add("List-Unsubscribe", "<mailto:" + MailAddressName + "?subject=unsubscribe>");
        mal.Headers.Add("List-Help", "<mailto:" + MailAddressName + "(only enquiries only)");

        mal.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
        mal.Priority = MailPriority.High;

        smtp.UseDefaultCredentials = false;
        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

        NetworkCredential net = new NetworkCredential(MailAddressName, MailPassword);
        smtp.Credentials = net;
        smtp.Host = SMTP.ToString();//"Smtp.gmail.com";

        if (SMTP.ToLower().Contains("gmail.com") || SMTP.ToLower().Contains("yahoo.com"))
        {
            smtp.Port = 587;
            smtp.EnableSsl = true;
        }
        else
        {
            if (MailAddressName.ToString().ToLower().Contains("gmail.com"))
            {
                try
                {
                    smtp.EnableSsl = true;
                    smtp.Port = 587;
                }
                catch { }
            }
            else
            {
                try
                {
                    smtp.EnableSsl = false;
                    smtp.Port = 25;

                }
                catch { }
            }
        }

        try
        {
            smtp.Send(mal);
            return true;
        }
        catch (SmtpException ex)
        {
            return false;
        }
    }

    //protected void btndown_Click(object sender, EventArgs e)
    //{
    //    string filePath = System.Web.HttpContext.Current.Server.MapPath("/Upload/FileUpload/");
    //    try
    //    {
    //        int Id =Int32.Parse(TicketId); //Convert.ToInt32(context.Request.QueryString["i"]);
    //        string g = TransactionForTicket;// context.Request.QueryString["g"];
    //        string EventId = null; //context.Request.QueryString["EventId"];
    //        DataSet datasetinfo = null;
    //        dot evt = new dot();
    //        if ((g != null) || (EventId != null))
    //        {

    //            if (EventId != null)
    //                datasetinfo = Portal.ConcertTicket.SelectforDownloadDemo(Int32.Parse(EventId));
    //            else
    //                datasetinfo = Portal.ConcertTicket.SelectforDownload(Id, Function.GetIntegerValue(HttpContext.Current.Session["Admin"]), g);

    //            if (datasetinfo.Tables.Count != 0)
    //            {
    //                DataTable dtinfo = datasetinfo.Tables[0];
    //                DataTable dtinfoTicket = datasetinfo.Tables[1];

    //                int Counter = 0;
    //                if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")//باانتخاب صندلی
    //                    Counter = dtinfoTicket.Rows.Count;
    //                else if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") && (dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "1"))//بدون انتخاب صندلی و چاپ به صورت گروهی
    //                    Counter = 1;
    //                else
    //                    Counter = Int32.Parse(dtinfo.Rows[0]["ChairCount"].ToString());

    //                float urx = iTextSharp.text.Utilities.MillimetersToPoints(80);
    //                var pgSize = new iTextSharp.text.Rectangle(urx, 250f);

    //               // FileStream stream = new FileStream(System.Web.HttpContext.Current.Server.MapPath("/Upload/FileUpload/TicketFile.pdf"), FileMode.Create);
    //                Document doc = new Document(new iTextSharp.text.Rectangle(200f, 800f), 0f, 0f, 0f, 15f);

                   
    //                RoundRectangle rr = new RoundRectangle();

    //                rr.radious = 4;
    //                using (MemoryStream output = new MemoryStream())
    //                {
    //                    PdfWriter wri = PdfWriter.GetInstance(doc, output);
    //                    doc.Open();
    //                    var fontPath = GetDomain() + "/Themes/Public/Fonts/Tahoma.ttf";
    //                    var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
    //                    var tahomaFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

    //                    var tahomaFontDescript = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

    //                    var BoldtahomaFont = new iTextSharp.text.Font(baseFont, 9, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
    //                    var BoldtahomaFont2 = new iTextSharp.text.Font(baseFont, 6, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
    //                    iTextSharp.text.Image jpgcalendar = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/calendar.png");
    //                    iTextSharp.text.Image jpgTime = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/Time.png");
    //                    iTextSharp.text.Image jpggps = iTextSharp.text.Image.GetInstance(GetDomain() + "/Themes/Concert/images/PDF/gps.png");

    //                    //create Row1 -----------------------------------------------------------------------------------------------------------
    //                    PdfPTable Row1 = new PdfPTable(2);
    //                    Row1.SetWidths(new float[] { 3, 1 });
    //                    PdfPTable ItemRow1 = new PdfPTable(1);
    //                    if (dtinfo.Rows[0]["PlaceName"].ToString() != dtinfo.Rows[0]["HallName"].ToString())
    //                    {
    //                        PdfPCell cellhall = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = PdfPCell.NO_BORDER };
    //                        cellhall.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
    //                        Paragraph pHallParent = new Paragraph();
    //                        pHallParent.Add(new Phrase(dtinfo.Rows[0]["PlaceName"].ToString(), BoldtahomaFont));
    //                        cellhall.AddElement(pHallParent);
    //                        ItemRow1.AddCell(cellhall);
    //                    }
    //                    PdfPCell cellEvent = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = PdfPCell.NO_BORDER };
    //                    cellEvent.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
    //                    Paragraph pEvent = new Paragraph();
    //                    //if ((dtinfo.Rows[0]["EventId"].ToString()=="3288")||(dtinfo.Rows[0]["EventId"].ToString()=="3287"))
    //                    if ((dtinfo.Rows[0]["EventId"].ToString() == "1255") || (dtinfo.Rows[0]["EventId"].ToString() == "1261") || (dtinfo.Rows[0]["EventId"].ToString() == "1262") || (dtinfo.Rows[0]["EventId"].ToString() == "1263"))
    //                        pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString() + "(" + dtinfo.Rows[0]["EventDayName"].ToString() + ")", BoldtahomaFont2));
    //                    else
    //                        pEvent.Add(new Phrase(dtinfo.Rows[0]["EventName"].ToString(), BoldtahomaFont));
                                               
    //                    cellEvent.AddElement(pEvent);
    //                    ItemRow1.AddCell(cellEvent);

    //                    PdfPCell cellgps = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
    //                    cellgps.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
    //                    jpggps.ScaleAbsolute(12f, 12f);
    //                    jpggps.Alignment = 0;
    //                    Paragraph pgps = new Paragraph();
    //                    pgps.Add(new Chunk(jpggps, 0, 0, true));
    //                    pgps.Add(new Phrase(dtinfo.Rows[0]["HallName"].ToString(), tahomaFont));
    //                    cellgps.AddElement(pgps);
    //                    ItemRow1.AddCell(cellgps);

    //                    PdfPCell cellcalendar = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
    //                    cellcalendar.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
    //                    jpgcalendar.ScaleAbsolute(12f, 12f);
    //                    jpgcalendar.Alignment = 0;
    //                    Paragraph pdate = new Paragraph();
    //                    pdate.Add(new Chunk(jpgcalendar, 0, 0, true));
    //                    pdate.Add(new Phrase(Helper.GetFarsiDate(dtinfo.Rows[0]["EventDayDate"].ToString(), false), tahomaFont));
    //                    cellcalendar.AddElement(pdate);
    //                    ItemRow1.AddCell(cellcalendar);

    //                    //add Time
    //                    PdfPCell cellTime = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
    //                    cellTime.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
    //                    jpgTime.ScaleAbsolute(12f, 12f);
    //                    jpgTime.Alignment = 0;
    //                    Paragraph pTime = new Paragraph();
    //                    pTime.Add(new Chunk(jpgTime, 0, 0, true));
    //                    pTime.Add(new Phrase(dtinfo.Rows[0]["EventDayStartTime"].ToString(), tahomaFont));
    //                    cellTime.AddElement(pTime);
    //                    ItemRow1.AddCell(cellTime);


    //                    PdfPCell CellRow1 = new PdfPCell(ItemRow1);
    //                    CellRow1.Border = 0;
    //                    CellRow1.Colspan = 2;
    //                    Row1.AddCell(CellRow1);

    //                    for (int i = 0; i < Counter; i++)
    //                    {
    //                        PdfPCell cellEndRow1 = new PdfPCell() { Border = PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER | PdfPCell.TOP_BORDER | PdfPCell.BOTTOM_BORDER, VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2 };
    //                        cellEndRow1.Colspan = 4;
    //                        cellEndRow1.AddElement(Row1);



    //                        PdfPTable MainTable = new PdfPTable(4);
    //                        MainTable.WidthPercentage = 96;
    //                        MainTable.DefaultCell.VerticalAlignment = Element.ALIGN_TOP;

    //                        PdfPTable ItemRow11 = new PdfPTable(1);
    //                        PdfPCell cellTime2 = new PdfPCell() { VerticalAlignment = Element.ALIGN_TOP, HorizontalAlignment = 2, Border = 0 };
    //                        cellTime2.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

    //                        Paragraph pFactor = new Paragraph();
    //                        pFactor.Add(new Phrase(" شماره فاکتور : " + dtinfo.Rows[0]["TicketId"].ToString(), BoldtahomaFont));
    //                        cellTime2.AddElement(pFactor);

    //                        Paragraph pKharidar = new Paragraph(new Phrase("نام خریدار :" + dtinfo.Rows[0]["Name"].ToString() + " " + dtinfo.Rows[0]["LastName"].ToString(), tahomaFont));
    //                        cellTime2.AddElement(pKharidar);


    //                        Paragraph pTime2 = new Paragraph();
    //                        pTime2.Add(new Phrase(" جایگاه : " + dtinfo.Rows[0]["Position"].ToString() + " _ " + dtinfo.Rows[0]["BlockName"].ToString() + "                   ", tahomaFont));
    //                        cellTime2.AddElement(pTime2);

    //                        Paragraph pTime3 = new Paragraph();
    //                        if (dtinfo.Rows[0]["IsForLessChair"].ToString() == "0")
    //                        {
    //                            pTime3.Add(new Chunk(" ردیف : " + dtinfoTicket.Rows[i]["Radif"].ToString() + "                                  ", tahomaFont));
    //                            pTime3.Add(new Chunk(" صندلی : " + dtinfoTicket.Rows[i]["ChairInRadif"].ToString(), tahomaFont));
    //                            cellTime2.AddElement(pTime3);
    //                        }


    //                        ItemRow11.AddCell(cellTime2);
    //                        cellEndRow1.AddElement(ItemRow11);
    //                        MainTable.AddCell(cellEndRow1);

    //                        PdfPTable tblBarcode = new PdfPTable(1);
    //                        tblBarcode.WidthPercentage = 90;
    //                        PdfPCell cellBarcode = new PdfPCell();
    //                        cellBarcode.Border = 0;
    //                        PdfContentByte cb = wri.DirectContent;
    //                        Barcode128 bc39 = new Barcode128();
    //                        string tracking = "";
    //                        if ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) //برقراری این شرط یعنی بلیت از نوع بدون صندلی و چاپ تکی می باشد
    //                            tracking = dtinfoTicket.Rows[0]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");
    //                        else
    //                            tracking = dtinfoTicket.Rows[i]["TrackingCode"].ToString().Substring(0, 10).Replace("-", "");


    //                        bc39.Code = ((((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ? "1" : "0") + tracking + (
    //                       ((dtinfo.Rows[0]["IsForLessChair"].ToString() == "1") || (dtinfo.Rows[0]["IsForLessChair"].ToString().ToLower() == "true")) ?
    //                       (dtinfo.Rows[0]["TicketId"].ToString() + (((dtinfo.Rows[0]["IsGroupingPrint"].ToString() == "0") || (dtinfo.Rows[0]["IsGroupingPrint"].ToString().ToLower() == "false")) ? ("." + (i + 1).ToString()) : ""))
    //                       : dtinfoTicket.Rows[i]["TicketChairId"].ToString()));



    //                        bc39.Font = null;
    //                        iTextSharp.text.Image barCodeImage = bc39.CreateImageWithBarcode(cb, null, null);
    //                        barCodeImage.Alignment = PdfAppearance.ALIGN_CENTER;
    //                        barCodeImage.ScaleAbsolute(100, 100);
    //                        cellBarcode.AddElement(barCodeImage);
    //                        tblBarcode.AddCell(cellBarcode);

    //                        PdfPCell EndcellBarcode = new PdfPCell() { };
    //                        EndcellBarcode.CellEvent = evt;
    //                        EndcellBarcode.Colspan = 4;
    //                        EndcellBarcode.AddElement(tblBarcode);
    //                        MainTable.AddCell(EndcellBarcode);

    //                        doc.Add(MainTable);
    //                        doc.NewPage();

    //                    }

    //                    doc.Close();
    //                    byte[] bytes = output.ToArray();
    //                    filePath = System.Web.HttpContext.Current.Server.MapPath("~/Upload/FileUpload/") + DateTime.Now.ToString("ddMMyyyyHHss") + ".pdf";
    //                    System.IO.File.WriteAllBytes(filePath, bytes);
    //                    output.Close();
                       
    //                }
    //            }


    //        }
    //    }

    //    catch (Exception ex)
    //    {
    //    }

    //    var doc2 = Patagames.Pdf.Net.PdfDocument.Load(filePath);
    //    var printDoc = new PdfPrintDocument(doc2);
    //    PrintController printController = new StandardPrintController();
    //    printDoc.PrintController = printController;
    //    printDoc.PrinterSettings.PrinterName = "POS80 Printer";
    //    printDoc.Print();
    //    //System.Threading.Thread.Sleep(1000);
    //    Response.Redirect("~/");
    //}
    public static string GetDomain()
    {
        return (HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority));

    }
    public class RoundRectangle : iTextSharp.text.pdf.IPdfPCellEvent
    {
        public int radious = 0;
        public void CellLayout(
         PdfPCell cell, iTextSharp.text.Rectangle rect, PdfContentByte[] canvas
        )
        {
            PdfContentByte cb = canvas[PdfPTable.LINECANVAS];
            cb.RoundRectangle(
              rect.Left,
              rect.Bottom,
              rect.Width,
              rect.Height,
              radious// change to adjust how "round" corner is displayed
            );
            cb.SetLineWidth(1f);
            cb.SetCMYKColorStrokeF(0f, 0f, 0f, 1f);
            cb.Stroke();
        }
    }
    class dot : IPdfPCellEvent
    {

        public void CellLayout(PdfPCell cell, Rectangle position, PdfContentByte[] canvases)
        {


            PdfContentByte cb = canvases[PdfPTable.LINECANVAS];
            cb.SetLineDash(1f, 1f);
            cb.RoundRectangle(position.Left, position.Bottom, position.Width, position.Height, 5);
            cb.Stroke();
        }
    }
}