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

public partial class BankForm : System.Web.UI.Page 
{

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserId"] == null)
        //    Response.Redirect("Login.aspx");
        if (!IsPostBack)
        {
            int IdOrderPayment = Convert.ToInt32(HttpUtility.UrlDecode(Encrypt.DecryptString(Request.QueryString["Id"].ToString(), true)));

            System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "IdOrderPayment:" + IdOrderPayment + Environment.NewLine);

            // Convert.ToInt32(Request.QueryString["Id"]);
            //DataTable dttDownload = Portal.FileUpload.SelectDownload(IdOrderPayment, 3063);
            //if (dttDownload.Rows.Count > 0)
            //{
            //    PlcDownload.Visible = true;
            //    rpDownload.DataSource = dttDownload;
            //    rpDownload.DataBind();
            //}

            DataTable dt = null;
            string Description = ""; //توضیحات ثبت جهت  خرید 

            string FishId = "";
            try
            {

                bool Payment = false;//چک کردن پرداخت اگر false باشد انجام نشده است
                dt = Form_Payment.SelectAll(IdOrderPayment, Function.GetIntegerValue(Session["UserId"]));

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        Int16 PaymentType = Convert.ToInt16(dt.Rows[0]["TypePayment"].ToString());//روش پرداخت

                        System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "PaymentType:" + PaymentType + Environment.NewLine);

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

                                            throw (new Exception(ConfirmPayment.Status + "  پرداخت از درگاه بانک پارسیان با مشکل مواجه شده است با خطای شماره "));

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

                            if (Convert.ToInt32(dt.Rows[0]["bankId"].ToString()) == 1)
                            {

                                try
                                {

                                    System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "ResCode:" + Request.Params["ResCode"].ToString() + Environment.NewLine);
                                    if (Request.Params["ResCode"].ToString() == "0")
                                    {
                                        BankMelat.PaymentGatewayImplService MellatOnlinePay = new BankMelat.PaymentGatewayImplService();

                                        string verifyResult;
                                        string settleResult;
                                        string[] VerifyArray;
                                        string[] settleArray;

                                        System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "saleOrderId:" + Request.Params["saleOrderId"].ToString() + Environment.NewLine);
                                        System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "saleReferenceId:" + Request.Params["saleReferenceId"].ToString() + Environment.NewLine);

