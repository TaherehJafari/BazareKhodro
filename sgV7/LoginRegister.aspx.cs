using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LoginRegister : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["action"] == "logout")
        {
            Session.Clear();
            Session.Abandon();
            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "")
            {
                Expires = DateTime.Now.AddDays(-1)
            });
        }

        // ادامه ریدایرکت SSO
        string redirectUrl = "https://khodro.samandehi.org/dashbord.aspx";
        string clientId = "ghorfeh";
        int level = 3;

        string endurl = "https://isfsso.isfahan.ir/SystemAuth/Authorize?client_id="
            + clientId
            + "&aut_level=" + level
            + "&redirect_uri=" + HttpUtility.UrlEncode(redirectUrl);

        Response.Redirect(endurl);
    }

}