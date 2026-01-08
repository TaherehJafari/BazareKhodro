using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Specialized;
using System.Net;

public partial class nextpay : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        ServicePointManager.Expect100Continue = true;
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        NameValueCollection n = new NameValueCollection();

        n.Add("api_key", "e004c154-1cc5-4c6c-9fee-0d024c370189");
        n.Add("amount", "100000"); //برای درگاه آقای پرداخت باید روی pricetoman باشد و برای بقیه روی priceriyal
        n.Add("order_id", "85NX85s427");
        n.Add("callback_uri", "http://test.concertcenter.ir/callbacknextpaytest.aspx");

        WebClient client = new WebClient();
        client.Headers["Content-Type"] = "application/x-www-form-urlencoded";
        client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
        client.Headers["Accept-Language"] = "en-us,en;q=0.5";
        client.Headers["Accept-Encoding"] = "gzip,deflate";
        //client.Headers["Accept-Charset"] = "ISO-8859-1,utf-8;q=0.7,*;q=0.7";
        byte[] responseArray = client.UploadValues("https://nextpay.org/nx/gateway/token", n);
        string result = System.Text.Encoding.UTF8.GetString(responseArray);
        var results = JsonConvert.DeserializeObject<WebServiceOutput>(result);

       // https://nextpay.org/nx/gateway/payment/["trans_id"]
       // var client = new RestSharp.RestClient("https://nextpay.org/nx/gateway/token");
        //client.Timeout = -1;
        //var request = new RestRequest(Method.POST);
        //request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
        //request.AddParameter("api_key", "e004c154-1cc5-4c6c-9fee-0d024c370189");
        //request.AddParameter("amount", "74250");
        //request.AddParameter("order_id", "85NX85s427");
        //request.AddParameter("customer_phone", "09121234567");
        //request.AddParameter("custom_json_fields", "{ \"productName\":\"Shoes752\" , \"id\":52 }");
        //request.AddParameter("callback_uri", "callbacknextpaytest.aspx");
        //IRestResponse response = client.Execute(request);

        // Label1.Text = response.Content;
        //Console.WriteLine(response.Content);
    }
    public class WebServiceOutput
    {
        public string code { get; set; }
        public string trans_id { get; set; }
        public string amount { get; set; }
    }
}