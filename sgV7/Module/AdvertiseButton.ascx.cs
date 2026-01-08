using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_AdvertiseButton : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    { 
        if (!IsPostBack)
        {
            hfIsLogedIn.Value = (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty) ? "1" : "0";

            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "SiteAdvertising", true);
            if (dt != null && dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Value1"].ToString() == "WithoutRegister")
                    hfRedirect.Value = "1";
                else
                    hfRedirect.Value = "0";
            }

            //ucRegistration.SuccessRedirect = false;
            ucLogin.IsPopup = true;
            ucLogin.IsLoginPage = 1;
            HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode("NewAdvertise.aspx"));
            MyCookie.Expires = DateTime.Now.AddHours(1);
            Response.Cookies.Add(MyCookie);
        }
    }
}