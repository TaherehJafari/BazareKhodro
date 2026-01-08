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

public partial class ReturnForRegister : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["ticket"] != null)
        {
            Response.Write("ghdhdfhdhdhdhdfhfdhdfhdfhdfhd");
            string t = Request.QueryString["ticket"];
            Task<string> task = CallWebAPIAsync(t);
            task.Wait();
            var x = task.Result;
            string[] value = x.ToString().Split(',');
            Response.Write(value[0] + "               " + value[1]);
            Session.Clear();
            Session.Add("UserId", value[0]);
            Response.Redirect(value[1]);
        }

    }
    static async Task<string> CallWebAPIAsync(string tickt)
    {
        string result = "";
        using (var client = new HttpClient())
        {


            client.BaseAddress = new Uri("https://profile.isfahan.ir");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var request = new HttpRequestMessage(HttpMethod.Post, "https://profile.isfahan.ir/api/Authenticate/Authenticate");
            var byteArray = new UTF8Encoding().GetBytes("sepahangostar:sePahangostar!@#4");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
            var response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {

                string jsonString = await response.Content.ReadAsStringAsync();
                object responseData = JsonConvert.DeserializeObject(jsonString);
                var token = response.Headers.GetValues("Token").FirstOrDefault();
                var actionurl = "https://profile.isfahan.ir/api/Reservation/LoginByTicket?ticket=" + tickt;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Token", token);
                HttpResponseMessage response2 = await client.GetAsync(actionurl);
                if (response2.IsSuccessStatusCode)
                {
                    try
                    {
                        
                        //Employee employee = await response2.Content.ReadAsAsync<Employee>();
                        //CitizenInfo cinfo = employee.CitizenInfo;
                        //DataRow Dr_Save = null;
                        //Dr_Save = ShopUser.InsertRow(cinfo.FirstName, cinfo.LastName, cinfo.NationCode, null, Function.GetNullString(cinfo.EMail), Function.GetNullString(cinfo.Mobile), Function.GetNullString(cinfo.Phone), Function.GetNullString(cinfo.FullAddress),
                        //           Function.GetNullString(cinfo.PostalCode), true, DateTime.Now, "", null, -2, null, new object[] { "Id", 0, "AdminId", null,
                        //       "PrivateCod", null, "MarketerCode", null,
                        //       "Type", 1, "AccountNumber", null, "UserName", cinfo.NationCode, "NationalCode", cinfo.NationCode,
                        //       "BrithDayDate", null, "CampaignId", null});

                        //if (Dr_Save != null)
                        //{
                        //    result = Dr_Save["UserId"].ToString() + "~" + cinfo.NationCode + "," + cinfo.ReturnUrl;
                        //}
                    }
                    catch
                    { }

                }
                else
                {
                    //return Json(new { error = response2.StatusCode }, JsonRequestBehavior.AllowGet);
                    Console.WriteLine("Internal server Error");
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

    public class CitizenInfo
    {
        public object Result { get; set; }
        public int Citizen_ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public object FatherName { get; set; }
        public string NationCode { get; set; }
        public object StrGender { get; set; }
        public object MariageStatus { get; set; }
        public object StrMariageStatus { get; set; }
        public DateTime BirthDate { get; set; }
        public object EducationLevel { get; set; }
        public object StrEducationLevel { get; set; }
        public int Nationality { get; set; }
        public object RegisterByServiceId { get; set; }
        public object RegisterByServiceName { get; set; }
        public object Mobile { get; set; }
        public int EducationGroup { get; set; }
        public object EducationField { get; set; }
        public int JobGroup { get; set; }
        public object JobTitle { get; set; }
        public int City { get; set; }
        public object CityName { get; set; }
        public int Region { get; set; }
        public object FullAddress { get; set; }
        public object PostalCode { get; set; }
        public object Phone { get; set; }
        public object EMail { get; set; }
        public object Scan_MelliCard { get; set; }
        public object Scan_PersonalPicture { get; set; }
        public bool DataIsLock { get; set; }
        public object VerifyCode { get; set; }
        public bool CodeVerified { get; set; }
        public object ConfirmedCenterID { get; set; }
        public object ConfirmedDate { get; set; }
        public object Date_SabtConfirm { get; set; }
        public object Date_LastEdit { get; set; }
        public object EsfahancardCode { get; set; }
        public object EsfahancardCode_Date { get; set; }
        public object RegisteredCitizen { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreationDate { get; set; }
        public object SabtStatus { get; set; }
        public int Queue_ID { get; set; }
        public int GroupID { get; set; }
        public string ReturnUrl { get; set; }
    }

    public class Employee
    {
        public string Result { get; set; }
        public bool LoginState { get; set; }
        public CitizenInfo CitizenInfo { get; set; }
        public object GroupsInfo { get; set; }
    }




   
}