using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Module_Statistics : System.Web.UI.UserControl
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
                Portal.Statistics.InsertRow(Convert.ToInt16(Portal.EnumHelper.EnumTableType.AllVisitOfSite), new object[] { "Ip", GetUserIP() });
                
                DataTable dt = Portal.Statistics.SelectAll(Convert.ToInt16(Portal.EnumHelper.EnumTableType.AllVisitOfSite));
                if (dt.Rows.Count > 0)
                {
                    lblAll.Text = dt.Rows[0]["CountAll"].ToString();
                    lblYesterday.Text = dt.Rows[0]["Yesterday"].ToString();
                    lblToday.Text = dt.Rows[0]["Today"].ToString();
                }
                lblOnline.Text = Application["UserCount"].ToString();
            }
            catch
             {}
        }
        
    }
    private string GetUserIP()
    {
        string ipList = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipList))
        {
            return ipList.Split(',')[0];
        }

        return Request.ServerVariables["REMOTE_ADDR"];
    }
}