                                        verifyResult = MellatOnlinePay.bpVerifyRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), IdOrderPayment, Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));

                                        System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "verifyResult:" + verifyResult + Environment.NewLine);

                                        VerifyArray = verifyResult.Split(',');

                                        settleResult = MellatOnlinePay.bpSettleRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), IdOrderPayment, Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));

                                        System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "settleResult:" + settleResult + Environment.NewLine);

                                        settleArray = settleResult.Split(',');

                                        if (settleArray == null && settleArray == null)

                                            throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است"));
                                        else if (settleArray != null && settleArray[0] == "0")
                                        {
                                            Payment = true;
                                            Description = "پرداخت از بانک ملت:";
                                            FishId = Request.Params["SaleReferenceId"].ToString();
                                        }
                                        if (settleArray[0] != "0" && VerifyArray[0] == "0")
                                        {
                                            MellatOnlinePay.bpReversalRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), IdOrderPayment, Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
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
                                Description = Description + "شماره تراکنش بانک " + FishId + " کد رهگیری سفارش " + dt.Rows[0]["TrackingCod"].ToString();

                                DtIbsert = Form_Payment.Update(IdOrderPayment, Description, 1, null, null, null, FishId);

                                #region SendSms
                                if (DtIbsert != null)
                                {
                                    if (Convert.ToBoolean(DtIbsert["Valid"]))
                                    {
                                        if (FishId != "")
                                            FireOutPut(true, dt.Rows[0]["TrackingCod"].ToString(), Convert.ToInt32(dt.Rows[0]["FKId"].ToString()), Convert.ToInt32(dt.Rows[0]["FBId"].ToString()));
                                        lblMessage.Text = Description;
                                    }
                                    else
                                        throw (new Exception(DtIbsert["Msg"] + "  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));
                                }
                                else
                                    throw (new Exception("  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));

                                #endregion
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
    }

    private void FireOutPut(bool IsSubmit, string Tracking, int? currentrow, int Id)
    {
        DataTable dt = FormBuilderOutput.SelectAllInfo(Id, Function.GetIntegerValue(currentrow));

        if (dt.Rows.Count > 0)
        {
            if (dt.Rows.Count > 0)
            {
                if (IsSubmit)
                {
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendSms"]))
                    {
                        string Text = ParsText(dt.Rows[0]["SendSmsText"].ToString(), Tracking);
                        string userMob = dt.Rows[0]["userMob"].ToString();
                        SendSMS(Text, userMob);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendEmail"]))
                    {
                        string Subject = dt.Rows[0]["SendEmailSubject"].ToString();
                        string userEmail = dt.Rows[0]["userEmail"].ToString();
                        string Text = ParsText(dt.Rows[0]["SendSmsText"].ToString(), Tracking);
                        SendEmail(Subject, Text, userEmail);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendEmailAdmin"]))
                    {
                        string Subject = dt.Rows[0]["EmailSubjectAmin"].ToString();
                        string userEmail = dt.Rows[0]["EmailsAdmin"].ToString();
                        string Text = ParsText(dt.Rows[0]["EmailTextAmin"].ToString(), Tracking);
                        SendEmail(Subject, Text, userEmail);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendSmsAdmin"]))
                    {
                        string Text = ParsText(dt.Rows[0]["SmsTextAmin"].ToString(), Tracking);
                        string userMob = dt.Rows[0]["MobilesAdmin"].ToString();
                        SendSMS(Text, userMob);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsMsgShow"]))
                    {
                        string Text = ParsText(dt.Rows[0]["MsgShowText"].ToString(), Tracking);
                        if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendUrl"]))
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("alert('{0}');location.href='{1}';", Text.Replace("\r", "\\r").Replace("\n", "\\n"), dt.Rows[0]["Url"].ToString()), true);
                        else
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("alert('{0}')", Text.Replace("\r", "\\r").Replace("\n", "\\n")), true);

                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendUrl"]) && !Function.GetNotNullBooleanValue(dt.Rows[0]["IsMsgShow"]))
                    {
                        string Url = dt.Rows[0]["Url"].ToString();
                        Response.Redirect(Url);
                    }
                }
                else
                {
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrEmail"]))
                    {
                        string Subject = dt.Rows[0]["ErrEmailTitle"].ToString();
                        string userEmail = dt.Rows[0]["ErrEmails"].ToString();
                        string Text = ParsText(dt.Rows[0]["ErrEmailText"].ToString(), Tracking);
                        SendEmail(Subject, Text, userEmail);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrSmsAdmin"]))
                    {
                        string Text = ParsText(dt.Rows[0]["ErrSmsMob"].ToString(), Tracking);
                        string userMob = dt.Rows[0]["ErrSmsMob"].ToString();
                        SendSMS(Text, userMob);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrMsgShow"]))
                    {
                        string Text = ParsText(dt.Rows[0]["ErrMsgShow"].ToString(), Tracking);
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", Text.Replace("\r", "\\r").Replace("\n", "\\n")), true);

                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrUrl"]))
                    {
                        string Url = dt.Rows[0]["ErrUrl"].ToString();
                        Response.Redirect(Url);
                    }
                }
            }
        }
    }

    private void SendSMS(string Text, string userMob)
    {
        try
        {
            DataTable dt = SettingsPost.SelectRow(1);
            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

            if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
            {
                string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                NameValueCollection _NameValueCollection = new NameValueCollection();
                for (int i = 0; i < userMob.Split(',').Length; i++)
                {
                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], userMob.Split(',')[i]);
                    _NameValueCollection.Add(Array[4], getText(Text));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                }
            }

        }
        catch (Exception ex)
        {
        }
    }

    private void SendEmail(string Subject, string Text, string userEmail)
    {
        try
        {

            DataTable dt = SettingsPost.SelectRow(2);
            for (int i = 0; i < userEmail.Split(',').Length; i++)
                SendMail(Subject, userEmail.Split(',')[i], Text, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());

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

    private string ParsText(string Text, string Tracking = "")
    {
        Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
        string ThisSiteUrl = "http://" + url.Authority;
        string SiteName = "";
        DataTable dtsetting = SiteSetting.SelectRow();
        Text = Text.Replace("{2}", Tracking);
        if (dtsetting.Rows.Count > 0)
        {
            SiteName = dtsetting.Rows[0]["SiteName"].ToString();
            Text = Text.Replace("{0}", ThisSiteUrl).Replace("{1}", SiteName);
        }
        return Text;
    }


    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
}