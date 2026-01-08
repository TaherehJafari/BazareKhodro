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

public partial class HallReserveReceipt : System.Web.UI.Page
{




    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {



                bool delete = false;
                int IdOrderPayment = Convert.ToInt32(Request.QueryString["Id"].ToString());
                DataTable dt = null;
                string Description = ""; //توضیحات ثبت جهت  خرید 

                string FishId = "";
                string bankparam = "";
                try
                {

                    bool Payment = false;//چک کردن پرداخت اگر false باشد انجام نشده است

                    dt = Portal.ConcertTicket.SelectRow(IdOrderPayment);
                    if (dt != null || dt.Rows.Count > 0)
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
                                btnAdmin.PostBackUrl = "~/Admin/Concert/HallManage.aspx";
                                if (dt.Rows[0]["HallType"].ToString() == "3")
                                    btnBack.PostBackUrl = "~/ReserveConferenceHall/" + dt.Rows[0]["HallId"].ToString() + "?Admin=1";

                                else if (dt.Rows[0]["HallType"].ToString() == "5")
                                    btnBack.PostBackUrl = "~/ReservePlace/" + dt.Rows[0]["HallId"].ToString() + "?Admin=1";

                                else if (dt.Rows[0]["HallType"].ToString() == "6")
                                    btnBack.PostBackUrl = "~/ReserveGarden/" + dt.Rows[0]["HallId"].ToString() + "?Admin=1";

                                else if (dt.Rows[0]["HallType"].ToString() == "7")
                                    btnBack.PostBackUrl = "~/ReserveMead/" + dt.Rows[0]["HallId"].ToString() + "?Admin=1";

                                else if (dt.Rows[0]["HallType"].ToString() == "8")
                                    btnBack.PostBackUrl = "~/ReserveCreativeHouse/" + dt.Rows[0]["HallId"].ToString() + "?Admin=1";

                                else
                                    btnBack.PostBackUrl = "~/HallReserve/" + dt.Rows[0]["HallId"].ToString() + "?Admin=1";
                            }
                            else
                            {
                                btnAdmin.Visible = false;
                                btnBack.Visible = false;
                            }


                            if (Convert.ToInt16(dt.Rows[0]["PayStatus"].ToString()) == 2 || (Convert.ToInt16(dt.Rows[0]["PayStatus"].ToString()) == 1 && dt.Rows[0]["TypePayment"].ToString()=="6"))
                            {


                                Int16 PaymentType = Convert.ToInt16(dt.Rows[0]["TypePayment"].ToString());//روش پرداخت
                                //SendSms("", FishId, "09139595872", "", "", "", "", "", "1", "", "", "", "","", Int32.Parse(dt.Rows[0]["InstallPaymentPercent"].ToString()) > 0 ? true : false);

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


                                    #region Final Step Buy

                                    if (Payment == true)
                                    {





                                        Description = Description + " " + "شماره تراکنش بانک :" + FishId + "</br>" + " شماره فاکتور : " + dt.Rows[0]["TicketId"].ToString();

                                        lblMessage.Text = Description;
                                        if (Int32.Parse(dt.Rows[0]["InstallPaymentPercent"].ToString()) > 0)//پرداخت اقساطی داشته
                                            lblInstallmentPayment.Visible = true;
                                        else
                                            lblInstallmentPayment.Visible = false;
                                        divSuccess.Visible = true;
                                        DataTable dtresult = Portal.Hall.UpdateOrderPayment(IdOrderPayment, 1, Description, FishId, bankparam);
                                        if (dtresult.Rows.Count > 0)
                                        {


                                            int? AdminId = null;
                                            if (Session["Admin"] != null)
                                                AdminId = Int32.Parse(Session["Admin"].ToString());
                                            if (Int16.Parse(dtresult.Rows[0]["ConfirmInstallPaymentStatus"].ToString()) == 1)//پرداخت به صورت اقساطی از سمت مدیریت تایید شده و یا اصلا پرداخت اقساطی ندارد
                                            {
                                                if (dtresult.Rows[0]["HallType"].ToString() == "4")//مراکز مشاوره
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintCounselingCenter", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                else if (dtresult.Rows[0]["HallType"].ToString() == "3" && PaymentType != 5)//سالن های اجتماعات
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintConferenceHall", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                else if (dtresult.Rows[0]["HallType"].ToString() == "5")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForPlace", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                else if (dtresult.Rows[0]["HallType"].ToString() == "6")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForGarden", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                else if (dtresult.Rows[0]["HallType"].ToString() == "7")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForMead", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                
                                                else if (dtresult.Rows[0]["HallType"].ToString() == "8")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForCreativeHouse", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);


                                                else //سالن های ورزشی
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                RpPrint.DataBind();

                                            }
                                            if (dtresult.Rows[0]["Mobile"].ToString().Length > 0)
                                                SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["HallName"].ToString(), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["HallType"].ToString(), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["StartReserveDate"].ToString())), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["EndReserveDate"].ToString())), dtresult.Rows[0]["SansTime"].ToString(), dtresult.Rows[0]["SansDay"].ToString(), dtresult.Rows[0]["ManagerMobile"].ToString(), Int32.Parse(dt.Rows[0]["InstallPaymentPercent"].ToString()) > 0 ? true : false, PaymentType);

                                            PlcMessage.Visible = true;
                                            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                                            perDate.separatorChar = '/';
                                            perDate.displyFormat = "dn;dd;MM;YY";

                                            //if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                            //    SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString());
                                        }




                                    }

                                    #endregion Final Step Buy
                                }
                                #endregion OnlinePayment

                                else if (PaymentType == 2 || PaymentType == 3 || PaymentType == 5)//پرداخت  اعتباری
                                {
                                    Int16 PayStatus = 1;
                                    if (PaymentType == 2)
                                        Description = "پرداخت اعتباری :" + "</br>" + " شماره فاکتور : " + dt.Rows[0]["TicketId"].ToString();
                                    else if (PaymentType == 3)
                                        Description = "پرداخت با کد تخفیف :" + "</br>" + " شماره فاکتور : " + dt.Rows[0]["TicketId"].ToString();
                                    else if (PaymentType == 5)
                                    {
                                        Description = "پرداخت به صورت ثبت سفارش :" + "</br>" + " شماره فاکتور : " + dt.Rows[0]["TicketId"].ToString();
                                        PayStatus = 2;

                                    }


                                    lblMessage.Text = Description;
                                    
                                    if (PaymentType == 2 || PaymentType == 3)
                                        divSuccess.Visible = true;
                                    else
                                        divPaymentByOrder.Visible = true;
                                    DataTable dtresult = Portal.ConcertTicket.UpdateForHall(IdOrderPayment, PayStatus, Description, "", "");
                                    if (dtresult.Rows.Count > 0)
                                    {


                                        int? AdminId = null;
                                        if (Session["Admin"] != null)
                                            AdminId = Int32.Parse(Session["Admin"].ToString());

                                        if (dtresult.Rows[0]["HallType"].ToString() == "4")//مراکز مشاوره
                                            RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintCounselingCenter", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                        else if (dtresult.Rows[0]["HallType"].ToString() == "1")//سالن های ورزشی
                                            RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                        else if (dtresult.Rows[0]["HallType"].ToString() == "3" && PaymentType != 5)//سالن های اجتماعات
                                            RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintConferenceHall", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                        else if (dtresult.Rows[0]["HallType"].ToString() == "5")
                                            RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForPlace", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                        else if (dtresult.Rows[0]["HallType"].ToString() == "6")
                                            RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForGarden", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                        else if (dtresult.Rows[0]["HallType"].ToString() == "7")
                                            RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForMead", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                        else if (dtresult.Rows[0]["HallType"].ToString() == "8")
                                            RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForCreativeHouse", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);


                                        RpPrint.DataBind();
                                        //DataTable dt00= Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                        //RpPrint.DataSource = dt00;
                                        //RpPrint.DataBind();
                                        PlcMessage.Visible = true;
                                        farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                                        perDate.separatorChar = '/';
                                        perDate.displyFormat = "dn;dd;MM;YY";
                                        SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["HallName"].ToString(), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["HallType"].ToString(), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["StartReserveDate"].ToString())), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["EndReserveDate"].ToString())), dtresult.Rows[0]["SansTime"].ToString(), dtresult.Rows[0]["SansDay"].ToString(), dtresult.Rows[0]["ManagerMobile"].ToString(), false, PaymentType);
                                        if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                            SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString());
                                    }



                                }

                                else if (PaymentType == 6)//pay by Pos
                                {
                                    FishId = IdOrderPayment.ToString();
                                    DataTable dtResult = Hall.GetOrderPaymentByPosResult(new object[]{ "OrderPaymentId", IdOrderPayment.ToString() });

                                    if (!bool.Parse(dtResult.Rows[0]["IsPay"].ToString()) )//پرداخت با کارن خوان انجام نشد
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
                                        DataTable dtresult = Portal.ConcertTicket.UpdateForHall(IdOrderPayment, 3, Description, FishId, "", delete);
                                    }
                                    else
                                    {
                                        Description = "پرداخت از طریق دستگاه کارت خوان :" + "</br>" + " شماره فاکتور : " + dt.Rows[0]["TicketId"].ToString();
                                        lblMessage.ForeColor = System.Drawing.Color.LawnGreen;
                                        Payment = true;
                                        delete = false;
                                        bankparam = IdOrderPayment.ToString() + "," + dtResult.Rows[0]["RRN"];
                                        lblMessage.Text = Description;
                                        divSuccess.Visible = true;
                                        DataTable dtresult = Portal.Hall.OrderPaymentByPos_GetInfo(IdOrderPayment);
                                        if (dtresult.Rows.Count > 0)
                                        {


                                            int? AdminId = null;
                                            if (Session["Admin"] != null)
                                                AdminId = Int32.Parse(Session["Admin"].ToString());
                                            if (Int16.Parse(dtresult.Rows[0]["ConfirmInstallPaymentStatus"].ToString()) == 1)//پرداخت به صورت اقساطی از سمت مدیریت تایید شده و یا اصلا پرداخت اقساطی ندارد
                                            {
                                                if (dtresult.Rows[0]["HallType"].ToString() == "4")//مراکز مشاوره
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintCounselingCenter", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                else if (dtresult.Rows[0]["HallType"].ToString() == "3" && PaymentType != 5)//سالن های اجتماعات
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintConferenceHall", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                else if (dtresult.Rows[0]["HallType"].ToString() == "5")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForPlace", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                else if (dtresult.Rows[0]["HallType"].ToString() == "6")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForGarden", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                else if (dtresult.Rows[0]["HallType"].ToString() == "7")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForMead", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);
                                                
                                                else if (dtresult.Rows[0]["HallType"].ToString() == "8")
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintForCreativeHouse", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);


                                                else //سالن های ورزشی
                                                    RpPrint.DataSource = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", AdminId, Int32.Parse(dtresult.Rows[0]["TicketId"].ToString()), dtresult.Rows[0]["TrackingCode"].ToString(), true);

                                                RpPrint.DataBind();

                                            }
                                            if (dtresult.Rows[0]["Mobile"].ToString().Length > 0)
                                                SendSms(dtresult.Rows[0]["TicketId"].ToString(), FishId, dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["HallName"].ToString(), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["HallType"].ToString(), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["StartReserveDate"].ToString())), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["EndReserveDate"].ToString())), dtresult.Rows[0]["SansTime"].ToString(), dtresult.Rows[0]["SansDay"].ToString(), dtresult.Rows[0]["ManagerMobile"].ToString(), Int32.Parse(dt.Rows[0]["InstallPaymentPercent"].ToString()) > 0 ? true : false, PaymentType);

                                            PlcMessage.Visible = true;
                                            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                                            perDate.separatorChar = '/';
                                            perDate.displyFormat = "dn;dd;MM;YY";

                                            //if (dtresult.Rows[0]["Email"].ToString().Length > 0)
                                            //    SendEmail(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["Email"].ToString());
                                        }

                                        ////////////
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


                    if (FishId != "")
                        MessageError = MessageError + "شماره تراکنش بانک " + FishId;
                    DataTable dtresult = Portal.ConcertTicket.UpdateForHall(IdOrderPayment, 3, MessageError, FishId, bankparam);
                    //Portal.ConcertTicket.Update(IdOrderPayment, 3, MessageError, FishId, bankparam, delete);
                    // Portal.OrderPayment.Update(IdOrderPayment, 3, MessageError);//عدم تائید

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

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            RadioButtonList rd = (RadioButtonList)e.Item.FindControl("rdSetting");
            DataTable dt = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", DataBinder.Eval(e.Item.DataItem, "value1"), "Active", true });
            rd.DataSource = dt;
            rd.DataTextField = "Name";
            rd.DataValueField = "Value";
            rd.DataBind();
        }
    }


    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    private void SendSms(string Factor, string TrackingCode, string Mobile, string Price, string HallName, string Count, string Name, string IdentificationCode, string HallType, string StartReserve, string EndReserve, string SansTime, string SansDay, string ManagerMobile, bool HasInstallmentPayment = false, int PaymentType = 1)
    {
        try
        {

            DataTable dtDescription = null;
            if (HallType == "4") //مشاوره
                dtDescription = SmsInfo.SelectRowClient(50, false);
            else if (HallType == "1")
                dtDescription = SmsInfo.SelectRowClient(54, false);
            else if (HallType == "3")
            {
                if (PaymentType == 5)
                    dtDescription = SmsInfo.SelectRowClient(61, false);
                else
                    dtDescription = SmsInfo.SelectRowClient(62, false);
            }
            else if (HallType == "5")//مکان های تفریحی
            {
                dtDescription = SmsInfo.SelectRowClient(63, false);
            }
            else if (HallType == "6")//باغ های بانوان
            {
                dtDescription = SmsInfo.SelectRowClient(64, false);
            }
            else if (HallType == "7")//میعاد شبانه
            {
                dtDescription = SmsInfo.SelectRowClient(65, false);
            }
            else if (HallType == "8")//خانه خلاقیت
            {
                dtDescription = SmsInfo.SelectRowClient(67, false);
            }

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
                if (HallType != "5" && HallType != "6" && HallType != "8")
                    desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Name).Replace("{3}", HallName).Replace("{4}", SansDay).Replace("{5}", SansTime).Replace("{6}", StartReserve + " تا " + EndReserve).Replace("{7}", Factor);
                else
                    desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Name).Replace("{3}", HallName).Replace("{4}", Factor);
                if (HasInstallmentPayment == true)
                    desc += "رزرو به صورت موقت می باشد ، برای نهایی شدن تا 5 روز آینده با در دست داشتن مدارک ،به واحد درآمد شهرداری مراجعه نمایید. ";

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
                            string UserId = null;
                            if (Session["UserId"] != null)
                                UserId = Session["UserId"].ToString().Split('~')[0];
                            _Sb.Append("<root><item><IdUser>" + UserId + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
                if (HallType == "1" || HallType == "3") //رزرو سالن های ورزشی باید یک پیامک هم برای مدیر سالن برود
                {


                    if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                    {
                        string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                        NameValueCollection _NameValueCollection = new NameValueCollection();

                        _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                        _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                        _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                        _NameValueCollection.Add(Array[3], ManagerMobile);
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
                                string UserId = null;
                                if (Session["UserId"] != null)
                                    UserId = Session["UserId"].ToString().Split('~')[0];
                                _Sb.Append("<root><item><IdUser>" + UserId + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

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

    private void SendEmail(string id, string Email)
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
            string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", id);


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