using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;
using Tejarat;
using RestSharp;
using RestSharp.Authenticators;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using thawani;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Net.Mail;
using RestSharp;
using System.Web.Script.Services;
using System.IO;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class BuyTicket : System.Web.Services.WebService
{


    public class resualtSave
    {
        public string Message { get; set; }
        public string Url { get; set; }
        public string Param { get; set; }
        public int? BankType { get; set; }
        public string CodePardakht { get; set; }

    }


    public class resualtDiscount
    {
        public string ErrorMessage { get; set; }
        public int? Price { get; set; }


    }



    #region OnlinePayment
    public void OnlinePayment(DataRow dr, resualtSave resualt, int PaymentType)
    {

        try
        {
            if (dr != null)
            {
                string domain = "Ticket.aspx";///////////////////////////////2024-04-21// string domain = "TicketAsync.aspx";
                string callbackPage = "";
                int IdOrderPayment = Convert.ToInt32(dr["OrderPayment"]);
                callbackPage = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + dr["OrderPayment"].ToString();
                //callbackPage= "https://esfahancenter.com/" + "/" + domain + "?Id=" + dr["OrderPayment"].ToString();
                if (Convert.ToInt16(dr["PaymentType"]) == 1)
                {




                    long PriceRial = 0;
                    long PriceToman = 0;


                    if (Convert.ToInt32(dr["PriceType"]) == 1)//واحد پولی سایت به ریال
                    {
                        PriceRial = Convert.ToInt64(dr["Price"]);
                        PriceToman = Convert.ToInt64(PriceRial.ToString().Substring(0, PriceRial.ToString().Length - 1));

                    }

                    else if (Convert.ToInt32(dr["PriceType"]) == 2)//واحد پولی سایت به تومان
                    {
                        PriceToman = Convert.ToInt64(dr["Price"]);
                        PriceRial = Convert.ToInt64(PriceToman.ToString() + "0");

                    }
                    else // other
                    {
                        PriceToman = Convert.ToInt64(dr["Price"]);
                        PriceRial = Convert.ToInt64(dr["Price"]);
                    }
                    // resualt.BankType = 0;////////////////// سویچ را باز کنم
                    // resualt.Url = callbackPage;///////////////////
                    switch (Convert.ToInt32(dr["BankId"].ToString()))
                    {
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

                                    result = service1.bpPayRequest(Int64.Parse(dr["Terminal"].ToString()),
                                       dr["PinCode"].ToString(),
                                    dr["Password"].ToString(),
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
                                    throw (new Exception(" خطا در اتصال کد "));

                                }






                                String[] resultArray = result.Split(',');

                                if (resultArray[0] == "0")
                                {
                                    resualt.BankType = 2;
                                    resualt.Param = resultArray[1].ToString();


                                }
                                else
                                {

                                    throw (new Exception(" خطا در اتصال کد  خطا " + resultArray[0]));

                                }

                            }
                            catch (Exception err)
                            {


                                throw (new Exception("ملت خطا در برقراری ارتباط با بانک" + err.Message));

                            }

                            break;

                        #endregion Mellat
                        #region bank Parsian
                        case 2://بانک پارسیان
                            ///گرفتن اطلاعات بانک پارسیان
                           #region InsertFish
                            BankParisan.SaleService bParsian = new BankParisan.SaleService();
                            BankParisan.ClientSaleRequestData requestData = new BankParisan.ClientSaleRequestData();
                            requestData.Amount = Convert.ToInt32(PriceRial);
                            requestData.LoginAccount = dr["PinCode"].ToString();
                            requestData.OrderId = IdOrderPayment;
                            requestData.CallBackUrl = callbackPage;
                            BankParisan.ClientSaleResponseData service = bParsian.SalePaymentRequest(requestData);
                            if (service.Status == 0 && service.Token > 0)
                            {
                                resualt.BankType = 1;
                                resualt.Url = "https://pec.shaparak.ir/NewIPG/?Token=" + service.Token.ToString();

                            }
                            else
                                throw (new Exception(" خطا در اتصال کد  خطا " + service.Status));


                            //com.pec24.www.EShopService service = new com.pec24.www.EShopService();
                            //
                            //long authority = 0;
                            //byte status = 0;
                            //service.PinPaymentRequest(dr["PinCode"].ToString(), Convert.ToInt32(PriceRial), IdOrderPayment, callbackPage, ref authority, ref status);
                            //if (status == 0)
                            //    resualt.Url = "https://pec.shaparak.ir/pecpaymentgateway/" + "?au=" + authority.ToString();
                            //resualt.BankType = 1;
                            /////ثبت فیش جهت شارژ پنل
                            #endregion InsertFish
                            break;

                        #endregion bank Parsian
                        #region Tejarat
                        case 3:

                            try
                            {
                                string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                                string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
                                Tejarat.Service1 service1 = new Tejarat.Service1();
                                string result = "";






                                tokenResponse tokenResp = service1.MakeToken(PriceRial.ToString(), dr["PinCode"].ToString(), IdOrderPayment.ToString(), IdOrderPayment.ToString(), null, callbackPage, "خرید بلیت");
                                if (tokenResp.result == true)
                                {
                                    resualt.BankType = 3;
                                    resualt.Url = "https://ikc.shaparak.ir/tpayment/payment/Index";
                                    resualt.Param = tokenResp.token + "," + dr["PinCode"].ToString() + "," + IdOrderPayment.ToString();

                                }
                                else
                                {

                                    throw (new Exception(" خطا در اتصال کد  خطا " + resualt.Message));

                                }





                            }
                            catch (Exception err)
                            {


                                throw (new Exception("تجارت خطا در برقراری ارتباط با بانک" + err.Message));

                            }

                            break;

                        #endregion Tejarat
                        #region saman
                        case 8:

                            try
                            {
                                ServicePointManager.Expect100Continue = true;
                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                NameValueCollection n = new NameValueCollection();



                                n.Add("action", "token");
                                n.Add("TerminalId", dr["Terminal"].ToString());
                                n.Add("Amount", PriceRial.ToString());
                                n.Add("ResNum", IdOrderPayment.ToString());
                                n.Add("RedirectUrl", callbackPage);
                                //n.Add("CellNumber", "09139595872");

                                WebClient client = new WebClient();
                                client.Headers["Content-Type"] = "application/x-www-form-urlencoded";
                                client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
                                client.Headers["Accept-Language"] = "en-us,en;q=0.5";
                                client.Headers["Accept-Encoding"] = "gzip,deflate";
                                byte[] responseArray = client.UploadValues("https://sep.shaparak.ir/onlinepg/onlinepg", n);
                                string result = System.Text.Encoding.UTF8.GetString(responseArray);
                                var results = JsonConvert.DeserializeObject<SamanTokenOutput>(result);
                                if (results.status.ToString() == "1")
                                {
                                    resualt.BankType = 8;
                                    resualt.Param = results.token;
                                    resualt.Url = "https://sep.shaparak.ir/onlinepg/onlinepg";


                                }
                                else
                                    throw (new Exception(" خطا  " + results.errorDesc));
                            }
                            catch (Exception err)
                            {

                                throw (new Exception(" خطا در اتصال کد خطا " + err.Message));

                            }

                            break;
                        #endregion
                        #region ZarinPal
                        case 9:

                            try
                            {
                                System.Net.ServicePointManager.Expect100Continue = false;

                                Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                                string Authority;

                                int Status = zp.PaymentRequest(dr["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman), "", "", callbackPage, out Authority);

                                if (Status == 100)
                                {
                                    resualt.BankType = 4;
                                    resualt.Url = "https://www.zarinpal.com/pg/StartPay/" + Authority;
                                }
                                else
                                {
                                    throw (new Exception(" خطا در اتصال کد خطا " + Status));

                                }

                            }

                            catch (Exception err)
                            {

                                throw (new Exception(" خطا در اتصال کد خطا " + err.Message));

                            }

                            break;
                        #endregion ZarinPal
                        #region JahanPay
                        case 10:
                            Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ servicejahan = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();

                            string statusjaha = servicejahan.requestpayment(dr["PinCode"].ToString(), PriceToman.ToString(), callbackPage, IdOrderPayment.ToString(), "", "");
                            resualt.BankType = 5;
                            if (Convert.ToInt64(statusjaha) >= 0)
                                resualt.Url = "http://www.jahanpay.com/pay_invoice/" + statusjaha;
                            else
                            {

                                throw (new Exception(" خطا در اتصال کد خطا " + statusjaha.ToString()));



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
                                pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + IdOrderPayment + "&MID=" + dr["PinCode"].ToString()
                                            + "&RedirectURL=" + callbackPage;

                                resualt.Url = pgwPage;
                                resualt.BankType = 6;
                            }
                            catch (Exception err)
                            {
                                throw (new Exception("خطا در برقراری ارتباط با بانک"));

                            }


                            break;
                        #endregion IranZamin
                        #region AghayePardakht
                        case 12:

                            try
                            {
                                NameValueCollection n = new NameValueCollection();
                                n.Add("amount", PriceToman.ToString()); //برای درگاه آقای پرداخت باید روی pricetoman باشد و برای بقیه روی priceriyal
                                n.Add("pin", dr["PinCode"].ToString());
                                n.Add("callback", callbackPage);
                                n.Add("bank", "mellat");
                                n.Add("description", "test");
                                WebClient client = new WebClient();
                                client.Headers["User-Agent"] = "Mozilla/5.0 (Windows; U; Windows NT 6.0; en-US; rv:1.9.2.6) Gecko/20100625 Firefox/3.6.6 (.NET CLR 3.5.30729)";
                                client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
                                client.Headers["Accept-Language"] = "en-us,en;q=0.5";
                                byte[] responseArray = client.UploadValues("http://panel.aqayepardakht.ir/api/create", n);
                                string result = System.Text.Encoding.UTF8.GetString(responseArray);

                                resualt.BankType = 12;
                                resualt.Url = "http://panel.aqayepardakht.ir/startpay/" + result.ToString();
                                resualt.Param = dr["PinCode"].ToString();
                                resualt.CodePardakht = result.ToString();



                            }
                            catch (Exception err)
                            {
                                throw (new Exception("خطا در برقراری ارتباط با بانک"));

                            }


                            break;
                        #endregion AghayePardakht
                        #region  EghtesadNovin
                        case 15:
                            try
                            {

                                var userName = dr["PinCode"].ToString(); //dr["PinCode"].ToString(); //نام کاربری اینترنتی که به پذیرنده اختصاص داده می شود
                                var password = dr["Password"].ToString(); //dr["Password"].ToString(); //کلمه عبور مربوط به نام کاربری که به پذیرنده اختصاص داده می شود
                                var terminalId = dr["Terminal"].ToString();//dr["Terminal"].ToString(); //شماره ترمینال پذیرنده مورد نظر 
                                var merchantId = dr["PinCode"].ToString(); //شماره پذیرندگی
                                var redirectUrl = callbackPage; //آدرس صفحه بازگشت
                                var price = PriceRial; // مبلغ قابل پرداخت

                                var goodsReferenceId = ""; //اطلاعات بازگشتی از صفحه پرداخت

                                const string merchantGoodReferenceId = "";
                                string productId = IdOrderPayment.ToString(); //کد محصول که برای خرید وچر اجباری می باشد
                                var ipgPage = new ir.shaparak.pna.TechnoPaymentWebServiceService();
                                try
                                {
                                    //Step1----> Login
                                    var loginParam = new ir.shaparak.pna.LoginParam
                                    {
                                        UserName = userName,
                                        Password = password
                                    };
                                    ipgPage.Timeout = 150000;
                                    var loginResult = ipgPage.MerchantLogin(loginParam);
                                    if (loginResult != null)
                                        if (loginResult.Result == "erSucceed")
                                        {

                                            //Get SessionId from Step1
                                            var sessionId = loginResult.SessionId;
                                            //Step2----> GenerateTransactionDataToSign
                                            var requestParam = new ir.shaparak.pna.RequestParam();
                                            //Make Required Params to Generate Transaction Data To Sign
                                            var wsContext = new ir.shaparak.pna.WSContext
                                            {
                                                SessionId = sessionId,
                                                UserId = userName,
                                                Password = password
                                            };

                                            requestParam.WSContext = wsContext;
                                            requestParam.TransType = ir.shaparak.pna.enTransType.enGoods;
                                            requestParam.TransTypeSpecified = true;
                                            requestParam.ReserveNum = Helper.ReserveNumber(1000, 9999).ToString();
                                            requestParam.TerminalId = terminalId;
                                            requestParam.Amount = Convert.ToDecimal(price);
                                            requestParam.RedirectUrl = redirectUrl;
                                            requestParam.MerchantId = merchantId;
                                            requestParam.AmountSpecified = true;
                                            requestParam.GoodsReferenceID = goodsReferenceId;
                                            requestParam.MerchatGoodReferenceID = merchantGoodReferenceId;
                                            requestParam.ProductId = productId;
                                            //Send Request to Generate Transaction Data to Sign 
                                            var generateTransactionDataToSignResult = ipgPage.GenerateTransactionDataToSign(requestParam);
                                            //Get Generate Transaction Data to Sign Result from Step2
                                            var resultGenerateTransactionDataToSign = generateTransactionDataToSignResult.Result;
                                            if (resultGenerateTransactionDataToSign == "erSucceed")
                                            {
                                                var dataToSign = generateTransactionDataToSignResult.DataToSign;
                                                var uniqueId = generateTransactionDataToSignResult.UniqueId;
                                                try
                                                {
                                                    //Step3----> Sign
                                                    //var sign = new Sign();
                                                    //var signedBytes = sign.SignSomeText(dataToSign);
                                                    //var signedText = Convert.ToBase64String(signedBytes);
                                                    //Step4----> GenerateSignedDataTokenIpgTest.GenerateSignedDataTokenParam generateSignedDataTokenParam = new GenerateSignedDataTokenParam();
                                                    var tokenParams = new ir.shaparak.pna.GenerateSignedDataTokenParam
                                                    {
                                                        //Signature = signedText,
                                                        Signature = dataToSign,
                                                        UniqueId = uniqueId,
                                                        WSContext = wsContext
                                                    };
                                                    var tokenResult = ipgPage.GenerateSignedDataToken(tokenParams);
                                                    if (tokenResult.Token != null)
                                                    {
                                                        resualt.BankType = 15;
                                                        resualt.Param = tokenResult.Token.ToString();
                                                        resualt.Url = "https://pna.shaparak.ir/_ipgw_/payment/";

                                                    }
                                                    else
                                                        throw (new Exception("خطا در دریافت توکن" + "<br/>" + tokenResult.Result));

                                                }
                                                catch (Exception ex)
                                                {
                                                    var s = ex.ToString();
                                                    s += ex.StackTrace;
                                                    throw (new Exception("خطا در مرحله ساین" + "<br/>" + s));

                                                }
                                            }
                                            else
                                                throw (new Exception("خطا در ارسال پارامترها جهت ساین و ساخت توکن" + "<br/>" + resultGenerateTransactionDataToSign));

                                        }
                                        else
                                        {
                                            var resultLogin = loginResult.Result;
                                            throw (new Exception("خطا در لاگین پذیرنده" + "<br/>" + resultLogin));

                                        }
                                } //End of Login Try
                                catch (Exception ex)
                                {
                                    throw (new Exception("خطا در فراخوانی وب سرویس" + "<br/>" + ex));
                                }


                            }
                            catch (Exception err)
                            {
                                throw (new Exception("اقتصاد نوین خطا در برقراری ارتباط با بانک" + err.Message));
                            }

                            break;

                        #endregion
                        #region nextpay
                        case 16:

                            try
                            {
                                ServicePointManager.Expect100Continue = true;
                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                NameValueCollection n = new NameValueCollection();

                                n.Add("api_key", dr["PinCode"].ToString());
                                n.Add("amount", PriceToman.ToString()); //برای درگاه آقای پرداخت باید روی pricetoman باشد و برای بقیه روی priceriyal
                                n.Add("order_id", IdOrderPayment.ToString());
                                n.Add("callback_uri", callbackPage);

                                WebClient client = new WebClient();
                                client.Headers["Content-Type"] = "application/x-www-form-urlencoded";
                                client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
                                client.Headers["Accept-Language"] = "en-us,en;q=0.5";
                                client.Headers["Accept-Encoding"] = "gzip,deflate";
                                //client.Headers["Accept-Charset"] = "ISO-8859-1,utf-8;q=0.7,*;q=0.7";
                                byte[] responseArray = client.UploadValues("https://nextpay.org/nx/gateway/token", n);
                                string result = System.Text.Encoding.UTF8.GetString(responseArray);
                                var results = JsonConvert.DeserializeObject<nextpayOutput>(result);

                                resualt.BankType = 16;
                                callbackPage += "&trans_Id=" + results.trans_id.ToString();
                                resualt.Url = "https://nextpay.org/nx/gateway/payment/" + results.trans_id.ToString();

                                // resualt.CodePardakht = results.trans_id.ToString();

                            }
                            catch (Exception err)
                            {
                                throw (new Exception("خطا در برقراری ارتباط با بانک"));

                            }
                            break;


                        #endregion
                        #region thawani
                        case 17:
                            try
                            {
                                Task<string> task = CallWebAPIAsync(dr, IdOrderPayment, Int32.Parse(PriceRial.ToString()), callbackPage);
                                task.Wait();
                                var x = task.Result;
                                string[] value = x.ToString().Split('~');
                                resualt.BankType = 17;
                                resualt.Param = value[0];
                                resualt.Url = "https://checkout.thawani.om/pay/" + value[0] + "?key=" + value[1];


                            }
                            catch (Exception err)
                            {
                                throw (new Exception("Error communicating with the bank"));

                            }
                            break;
                        #endregion thawani  
                        #region pasargad
                        case 18:
                            try
                            {
                                string BaseUrl = "https://pep.shaparak.ir/dorsa1";
                                var input = new PasargadTokenInput()
                                {
                                    username = dr["PinCode"].ToString(),
                                    password = dr["Password"].ToString()

                                };
                                var tokenResult = GetToken(BaseUrl, "/token/GetToken", input);
                                string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                                if (tokenResult != null && tokenResult.resultCode == 0)
                                {
                                    var inputPurchase = new purchaseInput()
                                    {
                                        invoice = IdOrderPayment.ToString(),
                                        invoiceDate = date,
                                        amount = (int)PriceRial,
                                        callbackApi = callbackPage,
                                        serviceCode = "8",
                                        serviceType = "PURCHASE",
                                        terminalNumber = dr["Terminal"].ToString()
                                    };
                                    var purchaseResult = purchaseMethod(BaseUrl, "/api/payment/purchase", inputPurchase, tokenResult.token);
                                    if (purchaseResult != null && purchaseResult.resultCode == 0)
                                    {
                                        resualt.BankType = 18;
                                        resualt.Url = purchaseResult.data.url;

                                    }
                                    else
                                        throw (new Exception(" خطا  " + purchaseResult.resultMsg));

                                }
                                else
                                    throw (new Exception(" خطا  " + tokenResult.resultMsg));
                            }
                            catch (Exception err)
                            {
                                throw (new Exception("خطا در برقراری ارتباط با بانک" + "\n\r" + err.Message));

                            }


                            break;
                            #endregion pasargad
                    }
                }
                else
                {
                    if (Convert.ToInt16(dr["PaymentType"]) == 2 || Convert.ToInt16(dr["PaymentType"]) == 3 || Convert.ToInt16(dr["PaymentType"]) == 4 || Convert.ToInt16(dr["PaymentType"]) == 5 || Convert.ToInt16(dr["PaymentType"]) == 6 || Convert.ToInt16(dr["PaymentType"]) == 7 || Convert.ToInt16(dr["PaymentType"]) == 8)
                    {
                        resualt.BankType = 0;
                        resualt.Url = callbackPage;
                        if (Convert.ToInt16(dr["PaymentType"]) == 6)
                        {
                            resualt.BankType = 6;
                            long PriceRial = 0;
                            long PriceToman = 0;


                            if (Convert.ToInt32(dr["PriceType"]) == 1)//واحد پولی سایت به ریال
                            {
                                PriceRial = Convert.ToInt64(dr["Price"]);
                                PriceToman = Convert.ToInt64(PriceRial.ToString().Substring(0, PriceRial.ToString().Length - 1));

                            }

                            if (Convert.ToInt32(dr["PriceType"]) == 2)//واحد پولی سایت به تومان
                            {
                                PriceToman = Convert.ToInt64(dr["Price"]);
                                PriceRial = Convert.ToInt64(PriceToman.ToString() + "0");

                            }
                            resualt.Param = PriceRial.ToString();

                        }
                        else if (Convert.ToInt16(dr["PaymentType"]) == 7)
                        { 
                        }
                        else if (Convert.ToInt16(dr["PaymentType"]) == 8)
                        { }
                    }
                }


            }
        }
        catch (Exception ex)
        {
            throw (new Exception(ex.Message));

        }

    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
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
    public class purchaseOutput
    {
        public string resultMsg { get; set; }
        public int resultCode { get; set; }
        public AddressClass data { get; set; }
    }
    public class purchaseInput
    {
        public string invoice { get; set; }
        public string invoiceDate { get; set; }
        public int amount { get; set; }
        public string callbackApi { get; set; }
        public string serviceCode { get; set; }
        public string serviceType { get; set; }
        public string terminalNumber { get; set; }
    }
    public class AddressClass
    {
        public string urlId { get; set; }
        public string url { get; set; }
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
    private purchaseOutput purchaseMethod(string baseUrl, string url, object inputForSign, string token)
    {
        var clientMessage = new RestSharp.RestClient(baseUrl);
        var requestmessage = new RestRequest(url, Method.POST);
        requestmessage.AddHeader("Accept", "application/json");
        requestmessage.AddHeader("content-type", "application/json");
        requestmessage.AddHeader("authorization", "Bearer " + token);
        string jsonContent = JsonConvert.SerializeObject(inputForSign, Newtonsoft.Json.Formatting.Indented);
        requestmessage.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
        var responsemessage = clientMessage.Execute(requestmessage);
        var content = responsemessage.Content; // raw content as string  
        var resultsMessage = JsonConvert.DeserializeObject<purchaseOutput>(content);
        return resultsMessage;
    }

    #endregion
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
    static async Task<string> CallWebAPIAsync(DataRow dr, int IdOrderPayment, int PriceRial, string callbackPage)
    {
        string result = "";
        var publishable_key = dr["Terminal"].ToString();// "HGvTMLDssJghr9tlN9gr4DVYt0qyBy";
        var Secret_Key = dr["PinCode"].ToString();//"rRQ26GcsZzoEhbrP2HZvLYDbn9C9et";
        ServicePointManager.Expect100Continue = true;
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        PaymentRequest paymentRequest = new PaymentRequest
        {
            client_reference_id = IdOrderPayment.ToString(),
            mode = "payment",
            products = new List<thawani.Product>
                                    {
                                        new thawani.Product
                                        {
                                            name = "Number of tickets",
                                            quantity = 1,//Convert.ToInt32(dr["ChairCount"]),
                                            unit_amount = int.Parse(PriceRial.ToString())
                                        }
                                    },
            success_url = callbackPage,
            cancel_url = callbackPage,
            metadata = new Metadata
            {
                Customer_name = "somename",
                order_id = IdOrderPayment
            }
        };
        string jsonContent = JsonConvert.SerializeObject(paymentRequest, Newtonsoft.Json.Formatting.Indented);
        var client = new HttpClient();
        var request = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            RequestUri = new Uri("https://checkout.thawani.om/api/v1/checkout/session"),
            Headers =
                                                {
                                                    { "Accept", "application/json" },
                                                    { "thawani-api-key",Secret_Key  },
                                                },
            Content = new StringContent(jsonContent)
            {
                Headers =
                                                            {
                                                                ContentType = new MediaTypeHeaderValue("application/json")
                                                            }
            }
        };
        var sessionId = "";
        using (var response = await client.SendAsync(request))
        {
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadAsStringAsync();
            var responseBody = await response.Content.ReadAsStringAsync();

            // Parse the JSON response
            var jsonResponse = JsonConvert.DeserializeObject<JObject>(responseBody);

            // Extract the session_id from the JSON structure
            sessionId = jsonResponse["data"]["session_id"].Value<string>();
            Console.WriteLine(body);
            //redirect to payment url
            result = sessionId + "~" + publishable_key;
            // Response.Redirect($"https://checkout.thawani.om/pay/{sessionId}?key={publishable_key}");

        }


        return result;
    }
    #endregion OnlinePayment
    public class nextpayOutput
    {
        public string code { get; set; }
        public string trans_id { get; set; }
        public string amount { get; set; }
    }
    public class SamanTokenOutput
    {
        public string status { get; set; }
        public string token { get; set; }

        public string errorCode { get; set; }
        public string errorDesc { get; set; }

    }

    #region ShowChair
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Id">کلید جایگاه</param>
    /// <param name="ed">کلید سانس</param>
    /// <param name="IdSelect">لیست صندلی های انتخابی_استفاده در حالت ویرایش</param>
    /// <returns></returns>
    [WebMethod(EnableSession = true)]
    public InfoChair TS0001(int Id, int ed, List<int> IdSelect, bool Admin)
    {
        InfoChair infoch = new InfoChair();
        if (Admin == true)
            if (HttpContext.Current.Session["Admin"] == null)
                return null;
        string NationCode = null;
        if (HttpContext.Current.Session["UserId"] != null)
        {
            string[] info = HttpContext.Current.Session["UserId"].ToString().Split(',');
            if (info[0].ToString().Contains("~"))
                NationCode = info[0].Split('~')[1].ToString();

            DataTable dtuser = ShopUser.SelectAll(Int32.Parse(info[0].Split('~')[0].ToString()));
            if (Convert.ToBoolean(dtuser.Rows[0]["Possibilityofactivitie"].ToString()) == false)
                infoch.Possibilityofactivitie = false;
            else
                infoch.Possibilityofactivitie = true;
        }
        if(Admin == true)
            infoch.Possibilityofactivitie = true;
        if (infoch.Possibilityofactivitie )
        {
            DataSet dts = null;
            if (Admin == true)
            
                dts = Chair.GeClientListChairAndChariHallAdmin(Id, ed, Convert.ToInt32(HttpContext.Current.Session["Admin"]));
            
            else
                dts = Chair.GeClientListChairAndChariHall(Id, ed, NationCode);


            bool ReserveBelit = false;
            bool BuyBelit = false;


            bool ChairBuyAdmin = false;

            if (dts.Tables.Count > 0)
            {
                DataTable distinctValues = dts.Tables[0];

                DataTable dtChair = dts.Tables[1];

                DataTable dtBlock = dts.Tables[2];
                //DataTable dtAccessUserGroup = dts.Tables[3];

                List<Radif> lradif = new List<Radif>();
                DataTable DtData = Block.SelectRow(Id);
                if (DtData.Rows.Count > 0)
                {
                    for (int i = 0; i < distinctValues.Rows.Count; i++)
                    {
                        Radif rf = new Radif();
                        rf.Name = distinctValues.Rows[i]["RowCaption"].ToString();

                        rf.Chair = new List<Chair>();
                        DataRow[] dr = null;

                        if (DtData.Rows[0]["Direction"].ToString() == "42")//rtl
                        {
                            dr = dtChair.Select("ChairHallID=" + distinctValues.Rows[i]["ChairHallID"].ToString());

                        }
                        else
                            dr = dtChair.Select("ChairHallID=" + distinctValues.Rows[i]["ChairHallID"].ToString(), "ChairID desc");



                        for (int j = 0; j < dr.Length; j++)
                        {
                            Chair ch = new Chair();
                            ch.Discount = 0;
                            if (Convert.ToBoolean(dr[j].ItemArray[4].ToString()) == true)
                            {
                                ch.ClassName = "ChairNoExist";
                                ch.NoExist = true;
                            }
                            else
                         if (Function.GetNotNullBooleanValue(dr[j].ItemArray[5].ToString()) == true)
                            {
                                if (Admin == true)
                                {
                                    if (dr[j].ItemArray[13].ToString() == "")
                                        ch.ClassName = "chairBuy";
                                    else
                                    {
                                        ChairBuyAdmin = true;
                                        ch.ClassName = "chairBuyAdmin";
                                    }
                                    if (dr[j]["IsForLessChair"].ToString().ToLower() == "true" && dr[j]["Entertick"].ToString().ToLower() == "true")
                                    {
                                        ch.ClassName = "chairBuyAndNotEnter";
                                    }
                                    else if (dr[j]["IsForLessChair"].ToString().ToLower() == "false" && dr[j]["EnterTicketChair"].ToString().ToLower() == "false")
                                    {
                                        ch.ClassName = "chairBuyAndNotEnter";
                                    }

                                }
                                else
                                    ch.ClassName = "chairBuy";

                                ch.ChairInRadif = dr[j].ItemArray[1].ToString();
                                if (Admin == true)
                                {//نمایش مشخصات خریدار
                                    ch.Price = dr[j]["FullName"].ToString() + "\r" + dr[j]["Mobile"].ToString();
                                }

                                else
                                    ch.Price = Resources.Resource.Sold;
                                ch.NoExist = true;

                                if (IdSelect.Count > 0)
                                {
                                    int idx = IdSelect.IndexOf(Convert.ToInt32(dr[j].ItemArray[0].ToString()));
                                    if (idx > 0)
                                    {
                                        BuyBelit = true;
                                        ch.Price = Resources.Resource.TheChairSelectBySomeoneElse;
                                        ch.ChairID = Convert.ToInt32(dr[j].ItemArray[0].ToString());
                                        ch.ClassName = "chairSelectBuy";

                                    }
                                }
                            }
                            else

                            if (Function.GetNotNullBooleanValue(dr[j].ItemArray[9].ToString()) == false)
                            {
                                ch.ClassName = dr[j].ItemArray[7].ToString();
                                ch.ChairInRadif = dr[j].ItemArray[1].ToString();
                                if (Admin == true)
                                    ch.Price = Resources.Resource.Inaccessible;
                                else
                                {
                                    if (Function.GetNotNullBooleanValue(dr[j].ItemArray[14].ToString()) == false)
                                        ch.Price = Resources.Resource.Sold;
                                    else
                                        ch.Price = Resources.Resource.Ineligible;
                                }

                                ch.NoExist = true;
                            }

                            else if (((Function.GetNotNullBooleanValue(dr[j]["EventAcceseChair"].ToString()) == true) && (Function.GetNotNullBooleanValue(dr[j]["UserGroupAccess"].ToString()) == false))) //چک کردن داشتن دسترسی گروه کاربری ,  و کد ملی
                            {
                                //if (dtAccessUserGroup.Rows.Count > 0)
                                // {
                                //var k = (from r in dtAccessUserGroup.Rows.OfType<DataRow>() where r["ChairID"].ToString() == dr[j]["ChairId"].ToString() && r["NationCode"].ToString() == NationCode select r).FirstOrDefault();
                                // if (k == null || Admin==true)
                                //{
                                ch.ClassName = "chairGray";
                                ch.Price = "غیر قابل دسترس";
                                ch.ChairInRadif = dr[j].ItemArray[1].ToString();
                                ch.NoExist = true;
                                //}
                                //else
                                //{
                                //    ch.NoExist = false;
                                //    ch.ChairHallID = Convert.ToInt32(distinctValues.Rows[i]["ChairHallID"].ToString());
                                //    ch.ChairID = Convert.ToInt32(dr[j].ItemArray[0].ToString());
                                //    ch.ChairInRadif = dr[j].ItemArray[1].ToString();
                                //    ch.Radif = dr[j].ItemArray[2].ToString();
                                //    ch.NoExist = false;
                                //    ch.ChairTypeName = dr[j].ItemArray[10].ToString();
                                //    ch.ClassName = dr[j].ItemArray[7].ToString();
                                //}


                                //    // DataRow[] drAccress = dtAccessUserGroup.Select("ChairID='" + dr[j]["ChairId"] + "'" + "and NationCode<>'" + NationCode + "'");
                                //    //if (drAccress.Length == 0)
                                //    //{
                                //ch.ClassName = "chairGray";
                                //ch.Price = "غیر قابل دسترس";
                                //ch.ChairInRadif = dr[j].ItemArray[1].ToString();
                                //ch.NoExist = true;
                                //    //}
                                //}
                                //}



                            }

                            else if (Function.GetNotNullBooleanValue(dr[j].ItemArray[6].ToString()) == true)
                            {


                                ch.ClassName = "chairReserve"; // //اگر صندلی رزرو شده
                                ch.Price = Resources.Resource.Reserve;
                                ch.ChairInRadif = dr[j].ItemArray[1].ToString();
                                ch.NoExist = true;
                                if (IdSelect.Count > 0)
                                {
                                    int idx = IdSelect.IndexOf(Convert.ToInt32(dr[j].ItemArray[0].ToString()));
                                    if (idx >= 0)
                                    {
                                        ReserveBelit = true;
                                        ch.Price = " صندلی انتخابی شما توسط شخص دیگری رزرو شده است و وضعیت ان که شامل خرید توسط شخص یا ازاد شدن می باشد تا 15 دقیقه دیگر مشخص می شود ";
                                        ch.ChairID = Convert.ToInt32(dr[j].ItemArray[0].ToString());
                                        ch.ClassName = "chairSelectReserve";
                                    }
                                }
                            }

                            else
                            {
                                ch.NoExist = false;
                                ch.ChairHallID = Convert.ToInt32(distinctValues.Rows[i]["ChairHallID"].ToString());
                                ch.ChairID = Convert.ToInt32(dr[j].ItemArray[0].ToString());
                                ch.ChairInRadif = dr[j].ItemArray[1].ToString();
                                ch.Radif = dr[j].ItemArray[2].ToString();
                                ch.NoExist = false;
                                ch.ChairTypeName = dr[j].ItemArray[10].ToString();
                                ch.ClassName = dr[j].ItemArray[7].ToString();       //اگر صندلی آزاد

                                if (Admin == true)
                                {
                                    ch.Price = Encrypt.SplitMoney((Convert.ToInt32(dr[j].ItemArray[3].ToString()) - (Convert.ToDecimal(dr[j].ItemArray[3].ToString()) * (Convert.ToDecimal(dr[j].ItemArray[12].ToString()) / 100))).ToString());

                                    ch.Discount = Convert.ToInt32(dr[j].ItemArray[12].ToString());
                                    if ((dr[j].ItemArray[7].ToString() == "chairRedBlock"))
                                        ch.ClassName = "chairRedBlockForAdmin";
                                }
                                else
                                    ch.Price = Encrypt.SplitMoney(dr[j].ItemArray[3].ToString());

                                //if (dr[j].ItemArray[14].ToString() != "")
                                //    ch.BlockNameChair = dr[j].ItemArray[14].ToString();
                                //else
                                ch.BlockNameChair = dtBlock.Rows[0]["BlockName"].ToString();


                            }
                            if (ConfigurationManager.AppSettings["Master"].ToString() == "Temp228Master")
                                ch.ClassName += " d-flex justify-content-center align-items-center";
                            ////اگر صندلی انتخاب شده
                            // ch.ClassName = "chairSelect";
                            rf.Chair.Add(ch);





                        }


                        lradif.Add(rf);




                    }


                    infoch.ShowChairInfo = new List<Radif>();
                    infoch.ShowChairInfo = lradif;
                    DataView view = new DataView(dtChair);
                    view.Sort = "ChairTypePrice asc";
                    view.RowFilter = "NoExist=0 and (IsReservation=0 or IsReservation is null) and (IsBuy=0 or IsBuy is null) ";
                    DataTable distincchairPrice = view.ToTable(true, "ChairTypeId", "ChairTypePrice", "ChairTypeName", "ColorNumber", "IsForSell", "IsShowChair");

                    List<ListPrice> lp = new List<ListPrice>();

                    if (ChairBuyAdmin == true)
                    {
                        ListPrice result = new ListPrice();
                        result.Price = Resources.Resource.ChairsPurchasedByManagement;
                        result.ClassName = "chairBuyAdmin";
                        result.IsAdmin = true;
                        result.IsShowChair = true;
                        lp.Add(result);
                    }


                    foreach (DataRow item in distincchairPrice.Rows)
                    {



                        ListPrice result = new ListPrice();


                        if (lp != null)
                            result = lp.Find(x => x.ClassName == item["ColorNumber"].ToString());


                        if (result != null)
                        {
                            if (Convert.ToBoolean(item["IsForSell"].ToString()))
                            {
                                if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == true) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == true))
                                    result.Price = "قابل خرید";
                                else if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == true) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == false))
                                    result.Price = result.Price + " _ " + Encrypt.SplitMoney(item["ChairTypePrice"].ToString());
                                else if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == false) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == true))
                                    result.Price = "قابل خرید";
                                else if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == false) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == false))
                                    result.Price = result.Price + " _ " + item["ChairTypeName"].ToString();

                                //if (Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"])==false)
                                //        result.Price = result.Price + " _ " + item["ChairTypeName"].ToString();
                                //    else

                                //        result.Price = result.Price + " _ " + Encrypt.SplitMoney(item["ChairTypePrice"].ToString());
                            }

                        }
                        else
                        {
                            result = new ListPrice();
                            result.ClassName = item["ColorNumber"].ToString();
                            if ((item["ColorNumber"].ToString() == "chairRedBlock") && (Admin == true))
                                result.ClassName = "chairRedBlockForAdmin";
                            else
                                result.ChairTypeName = item["ChairTypeName"].ToString();
                            result.IsShowChair = bool.Parse(item["IsShowChair"].ToString());
                            if (Admin == true)
                                result.IsAdmin = true;


                            if (Convert.ToBoolean(item["IsForSell"].ToString()))
                            {
                                if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == true) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == true))
                                    result.Price = "قابل خرید";
                                else if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == true) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == false))
                                    result.Price = Encrypt.SplitMoney(item["ChairTypePrice"].ToString());
                                else if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == false) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == true))
                                    result.Price = "قابل خرید";
                                else if ((Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == false) && (Convert.ToBoolean(dtBlock.Rows[0]["ShowPriceInHelp"]) == false))
                                    result.Price = item["ChairTypeName"].ToString();




                                //if (Convert.ToBoolean(dtBlock.Rows[0]["ShowPrice"]) == false)

                                //    result.Price = item["ChairTypeName"].ToString();
                                //else
                                //    result.Price = Encrypt.SplitMoney(item["ChairTypePrice"].ToString());

                            }
                            else
                            {
                                if (Admin == true)
                                    result.Price = Resources.Resource.Inaccessible;
                                else
                                    result.Price = Resources.Resource.Ineligible;


                            }


                            lp.Add(result);

                        }

                    }


                    if (ReserveBelit == true)
                    {
                        ListPrice result = new ListPrice();
                        result.ClassName = "chairSelectReserve";
                        result.ChairTypeName = "";
                        result.Price = " صندلی انتخابی شما توسط شخص دیگری رزرو شده است و وضعیت ان که شامل خرید توسط شخص یا ازاد شدن می باشد تا 10 دقیقه دیگر مشخص می شود ";

                        lp.Add(result);

                    }



                    if (BuyBelit == true)
                    {
                        ListPrice result = new ListPrice();
                        result.ClassName = "chairSelectBuy";
                        result.ChairTypeName = "";
                        result.Price = "صندلی خریداری شما توسط شخص دیگر خریداری شده است";

                        lp.Add(result);

                    }
                    infoch.Price = new List<ListPrice>();
                    infoch.Price = lp;



                    infoch.BlockImageName = dtBlock.Rows[0]["BlockImage"].ToString();

                }
            }
        }
            return infoch;
        
    }

    #endregion


    protected string GetIPAddress()
    {
        System.Web.HttpContext context = System.Web.HttpContext.Current;
        string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipAddress))
        {
            string[] addresses = ipAddress.Split(',');
            if (addresses.Length != 0)
            {
                return addresses[0];
            }
        }

        return context.Request.ServerVariables["REMOTE_ADDR"];
    }


    public class ChairPrice
    {
        public string Name { get; set; }
        public int Id { get; set; }

    }
    public class DiscountChairPrice
    {
        public string PriceWithDiscount { get; set; }
        public string Discount { get; set; }
        public string DiscountCaption { get; set; }
        public string Price { get; set; }
    }
    #region GetPrice
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Id">کلید جایگاه</param>
    /// <param name="HallIsLessChair">فیلد مشخص کننده سالن بدون صندلی</param>
    /// <returns></returns>
    [WebMethod(EnableSession = true)]
    public List<ChairPrice> TS0004(int Id, bool HallIsLessChair, int EventDayId, int EventId, int Chaircount)
    {
        DataTable dt = ConcertTicket.SelectPrice(Id, Function.GetIntegerValue(HttpContext.Current.Session["Admin"]), HallIsLessChair, EventDayId, EventId, Chaircount);

        List<ChairPrice> ChairPrice = new List<ChairPrice>();

        foreach (DataRow dtrow in dt.Rows)
        {
            ChairPrice city = new ChairPrice();
            city.Id = int.Parse(dtrow["edbId"].ToString());
            city.Name = Encrypt.SplitMoney(dtrow["ChairTypePrice"].ToString());//.ToString("N0");
            ChairPrice.Add(city);
        }


        return ChairPrice;
    }

    [WebMethod(EnableSession = true)]
    public List<DiscountChairPrice> TS0007(int EventId, int BId, int EDId, int CountTicket, string ChairList)
    {
        DataTable dt = ConcertTicket.SelectPriceForDiscountByCountTicket(EventId, EDId, BId, CountTicket, ChairList);

        List<DiscountChairPrice> DiscountChairPrice = new List<DiscountChairPrice>();

        foreach (DataRow dtrow in dt.Rows)
        {
            DiscountChairPrice dicount = new DiscountChairPrice();
            dicount.PriceWithDiscount = dtrow["PriceWithDiscount"].ToString();
            dicount.Discount = dtrow["DiscountAmount"].ToString();//Encrypt.SplitMoney
            dicount.DiscountCaption = dtrow["DiscountCaption"].ToString();
            DiscountChairPrice.Add(dicount);
        }


        return DiscountChairPrice;
    }

    [WebMethod(EnableSession = true)]
    public List<DiscountChairPrice> TS0009(int EventId, int BId, int EDId, int CountTicket, string ChairList)
    {
        DataTable dt = ConcertTicket.SelectPriceForDiscountByUserGroupTicket(EventId, EDId, BId, CountTicket, ChairList);

        List<DiscountChairPrice> DiscountChairPrice = new List<DiscountChairPrice>();

        foreach (DataRow dtrow in dt.Rows)
        {
            DiscountChairPrice dicount = new DiscountChairPrice();
            dicount.Price = dtrow["Price"].ToString();
            dicount.PriceWithDiscount = dtrow["PriceWithDiscount"].ToString();
            dicount.Discount = dtrow["DiscountAmount"].ToString();//Encrypt.SplitMoney
            dicount.DiscountCaption = "با احتساب " + " تخفیف ";
            DiscountChairPrice.Add(dicount);
        }


        return DiscountChairPrice;
    }


    #endregion

    #region CheckUserGroupAccess
    [WebMethod(EnableSession = true)]
    public bool TSCheckUserGroupAccess(int eId, int edId, int bIdless)
    {
        if (Session["UserId"] != null)
        {
            string info = Session["UserId"].ToString();
            string[] id = info.Split(',')[0].Split('~');
            string nationcode = "";
            if (id.Length > 1)
                nationcode = id[1];
            bool result = Event.GetUserGroupAccessForEventLessChair(new object[] { "EventId", eId, "EventDayId", edId, "BlockId", bIdless, "NationalCode", nationcode });
            return result;
        }
        return true;//اگر کاربر لاگین نکرده پس دسترسی گروه کاربری ندارد و آزاد هست
    }
    #endregion

    [WebMethod(EnableSession = true)]
    public string GetLawInfo()
    {
        string result = "";
        if (HttpContext.Current.Session["Admin"] == null)
        {
            DataTable dtinfo = Info.SelectRow(56);
            if (dtinfo != null && dtinfo.Rows.Count > 0)
                result = dtinfo.Rows[0]["Descroption"].ToString();


        }
        return result;


    }



    #region save
    /// <summary>
    /// ذخیره اطلاعات سمت دیتابیس
    /// </summary>
    /// <param name="Discount">تخفیف(فقط برای برگزار کننده)</param>
    /// <param name="PaymentType">روش پرداخت</param>
    /// <param name="EventId">کلید برنامه</param>
    /// <param name="EventDayId">کلید سانس</param>
    /// <param name="BlockId">کلید جایگاه</param>
    /// <param name="Name">نام خریدار</param>
    /// <param name="LastName">نام خانوادگی</param>
    /// <param name="Mobile">موبایل</param>
    /// <param name="NationalCode">کدملی</param>
    /// <param name="Email">ایمیل</param>
    /// <param name="PaymentId">کلید بانک</param>
    /// <param name="Captcha">تصویر امنیتی</param>
    /// <param name="Chair">صندلی های خریداری شده</param>
    /// <param name="Admin">مشخص کننده این است که از سمت مدیریت خرید کرده است یا کاربر</param>
    /// <returns></returns>
    readonly object locker = new object();
    [WebMethod(EnableSession = true)]
    public resualtSave TS0003(string Discount, Int16? PaymentType, int EventId, int EventDayId, int BlockId, string CustomerInfo, int? PaymentId, string Captcha, List<int> Chair, bool Admin, int? PriceId, int? Count, bool BuyType, Int16 PrintType, byte BuyStatusForMe, byte CheckForRequiredNationCode, string InternationalNumber, string CreditPaymentDescription)
    {

        if (Admin == true)
            if (HttpContext.Current.Session["Admin"] == null)
                return null;

        resualtSave resualt = new resualtSave();
        try
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(CustomerInfo);
            XmlNodeList itemNodes = doc.SelectNodes("//root/Item");
            DataTable MobileFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "MobileFormat" });
            DataRow[] dtMobileFormat = MobileFormat.Select("Value1=True");
            //if (dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
            //{
            //    string str = Mobile.Replace(" ", String.Empty);
            //    if(str.Contains()
            //    Mobile = "0"+ str.Substring(3, Mobile.Length-3);
            //}
            //else
            if (dtMobileFormat[0]["Value"].ToString() == "2")
            {

                System.Globalization.CultureInfo c = new System.Globalization.CultureInfo(CultureInfo.CurrentCulture.Name);
                var ri = new RegionInfo(c.Name);
                string countryAbbrivation = ri.TwoLetterISORegionName;
                string isoCountryCode = Helper.getCountryCode(countryAbbrivation);
                foreach (XmlNode itemNode in itemNodes)
                {

                    XmlNode CustomerMobile = itemNode.SelectSingleNode("CustomerMobile");
                    if (CustomerMobile.FirstChild != null)
                    {
                        string str = CustomerMobile.FirstChild.Value.Replace(" ", String.Empty);
                        CustomerMobile.FirstChild.Value = "0" + str.Substring(isoCountryCode.Length, str.Length - isoCountryCode.Length);
                    }
                }



            }

            if (BuyType == true)
                if (PriceId == null || Count == null)
                    throw (new Exception(Resources.Resource.FilingInfo));

            //if ((string.IsNullOrEmpty(NationalCode) && CheckForRequiredNationCode == 1) || string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(Mobile))
            //{
            //    throw (new Exception("پر کردن اطلاعات ستاره دار الزامی می باشد"));
            //}


            //if ((!System.Text.RegularExpressions.Regex.IsMatch(Mobile, @"09[0-9]{9}") || Mobile.Length != 11) && (InternationalNumber == "0")) //InternationalNumber=="0" فرمت رسمی کشور
            //    throw (new Exception("فرمت موبایل صحیح نمی باشد"));


            foreach (XmlNode itemNode in itemNodes)
            {
                var dtinfo = ReservationSetting.SelectAll(null, null, null);
                var IsRequired = false;
                foreach (DataRow row in dtinfo.Rows)
                {
                    string CurName = "Customer" + row["FieldName"].ToString();

                    if (itemNode.SelectSingleNode(CurName) != null)
                    {
                        if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        {
                            if (string.IsNullOrEmpty(itemNode.SelectSingleNode(CurName).FirstChild.Value) || itemNode.SelectSingleNode(CurName).FirstChild.Value == "undefined")
                                IsRequired = true;
                        }

                        //if (CustomerNationalCode.FirstChild != null && (string.IsNullOrEmpty(CustomerNationalCode.FirstChild.Value) && CheckForRequiredNationCode == 1) || string.IsNullOrEmpty(CustomerName.FirstChild.Value) || string.IsNullOrEmpty(CustomerFamily.FirstChild.Value))
                        //{
                        //    throw (new Exception(Resources.Resource.FilingInfo));
                        //}
                    }

                    //i.IsMandatory = Boolean.Parse(row["IsMandatory"].ToString());

                }
                if (IsRequired)
                    throw (new Exception(Resources.Resource.FilingInfo));

                XmlNode CustomerMobile = itemNode.SelectSingleNode("CustomerMobile");
                //XmlNode CustomerNationalCode = itemNode.SelectSingleNode("CustomerNationalCode");
                XmlNode CustomerEmail = itemNode.SelectSingleNode("CustomerEmail");
                if (ConfigurationManager.AppSettings["Master"].ToString() != "Temp192Master" && ConfigurationManager.AppSettings["Master"].ToString() != "Temp215Master" && ConfigurationManager.AppSettings["Master"].ToString() != "Temp228Master")
                    if (CustomerMobile != null && CustomerMobile.FirstChild != null && ((!System.Text.RegularExpressions.Regex.IsMatch(CustomerMobile.FirstChild.Value, @"09[0-9]{9}") || CustomerMobile.FirstChild.Value.Length != 11) && (InternationalNumber == "0")))//InternationalNumber=="0" فرمت رسمی کشور
                        throw (new Exception(string.Format(Resources.Resource.CheckFortmat, Resources.Resource.Mobile)));

                if (CustomerEmail != null && CustomerEmail.FirstChild != null)
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(CustomerEmail.FirstChild.Value, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
                        //([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)
                        throw (new Exception(string.Format(Resources.Resource.CheckFortmat, Resources.Resource.Email)));
                }

               
            }

            



            if (Captcha.ToLower() != Session["captcha"].ToString().ToLower())
                throw (new Exception(Resources.Resource.CaptchaError));

            if (BuyType == false)
                if (Chair.Count() == 0)
                    throw (new Exception(Resources.Resource.BasketIsEmpty));

            string chairSeat = "<r>";
            foreach (var item in Chair)
            {
                chairSeat += "<it><id>" + item + "</id></it>";
            }
            chairSeat += "</r>";
            string Ip = GetIPAddress();

            string Message = null;
            DataRow dt = null;


            if (Admin == true)
            {
                //خرید با انتخاب صندلی
                if (BuyType == false)
                {

                    dt = ConcertTicket.InsertRowAdminWithChair(Function.GetNullString(Discount), Convert.ToInt16(PaymentType), Ip, "", Convert.ToInt32(HttpContext.Current.Session["Admin"]), Chair.Count, EventId, EventDayId, BlockId, CustomerInfo, PaymentId, chairSeat, CreditPaymentDescription, ref Message);
                }
                else
                    dt = ConcertTicket.InsertRowAdminLessChair((int)PriceId, Function.GetNullString(Discount), Convert.ToInt16(PaymentType), Ip, "", Convert.ToInt32(HttpContext.Current.Session["Admin"]), (int)Count, EventId, EventDayId, BlockId, CustomerInfo, PaymentId, PrintType.ToString() == "0" ? false : true, CreditPaymentDescription, ref Message);


            }
            else
            {     // PaymentType = 1; این خط مربوط به زمانی  بود که کاربر فقط از طریق خرید آنلاین هزینه را پرداخت می کرد با اضافه شده خرید با فیش این خط حذف می شود
                  //خرید با انتخاب صندلی

                int? UserId = null;
                if (HttpContext.Current.Session["UserId"] != null)
                {
                    string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
                    UserId = Function.GetIntegerValue(info[0]);
                }

                if (BuyType == false)
                {


                    lock (locker)
                    {

                        if (ConcertTicket.CheckStatusChair(new object[] { "EventId", EventId.ToString(), "EventDayId", EventDayId.ToString(), "BlockId", BlockId.ToString(), "Chair", chairSeat }))
                        {
                            dt = ConcertTicket.InsertRowSaveWithChair(Function.GetNullString(Discount), Convert.ToInt16(PaymentType), Ip, "", UserId, Chair.Count, EventId, EventDayId, BlockId, CustomerInfo, PaymentId, chairSeat, BuyStatusForMe, ref Message);//, BuyStatusForMe
                        }
                        else
                            Message = "صندلی های انتخابی شما توسط شخص دیگر خرید یا رزرو شده است جهت مشاهده دکمه ویرایش را بزنید";

                    }
                }
                else
                    dt = ConcertTicket.InsertRowLessChair(Function.GetNullString(Discount), Convert.ToInt16(PaymentType), (int)PriceId, Ip, "", UserId, (int)Count, EventId, EventDayId, BlockId, CustomerInfo, PaymentId, PrintType.ToString() == "0" ? false : true, BuyStatusForMe, ref Message);



            }


            if (!string.IsNullOrEmpty(Message))
                throw (new Exception(Message));

            if (dt != null)
                OnlinePayment(dt, resualt, (Int16)PaymentType);


            if (Message != "")
                throw (new Exception(Message));


        }
        catch (Exception ex)
        {

            resualt.Message = ex.Message;

        }

        return resualt;

    }

    public class Radif
    {
        public string Name { get; set; }//عنوان ردیف //RowCaption in ChairHall

        public List<Chair> Chair { get; set; }

    }


    public class InfoChair
    {

        public List<ListPrice> Price { get; set; }

        public List<Radif> ShowChairInfo { get; set; }

        public string BlockImageName { get; set; }

        public bool Possibilityofactivitie { get; set; }
    }
    public class Customerclass
    {

        public string FieldName { get; set; }

        public bool IsMandatory { get; set; }
        public string UserShowText { get; set; }
        public string Description { get; set; }
    }
    public class CustomerInfo
    {

        public List<Customerclass> infocustom { get; set; }


    }

    public class Sans
    {
        public string Name { get; set; }//عنوان سانس //sansTime in HallSans

        public int HallsansId { get; set; }
        public List<HallSansDate> HallSansDate { get; set; }

    }

    public class InfoHallSansDate
    {

        public string HallName { get; set; }
        public int MinSession { get; set; }
        public int MaxSession { get; set; }
        public string PriceType { get; set; }
        public List<Sans> ShowDateInfo { get; set; }


    }


    #endregion
    #region GetCustomerInfo
    [WebMethod()]
    public CustomerInfo TS0008()
    {

        CustomerInfo info = new CustomerInfo();
        List<Customerclass> lst = new List<Customerclass>();

        var dtinfo = ReservationSetting.SelectAll(null, null, null);
        foreach (DataRow row in dtinfo.Rows)
        {
            Customerclass i = new Customerclass();
            i.FieldName = row["FieldName"].ToString();
            i.IsMandatory = Boolean.Parse(row["IsMandatory"].ToString());
            i.UserShowText = row["UserShownText"].ToString();
            i.Description = row["Description"].ToString();
            lst.Add(i);
        }
        info.infocustom = lst;
        return info;
    }
    #endregion

    #region Check Code Takhfif
    [WebMethod(EnableSession = true)]
    public resualtDiscount TS0005(int EventId, int EventDayId, int BlockId, string Code, bool Admin, List<int> Chair, int? PriceId, int? Count, bool BuyType)
    {

        if (Admin == true)
            if (HttpContext.Current.Session["Admin"] == null)
                return null;

        if (BuyType == true)
            if (PriceId == null || Count == null)
                throw (new Exception("پر کردن اطلاعات ستاره دار الزامی می باشد"));

        string Msg = null;

        string chairSeat = "";
        if (BuyType == false)
        {
            chairSeat = "<r>";
            foreach (var item in Chair)
            {
                chairSeat += "<it><id>" + item + "</id></it>";
            }
            chairSeat += "</r>";

        }
        DataTable dt = new DataTable();
        dt = Portal.Event.CkeckDiscount(Count, BuyType, PriceId, chairSeat, Code, EventId, EventDayId, BlockId, ref Msg, Function.GetIntegerValue(Session["Admin"]));

        resualtDiscount res = new resualtDiscount();
        res.ErrorMessage = Msg;
        if (dt.Rows.Count > 0)
            if (dt.Rows[0]["PriceWithDescount"].ToString() != "")
                res.Price = Convert.ToInt32(dt.Rows[0]["PriceWithDescount"].ToString());

        return res;


    }

    #endregion Check Code Takhfif

    [WebMethod(EnableSession = true)]
    public LoginUserInfo GetLoginUserInfo()
    {
        LoginUserInfo res = new LoginUserInfo();

        if (Session["UserId"] != null && Session["UserId"].ToString() != "0")
        {
            string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');
            string UserId = info[0];
            DataTable dt = Portal.CustomerDetail.SelectRowByUserId(Int32.Parse(UserId));
            if (dt != null && dt.Rows.Count > 0)
            {
                if(dt.Rows[0]["Name"].ToString().Length>0)
                res.Name = dt.Rows[0]["Name"].ToString();
                if (dt.Rows[0]["LastName"].ToString().Length > 0)
                    res.LastName = dt.Rows[0]["LastName"].ToString();
            }
            else
                res.Name = res.LastName = "";
            DataTable MobileFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "MobileFormat" });
            DataRow[] dtMobileFormat = MobileFormat.Select("Value1=True");
            if (dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
            {
                if(dt.Rows[0]["Mobile"].ToString().Length>0)
                res.Mobile = dt.Rows[0]["Mobile"].ToString();
            }
            else
            {

                System.Globalization.CultureInfo c = new System.Globalization.CultureInfo(CultureInfo.CurrentCulture.Name);
                var ri = new RegionInfo(c.Name);
                string countryAbbrivation = ri.TwoLetterISORegionName;
                string isoCountryCode = Helper.getCountryCode(countryAbbrivation);
                res.Mobile = isoCountryCode + ((dt.Rows[0]["Mobile"].ToString().Length > 0) ? dt.Rows[0]["Mobile"].ToString().Substring(1, dt.Rows[0]["Mobile"].ToString().Length - 1) : "");
            }
            if(dt.Rows[0]["NationalCode"].ToString().Length>0)
            res.NationalCode = dt.Rows[0]["NationalCode"].ToString();
            res.Email = dt.Rows[0]["Email"].ToString();

        }
        else if (HttpContext.Current.Session["Admin"] != null)
        {
            string AdminId = HttpContext.Current.Session["Admin"].ToString();
            DataTable dt = Portal.User.SelectRow(Int32.Parse(AdminId));
            if(dt.Rows[0]["Name"].ToString().Length>0)
            res.Name = dt.Rows[0]["Name"].ToString();
            if(dt.Rows[0]["LastName"].ToString().Length>0)
            res.LastName = dt.Rows[0]["LastName"].ToString();
            DataTable MobileFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "MobileFormat" });
            DataRow[] dtMobileFormat = MobileFormat.Select("Value1=True");
            if (dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
            {
                if(dt.Rows[0]["Mobile"].ToString().Length>0)
                res.Mobile = dt.Rows[0]["Mobile"].ToString();
            }
            else
            {

                System.Globalization.CultureInfo c = new System.Globalization.CultureInfo(CultureInfo.CurrentCulture.Name);
                var ri = new RegionInfo(c.Name);
                string countryAbbrivation = ri.TwoLetterISORegionName;
                string isoCountryCode = Helper.getCountryCode(countryAbbrivation);
                res.Mobile = isoCountryCode + dt.Rows[0]["Mobile"].ToString().Substring(1, dt.Rows[0]["Mobile"].ToString().Length - 1);
            }

            //res.NationalCode = dt.Rows[0]["NationalCode"].ToString();
            //res.Email = dt.Rows[0]["Email"].ToString();

        }
        return res;

    }


    public class ListPrice
    {
        public string ClassName { get; set; }
        public string ChairTypeName { get; set; }
        public string Price { get; set; }
        public string BlockChairName { get; set; }
        public bool IsShowChair { get; set; }
        public bool IsAdmin { get; set; }
    }

    public class LoginUserInfo
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string NationalCode { get; set; }
        public string Email { get; set; }
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public  List<object> GetTypeOfCarOptions()
    {
        DataTable dtFields = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumTypeOfCar));
        var list = new List<object>();

        foreach (DataRow dr in dtFields.Rows)
        {
            list.Add(new
            {
                Id = dr["Id"].ToString(),
                Desc = dr["Desc"].ToString()
            });
        }

        return list;
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public List<object> GetTypeOfSokht()
    {
        DataTable dtFields = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.TypeOfSokht));
        var list = new List<object>();

        foreach (DataRow dr in dtFields.Rows)
        {
            list.Add(new
            {
                Id = dr["Id"].ToString(),
                Desc = dr["Desc"].ToString()
            });
        }

        return list;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public  List<object> GetCompanyOfCarOptions()
    {
        DataTable dtFields = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.CompanyOfCar));
        var list = new List<object>();

        foreach (DataRow dr in dtFields.Rows)
        {
            list.Add(new
            {
                Id = dr["Id"].ToString(),
                Desc = dr["Desc"].ToString()
            });
        }

        return list;
    }

    [WebMethod]
    [ScriptMethod(UseHttpGet = false)]
    public static string UploadFiles()
    {
        try
        {
            HttpContext context = HttpContext.Current;

            // مسیر ذخیره‌سازی فایل‌ها
            string uploadPath = context.Server.MapPath("~/Upload/FileUpload/");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            foreach (string key in context.Request.Files)
            {
                HttpPostedFile file = context.Request.Files[key];
                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string savePath = Path.Combine(uploadPath, fileName);
                    file.SaveAs(savePath);
                }
            }

            return "OK"; // یا می‌توانی JSON بازگردانی کنی
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }


    //[WebMethod(EnableSession = true)]
    //public  void UpdateCaptchaText()
    //{
    //    var GuID = Guid.NewGuid().ToString().Substring(0, 6);

    //    while (GuID == Guid.Empty.ToString())
    //        GuID = Guid.NewGuid().ToString().Substring(0, 6);

    //    HttpContext.Current.Session["captcha"] = GuID;

    //}

}
