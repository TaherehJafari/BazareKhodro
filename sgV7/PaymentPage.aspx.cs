using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
public partial class PaymentPage : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        int IdOrderPayment = Convert.ToInt32(Request.QueryString["Id"]);
        DataTable dt = null;
        string Description = ""; //توضیحات ثبت جهت  خرید 

        string FishId = "";

        try
        {

            bool Payment = false;//چک کردن پرداخت اگر false باشد انجام نشده است

            dt = OrderFormResualt.SelectOrderPayment(IdOrderPayment);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    Int16 PaymentType = Convert.ToInt16(dt.Rows[0]["TypePayment"].ToString());//روش پرداخت
                    //if (PaymentType == 2 || PaymentType == 3 || PaymentType == 5)//اگر روش پرداخت یکی ا روش های کارت به کارت یا ثبت فیش یا ثبت چک باشد
                    //{
                    //    lblMessage.Text = "  ثبت شما با مو فقیت انجام شد لطفا منتظر تائید پرداخت خود از سمت مدیریت باشید کد پیگری سفارش" + dt.Rows[0]["TrackingCode"].ToString();
                    //    SendSmsToAdmin(dt.Rows[0]["TrackingCode"].ToString());
                    //    SendSms(dt.Rows[0]["TrackingCode"].ToString());
                    //}
                    //if (PaymentType == 4)//پرداخت زمان تحویل کالا
                    //{
                    //    lblMessage.Text = "  ثبت شما با موفقیت انجام شد کد پیگری سفارش" + dt.Rows[0]["TrackingCode"].ToString();
                    //    SendSmsToAdmin(dt.Rows[0]["TrackingCode"].ToString());
                    //    SendSms(dt.Rows[0]["TrackingCode"].ToString());
                    //}

                    #region OnlinePayment
                    if (PaymentType == 1)//پرداخت انلاین
                    {
                        #region  BankParsian

                        if (Convert.ToInt32(dt.Rows[0]["bankId"]) == 2)//بانک پارسیان
                        {
                            try
                            {
                                string authorityStr = Request.Params["au"];
                                string response = Request.Params["rs"];


                                if (response == "0" && authorityStr != null)
                                {
                                    com.pec24.www.EShopService service = new com.pec24.www.EShopService();
                                    byte status = 0;


                                    service.PinPaymentEnquiry(dt.Rows[0]["PinCode"].ToString(), long.Parse(authorityStr), ref status);

                                    if (status != 0)
                                    {

                                        throw (new Exception(status + "  پرداخت از درگاه بانک پارسیان با مشکل مواجه شده است با خطای شماره "));

                                    }
                                    else
                                    {
                                        Payment = true;


                                        Description = "پرداخت از بانک پارسیان:";
                                        FishId = authorityStr.ToString();



                                    }

                                }
                                else

                                    throw (new Exception("پرداخت از طرف بانک پارسیان با مشکل مواجه شده است"));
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
                                if (Request.Params["ResCode"].ToString() == "0")
                                {
                                    BankMelat.PaymentGatewayImplService MellatOnlinePay = new BankMelat.PaymentGatewayImplService();

                                    string verifyResult;
                                    string settleResult;
                                    string[] VerifyArray;
                                    string[] settleArray;
                                    verifyResult = MellatOnlinePay.bpVerifyRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Int64.Parse(Request.QueryString["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                    VerifyArray = verifyResult.Split(',');

                                    settleResult = MellatOnlinePay.bpSettleRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Int64.Parse(Request.QueryString["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                    settleArray = settleResult.Split(',');

                                    if (settleArray == null && settleArray == null)

                                        throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است"));
                                    else

                                        if (settleArray != null && settleArray[0] == "0")
                                        {
                                            Payment = true;


                                            Description = "پرداخت از بانک ملت:";



                                            FishId = Request.Params["SaleReferenceId"].ToString();




                                        }
                                    if (settleArray[0] != "0" && VerifyArray[0] == "0")
                                    {
                                        MellatOnlinePay.bpReversalRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Int64.Parse(Request.QueryString["OrderId"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                        throw (new Exception(settleArray[0].ToString() + "  پرداخت از درگاه بانک ملت با مشکل مواجه شده است با خطای شماره "));

                                    }
                                }
                                else
                                    throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است"));
                            }
                            catch (Exception ex)
                            {

                                throw (new Exception(ex.Message));
                            }
                        }
                        #endregion  BankMellat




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
                                        int Amount = Convert.ToInt32(dt.Rows[0]["Price"].ToString());

                                        System.Net.ServicePointManager.Expect100Continue = false;
                                        Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                                        long RefID = 0;

                                        //    System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "ok:" + Environment.NewLine);
                                        int Status = zp.PaymentVerification(dt.Rows[0]["PinCode"].ToString(), Request.QueryString["Authority"].ToString(),
                                            Convert.ToInt32(Amount.ToString().Substring(0, Amount.ToString().Length - 1)), out RefID);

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
                                            throw (new Exception(Status.ToString() + "  پرداخت از درگاه زرین پال با مشکل مواجه شده است با خطای شماره "));

                                        }

                                    }
                                    else
                                    {
                                        throw (new Exception("پرداخت از طریق زرین پال با مشکل مواجه شده است"));
                                    }
                                }
                                else
                                    throw (new Exception("پرداخت از طریق زرین پال با مشکل مواجه شده است"));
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
                                                    "<order_id>" + IdOrderPayment.ToString() + "</order_id>" +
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
                                    double resulted = SamanService.verifyTransaction(Request.QueryString["order_Id"].ToString(), Request.QueryString["PinCode"].ToString());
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


                        #region Final Step Buy

                        if (Payment == true)
                        {
                            DataRow DtIbsert = null;
                            
                            Description = Description + "شماره تراکنش بانک :  " + FishId ;

                            DtIbsert = OrderFormResualt.UpdatePaymentStatus(IdOrderPayment, 1, Description, FishId);
                                          
                            #region SendSms
                            if (DtIbsert != null)
                            {
                                if (Convert.ToBoolean(DtIbsert["Valid"]))
                                {                                     
                                    DataTable dtOrderFormResualt = OrderFormResualt.SelectRowPayment(IdOrderPayment);
                                    if (FishId != "")
                                    {
                                        if (dtOrderFormResualt.Rows.Count > 0)
                                        {
                                            lbltracking.Text = Description;
                                            lbldate.Text = dtOrderFormResualt.Rows[0]["CreateDate"].ToString();
                                            lblprice.Text = dtOrderFormResualt.Rows[0]["price"].ToString();
                                            lblpaymnt.Text = dtOrderFormResualt.Rows[0]["PaymntDate"].ToString();
                                            lblprepareDate.Text = dtOrderFormResualt.Rows[0]["prepareTime"].ToString();                                            
                                        }
                                    }
                                    // lblMessage.Text = Description;

                                    SendSmsToAdmin(IdOrderPayment.ToString());
                                    SendSms(IdOrderPayment.ToString());
                                    SendEmail(IdOrderPayment.ToString());
                                }
                                else
                                    throw (new Exception(DtIbsert["Msg"] + "  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));
                            }
                            else
                                throw (new Exception("  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));

                            #endregion SendSms

                        }

                        #endregion Final Step Buy
                    }
                    #endregion OnlinePayment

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
            
            if (FishId != "")
               MessageError = MessageError + "شماره تراکنش بانک " + FishId;

            Portal.OrderPayment.Update(IdOrderPayment, 3, MessageError);//عدم تائید

            lblMessage.Text = MessageError;
        }

    }

    private void SendSmsToAdmin( string id)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(24, false);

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

                DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 3, "paymntId", id });

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{6}", dtSend.Rows[0]["RealprepareTime"].ToString());

                DataTable dtAdminmob = Portal.User.SelectOneFormAdmin(new object[] { "paymntId", id });//store user_list dar db taqyeer karde

                for (int i = 0; i < dtAdminmob.Rows.Count; i++)
                {

                    if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                    {
                        string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                        NameValueCollection _NameValueCollection = new NameValueCollection();

                        _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                        _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                        _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                        _NameValueCollection.Add(Array[3], dtAdminmob.Rows[i]["Mobile"].ToString());
                        _NameValueCollection.Add(Array[4], getText(desc));

                        WebClient _CLIENT = new WebClient();
                        byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                        string result = System.Text.Encoding.UTF8.GetString(response);

                        //------ثبت ارسال در دیتابیس
                        DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false,dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                        if (Dr_Save != null)
                        {
                            if (Convert.ToBoolean(Dr_Save[0]))
                            {
                                //int sendId = Convert.ToInt32(Dr_Save[2]);
                                //StringBuilder _Sb = new StringBuilder();
                                //_Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                                //Send.InsertUser(_Sb.ToString(), sendId, 8);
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

    private void SendSms(string id)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(23,false);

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
                DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 3, "paymntId", id });
                string mobile = dtSend.Rows[0]["TextValue"].ToString();

                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{6}", dtSend.Rows[0]["RealprepareTime"].ToString());


                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], mobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false,dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            //int sendId = Convert.ToInt32(Dr_Save[2]);
                            //StringBuilder _Sb = new StringBuilder();
                            //_Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            //Send.InsertUser(_Sb.ToString(), sendId, 8);
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }

    }


    private void SendEmail(string id)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(2, true);

            DataTable dt = SettingsPost.SelectRow(2);
           
            Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
            string MySite = "http://" + url.Authority;
            string SiteName = "";

            if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
            {
                DataTable dtsetting = SiteSetting.SelectRow();
                SiteName = dtsetting.Rows[0]["SiteName"].ToString();
            }
            DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 4, "paymntId", id });
            string Email = dtSend.Rows[0]["TextValue"].ToString();

            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
            string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{5}", dtSend.Rows[0]["prepareTime"].ToString());

          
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