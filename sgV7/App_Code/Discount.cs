using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;

/// <summary>
/// Summary description for Discount
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
 [System.Web.Script.Services.ScriptService]
public class Discount : System.Web.Services.WebService {

    public Discount () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld() {
        return "Hello World";
    }

    [WebMethod]
    public string CreateCode()//ایجاد داینامیک کد ب شرط غیرتکراری بودن در دیتابیس
    {


        DataTable dt = DiscountCode.GetDynamicCod();

        if (dt.Rows.Count > 0)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

            Dictionary<string, object> row = new Dictionary<string, object>();

            row.Add("code", dt.Rows[0]["code"]);

            rows.Add(row);
            string s = serializer.Serialize(rows);
            return serializer.Serialize(rows);
        }
        else return "";
    }
    
}
