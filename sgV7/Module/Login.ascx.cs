using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Portal;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using System.Configuration;

public partial class Module_Login : System.Web.UI.UserControl
{
    public delegate void CloseModalBoxEvent();
    public CloseModalBoxEvent CloseLogin;
    protected void Page_Init(object sender, EventArgs e)
    {
        ucRegistration.CloseModal += new Module_Registration.UserParentLoadEvent(CloseModal);
    }
    public void CloseModal()
    {
        CloseLogin();
    }
    public bool IsPopup
    {
        get
        {
            if (ViewState["IsPopup"] != null)
                return (bool)ViewState["IsPopup"];
            else
                return false;
        }
        set
        {
            ViewState["IsPopup"] = value;
        }
    }
    public string PrevPage
    {
        get
        {
            if (ViewState["PrevPage"] != null)
                return ViewState["PrevPage"].ToString();
            else
                return string.Empty;
        }
        set
        {
            ViewState["PrevPage"] = value;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //PrevPage = Request.UrlReferrer.ToString();

            if (Request.UrlReferrer != null)
            {
                if (Request.UrlReferrer.ToString().Contains("Product"))
                {
                    HttpCookie MyCookie = new HttpCookie("RefererCookie", Server.UrlEncode(Request.UrlReferrer.ToString()));
                    MyCookie.Expires = DateTime.Now.AddHours(2);
                    Response.Cookies.Add(MyCookie);
                }
            }
            DataTable dtSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "RegisterType" });
            if ((dtSetting == null || dtSetting.Rows.Count == 0 || dtSetting.Rows[0]["Value"].ToString() == "2") && (IsLoginPage != null && IsLoginPage == 1))//ورود با رمز عبور یکبار مصرف
            {
                login.Visible = false;
                divRegister.Visible = true;
                ucRegistration.IsModal = IsPopup;
                divRegister.Attributes.Add("class", "col-md-12 col-sm-12 col-xs-12");
            }
            else
            {
                login.Attributes.Add("class", "col-md-12 col-sm-12 col-xs-12 ");
                DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "PageRegister", true);
                if (dtsetting.Rows.Count > 0)
                {
                    int Type = Convert.ToInt32(dtsetting.Rows[0]["Value"].ToString());

                    ViewState["Type"] = Type;

                    if (Type == 1)
                    {
                        LblUserLogin.Text = Resources.Resource.Email;
                        regexEmailValid.Enabled = true;
                    }
                    else
                    {
                        LblUserLogin.Text = Resources.Resource.User;
                        regexEmailValid.Enabled = false;
                    }
                }
            }
        }
    }

    public void checkSession(int UserId,string NationalCode="")
    {
        if (UserId != null)
        {
            SateManagment stateManagement = new SateManagment();
            stateManagement.DeleteCooki("Basket");
            Session.Clear();
            if (NationalCode.Length == 0)
                Session.Add("UserId", UserId.ToString());/////////////main///////////////
            else
            {
                ///NationalCode = "1291897909";
                Session.Add("UserId", UserId.ToString() + "~" + NationalCode); //NationalCode  1292502635   5649921520 1271356732 1282281331
            }                                                                 // if (UserId.ToString() == "6392") //6392   6387

            // Session.Add("UserType", UserType.ToString());
            //Session.Timeout = 30;
        }
    }
    protected void btnEnter_Click(object sender, EventArgs e)
    {
        string Xml = null;
        string nationcode = "";
        if (Session["UserId"] == null)
        {
            SateManagment stateManagement = new SateManagment();
            Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
        }
       
        DataTable userok = Portal.ShopUser.SelectUser(txtUserName.Text, txtPassword.Text, new object[] { "Xml", Xml , "Type", ConfigurationManager.AppSettings["Type"].ToString() });
        LabelNotice.Visible = true;

        if (userok == null || userok.Rows.Count == 0 || userok.Rows[0]["Id"].ToString() == string.Empty)
        {
            LabelNotice.Visible = true;
            LabelNotice.Text = Resources.Resource.InvalidUserOrPass;
            // LabelNotice.ForeColor = Color.Red;
            //divloginFail.Visible = true;
            //divloginOk.Visible =false;
        }
        else
        {
            if (Convert.ToBoolean(userok.Rows[0]["Active"].ToString()) == true)
            {
                //checkSession(Convert.ToInt32(userok.Rows[0]["Id"].ToString()), Convert.ToInt32(userok.Rows[0]["UserType"].ToString()));
                if (ConfigurationManager.AppSettings["Type"].ToString() == "4")
                     //nationcode = userok.Rows[0]["NationalCode"].ToString();
                    nationcode = txtUserName.Text; //برای سازمان میادین




                 checkSession(Convert.ToInt32(userok.Rows[0]["Id"].ToString()), nationcode);
                LabelNotice.Visible = true;
                if (!IsPopup)
                {
                    if (Request.Cookies["RefererCookie"] != null)
                    {
                        string Referer = Server.UrlDecode(Request.Cookies["RefererCookie"].Value.ToString());
                        Response.Cookies["RefererCookie"].Expires = DateTime.Now.AddDays(-1);
                        Response.Redirect(Referer);
                    }
                    if (Request.Cookies["RefererBackCookie"] != null)
                    {
                        string Referer = Server.UrlDecode(Request.Cookies["RefererBackCookie"].Value.ToString());
                        Response.Cookies["RefererBackCookie"].Expires = DateTime.Now.AddDays(-1);
                        Response.Redirect(Referer);
                    }
                    else
                    {
                        DataTable dt = Portal.SiteSetting.SelectRow();
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0]["PagerRedirectUser"].ToString() != "")
                                Response.Redirect("~/" + dt.Rows[0]["PagerRedirectUser"].ToString());
                            else if (!PrevPage.ToLower().Contains("login.aspx"))
                                Response.Redirect(PrevPage);
                            else
                                Response.Redirect("~/Default.aspx");
                        }
                    }
                }
                else
                {
                    try
                    {
                        CloseLogin();
                    }
                    catch
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpOfParent", string.Format("ParentOpration()"), true);
                    }
                }
            }
            else
                LabelNotice.Text = Resources.Resource.DeactiveUserName;
        }
    }

    protected void lbEditProfile_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Register.aspx?Reg=1");
    }

    public int? IsLoginPage { get; set; }
    public int? LoginWithRegister { get; set; }

}