using ir.shaparak.pna;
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

public partial class Ticket2 : System.Web.UI.Page
{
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
                            UserId = Convert.ToInt32(Request["ui"]);
                            Session["UserId"] = UserId;
                        }
                    }
                    else
                        UserId = Convert.ToInt32(Session["UserId"]);
                    ///new
                    dt = Portal.ConcertTicket.SelectRow(IdOrderPayment);
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            int Price = Convert.ToInt32(dt.Rows[0]["Price"].ToString());
                            int PriceRial = 0;
                            int PriceToman = 0;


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
                                                    ir.shaparak.pec.ClientReversalRequestData Reversal = new ir.shaparak.pec.ClientReversalRequestData();
                                                    Reversal.Token = Convert.ToInt64(Request.Form["Token"]);
                                                    Reversal.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                                                    ir.shaparak.pec.ReversalService rs = new ir.shaparak.pec.ReversalService();
                                                    ir.shaparak.pec.ClientReversalResponseData confirmReversal = rs.ReversalRequest(Reversal);
                                                    try
                                                    {
                                                        if (confirmReversal.Status == 0)//برگشت وجه موفقیت آمیز
                                                        {
                                                            delete = true;
                                                            Portal.ConcertTicket.Update(IdOrderPayment, 4, "برگشت وجه", FishId, bankparam, delete);
                                                        }
                                                        else
                                                        {
                                                            delete = true;
                                                            throw (new Exception(confirmReversal.Status + "  مشکل در برگشت وجه "));
                                                        }


                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        delete = true;
                                                        throw (new Exception(confirmReversal.Status + "  مشکل در تابع برگشت وجه  "));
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
                                                Description = "پرداخت از درگاه  ";
                                                FishId = transid;
                                            }
                                            else if (result == "0")
                                            {

                                                delete = true;
                                                throw (new Exception("  پرداخت از درگاه  انجام نشد "));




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


                                    #region Final Step Buy
                                    //Payment = true; /////////////////////////////////////////////////
                                    if (Payment == true)
                                    {

                                        Description = Description + " " + "شماره تراکنش بانک :" + FishId + "</br>" + " شماره فاکتور : " + dt.Rows[0]["TicketId"].ToString();

                                        lblMessage.Text = Description;

                                        DataSet dsresult = Portal.ConcertTicket.Update(IdOrderPayment, 1, Description, FishId, bankparam);
                                        if (dsresult != null && dsresult.Tables.Count > 0)
                                        {
                                            DataTable dtresult = dsresult.Tables[0];
                                            if (dtresult.Rows.Count > 0)
                                            {

                                                //  btnDownload.NavigateUrl = "~/ShowTicket.ashx?i=" + dtresult.Rows[0]["TicketId"].ToString() + "&g=" + dtresult.Rows[0]["TrackingCode"].ToString();
                                                int? AdminId = null;
                                                if (Session["Admin"] != null)
                                                    AdminId = Int32.Parse(Session["Admin"].ToString());
                                                RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                RpPrint.DataBind();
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
                                        else //سیستم نتواسته بلیت خریداری شده را برای کاربر برگردانه پس باید برگشت وجه را صدا زد
                                        {
                                            ir.shaparak.pec.ClientReversalRequestData Reversal = new ir.shaparak.pec.ClientReversalRequestData();
                                            Reversal.Token = Convert.ToInt64(Request.Form["Token"]);
                                            Reversal.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                                            ir.shaparak.pec.ReversalService rs = new ir.shaparak.pec.ReversalService();
                                            ir.shaparak.pec.ClientReversalResponseData confirmReversal = rs.ReversalRequest(Reversal);
                                            try
                                            {
                                                if (confirmReversal.Status == 0)//برگشت وجه موفقیت آمیز
                                                {
                                                    delete = true;
                                                    Portal.ConcertTicket.Update(IdOrderPayment, 4, "برگشت وجه", FishId, bankparam, delete);
                                                }

                                            }
                                            catch (Exception ex)
                                            {
                                                delete = true;
                                                throw (new Exception(confirmReversal.Status + "  عدم توانایی برگشت وجه با خطای شماره "));
                                            }

                                        }



                                    }

                                    #endregion Final Step Buy

                                }
                                #endregion OnlinePayment

                                if (PaymentType == 2 || PaymentType == 3 || PaymentType == 4 || PaymentType == 5)//پرداخت  اعتباری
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
                                                        lblMessageByFish.Text += @" <div style='padding:12px; line-height:34px;'><h4 style='color: green;'>" + " هنر دوست گرامی : " + dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString() + "</h4>";
                                                        lblMessageByFish.Text += "رزرو موقت شما با موفقیت انجام شد ." + "<br/>";
                                                        lblMessageByFish.Text += "صندلی های زروی شما پس از تایید مدیریت ، به صورت نهایی برای شما ثبت خواهند شد.";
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

                                                RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintSetting", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                RpPrint.DataBind();
                                                if (Int16.Parse(dt.Rows[0]["HowToDisplay"].ToString()) != 5)
                                                    PlcMessage.Visible = true;
                                                plcMessageFish.Visible = false;
                                                if (!bool.Parse(dtresult.Rows[0]["ReceiveCustomerInfoSeparately"].ToString()))
                                                    SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString());
                                                else
                                                {
                                                    DataTable dtCustomerInfo = dsresult.Tables[1];
                                                    for (int i = 0; i < dtCustomerInfo.Rows.Count; i++)
                                                    {
                                                        SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtCustomerInfo.Rows[i]["Mobile"].ToString(), dtresult.Rows[0]["Price"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtCustomerInfo.Rows[i]["Name"].ToString() + " " + dtCustomerInfo.Rows[i]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["ChairList"].ToString());
                                                    }
                                                }
                                                if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                                    SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString(), dtresult.Rows[0]["Price"].ToString(), dtresult.Rows[0]["EventName"].ToString(), perDate.getPersianDate(Convert.ToDateTime(dtresult.Rows[0]["EventDayDate"].ToString())), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString());
                                            }



                                        }
                                    }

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
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Factor).Replace("{3}", TrackingCode).Replace("{4}", Price).Replace("{5}", NameConcert).Replace("{6}", DateEvent).Replace("{7}", Count).Replace("{8}", Name).Replace("{9}", IdentificationCode).Replace("{10}", ChairSelected);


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