using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_CheckLoginUser : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {

          
            DataTable dtSettingLogin = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "LoginAndRegisterSetting" });
            if (dtSettingLogin.Rows[0]["Value"].ToString() == "1")//ورود و  عضویت به صورت عادی
            {
                divLocal.Visible = true;
                divportal.Visible = false;
                divLocalReg.Visible = true;
                divportalReg.Visible = false;
            }
            else //ورود و عضویت از طریق پرتال شهرداری
            {
                divportal.Visible = true;
                divLocal.Visible = false;
                divLocalReg.Visible = false;
                divportalReg.Visible = true;

            }
            ucRegistration.SuccessRedirect = false;
            DataTable dtSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "RegisterType" });
            if (dtSetting==null || dtSetting.Rows.Count==0 || dtSetting.Rows[0]["Value"].ToString() == "2")//ورود با رمز عبور یکبار مصرف
            {
                divLogin.Visible = false;
                divRegister.Attributes.Add("class", "col-md-12 col-sm-12 col-xs-12");
            }

            else
            {
                divLogin.Visible = true;
                divRegister.Attributes.Add("class", "col-md-6 col-sm-6 col-xs-12 seprate-L");
                divLogin.Attributes.Add("class", "col-md-6 col-sm-6 col-xs-12 text-center");

            }
            
        }
    }

    protected void btnHidden_Click(object sender, EventArgs e)
    {
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {

        //string url = Request.RawUrl.ToString();
        //if (url.Replace("/", "") == "LoginRegister.aspx")
        //    url = "";
        //Response.Redirect("https://profile.isfahan.ir/account/login?returnUrl='" + url + "'&serviceId=230");

        //string redirectUrl = "https://khodro.samandehi.org/dashbord.aspx"; // همان آدرسی که ثبت کردی
        //string clientId = "ghorfeh";
        //int level = 3;
        //string endurl = "http://isfsso.isfahan.ir/SystemAuth/Authorize?client_id=" + clientId + "&aut_level=" + level + "&redirect_uri=" + redirectUrl;

        //Response.Redirect(endurl);

        string redirectUrl = "https://khodro.samandehi.org/dashbord.aspx";
        string clientId = "ghorfeh";
        int level = 3;

        string endurl = "https://isfsso.isfahan.ir/SystemAuth/Authorize?client_id="
            + clientId
            + "&aut_level=" + level
            + "&redirect_uri=" + HttpUtility.UrlEncode(redirectUrl);

        Response.Redirect(endurl);


    }


    protected void btnPortalReg_Click(object sender, EventArgs e)
    {

        //string url = Request.RawUrl.ToString();
        //if (url.Replace("/", "") == "LoginRegister.aspx")
        //    url = "";

        // Response.Redirect("https://profile.isfahan.ir/userregister/preregister?serviceId=230&"+"returnUrl='" + url + "'");

        //string redirectUrl = "https://khodro.samandehi.org/dashbord.aspx"; // همان آدرسی که ثبت کردی
        //string clientId = "ghorfeh";
        //int level = 3;
        //string endurl = "http://isfsso.isfahan.ir/SystemAuth/Authorize?client_id=" + clientId + "&aut_level=" + level + "&redirect_uri=" + redirectUrl;

        //Response.Redirect(endurl);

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