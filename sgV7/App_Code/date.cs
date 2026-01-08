using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for date
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
 [System.Web.Script.Services.ScriptService]
public class date : System.Web.Services.WebService {

    public date () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld() {
        return "Hello World";
    }

    [WebMethod(EnableSession = true)]
    public  string datetime()
    {
        PersianCalendar _PersianCalendar = new PersianCalendar();

        string Date = string.Format("{0}/{1}/{2}", _PersianCalendar.GetYear(DateTime.Now).ToString("0000"), _PersianCalendar.GetMonth(DateTime.Now).ToString("00"), _PersianCalendar.GetDayOfMonth(DateTime.Now).ToString("00"));
        string Time = string.Format("{0}:{1}:{2}", DateTime.Now.Hour.ToString("00"), DateTime.Now.Minute.ToString("00"), DateTime.Now.Second.ToString("00"));
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

        
        Dictionary<string, object> row = new Dictionary<string, object>();

        row.Add("date", Date);
        row.Add("time", Time);

        rows.Add(row);
        string s = serializer.Serialize(rows);
        return serializer.Serialize(rows);
    }

    [WebMethod(EnableSession = true)]
    public string datetimeWithName()
    {
        PersianCalendar _PersianCalendar = new PersianCalendar();

        //string Date = string.Format("{0}/{1}/{2}", _PersianCalendar.GetYear(DateTime.Now).ToString("0000"), _PersianCalendar.GetMonth(DateTime.Now).ToString("00"), _PersianCalendar.GetDayOfMonth(DateTime.Now).ToString("00"));
        string Time = string.Format("{0}:{1}:{2}", DateTime.Now.Hour.ToString("00"), DateTime.Now.Minute.ToString("00"), DateTime.Now.Second.ToString("00"));
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        string Date = Helper.GetFarsiDate(DateTime.Now, false);
        Dictionary<string, object> row = new Dictionary<string, object>();

        row.Add("date", Date);
        row.Add("time", Time);

        rows.Add(row);
        string s = serializer.Serialize(rows);
        return serializer.Serialize(rows);
    }
}
