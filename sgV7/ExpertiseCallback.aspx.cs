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

public partial class ExpertiseCallback : System.Web.UI.Page
{
    private string refrenceNumber = string.Empty;
    private string reservationNumber = string.Empty;
    private string transactionState = string.Empty;
    private string SamanRRN = string.Empty;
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
                if (Request.QueryString["PaymentId"] == null || Request.QueryString["PaymentId"].ToString() == "0")
                {
                    throw (new Exception("شناسه پرداخت معتبر نیست"));
                }
                int IdOrderPayment = Convert.ToInt32(Request.QueryString["PaymentId"].ToString());

                DataTable dt = null;
                string Description = ""; //توضیحات ثبت جهت  خرید 

                string FishId = "";
                string StatusCode = "";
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


                    dt = Portal.ConcertTicket.Expert_SelectRow(IdOrderPayment);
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
                            if (Convert.ToBoolean(dt.Rows[0]["PayStatus"].ToString()) == false)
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
                                                    StatusCode = ConfirmPayment.Status.ToString();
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
                                                        throw (new Exception(ConfirmPayment.Status + "  پرداخت از درگاه بانک پارسیان با مشکل مواجه شده است با خطای شماره "));
                                                    }
                                                    catch (Exception ex)
                                                    {

                                                        throw (new Exception(ConfirmPayment.Status + "  پرداخت از درگاه بانک پارسیان با مشکل مواجه شده است با خطای شماره "));
                                                    }
                                                }


                                            }
                                            else
                                            {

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
                                                    StatusCode = settleArray[0];
                                                    Payment = true;
                                                    Description = "پرداخت از بانک ملت:";
                                                    FishId = Request.Params["SaleReferenceId"].ToString();
                                                    bankparam = Request.Params["saleOrderId"].ToString() + "," + Request.Params["saleReferenceId"].ToString();
                                                }
                                                if (settleArray[0] != "0" && VerifyArray[0] == "0")
                                                {
                                                    MellatOnlinePay.bpReversalRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Convert.ToInt64(dt.Rows[0]["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                                    //delete = true;
                                                    throw (new Exception(settleArray[0].ToString() + "  پرداخت از درگاه بانک ملت با مشکل مواجه شده است با خطای شماره "));

                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(Request.Params["ResCode"].ToString()) > 0)
                                                {
                                                    //delete = true;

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
                                                        StatusCode = resultCode;

                                                        Description = "پرداخت از بانک تجارت:";



                                                        FishId = Request.Params["ReferenceId"].ToString();


                                                        //  Verification succed , your statements Goes here

                                                    }
                                                    else
                                                    {
                                                        //delete = true;
                                                        throw (new Exception(res + "  پرداخت از درگاه بانک تجارت با مشکل مواجه شده است با خطای شماره "));

                                                        //  Verification Failed , your statements Goes here

                                                    }
                                                }
                                                else
                                                {
                                                    //delete = true;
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
                                                                StatusCode = results.ResultCode.ToString();
                                                            }
                                                            else
                                                            {
                                                                //delete = true;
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
                                                            //delete = true;
                                                            throw (new Exception(TransactionChecking((int)results.ResultCode)));
                                                        }

                                                    }
                                                    else
                                                    {
                                                        //delete = true;
                                                        throw (new Exception(TransactionChecking((int)results.ResultCode)));

                                                    }


                                                }
                                                else
                                                {
                                                    //delete = true;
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
                                                //delete = true;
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


                                                    int Status = zp.PaymentVerification(dt.Rows[0]["PinCode"].ToString(), Request.QueryString["Authority"].ToString(),
                                                        (int)PriceToman, out RefID);


                                                    if (Status == 100)
                                                    {
                                                        Payment = true;
                                                        Description = "پرداخت اززرین پال:";
                                                        FishId = RefID.ToString();
                                                        StatusCode = Status.ToString();

                                                    }
                                                    else
                                                    {

                                                        throw (new Exception(Status.ToString() + "  پرداخت از درگاه زرین پال با مشکل مواجه شده است با خطای شماره "));

                                                    }

                                                }
                                                else
                                                {
                                                    throw (new Exception("پرداخت از طریق زرین پال با مشکل مواجه شده است"));
                                                }
                                            }
                                            else
                                            {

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
                                                        StatusCode = resultNode.InnerText.ToString();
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
                                                    StatusCode = resulted.ToString();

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
                                                StatusCode = result;
                                            }
                                            else if (result == "0")
                                            {

                                                //delete = true;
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
                                                StatusCode = "0";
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

                                                if (Request.Form["State"].ToString() == "Canceled By User")
                                                    throw (new Exception("تراکنش مورد نظر انجام نشد!" + "(انصراف کاربر از انجام تراکنش)"));
                                                else
                                                    throw (new Exception(Request.Form["State"].ToString() + "تراکنش مورد نظر انجام نشد!"));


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
                                                StatusCode = results.code.ToString();
                                            }
                                            else if (results.code != "0")
                                            {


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
                                    //            //delete = true;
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
                                                //delete = true;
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
                                                        StatusCode = VerifyResult.resultCode.ToString();
                                                    }
                                                    else
                                                    {
                                                        //delete = true;
                                                        throw (new Exception(VerifyResult.resultMsg));
                                                    }
                                                }
                                                else if (inquiryResult.resultCode == 13018)
                                                {
                                                    //delete = true;
                                                    throw (new Exception("پرداخت لغو شده است"));
                                                }
                                                else
                                                {
                                                    //delete = true;
                                                    throw (new Exception(inquiryResult.resultMsg));
                                                }
                                            }
                                            else
                                            {
                                                //delete = true;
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

                                            
                                            Description = Description + " " + " شماره تراکنش بانک " + " : " + FishId + "</br>" + "کد رهگیری شما " + " : " + dt.Rows[0]["TrackingCode"].ToString();

                                            DataTable dsresult = Portal.ConcertTicket.ExpertisePaymentConfirm(IdOrderPayment, FishId, Description, StatusCode);

                                            if (dsresult != null && dsresult.Rows.Count > 0)
                                            {
                                                PlcMessage.Visible = true;
                                                lblMessage.Text = Description;
                                                SendSms(dsresult.Rows[0]["TrackingCode"].ToString(), dsresult.Rows[0]["Mobile"].ToString());
                                               
                                                //if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                                //    SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString());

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

                                //else if (PaymentType == 7)
                                //{

                                //    Int16 PayStatus = 1;

                                //    Description = "پرداخت از طریق کیف پول" + " :" + "</br>" + "شماره درخواست " + " : " + dt.Rows[0]["RequestId"].ToString();
                                //    PayStatus = 1;

                                //    DataTable dsresult = Portal.ConcertTicket.ExpertisePaymentConfirm(IdOrderPayment, FishId, Description, StatusCode);
                                //    if (dsresult != null)
                                //    {
                                //        DataTable dtresult = dsresult.Tables[0];

                                //        if (dtresult.Rows.Count > 0)
                                //        {


                                //            int? AdminId = null;
                                //            if (Session["Admin"] != null)
                                //                AdminId = Int32.Parse(Session["Admin"].ToString());
                                //            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                                //            perDate.separatorChar = '/';
                                //            perDate.displyFormat = "dn;dd;MM;YY";



                                //        }
                                //    }

                                //}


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
                    Portal.ConcertTicket.ExpertisePaymentFail(IdOrderPayment, MessageError, "-1");





                }
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.Message;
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
        SamanRRN = Request.Form["RRN"].ToString();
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
    
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    private void SendSms(string TrackingCode, string Mobile)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(68, false);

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
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", TrackingCode);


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


    public static string GetDomain()
    {
        return (HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority));

    }
}