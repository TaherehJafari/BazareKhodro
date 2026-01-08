using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class BankOnline : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    { 

        if (!IsPostBack)
        {
            DataTable dt = null;
            string Description = ""; //توضیحات ثبت جهت  خرید 

            string FishId = "";

            bool Payment = false;//چک کردن پرداخت اگر false باشد انجام نشده است
            if (Request.QueryString.Count == 0)
            {
                lblMessage.Text = "پارامتر های ارسالی صحیح نمی باشد";
            }
            int IdOrderPayment = Convert.ToInt32(Request.QueryString["Id"]);
            try
            {
                dt = Portal.OnlinePayments.SelectRow(IdOrderPayment);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        Int16 PaymentType = Convert.ToInt16(dt.Rows[0]["PaymentType"].ToString());//روش پرداخت
                        if (PaymentType == 2 || PaymentType == 3 || PaymentType == 5)//اگر روش پرداخت یکی ا روش های کارت به کارت یا ثبت فیش یا ثبت چک باشد
                        {
                            lblMessage.Text = "  ثبت شما با مو فقیت انجام شد لطفا منتظر تائید پرداخت خود از سمت مدیریت باشید کد پیگری سفارش" + dt.Rows[0]["TrackingCode"].ToString();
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


                                Description = Description + "شماره تراکنش بانک " + FishId + " کد رهگیری سفارش " + dt.Rows[0]["TrackingCode"].ToString();


                                DtIbsert = Portal.OnlinePayments.Update(IdOrderPayment, 1, Description, FishId);

                                #region SendSms
                                if (DtIbsert != null)
                                {
                                    if (Convert.ToBoolean(DtIbsert["Valid"]))
                                    {


                                        if (FishId != "")

                                            lblMessage.Text = Description;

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

                Portal.OnlinePayments.Update(IdOrderPayment, 3, MessageError);//عدم تائید

                lblMessage.Text = MessageError;
            }
        }
    }

    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    string verifyResult;
    //    string settleResult;
    //    string reversalResult;
    //    string[] VerifyArray;
    //    string[] settleArray;
    //    string alertBank = "";

    //    MellatOnlinePay = new bankmelat.PaymentGatewayImplService();
    //    ParsianOnlinePay = new com.pec24.www.EShopService();
    //    #region Mellat

    //    DataTable dt = Portal.Payment.SelectOne(Convert.ToInt32(Request.Params["BankName"].ToString()));

    //    //dt = Project.SelectBank(Convert.ToInt32(Session["adminCode"]), Request.Params["BankName"]);

    //    if (dt.Rows.Count > 0)
    //    {
    //        if (Convert.ToInt32(Request.Params["BankName"].ToString()) == 1)
    //        {



    //            if (Request.Params["ResCode"].ToString() != "0")
    //            {
    //                return;
    //            }
    //            else
    //            {
    //                verifyResult = MellatOnlinePay.bpVerifyRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["User"].ToString(), dt.Rows[0]["Pass"].ToString(), Int64.Parse(Request.QueryString["OrderId"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
    //                VerifyArray = verifyResult.Split(',');

    //                settleResult = MellatOnlinePay.bpSettleRequest(Convert.ToInt64(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["User"].ToString(), dt.Rows[0]["Pass"].ToString(), Int64.Parse(Request.QueryString["OrderId"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
    //                settleArray = settleResult.Split(',');

    //                if (settleArray != null && settleArray[0] == "0")
    //                {
    //                    if (Request.QueryString["OrderId"] != null)
    //                    {
    //                        Portal.OrderPayment.UpdateStatuse(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                    }
    //                    if (Request.QueryString["TypeOnline"] != null)
    //                    {
    //                        Portal.OnlinePayments.UpdateStatuse(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                    }
    //                    lbltext.Text = "  پرداخت با موفقیت انجام  شد با شماره پیگیری ";
    //                    //lblMessage.Text = Request.QueryString["orderid"].ToString();
    //                  if (Request.QueryString["OrderId"] != null)
    //                    {
    //                       // lblMessage.Text = Portal.ProductOrder.SelectTrackCode(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                        lblMessage.Text =  Request.Params["SaleReferenceId"].ToString();
    //                    }
    //                    if (Request.QueryString["OrderId"] != null)
    //                    {
    //                       // lblMessage.Text = Portal.ProductOrder.SelectTrackCode(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                    }
    //                    alertBank = " با موفقیت انجام  شد";
    //                }
    //                if (settleArray[0] != "0" && VerifyArray[0] == "0")
    //                {
    //                    reversalResult = MellatOnlinePay.bpReversalRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()), dt.Rows[0]["Terminal"].ToString(), dt.Rows[0]["Terminal"].ToString(), Int64.Parse(Request.QueryString["OrderId"].ToString()), Int64.Parse(Request.Params["saleOrderId"].ToString()), Int64.Parse(Request.Params["saleReferenceId"].ToString()));
    //                    lbltext.Text = "پرداخت از درگاه بانک ملت با مشکل مواجه شد";
    //                    lblMessage.Text = settleArray[0].ToString();
    //                    alertBank = "با خطا شماره" + settleArray[0].ToString() + "مواجه شد.";
    //                }
    //                else
    //                {
    //                    //if (Request.QueryString["OrderId"].ToString() == "0")
    //                    //{
    //                    //    lblMessage.Text = VerifyArray[0].ToString();
    //                    //}
    //                }
    //                if (Request.QueryString["TypeOnline"] == null)
    //                {
    //                    Portal.OrderPayment.UpdateDescription(Convert.ToInt32(Request.QueryString["OrderId"].ToString()), alertBank);
    //                }
    //                else
    //                {
    //                    Portal.OnlinePayments.UpdateDescription(Convert.ToInt32(Request.QueryString["OrderId"].ToString()), alertBank);
    //                }
    //            }
    //        }
    //    #endregion

    //        #region Parsian
    //        if (Convert.ToInt32(Request.Params["BankName"]) == 2)
    //        {

    //            string authorityStr = Request.Params["au"];
    //            string response = Request.Params["rs"];


    //            //long authority = Convert.ToInt64(Request.QueryString["au"].ToString());
    //            //byte status = Convert.ToByte(Request.QueryString["rs"].ToString());
    //            if (response == "0" && authorityStr != null)
    //            {
    //                long authority = long.Parse(authorityStr);

    //                byte status = 0;


    //                ParsianOnlinePay.PinPaymentEnquiry(dt.Rows[0]["Terminal"].ToString(), authority, ref status);

    //                if (status != 0)
    //                {
    //                    lbltext.Text = "پرداخت از درگاه بانک پارسیان با مشکل مواجه شد";
    //                    lblMessage.Text = status.ToString();
    //                    alertBank = "با خطا شماره" + status + "مواجه شد.";
    //                }
    //                else
    //                {
    //                    //if (Request.QueryString["OrderId"] != null)
    //                    //{
    //                    //    Portal.OrderPayment.UpdateStatuse(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                    //}
    //                    if (Request.QueryString["OrderId"] != null)
    //                    {
    //                        Portal.OnlinePayments.UpdateStatuse(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                    }
    //                    //ShopPaymentOrder.Update(Convert.ToInt32(Request.QueryString["OrderId"].ToString()), 0);
    //                    lbltext.Text = "  پرداخت با موفقیت انجام  شد با شماره پیگیری ";
    //                    // lblMessage.Text = Request.QueryString["OrderId"].ToString();
    //                    if (Request.QueryString["OrderId"] != null)
    //                    {
    //                    //    lblMessage.Text = Portal.ProductOrder.SelectTrackCode(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                   // lblMessage.Text =Request.QueryString["OrderId"].ToString()+"_"+status;
    //                        //lblMessage.Text = Request.Params["SaleReferenceId"].ToString();
    //                       // lblMessage.Text = Request.Params["InvoiceNumber"].ToString();
    //                        lblMessage.Text = Portal.OnlinePayments.SelectTrackCode(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                   }
    //                    alertBank = " با موفقیت انجام  شد";
    //                }
    //                if (Request.QueryString["TypeOnline"] == null)
    //                {
    //                    Portal.OrderPayment.UpdateDescription(Convert.ToInt32(Request.QueryString["OrderId"].ToString()), alertBank);
    //                }
    //                else
    //                {
    //                    Portal.OnlinePayments.UpdateDescription(Convert.ToInt32(Request.QueryString["OrderId"].ToString()), alertBank);
    //                }
    //            }

    //        }
    //        #endregion

    //        #region Tejarat
    //        if (Convert.ToInt32(Request.Params["BankName"]) == 4)
    //        {
    //            long amunt;
    //            int OrderId = System.Convert.ToInt32(Request.Form["resultCode"]);
    //            TejaratPayOnline = new bankTejarat.MerchantService();
    //            //System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "rCode1: " + OrderId + System.Environment.NewLine);
    //            //lblAmount.Text = OrderId.ToString();
    //            //lblDosNo.Text = refrenceId;
    //            if (OrderId != 100)
    //            {
    //                // System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "rCode: " + OrderId + System.Environment.NewLine);
    //                lbltext.Text = "پرداخت از درگاه بانک تجارت با مشکل مواجه شد";
    //                lblMessage.Text = OrderId.ToString();
    //                alertBank = "با خطا شماره" + OrderId + "مواجه شد.";
    //            }
    //            else
    //            {
    //                string refrenceId = Request.Form["referenceId"].ToString();
    //                //System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "referenceId: " + refrenceId + System.Environment.NewLine);

    //                bankTejarat.verifyRequest k = new bankTejarat.verifyRequest();
    //                //k.merchantId = "920624";
    //                k.referenceNumber = refrenceId;
    //                amunt = TejaratPayOnline.verify(k);
    //                //lblInatallmentQty.Text = amunt.ToString();
    //                //System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "ret Val:" + amunt + System.Environment.NewLine);

    //                if (amunt < 0)
    //                {
    //                    lbltext.Text = "پرداخت از درگاه بانک تجارت با مشکل مواجه شد";
    //                    lblMessage.Text = amunt.ToString();
    //                }
    //                else
    //                {
    //                    if (Request.QueryString["OrderId"] != null)
    //                    {
    //                        Portal.OrderPayment.UpdateStatuse(Convert.ToInt32(Request.QueryString["OrderId"].ToString()));
    //                    }
    //                    lbltext.Text = "  پرداخت با موفقیت انجام  شد با شماره پیگیری ";
    //                    lblMessage.Text = refrenceId.ToString();
    //                    alertBank = " با موفقیت انجام  شد";
    //                }
    //                if (Request.QueryString["OrderId"] != null)
    //                {
    //                    Portal.OrderPayment.UpdateDescription(Convert.ToInt32(Request.QueryString["OrderId"].ToString()), alertBank);
    //                }
    //            }
    //        }
    //        #endregion

    //    }
    //}
}