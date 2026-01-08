using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LogOut : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Session["UserId"] = null;
        //Application.Lock();
        //Application["UserCount"] = (((int)Application["UserCount"] - 1) <= 0 ? 1 : (int)Application["UserCount"] - 1);
        //Application.UnLock();
        // 1) پاک کردن Session سایت
        Session.Clear();
        Session.Abandon();

        // 2) حذف کوکی Session
        Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "")
        {
            Expires = DateTime.Now.AddDays(-1)
        });

        // 3) ریدایرکت به SSO Logout و برگشت به صفحه اصلی سایت
        //string redirectAfterSSO = "https://khodro.samandehi.org/Default.aspx"; // صفحه اصلی سایت
        //string ssoLogoutUrl = "https://isfsso.isfahan.ir/CitizenLogin/LogOut?ReturnUrl=" + HttpUtility.UrlEncode(redirectAfterSSO);
        //string redirectUrl = "https://khodro.samandehi.org/dashbord.aspx";
       // string clientId = "ghorfeh"; // مطابق داکیومنت SSO
        string redirectAfterSSO = "https://khodro.samandehi.org/Default.aspx"; // صفحه اصلی سایت خودت

        //string ssoLogoutUrl = "https://isfsso.isfahan.ir/CitizenLogin/LogOut?client-id="
        //                      + HttpUtility.UrlEncode(clientId)
        //                      + "&ReturnUrl=" + HttpUtility.UrlEncode(redirectAfterSSO);

        //Response.Redirect(ssoLogoutUrl, true);
         Response.Redirect(redirectAfterSSO, true);
    }

}
    


