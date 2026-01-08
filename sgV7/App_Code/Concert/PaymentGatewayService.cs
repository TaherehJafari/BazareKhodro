using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using Tejarat;
using thawani;

namespace Portal
{
    public static class PaymentGatewayService
    {
        // ✅ پرداخت (ارسال کاربر به درگاه)
        public static resualtSave OnlinePaymentUniversal(DataRow dr, string callbackPage, string message)
        {
            resualtSave resualt = new resualtSave();
            try
            {
                if (dr == null)
                    throw new Exception("اطلاعات پرداخت یافت نشد.");

                int paymentType = Convert.ToInt32(dr["PaymentType"]);
                int bankId = Convert.ToInt32(dr["BankId"]);
                long price = Convert.ToInt64(dr["Amount"]);
                int idOrderPayment = Convert.ToInt32(dr["PaymentId"]);

                long priceRial = price;
                long priceToman = price;
                if (dr.Table.Columns.Contains("PriceType"))
                {
                    int priceType = Convert.ToInt32(dr["PriceType"]);
                    if (priceType == 2)
                        priceToman = price / 10;
                    else if (priceType == 1)
                        priceRial = price * 10;
                }

                callbackPage = HttpUtility.UrlEncode(callbackPage);

                if (paymentType != 1)
                {
                    resualt.BankType = 0;
                    resualt.Url = callbackPage;
                    resualt.Message = "پرداخت غیرآنلاین.";
                    return resualt;
                }

                switch (bankId)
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
                                   idOrderPayment,
                                   priceRial,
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
                        requestData.Amount = Convert.ToInt32(priceRial);
                        requestData.LoginAccount = dr["PinCode"].ToString();
                        requestData.OrderId = idOrderPayment;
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
                        //service.PinPaymentRequest(dr["PinCode"].ToString(), Convert.ToInt32(priceRial), idOrderPayment, callbackPage, ref authority, ref status);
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
                            tokenResponse tokenResp = service1.MakeToken(priceRial.ToString(), dr["PinCode"].ToString(), idOrderPayment.ToString(), idOrderPayment.ToString(), null, callbackPage, "خرید بلیت");
                            if (tokenResp.result == true)
                            {
                                resualt.BankType = 3;
                                resualt.Url = "https://ikc.shaparak.ir/tpayment/payment/Index";
                                resualt.Param = tokenResp.token + "," + dr["PinCode"].ToString() + "," + idOrderPayment.ToString();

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
                            n.Add("Amount", priceRial.ToString());
                            n.Add("ResNum", idOrderPayment.ToString());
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

                            int Status = zp.PaymentRequest(dr["PinCode"].ToString(), Convert.ToInt32(priceToman), " پرداخت مبلغ " + Convert.ToInt32(priceToman), "", "", callbackPage, out Authority);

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

                        string statusjaha = servicejahan.requestpayment(dr["PinCode"].ToString(), priceToman.ToString(), callbackPage, idOrderPayment.ToString(), "", "");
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
                            pgwPage += "?Amount=" + priceRial.ToString() + "&ResNum=" + idOrderPayment + "&MID=" + dr["PinCode"].ToString()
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
                            n.Add("amount", priceToman.ToString()); //برای درگاه آقای پرداخت باید روی priceToman باشد و برای بقیه روی priceriyal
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
                            //var price = priceRial; // مبلغ قابل پرداخت

                            var goodsReferenceId = ""; //اطلاعات بازگشتی از صفحه پرداخت

                            const string merchantGoodReferenceId = "";
                            string productId = idOrderPayment.ToString(); //کد محصول که برای خرید وچر اجباری می باشد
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
                                        requestParam.Amount = Convert.ToDecimal(priceRial);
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
                            n.Add("amount", priceToman.ToString()); //برای درگاه آقای پرداخت باید روی priceToman باشد و برای بقیه روی priceriyal
                            n.Add("order_id", idOrderPayment.ToString());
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
                            Task<string> task = CallWebAPIAsync(dr, idOrderPayment, Int32.Parse(priceRial.ToString()), callbackPage);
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
                                    invoice = idOrderPayment.ToString(),
                                    invoiceDate = date,
                                    amount = (int)priceRial,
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

                    default:
                        throw new Exception("بانک انتخابی پشتیبانی نمی‌شود.");
                }

                return resualt;
            }
            catch (Exception ex)
            {
                resualt.Message = "خطا در پرداخت: " + ex.Message;
                return resualt;
            }
        }

            
              
       
        // مدل‌های کمکی
        public class resualtSave
        {
            public string Message { get; set; }
            public string Url { get; set; }
            public string Param { get; set; }
            public int? BankType { get; set; }
            public string CodePardakht { get; set; }
        }
        public class PaymentResult
        {
            public bool Success { get; set; }
            public string RefNumber { get; set; }
            public string Message { get; set; }
            public int BankType { get; set; }
        }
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
        private static PasargadTokenOutput GetToken(string baseUrl, string url, object inputForSign)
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
        private static purchaseOutput purchaseMethod(string baseUrl, string url, object inputForSign, string token)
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
        #endregion
    }
}
