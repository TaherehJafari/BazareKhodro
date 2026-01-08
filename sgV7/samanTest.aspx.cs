using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class samanTest : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            string callbackPage = "";
            string domain = "Ticket3.aspx";
            callbackPage = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=18032";
           
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            NameValueCollection n = new NameValueCollection();

            n.Add("action", "token");
            n.Add("TerminalId", "14820329");
            n.Add("Amount", "10000");
            n.Add("ResNum", "18032");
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
                Label1.Text = results.status+"  "+results.errorCode+"  "+results.token;
                Response.Redirect("https://sep.shaparak.ir/OnlinePG/SendToken?token=" + results.token);
               Label1.Text+= "https://sep.shaparak.ir/OnlinePG/SendToken?token=" + results.token;
               // resualt.BankType = 8;
                //resualt.Param = results.token;
                //resualt.Url = "https://sep.shaparak.ir/OnlinePG/SendToken?token=" + results.token;


            }
            else
                throw (new Exception(" خطا  " + results.errorDesc));
        }
        catch (Exception err)
        {

            throw (new Exception(" خطا در اتصال کد خطا " + err.Message));

        }
    }
    public class SamanTokenOutput
    {
        public string status { get; set; }
        public string token { get; set; }
        public string errorCode { get; set; }
        public string errorDesc { get; set; }

    }
}