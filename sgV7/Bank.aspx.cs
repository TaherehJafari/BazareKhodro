using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls; 
using System.Xml;

public partial class Bank : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserId"] == null)
        //    Response.Redirect("Login.aspx");
        if (!IsPostBack)
        {
            int IdOrderPayment = Convert.ToInt32(Request.QueryString["Id"]);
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
            int Price = 0;
            int UserId = 0;
            try
            {
                bool Payment = false;//چک کردن پرداخت اگر false باشد انجام نشده است

                if (Session["UserId"] == null || Session["UserId"].ToString() == string.Empty)
                {
                    UserId = Convert.ToInt32(Request["ui"]);
                    Session["UserId"] = UserId;
                }
                else
                    UserId = Convert.ToInt32(Session["UserId"]);

                dt = Portal.OrderPayment.SelectRow(IdOrderPayment, UserId);
                if (dt != null )
                {
                    if (dt.Rows.Count > 0)
                    {
                        
                        Price = Convert.ToInt32(dt.Rows[0]["Price"].ToString());
                        Int16 PaymentType = Convert.ToInt16(dt.Rows[0]["TypePayment"].ToString());//روش پرداخت
                        if (PaymentType == 2 || PaymentType == 3 || PaymentType == 5)//اگر روش پرداخت یکی ا روش های کارت به کارت یا ثبت فیش یا ثبت چک باشد
                        {
                            lblMessage.Text = "  ثبت شما با مو فقیت انجام شد لطفا منتظر تائید پرداخت خود از سمت مدیریت باشید کد پیگیری سفارش" + dt.Rows[0]["TrackingCode"].ToString();
                            SendSmsToAdmin(dt.Rows[0]["TrackingCode"].ToString(), "", Price);
                            SendSms(dt.Rows[0]["TrackingCode"].ToString(), "", Price);
                        }
                        if (PaymentType == 6)//اگر روش پرداخت یکی ا روش های کارت به کارت یا ثبت فیش یا ثبت چک باشد
                        {
                            lblMessage.Text = "  ثبت شما با مو فقیت انجام شد لطفا منتظر تماس از سمت مدیریت باشید کد پیگری سفارش" + dt.Rows[0]["TrackingCode"].ToString();
                            SendSmsToAdmin(dt.Rows[0]["TrackingCode"].ToString(), "", Price);
                            SendSms(dt.Rows[0]["TrackingCode"].ToString(), "", Price);
                        }
                        if (PaymentType == 4)//پرداخت زمان تحویل کالا
                        {
                            lblMessage.Text = "  ثبت شما با موفقیت انجام شد  کد پیگری سفارش" + dt.Rows[0]["TrackingCode"].ToString();
                            SendSmsToAdmin(dt.Rows[0]["TrackingCode"].ToString(), "", Price);
                            SendSms(dt.Rows[0]["TrackingCode"].ToString(), "", Price);
                        }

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
                                        
                                       // Response.Write(Request.Form["Token"]);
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
                                        else if (settleArray != null && settleArray[0] == "0")
                                        {
                                            Payment = true;
                                            Description = "پرداخت از بانک ملت:";
                                            FishId = Request.Params["SaleReferenceId"].ToString();
                                        }
                                        if (settleArray[0] != "0" && VerifyArray[0] == "0")
                                        {
                                            MellatOnlinePay.bpReversalRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["PinCode"].ToString(), dt.Rows[0]["Password"].ToString(), Int64.Parse(Request.QueryString["Id"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
                                            throw (new Exception(settleArray[0].ToString() + "  پرداخت از درگاه بانک ملت با مشکل مواجه شده است با خطای شماره "));
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(Request.Params["ResCode"].ToString()) > 0)
                                        {
                                            if (Convert.ToInt32(Request.Params["ResCode"].ToString()) == 17)
                                                throw (new Exception("كاربر از انجام تراكنش منصرف شده است"));
                                            else
                                                throw (new Exception("پرداخت از طریق بانک ملت با مشکل مواجه شده است" + Request.Params["ResCode"].ToString()));
                                        }
                                    }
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

                                            int PriceRial = 0;
                                            int PriceToman = 0;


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

                                            System.Net.ServicePointManager.Expect100Continue = false;
                                            Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                                            long RefID = 0;

                                            //    System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "ok:" + Environment.NewLine);
                                            int Status = zp.PaymentVerification(dt.Rows[0]["PinCode"].ToString(), Request.QueryString["Authority"].ToString(),
                                                PriceToman, out RefID);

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
                                Description = Description + "شماره تراکنش بانک " + FishId + " کد رهگیری سفارش " + dt.Rows[0]["TrackingCode"].ToString();
                                DtIbsert = Portal.OrderPayment.Update(IdOrderPayment, 1, Description, FishId);
                                //Response.Write("step1");
                                #region SendSms
                                if (DtIbsert != null)
                                {
                                    //Response.Write("step2");
                                    if (Convert.ToBoolean(DtIbsert["Valid"]))
                                    {
                                        Description = DtIbsert["Msg"].ToString();
                                        lblMessage.Text = Description;

                                        //SendSmsToAdmin(FishId,DtIbsert["Code"].ToString(),Price);
                                        //SendSms(FishId,DtIbsert["Code"].ToString(),Price);

                                        SendSmsToAdmin(FishId, "", Price);
                                        SendSms(FishId, "", Price);
                                    }
                                    else
                                        throw (new Exception(DtIbsert["Msg"] + "  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));


                                }
                                else
                                    throw (new Exception("  ثبت اطلاعات پرداخت با مشکل مواجه شده است  "));

                                #endregion SendSms

                                DataTable dtDownload = Portal.FileUpload.SelectDownload(Convert.ToInt32(dt.Rows[0]["ProductOrderId"].ToString()), UserId);

                                if (dtDownload.Rows.Count > 0)
                                {
                                    PlcDownload.Visible = true;
                                    rpDownload.DataSource = dtDownload;
                                    rpDownload.DataBind();
                                }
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

    private void Download_File(string FilePath)
    {
        Response.ContentType = ContentType;
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(FilePath));
        Response.WriteFile(FilePath);
        Response.End();
    }


    protected void rpDownload_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Download")
        {
            Download_File(Server.MapPath(@"~\Upload\FileUpload\Product\\" + e.CommandArgument.ToString()));
        }
    }

    private void SendSmsToAdmin(string TrackingCode, string DiscountCode,int Price)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(20,false);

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
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{5}", DiscountCode).Replace("{4}", TrackingCode).Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{6}", Price.ToString());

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
                        DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false,dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                        if (Dr_Save != null)
                        {
                            if (Convert.ToBoolean(Dr_Save[0]))
                            {
                                int sendId = Convert.ToInt32(Dr_Save[2]);
                                StringBuilder _Sb = new StringBuilder();
                                _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                                Send.InsertUser(_Sb.ToString(), sendId,5);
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

    private void SendSms(string TrackingCode,string DiscountCode,int Price)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(17,false);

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
                DataTable dtShopUser = ShopUser.SelectRow(Convert.ToInt32(Session["UserId"]));
                string mobile = dtShopUser.Rows[0]["Mobile"].ToString();

                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{6}", Price.ToString()).Replace("{5}", DiscountCode).Replace("{4}", TrackingCode).Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtShopUser.Rows[0]["Password"].ToString()).Replace("{2}", dtShopUser.Rows[0]["Email"].ToString());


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
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId,5);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
}