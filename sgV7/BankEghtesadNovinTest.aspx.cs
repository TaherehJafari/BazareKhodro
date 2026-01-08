using System;
using System.Web;
using System.Web.Services;


public partial class BankEghtesadNovinTest : System.Web.UI.Page
{
   
    protected void Page_Load(object sender, EventArgs e)
    {

        
    }

    public class resualtSave
    {
        public string Message { get; set; }
        public string Url { get; set; }
        public string Param { get; set; }
        public int? BankType { get; set; }
        public string CodePardakht { get; set; }

    }

    [WebMethod(EnableSession = true)]
    public static resualtSave TS0003()
    {

        resualtSave resualt = new resualtSave();
        string domain = "BankEghtesadNovinBack.aspx";

        string callbackPage = "";
        int IdOrderPayment = 1000525;

        var pId = Helper.ReserveNumber(1000, 9999).ToString();
        callbackPage = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + pId.ToString();

        try
        {

            var userName = "011321262"; //dr["PinCode"].ToString(); //نام کاربری اینترنتی که به پذیرنده اختصاص داده می شود
            var password = "belitbnd@0"; //dr["Password"].ToString(); //کلمه عبور مربوط به نام کاربری که به پذیرنده اختصاص داده می شود
            var terminalId = "11326909";//dr["Terminal"].ToString(); //شماره ترمینال پذیرنده مورد نظر 
            var merchantId = "011321262"; //شماره پذیرندگی
            var redirectUrl = callbackPage; //آدرس صفحه بازگشت
            var price = 200000; // مبلغ قابل پرداخت

            var goodsReferenceId = ""; //اطلاعات بازگشتی از صفحه پرداخت

            const string merchantGoodReferenceId = "";
            string productId = pId.ToString(); //کد محصول که برای خرید وچر اجباری می باشد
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


                        ////Get SessionId from Step1
                        var sessionId = loginResult.SessionId;
                        ////Step2----> GenerateTransactionDataToSign
                        var requestParam = new ir.shaparak.pna.RequestParam();
                        ////Make Required Params to Generate Transaction Data To Sign
                        var wsContext = new ir.shaparak.pna.WSContext
                        {
                            SessionId = sessionId,
                            UserId = userName,
                            Password = password
                        };

                        requestParam.WSContext = wsContext;
                        requestParam.TransType = ir.shaparak.pna.enTransType.enGoods;
                        requestParam.TransTypeSpecified = true;
                        requestParam.ReserveNum = productId; //Helper.ReserveNumber(1000, 9999).ToString();
                        requestParam.TerminalId = terminalId;
                        requestParam.Amount = Convert.ToDecimal(price);
                        requestParam.RedirectUrl = redirectUrl;
                        requestParam.MerchantId = merchantId;
                        requestParam.AmountSpecified = true;
                        requestParam.GoodsReferenceID = goodsReferenceId;
                        requestParam.MerchatGoodReferenceID = merchantGoodReferenceId;
                        requestParam.ProductId = productId;
                        ////Send Request to Generate Transaction Data to Sign 
                        var generateTransactionDataToSignResult = ipgPage.GenerateTransactionDataToSign(requestParam);
                        ////Get Generate Transaction Data to Sign Result from Step2
                        var resultGenerateTransactionDataToSign = generateTransactionDataToSignResult.Result;

                        if (resultGenerateTransactionDataToSign == "erSucceed")
                        {
                            //    resualt.BankType = 15;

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
                                    //resualt.Url = "https://pna.shaparak.ir/_ipgw_/payment/?Token=" + tokenResult.Token.ToString();
                                    resualt.Url = "https://pna.shaparak.ir/_ipgw_/payment/";
                                    //return Json(new
                                    //{
                                    //    token = tokenResult.Token,
                                    //    amount,
                                    //    reserveNum
                                    //});
                                }

                            }
                            catch (Exception ex)
                            {
                                var s = ex.ToString();
                                s += ex.StackTrace;
                                throw (new Exception("خطا در مرحله ساین" + "<br/>" + s));
                                
                            }
                        } //End of (ResultgenerateTransactionDataToSign == "erSucceed")
                        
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
        return resualt;
    }

     
}