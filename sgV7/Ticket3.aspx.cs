using ir.shaparak.pna;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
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

public partial class Ticket3 : System.Web.UI.Page
{
    private string refrenceNumber = string.Empty;
    private string reservationNumber = string.Empty;
    private string transactionState = string.Empty;
    private string SamanRRN = string.Empty;

    bool isError = false;
    string errorMsg = "";
    string succeedMsg = "";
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

                            Label1.Text = "order " + IdOrderPayment.ToString() + "     RefNum " + Request.Form["RefNum"].ToString() + "  ResNum" + Request.Form["ResNum"].ToString(); ;
                            if (Convert.ToInt16(dt.Rows[0]["PayStatus"].ToString()) == 2)
                            {

                                Int16 PaymentType = Convert.ToInt16(dt.Rows[0]["TypePayment"].ToString());//روش پرداخت
                                Label1.Text = dt.Rows.Count + " PaymentType" + PaymentType;
                                #region OnlinePayment
                                if (PaymentType == 1)//پرداخت انلاین
                                {




                                    #region BankSaman
                                    if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 8)
                                    {
                                        try
                                        {

                                            if (RequestUnpack())
                                            {
                                                if (transactionState.Equals("OK"))
                                                {
                                                    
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
                                                            if (dt.Rows[0]["Price"].ToString() == results.TransactionDetail.OrginalAmount)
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
                                                        else { 
                                                        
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












                                    #region Final Step Buy
                                    //
                                    Payment = true; /////////////////////////////////////////////////
                                    if (Payment == true)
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
                                                    SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString());
                                                else
                                                {
                                                    DataTable dtCustomerInfo = dsresult.Tables[1];
                                                    for (int i = 0; i < dtCustomerInfo.Rows.Count; i++)
                                                    {
                                                        SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtCustomerInfo.Rows[i]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtCustomerInfo.Rows[i]["Name"].ToString() + " " + dtCustomerInfo.Rows[i]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString());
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

                                    #endregion Final Step Buy

                                }
                                #endregion OnlinePayment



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

    private void SendSms(string Factor, string TrackingCode, string Mobile, string Price, string NameConcert, string DateEvent, string Count, string Name, string IdentificationCode, string ChairSelected)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(29, false);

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
                string desc = "";
                if (ChairSelected.Length > 0)
                    desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Factor).Replace("{3}", TrackingCode).Replace("{4}", Price).Replace("{5}", NameConcert).Replace("{6}", DateEvent).Replace("{7}", Count).Replace("{8}", Name).Replace("{9}", IdentificationCode).Replace("{10}", ChairSelected);
                else
                    desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Factor).Replace("{3}", TrackingCode).Replace("{4}", Price).Replace("{5}", NameConcert).Replace("{6}", DateEvent).Replace("{7}", Count).Replace("{8}", Name).Replace("{9}", IdentificationCode);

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
}