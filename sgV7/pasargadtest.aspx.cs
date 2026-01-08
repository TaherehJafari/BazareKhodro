using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using RestSharp;
using RestClient;
using Newtonsoft.Json;
using System.Web;
using System.Xml;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using System.Collections.Specialized;

public partial class pasargadtest : System.Web.UI.Page
{
    string PrivateKey,XmlFile, Action="1003";
    public string invoiceId = "203011141";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            
            const string URL_GET_TOKEN = "https://pep.shaparak.ir/dorsa1";
            const string URL_Purchase = URL_GET_TOKEN+ "/api/payment/purchase";
            // string URL_CHECK_TRANSACTION = "https://pep.shaparak.ir/Api/v1/Payment/CheckTransactionResult";
            //const string URL_VERIFY_PAYMENT = "https://pep.shaparak.ir/Api/v1/Payment/VerifyPayment";
            //if (string.IsNullOrEmpty(PrivateKey))
            //{
            //    try
            //    {
            //        XmlDocument doc = new XmlDocument();
            //        doc.Load(XmlFile);
            //        PrivateKey = doc.OuterXml;
            //    }
            //    catch (Exception EX)
            //    {

            //    }
            //}
            var input = new PasargadTokenInput()
            {
                username = "ERP77065262",
                password = "7CH28s=lx8",

            };
            var token = GetToken(URL_GET_TOKEN, "/token/GetToken", input);
            var inputPurchase = new purchaseInput()
            {
                invoice= invoiceId,
                invoiceDate= "1403/05/24",
                amount= 5000,
                callbackApi= "https://reg.den.events/pasargadConfirm.aspx",
                serviceCode="8",
                serviceType= "PURCHASE",
                terminalNumber= "77057806"
            };
            string url = purchaseMethod(URL_GET_TOKEN, "/api/payment/purchase", inputPurchase, token);
            //string[] info = url.Split('~');
            //Label1.Text = url;
            Response.Redirect(url);

            //var PaymentInquiry = new PaymentInquiryInput()
            //{
            //    invoiceId = "203011134"
            //};
            //var urlid = PaymentInquiryMethod(URL_GET_TOKEN, "/api/payment/payment-inquiry", PaymentInquiry, token);
            //Label1.Text += "\n\r"+urlid;

        }
        catch (Exception ex)
        {
            //return ex.Message;
        }

    }
    private string PaymentInquiryMethod(string baseUrl, string url, object inputForSign, string token)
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
        var resultsMessage = JsonConvert.DeserializeObject<InquiryOutput>(content);
        if (resultsMessage.resultCode == 0)//موفقیت آمیز بودن دریافت توکن
            return resultsMessage.data.url;
        else
            return "";


    }
    public class PaymentInquiryInput
    {
        public string invoiceId { get; set; }
    }
    public class PasargalRole
    {

        public string authority { get; set; }
    }
    public class AddressClass
    {
        public string urlId { get;set; }
        public string url { get; set; }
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
    private string GetToken(string baseUrl,string url, object inputForSign)
    {
        var clientMessage = new RestSharp.RestClient(baseUrl);
        var requestmessage = new RestRequest(url, Method.POST);
        requestmessage.AddHeader("Accept", "application/json");
        requestmessage.AddHeader("content-type", "application/json");
        string jsonContent = JsonConvert.SerializeObject(inputForSign, Newtonsoft.Json.Formatting.Indented);
        requestmessage.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
        var responsemessage = clientMessage.Execute(requestmessage);
        var content = responsemessage.Content; // raw content as string  
        var resultsMessage = JsonConvert.DeserializeObject<PasargadTokenOutput>(content);
        if (resultsMessage.resultCode == 0)//موفقیت آمیز بودن دریافت توکن
            return resultsMessage.token;
        else
            return "";


    }
    private string purchaseMethod(string baseUrl, string url, object inputForSign, string token)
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
        if (resultsMessage.resultCode == 0)//موفقیت آمیز بودن دریافت توکن
        {
                 return resultsMessage.data.url;//+"~"+ resultsMessage.data.urlId;
        }
        else
            return "";


        //try
        //{

        //   // var client = new RestSharp.RestClient(baseUrl);
        //   // RestRequest request = new RestRequest(Method.POST);
        //   // object obj = inputForSign;
        //   // string output = JsonConvert.SerializeObject(obj);
        //   // //string sign = getSign(output);
        //   // //request.AddHeader("Sign", sign);
        //   //// request.AddJsonBody(obj);
        //   // var response = client.Execute(request);
        //   // string content = response.Content;
        //   // return content;
        //}
        //catch (Exception ex)
        //{
        //    return ex.Message;
        //}
    }
    public class InquiryOutput
    {

        public string resultMsg { get; set; }
        public int resultCode { get; set; }
        public InquiryClass data { get; set; }
    }
    public class InquiryClass
    {
        public int status { get; set; }
        public string trackId { get; set; }
        public string transactionId { get; set; }
        public int amount { get; set; }
        public string cardNumber { get; set; }
        public string invoice { get; set; }

        public string url { get; set; }
        public string referenceNumber { get; set; }
        public string requestDate { get; set; }
    }

}