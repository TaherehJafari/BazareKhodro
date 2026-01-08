using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections.Specialized;
using Portal;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Configuration;

public partial class Admin_Login : System.Web.UI.Page
{
    public string CssName { get; set; }
    protected void Page_PreRender(object sender, EventArgs e)
    {
      
        DataTable dtcss = Portal.TbPublic.SelectAll(null, null, null, ConfigurationManager.AppSettings["Master"].ToString(), "LoginCss", true);
        if (dtcss!=null && dtcss.Rows.Count > 0)
            CssName = dtcss.Rows[0]["Name"].ToString();
        else
            CssName = "Login.css";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void Submit_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable data = Portal.User.SelectUser(user_name.Text,user_password.Text);

            if (data.Rows.Count == 0)
                lblEroor.Text = "نام کاربری یا رمز عبور شما صحیح نمی باشد";
            else
            {
                if (!bool.Parse(data.Rows[0].ItemArray[3].ToString()))
                {
                    lblEroor.Text = "حساب کاربری شما فعال نمی باشد";
                    return;
                }
               
                DataTable dataRole = Portal.User_Role.SelectRow(Int32.Parse(data.Rows[0]["Id"].ToString()));

                Session["Admin"] = data.Rows[0]["Id"];
                Session["UserName"] = data.Rows[0]["FullName"];
                Session["IsSysAdmin"] = data.Rows[0]["IsSysAdmin"];
                Session["IdParent"] = data.Rows[0]["IdParent"];
              

                if (Convert.ToBoolean(data.Rows[0]["IsSysAdmin"]))
                {
                    Session["Theme"] = "Admintheme.master";
                    Response.Redirect("~/Admin/Admin.aspx", false);
                }
                else
                {
                    if (dataRole != null)
                    {
                        Session["Theme"] = dataRole.Rows[0]["MasterPageName"].ToString();
                        Response.Redirect("~/Admin/" + dataRole.Rows[0]["RedirectPage"].ToString(), false);
                    }
                }
                if (!Convert.ToBoolean(data.Rows[0]["IsSysAdmin"]))
                    SendSms(data.Rows[0]["IsMan"].ToString(), data.Rows[0]["FullName"].ToString(), data.Rows[0]["Mobile"].ToString());
            }
        }
        catch
        {
            lblEroor.Text = "خطا در دریافت داده";
        }
    }
    protected string GetIPAddress()
    {
        System.Web.HttpContext context = System.Web.HttpContext.Current;
        string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipAddress))
        {
            string[] addresses = ipAddress.Split(',');
            if (addresses.Length != 0)
            {
                return addresses[0];
            }
        }

        return context.Request.ServerVariables["REMOTE_ADDR"];
    }
    private void SendSms(string IsMan, string Name, string Mobile)
    {
        try
        {
            if (Mobile.Trim().Length == 11)
            {
                DataTable dtDescription = SmsInfo.SelectRowClient(32, false);

                if (dtDescription.Rows.Count > 0)
                {

                    Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                    string MySite = "http://" + url.Authority;
                    string SiteName = "";

                    //string hostName = Dns.GetHostName(); // Retrive the Name of HOST  
                    //string myIP = Dns.GetHostByName(hostName).AddressList[0].ToString();

                    string Ip = GetIPAddress();

                    if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{5}"))
                    {
                        DataTable dtsetting = SiteSetting.SelectRow();
                        SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                    }


                    DataTable dt = SettingsPost.SelectRow(1);
                    DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                    string IsmanCaption = bool.Parse(IsMan) ? " آقای " : " خانم ";
                    //string desc = IsmanCaption + dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", Name).Replace("{2}", Function.ConvertToShamsi(DateTime.Now)).Replace("{3}", DateTime.Now.ToString("HH:mm")).Replace("{4}", Ip).Replace("{5}", SiteName);
                    string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{5}", SiteName+":").Replace("{1}", IsmanCaption+" "+Name).Replace("{2}", Function.ConvertToShamsi(DateTime.Now)).Replace("{3}", DateTime.Now.ToString("HH:mm")).Replace("{4}", Ip);


                    if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                    {
                        string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                        NameValueCollection _NameValueCollection = new NameValueCollection();

                        _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                        _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                        _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                        _NameValueCollection.Add(Array[3], Mobile);
                        _NameValueCollection.Add(Array[4], getText(desc));

                        WebClient _CLIENT = new WebClient();
                        byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                        string result = System.Text.Encoding.UTF8.GetString(response);

                        //------ثبت ارسال در دیتابیس
                        DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                        if (Dr_Save != null)
                        {
                            if (Convert.ToBoolean(Dr_Save[0]))
                            {
                                int sendId = Convert.ToInt32(Dr_Save[2]);
                                StringBuilder _Sb = new StringBuilder();
                                _Sb.Append("<root><item><IdUser>" + Session["Admin"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                                Send.InsertUser(_Sb.ToString(), sendId, 32);
                            }
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
        }
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
}