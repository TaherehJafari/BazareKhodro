using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pasargadConfirm : System.Web.UI.Page
{
    public string invoiceId = "203011141";
    public class PasargadConfirmInput
    {
        public string invoice { get; set; }
        public string urlId { get; set; }

    }
    public class ConfirmInfo
    {
        public string invoice { get; set; }
        public string referenceNumber { get; set; }
        public string trackId { get; set; }
        public string maskedCardNumber { get; set; }
        public string hashedCardNumber { get; set; }
        public string requestDate { get; set; }
        public string amount { get; set; }

    }
    public class ConfrimOutput
    {

        public string resultMsg { get; set; }
        public int resultCode { get; set; }
        public ConfirmInfo data { get; set; }
    }
    public class AddressClass
    {
        public string urlId { get; set; }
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
    public class PasargalRole
    {

        public string authority { get; set; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        string baseUrl = "https://pep.shaparak.ir/dorsa1";

        var input = new PasargadTokenInput()
        {
            username = "ERP77065262",
            password = "7CH28s=lx8",

        };
        var token = mainMethod(baseUrl, "/token/GetToken", input);
        //////////////////////////////////////////////////////////////////////////////
        var PaymentInquiry = new PaymentInquiryInput()
        {
            invoiceId = invoiceId
        };
        var inquiryResult = PaymentInquiryMethod(baseUrl, "/api/payment/payment-inquiry", PaymentInquiry, token);
        if (inquiryResult.resultCode == 0 || inquiryResult.resultCode == 13031)
        {
            InquiryClass result = inquiryResult.data;
            var url = result.url;
            var TransactionReferenceID = result.referenceNumber;
            var inputConfirm = new PasargadConfirmInput()
            {
                invoice = invoiceId,
                urlId = url

            };
            var Request = VerifyMethod(baseUrl, "/api/payment/verify-transactions", inputConfirm,token);
            if (Request != null && (Request.resultCode == 0 || Request.resultCode == 13029))
            {

            }
        }
       
       

        //var clientMessage = new RestSharp.RestClient(baseUrl);
        //var requestmessage = new RestRequest("/api/payment/confirm-transactions", Method.POST);
        //requestmessage.AddHeader("Accept", "application/json");
        //requestmessage.AddHeader("content-type", "application/json");
        //requestmessage.AddHeader("authorization", "Bearer " + token);
        //string jsonContent = JsonConvert.SerializeObject(inputConfirm, Newtonsoft.Json.Formatting.Indented);
        //requestmessage.AddParameter("application/json", jsonContent, ParameterType.RequestBody);
        //var responsemessage = clientMessage.Execute(requestmessage);
        //var content = responsemessage.Content; // raw content as string  
        //var resultsMessage = JsonConvert.DeserializeObject<ConfrimOutput>(content);
        //Label1.Text = resultsMessage.resultMsg + "\n\r" + resultsMessage.resultCode;

    }
    private string mainMethod(string baseUrl, string url, object inputForSign)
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
    private InquiryOutput PaymentInquiryMethod(string baseUrl, string url, object inputForSign,string token)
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
        return resultsMessage;
        //if (resultsMessage.resultCode == 0)//موفقیت آمیز بودن دریافت توکن
        //    return resultsMessage.data.url+"~"+ resultsMessage.data.status;
        //else
        //    return "";


    }
    private VerifyOutput VerifyMethod(string baseUrl, string url, object inputForSign, string token)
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
        var resultsMessage = JsonConvert.DeserializeObject<VerifyOutput>(content);
        return resultsMessage;
        //if (resultsMessage.resultCode == 0)//موفقیت آمیز بودن دریافت توکن
        //    return resultsMessage.data.url+"~"+ resultsMessage.data.status;
        //else
        //    return "";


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
            return resultsMessage.data.urlId;
        }
        else
            return "";



    }
    public class PaymentInquiryInput
    {
        public string invoiceId { get; set; }
    }
    public class InquiryOutput
    {

        public string resultMsg { get; set; }
        public int resultCode { get; set; }
        public InquiryClass data { get; set; }
    }
    public class VerifyOutput
    {

        public string data { get; set; }
        public int resultCode { get; set; }
        public string resultMsg { get; set; }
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