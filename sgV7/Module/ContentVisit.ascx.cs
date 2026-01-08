using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_ContentVisit : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Portal.Statistics.InsertRow(TableType, new object[] { "Ip", GetUserIP(), "TableId", TableId, "UserId", Session[""] });

            DataTable dtRet = Portal.Statistics.SelectAll(TableType, new object[] { "TableId", TableId });
            if (dtRet.Rows.Count > 0)
                lblCount.Text = dtRet.Rows[0]["CountAll"].ToString(); 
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

    public Int16 TableType { get; set; }
    public int TableId { get; set; }
}