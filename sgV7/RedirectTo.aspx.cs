using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RedirectTo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request["ID"] != null && Request["ID"].ToString() != string.Empty)
        {
            DataTable dtRet = Campaign.SelectAll(null, null, new object[] { "Id", Request["Id"].ToString() });
            Response.Cookies["cCampaign"].Value = Request["ID"].ToString();
            Response.Cookies["cCampaign"].Expires = DateTime.Now.AddDays(1);

            CampaignIP.InsertRow(GetIpValue(), Request["ID"].ToString());

            Response.Redirect(dtRet.Rows[0]["Url"].ToString());
        }
        else
            Response.Redirect("Default.aspx");
    }


    private string GetIpValue()
    {
        string ipAdd = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (string.IsNullOrEmpty(ipAdd))
        {
            ipAdd = Request.ServerVariables["REMOTE_ADDR"];
        }
        return ipAdd;
    }
}