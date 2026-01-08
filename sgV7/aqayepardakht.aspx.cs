using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;



public partial class aqayepardakht : System.Web.UI.Page
{
    const string baseUri = "'http://panel.aqayepardakht.ir/api/create/";
    protected void Page_Load(object sender, EventArgs e)
    {

        NameValueCollection n = new NameValueCollection ();
        n.Add("amount", "2000");
        n.Add("pin", "B5152C192A7645FF8A");
        n.Add("callback", "http://website.com/callback/22");

        n.Add("bank", "mellat");
        n.Add("description", "test");
        WebClient client = new WebClient();
        byte[] r= { };
        client.UploadValues("http://panel.aqayepardakht.ir/api/create", n);
        string result = System.Text.Encoding.UTF8.GetString(r);
        



            //string OrderId = new Random().Next(1000, int.MaxValue).ToString();
            //var amount = 1000;
            //var pin = "220722A6C466EC5399BA";
            //string domain = "Ticket.aspx";

            //string callbackPage = "";
            //callbackPage = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + OrderId;
            //var bank = "mellat";
            //var description = "تست";
            //var data = new
            //{
            //    amount,
            //    pin,
            //    callbackPage,
            //    bank,
            //    description,

            //};
            // Task<string> task = CallApi("http://panel.aqayepardakht.ir", data);
            //task.Wait();
            //var x = task.Result;

            //Uri u = new Uri("http://panel.aqayepardakht.ir/api/create");
            //var payload = "{\"amount\": 0}";
            ////,\"pin\": \"220722A6C466EC5399BA\",\"callback\": \"220722A6C466EC5399BA\",\"bank\": \"mellat\",\"description\": \"description\"
            //HttpContent c = new StringContent(payload, Encoding.UTF8, "application/json");
            //var t = Task.Run(() => PostURI(u, c));
            //t.Wait();
            //Response.Write(t.Result);
            //Response.Write(t.Id);
            //Response.Write(t.Result);




        }
    [WebMethod]
    public static void test(string name)
    {
        string param = name;
    }
    public static async Task<string> CallApi(string apiUrl, object value)
    {
        string Result = "";
        var amount = 1000;
        var pin = "220722A6C466EC5399BA";
        string domain = "Ticket.aspx";
        string OrderId = new Random().Next(1000, int.MaxValue).ToString();

        string callbackPage = "";
        callbackPage = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + OrderId;
        var bank = "mellat";
        var description = "تست";

        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        using (var client = new HttpClient())
        {

            var actionurl = "http://panel.aqayepardakht.ir/api/create?amount=5000&pin=220722A6C466EC5399BA&callback=http://shahrvandticket.ir/&bank=mellat&description=test";
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpResponseMessage response2 = await client.GetAsync(actionurl);
            if (response2.IsSuccessStatusCode)
            {
                var foo = response2.Content.ReadAsStringAsync().Result;
               // CitizenInfo employee = await response2.Content.ReadAsAsync<CitizenInfo>();
            }
            //var actionurl = "http://panel.aqayepardakht.ir/api/create";
            //client.BaseAddress = new Uri(actionurl);
            //client.DefaultRequestHeaders.Accept.Clear();
            //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //var payload = "{\"amount\": 5000}";

                //HttpContent c = new StringContent(payload, Encoding.UTF8, "application/json");
                //HttpResponseMessage response2 = await client.PostAsync(actionurl, c);
                //if (response2.IsSuccessStatusCode)
                //{
                //    var foo = response2.Content.ReadAsStringAsync().Result;
                //    CitizenInfo employee = await response2.Content.ReadAsAsync<CitizenInfo>();
                //}



        }
        return Result;
    }
    static async Task<string> PostURI(Uri u, HttpContent c)
    {
        var response = string.Empty;
        using (var client = new HttpClient())
        {
            HttpResponseMessage result = await client.PostAsync(u, c);
            if (result.IsSuccessStatusCode)
            {
                response = result.StatusCode.ToString();
            }
        }
        return response;
    }



    public class MovieInputModel
    {
        public float amount { get; set; }
        public string pin { get; set; }
        public string callback { get; set; }
        public string bank { get; set; }
        public string description { get; set; }
    }
    public class CitizenInfo
    {
        string TRANSID { get; set; }
    }

  
}

    