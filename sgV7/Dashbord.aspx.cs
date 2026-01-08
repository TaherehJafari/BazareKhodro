using Newtonsoft.Json;
using Portal;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Post : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string code = null;

            // حالت 1: code مستقیم در QueryString
            if (!string.IsNullOrEmpty(Request.QueryString["code"]))
            {
                code = Request.QueryString["code"];
                // اینجا که رسیدیم، کد داریم -> میریم دیتا بگیریم
                var citizen = GetCitizenAllData(code);
                DataTable userok = Portal.ShopUser.SelectUser(
                    citizen.CitizenNationalCode,
                    "",
                    new object[] { "Type", 2, "Firstname", citizen.CitizenFirstName, "LastName", citizen.CitizenLastName }
                );

                string result = "";

                if (userok != null && userok.Rows.Count != 0 && userok.Rows[0]["Id"].ToString() != string.Empty)
                {
                    result = userok.Rows[0]["Id"].ToString() + "~" + citizen.CitizenNationalCode;
                }
                else
                {
                    // ثبت نام کاربر جدید
                    DataRow Dr_Save = ShopUser.InsertRow(
                        citizen.CitizenFirstName,
                        citizen.CitizenLastName,
                        citizen.CitizenNationalCode,
                        null,
                        Function.GetNullString(""),
                        Function.GetNullString(citizen.CitizenMobile),
                        Function.GetNullString(""),
                        Function.GetNullString(""),
                        Function.GetNullString(""),
                        true,
                        DateTime.Now,
                        "",
                        null,
                        -2,
                        null,
                        new object[] {
                    "Id", 0, "AdminId", null,
                    "PrivateCod", null, "MarketerCode", null,
                    "Type", 1, "AccountNumber", null,
                    "UserName", citizen.CitizenNationalCode,
                    "NationalCode", citizen.CitizenNationalCode,
                    "BrithDayDate", null, "CampaignId", null
                        });

                    if (Dr_Save != null)
                    {
                        result = Dr_Save["UserId"].ToString() + "~" + citizen.CitizenNationalCode;
                    }
                }

                // ذخیره در سشن
                Session["UserId"] = result;
                // ریدایرکت به صفحه اصلی یا هرجایی که خواستی
                Response.Redirect("/dashbord.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }

           
           
        }
    }
      

    private string GetToken()
    {
        string BaseUrl = "https://isfsso.isfahan.ir/";
        var URL = BaseUrl + "api/Authenticate/login";
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
        {
            return true;
        };

        var client = new RestSharp.RestClient(BaseUrl);
        var request = new RestRequest(URL, Method.POST);
        request.AddHeader("Accept", "application/json");
        request.AddHeader("Content-Type", "application/json");
        request.AddJsonBody(new { Username = "ghorfeh", Password = "@Aa123456" });
        var response = client.Execute(request);
        var content = response.Content;
        var resultsMessage = JsonConvert.DeserializeObject<FavaSSOTokenData>(content);
        return resultsMessage.token;
    }
    public FavaSSOCitizenData GetCitizenAllData(string Code)
    {
        var token = GetToken();
        string BaseUrl = "https://isfsso.isfahan.ir/";
        var URL = BaseUrl + "api/Citizens/GetCitizenInfo";
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
        {
            return true;
        };
        //var client = new RestClient(BaseUrl + "api/Citizens/GetCitizenInfo");
        var client = new RestSharp.RestClient(BaseUrl);
        var request = new RestRequest(URL, Method.POST);
        request.AddHeader("Authorization", "Bearer " + token);
        request.AlwaysMultipartFormData = true;
        request.AddParameter("code", Code);
        var response = client.Execute(request);
        var content = response.Content;
        var resultsMessage = JsonConvert.DeserializeObject<FavaSSOCitizenData>(content);
        return resultsMessage;
    }
    public class FavaSSOCitizenData
    {
        public string CitizenFirstName { get; set; }
        public string CitizenLastName { get; set; }
        public string CitizenFatherName { get; set; }
        public string CitizenNationalCode { get; set; }
        public bool CitizenGender { get; set; }
        public string CitizenBirthDate { get; set; }
        public string CitizenMobile { get; set; }
        public string CitizenMaritalStatusName { get; set; }
        public string CitizenCity { get; set; }
        public string CitizenFullAddress { get; set; }
        public string CitizenMainStreet { get; set; }
        public string CitizenSubStreet { get; set; }
        public string CitizenAlley { get; set; }
        public string CitizenPelak { get; set; }
        public string CitizenPostalCode { get; set; }
        public string CitizenFullName { get; set; }
        public string CitizenPic { get; set; }
    }

    private partial class FavaSSOTokenData
    {
        public string token { get; set; }
        public DateTime expiration { get; set; }
    }

}