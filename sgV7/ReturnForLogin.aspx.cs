using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using System.Data;
using Portal;
using System.Web.Services;

public partial class ReturnForLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString["ticket"] != null)
        {


            //try
            //{


            string t = Request.QueryString["ticket"];
            Task<string> task = CallWebAPIAsync(t);
            task.Wait();
            string[] value = { };
            var x = task.Result;
            if (x != "")
            {
                value = x.ToString().Split(',');

                if (value[0] != "0")
                {
                    Session.Clear();
                    if (value[2].Length > 0)//تاریخ تولد را وارد کرده بود
                    {
                        DateTime birthDay = new DateTime();
                        DateTime today = DateTime.Today;
                        birthDay = Convert.ToDateTime(value[2]);
                        TimeSpan age = today.Subtract(birthDay);
                        int year = age.Days / 360;
                         if (year >= 18)//اگر سن بزرگتر از 18 سال بود
                            Session.Add("UserId", value[0]);
                        else
                            Session.Add("Under18", "1");

                       
                    }
                    else
                        Session.Add("Under18", "0");

                }
                if (value.Count() > 1)
                {
                    if (value[1].Length > 0)   //http://www.shahrvandticket.ir
                    Response.Redirect("https://test.shahrvandticket.ir/" + value[1].Replace("'", ""), false);
                    else
                        Response.Redirect("https://test.shahrvandticket.ir/", false);
                }
                else
                    Response.Redirect("https://test.shahrvandticket.ir/", false);
            }
            else
                Response.Redirect("https://test.shahrvandticket.ir/", false);

            //catch {

            //}
        }

    }



    static async Task<string> CallWebAPIAsync(string tickt)
    {
        string result = "";
        using (var client = new HttpClient())
        {


            // client.BaseAddress = new Uri("https://profileapi.isfahan.ir/");
            client.BaseAddress = new Uri("https://profile.isfahan.ir/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            UserLogin userlogin = new UserLogin
            {
                username = "sepahangostar",
                password = "sepahanGostar@14%!**",
                serviceId = "230"
            };
            HttpResponseMessage response = await client.PostAsJsonAsync("https://profile.isfahan.ir/api/Account/UserLogin", userlogin);
            
            response.EnsureSuccessStatusCode();
            if (response.IsSuccessStatusCode)
            {

                ShortCitizenInfo shortcitizeninfo = await response.Content.ReadAsAsync<ShortCitizenInfo>();
                ShortCitizenInfodata data = shortcitizeninfo.data;
                var actionurl = "https://profile.isfahan.ir/api/Citzens/GetShortCitizenInfoByTicket?ticket=" + tickt;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", data.access_token);
                 HttpResponseMessage response2 = await client.GetAsync(actionurl);
                if (response2.IsSuccessStatusCode)
                {
                    try
                    {

                        Employee employee = await response2.Content.ReadAsAsync<Employee>();
                        data cinfo = employee.data;

                        DataTable userok = Portal.ShopUser.SelectUser(cinfo.nationCode, "", new object[] { "Type", 2,"Firstname",cinfo.firstName,"LastName",cinfo.lastName });//type=2 for login by shahrvand portal and check just username
                        if (userok != null && userok.Rows.Count != 0 && userok.Rows[0]["Id"].ToString() != string.Empty)
                        {
                            result = userok.Rows[0]["Id"].ToString() + "~" + cinfo.nationCode + "," + cinfo.returnUrl+","+cinfo.birthDate;

                        }
                        else//register
                        {
                            DataRow Dr_Save = null;
                            Dr_Save = ShopUser.InsertRow(cinfo.firstName, cinfo.lastName, cinfo.nationCode, null, Function.GetNullString(""), Function.GetNullString(cinfo.mobile), Function.GetNullString(""), Function.GetNullString(""),
                                       Function.GetNullString(""), true, DateTime.Now, "", null, -2, null, new object[] { "Id", 0, "AdminId", null,
                               "PrivateCod", null, "MarketerCode", null,
                               "Type", 1, "AccountNumber", null, "UserName", cinfo.nationCode, "NationalCode", cinfo.nationCode,
                               "BrithDayDate", null, "CampaignId", null});


                            if (Dr_Save != null)
                            {

                                result = Dr_Save["UserId"].ToString() + "~" + cinfo.nationCode + "," + cinfo.returnUrl + "," + cinfo.birthDate;
                            }
                        }
                        
                    }
                    catch (Exception e)
                    {

                    }

                }
                else
                {
                    //return Json(new { error = response2.StatusCode }, JsonRequestBehavior.AllowGet);
                    Console.WriteLine("Internal server Error"+ response2.StatusCode);
                }


            }
            else
            {
                // return Json(new { error = response.StatusCode }, JsonRequestBehavior.AllowGet);
                Console.WriteLine("Internal server Error");
            }

        }
        return result;
    }


    public class UserLogin
    {
        public string username { get; set; }
        public string password { get; set; }
        public string serviceId { get; set; }

    }


    public class data
    {
        
        public int citizenId { get; set; }
        public string gender { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string fatherName { get; set; }
        public string nationality { get; set; }

        public string nationCode { get; set; }
        //public object StrGender { get; set; }
        public string registerByService { get; set; }
        public int sabtStatus { get; set; }
        public string mobile { get; set; }
        
        public DateTime creationDate { get; set; }
      
        public DateTime? birthDate { get; set; }
        
        public DateTime? lastUpdateOnDate { get; set; }
        public bool personalPictureIsUploaded { get; set; }
        public string personalPictureUrl { get; set; }
        public int? personalPicture_Confirmed { get; set; }

        public string returnUrl { get; set; }
    }

    public class Employee
    {
        public data data { get; set; }
        public bool isSuccess { get; set; }
        public int statusCode { get; set; }
        public string messages { get; set; }
        public string errors { get; set; }
        
    }


    public class ShortCitizenInfo
    {
        public ShortCitizenInfodata data { get; set; }
        public string isSuccess { get; set; }
        public string statusCode { get; set; }
        public string messages { get; set; }
        public string errors { get; set; }
    }
    public class ShortCitizenInfodata
    {

        public string userId { get; set; }
        public string serviceId { get; set; }
        public string serviceName { get; set; }
        public string userName { get; set; }
        public string userAccountState { get; set; }
        public string lastLoggedIn { get; set; }
        public string createdOnDate { get; set; }
        public string roles { get; set; }
        public string displayName { get; set; }
        public string emailAddress { get; set; }
        public string emailVerification { get; set; }
        public string mobileNumber { get; set; }
        public string mobileNumberVerification { get; set; }
        public string organizationalUnit { get; set; }
        public string organization { get; set; }
        public string companyId { get; set; }
        public string companyName { get; set; }
        public string userCompanyAccountStatus { get; set; }
        public string rejectDesription { get; set; }
        public string permissions { get; set; }
        public string access_token { get; set; }
        public string refresh_token { get; set; }


    }





}