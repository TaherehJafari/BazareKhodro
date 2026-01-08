using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Module_StatisticsHorizontal : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                //if (Session["Ip"] == null)
                //{
                //    Session["Ip"] = GetUserIP();
                //    Portal.Statistics.InsertRow();
                //}
                //if (Session["Admin"] == null)
                //{
                //    Portal.Statistics.InsertRow(Convert.ToInt16(Portal.EnumHelper.EnumTableType.AllVisitOfSite), new object[] { "Ip", GetUser_IP() });
                //}
                    DataTable dt = Portal.Statistics.SelectAll(Convert.ToInt16(Portal.EnumHelper.EnumTableType.AllVisitOfSite));
                    if (dt.Rows.Count > 0)
                    {
                        lblAll.Text = dt.Rows[0]["CountAll"].ToString();
                        lblYesterday.Text = dt.Rows[0]["Yesterday"].ToString();
                        lblToday.Text = dt.Rows[0]["Today"].ToString();
                       lblCountPortal.Text= dt.Rows[0]["CountUserBank"].ToString();
                     }
                    lblOnline.Text = Application["UserCount"].ToString();
                
            }
            catch
             {}
        }
        
    }
    //private string GetUserIP()
    //{
    //    string ipList = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

    //    if (!string.IsNullOrEmpty(ipList))
    //    {
    //        return ipList.Split(',')[0];
    //    }

    //    return Request.ServerVariables["REMOTE_ADDR"];
    //}
    protected string GetUser_IP()
    {
        string VisitorsIPAddr = string.Empty;
        if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
        {
            VisitorsIPAddr = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
        }
        else if (HttpContext.Current.Request.UserHostAddress.Length != 0)
        {
            VisitorsIPAddr = HttpContext.Current.Request.UserHostAddress;
        }
        return VisitorsIPAddr;
    }
}