using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default3 : System.Web.UI.Page
{
   

    protected void Page_Load(object sender, EventArgs e)
    {

       


    }




    protected void Button1_Click(object sender, EventArgs e)
    {
        //ServicePointManager.Expect100Continue = true;
        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //NameValueCollection n = new NameValueCollection();

        //n.Add("action", "token");
        //n.Add("TerminalId", "13698942"); 
        //n.Add("Amount", "120000");
        //n.Add("ResNum", "1qaz@WSX");
        //n.Add("RedirectUrl", "https://www.mytick8.com/");
        ////n.Add("CellNumber", "09139595872");

        //WebClient client = new WebClient();
        //client.Headers["Content-Type"] = "application/x-www-form-urlencoded";
        //client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
        //client.Headers["Accept-Language"] = "en-us,en;q=0.5";
        //client.Headers["Accept-Encoding"] = "gzip,deflate";
        //byte[] responseArray = client.UploadValues("https://sep.shaparak.ir/onlinepg/onlinepg", n);
        //string result = System.Text.Encoding.UTF8.GetString(responseArray);
        //var results = JsonConvert.DeserializeObject<SamanTokenOutput>(result);
        //if(results.status.ToString()=="1")
        //{
        //    Response.Redirect("https://sep.shaparak.ir/OnlinePG/SendToken?token=" + results.token);


        //}
        decimal ddd = decimal.Parse(TextBox1.Text);
    }
    public class SamanTokenOutput
    {
        public string status { get; set; }
        public string token { get; set; }
        
    }
}