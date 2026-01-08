using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Web.Services;
using System.Threading;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Collections;
using System.Net.Mail;
using System.Collections.Generic;
 
public partial class Register : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["Reg"] != null)
                ucRegistration.EditMode = Request["Reg"].ToString();

            lblHeader.Text = Resources.Resource.Register;
        }
    }

    [WebMethod]
    public static string GetCityList(string ProvinceID)
    {
        DataTable dtProvience = Province.SelectParent(Convert.ToInt32(ProvinceID));
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dtProvience.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dtProvience.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return serializer.Serialize(rows);
    }
}