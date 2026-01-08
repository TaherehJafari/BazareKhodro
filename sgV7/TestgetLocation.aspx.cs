using HtmlAgilityPack;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class TestgetLocation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
        ServicePointManager.Expect100Continue = true;
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls |
                                       SecurityProtocolType.Tls11 |
                                       SecurityProtocolType.Tls12;


        using (var client = new WebClient() {Encoding=Encoding.UTF8 })
        {
            client.Headers.Clear();
            client.Headers.Add("Api-Key", "service.a4142174a6e84214965b6f7defb6f18c");
            var json = client.DownloadString("https://api.neshan.org/v5/reverse?lat=32.63282378955757&lng=51.69403890895763");
            var results = JsonConvert.DeserializeObject<WebServiceOutput>(json);
            string[] state = results.state.Split(' ');
            string Ostan = state[1];

        }
        //ScriptManager.RegisterStartupScript(Page, GetType(), "Javascript", "javascript:FUNCTIONNAME(); ", false);
        //string ss = hflat.Value;


        //var request = (HttpWebRequest)WebRequest.Create("https://api.neshan.org/v5/reverse?lat=32.632814946011436&lng=51.69401430575203");
        //request.Headers.Add("Api-Key", "service.a4142174a6e84214965b6f7defb6f18c");
        //request.ContentType = "application/json";
        //string res = "";
        //using (var response = (HttpWebResponse)request.GetResponse())
        //{
        //    var encoding = Encoding.GetEncoding(response.ContentType);

        //    using (var responseStream = response.GetResponseStream())
        //    using (var reader = new StreamReader(responseStream, encoding))
        //        res = reader.ReadToEnd();
        //}

        //HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://api.neshan.org/v5/reverse?lat=32.632814946011436&lng=51.69401430575203");
        //request.Headers.Clear();
        //request.Headers.Add("Api-Key", "service.a4142174a6e84214965b6f7defb6f18c");
        //request.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip,deflate");
        //request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
        //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        //if (response.StatusCode == HttpStatusCode.OK)
        //{
        //    Stream receiveStream = response.GetResponseStream();
        //    StreamReader readStream = null;

        //    if (response.CharacterSet == null)
        //    {
        //        readStream = new StreamReader(receiveStream);
        //    }
        //    else
        //    {
        //        readStream = new StreamReader(receiveStream, Encoding.GetEncoding(response.CharacterSet));
        //    }

        //    string data = readStream.ReadToEnd();

        //    response.Close();
        //    readStream.Close();

        //    document.LoadHtml(data);
        //}
        //using (var client = new HttpClient())
        //{
        //    client.BaseAddress = new Uri("https://api.neshan.org/");
        //    client.DefaultRequestHeaders.Accept.Clear();
        //    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //    client.DefaultRequestHeaders.Add("Api-Key", "service.a4142174a6e84214965b6f7defb6f18c");
        //    var actionurl = "https://api.neshan.org/v5/reverse?lat=32.632814946011436&lng=51.69401430575203";
        //    HttpResponseMessage response2 = client.

        //}
        //Task<string> task = CallWebAPIAsync();
        //task.Wait();
        //string[] value = { };
        //var x = task.Result;
        //if (x != "")
        //{
        //}

        //string authInfo = "info@sepahangostar.com" + ":" + "Sepahan2349988!";
        //authInfo = Convert.ToBase64String(Encoding.Default.GetBytes(authInfo));
        // HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://api.neshan.org/v5/reverse?l32.632814946011436&lng=51.69401430575203");
        //request.Headers.Add(HttpRequestHeader.AcceptEncoding, "Api-Key,service.a4142174a6e84214965b6f7defb6f18c");
        //request.Headers.Add(HttpRequestHeader.Authorization, "Basic " + authInfo);
        //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        //if (response.StatusCode == HttpStatusCode.OK)
        //{
        //}
        //Stream receiveStream = response.GetResponseStream();
        //StreamReader readStream = null;

        //if (response.CharacterSet == null)
        //{
        //    readStream = new StreamReader(receiveStream);
        //}
        //else
        //{
        //    readStream = new StreamReader(receiveStream, Encoding.GetEncoding(response.CharacterSet));
        //}

        //string data = readStream.ReadToEnd();

        //response.Close();
        //readStream.Close();

        //document.LoadHtml(data);
        //}
        //    ServicePointManager.Expect100Continue = true;
        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //NameValueCollection n = new NameValueCollection();
        //n.Add("lat", "35.7269"); //برای درگاه آقای پرداخت باید روی pricetoman باشد و برای بقیه روی priceriyal
        //n.Add("lng", "51.3335");
        // WebClient client = new WebClient();
        //client.Headers["User-Agent"] = "Mozilla/5.0 (Windows; U; Windows NT 6.0; en-US; rv:1.9.2.6) Gecko/20100625 Firefox/3.6.6 (.NET CLR 3.5.30729)";
        //client.Headers["Accept"] = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
        //client.Headers["Accept-Language"] = "en-us,en;q=0.5";
        //client.Headers["Api-Key"] = "service.a4142174a6e84214965b6f7defb6f18c";
        ////client.Headers["Accept-Encoding"] = "gzip,deflate";
        ////client.Headers["Accept-Charset"] = "ISO-8859-1,utf-8;q=0.7,*;q=0.7";
        //byte[] responseArray = client.UploadValues("https://api.neshan.org/v5/reverse", n);
        //string result = System.Text.Encoding.UTF8.GetString(responseArray);



    }

        static async Task<string> CallWebAPIAsync()
        {
            string result = "";
            using (var client = new HttpClient())
            {

            client.BaseAddress = new Uri("https://api.neshan.org/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Api-Key", "service.a4142174a6e84214965b6f7defb6f18c");
            var actionurl = "https://api.neshan.org/v5/reverse?lat=32.633&lng=51.694";
            HttpResponseMessage response2 = await client.GetAsync(actionurl);
           
            if (response2.IsSuccessStatusCode)
                    {
                        try
                        {

                    WebServiceOutput employee = await response2.Content.ReadAsAsync<WebServiceOutput>();
                           

                        }
                        catch (Exception e)
                        {

                        }

                    }
                    else
                    {
                        //return Json(new { error = response2.StatusCode }, JsonRequestBehavior.AllowGet);
                        Console.WriteLine("Internal server Error" + response2.StatusCode);
                    }


               

            }
            return result;
        }


    public class WebServiceOutput
    {
        public string status { get; set; }
        public string neighbourhood { get; set; }
        public string municipality_zone { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public bool in_traffic_zone { get; set; }
        public bool in_odd_even_zone { get; set; }
        public string route_name { get; set; }
        public string route_type { get; set; }
        public string place { get; set; }
        public string formatted_address { get; set; }
        public string village { get; set; }
        public string county { get; set; }

        public override string ToString()
        {
            return String.Format("status: {0}, neighbourhood: {1}, municipality_zone: {2},state: {3}, city: {4}, in_traffic_zone: {5},in_odd_even_zone: {6}, route_name: {7}, route_type: {8},place: {9}, formatted_address: {10}, village: {11},county: {12}", status, neighbourhood, municipality_zone, state, city, in_traffic_zone, in_odd_even_zone, route_name, route_type, place, formatted_address,village,county);
        }

    }
   

}