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
using System.Web.Script.Services;
using System.IO;
using Tejarat;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class ExpertiseOp : System.Web.Services.WebService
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
                string domain = "ExpertiseCallback.aspx";
                string callbackPage = "";
                int IdOrderPayment = Convert.ToInt32(dr["PaymentId"]);
                callbackPage = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?PaymentId=" + IdOrderPayment.ToString();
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
                    if (Convert.ToInt16(dr["PaymentType"]) == 7 )
                    {
                        resualt.BankType = 0;
                        resualt.Url = callbackPage;
                      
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

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public resualtSave StartExpertisePayment(
    int userId,
    int carDetailId,
    int paymentType,
    int bankId,
    long totalPrice,
    string expertiseItemsJson)
    {
        resualtSave resualt = new resualtSave();
        try
        {
            //  اجرای SP ثبت درخواست کارشناسی و پرداخت
            DataRow dr = ConcertTicket.ExpertiseRequestCreateFull(
                userId,
                carDetailId,
                totalPrice,
                paymentType,
                bankId,
                expertiseItemsJson
            );

            if (dr == null || dr.ItemArray.Count() == 0)
                throw new Exception("اطلاعات پرداخت ایجاد نشد.");
            int PaymentType = Convert.ToInt32(dr["PaymentType"]);
            if (dr != null)
                OnlinePayment(dr, resualt, (Int16)PaymentType);
            
            
        }
        catch (Exception ex)
        {
            resualt.Message = ex.Message;
        }
        return resualt;
    }
    

}
