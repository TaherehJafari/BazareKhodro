using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reg : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindProvince();
            DataTable dtSiteSetting = SiteSetting.SelectRow();

           
            if (Request.QueryString["Reg"] != null)
            {
                if (Session["UserId"] != null)
                {
                   
                    DataTable user = CMSUser.SelectRow(Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]));
                    txtAddress.Text = user.Rows[0]["Adress"].ToString();
                    txtFamily.Text = user.Rows[0]["LastName"].ToString();
                    txtMobile.Text = user.Rows[0]["Mobile"].ToString();
                    txtName.Text = user.Rows[0]["Name"].ToString();
                    drpProvince.SelectedValue = user.Rows[0]["ProvinceId"].ToString();
                    drpProvince_SelectedIndexChanged(null, null);
                    drpCity.SelectedValue = user.Rows[0]["CityId"].ToString();
                    txtTell.Text = user.Rows[0]["Tell"].ToString();
                    txtEmail.Text = user.Rows[0]["Email"].ToString();
                    txtEmail.Enabled = false;//ایمیل بعنوان نام کاربری ست نباید تغییر کند
                   
                    //dvReagentEmail.Visible = false;

                    txtpostalcode.Text = user.Rows[0]["PostalCode"].ToString();
                    //txtUserName.Text = user.Rows[0]["UserName"].ToString();
                    txtPassword.Text = user.Rows[0]["Password"].ToString();
                    // pass.Attributes["style"] = "visibility: hidden";
                    // passtwo.Attributes["style"] = "visibility: hidden";
                    pass.Visible = false;
                    passtwo.Visible = false;
                    //---------------------userType----------------------
                    //DataTable dt = CMSUser.SelectUserType(Convert.ToInt32(Session["UserId"].ToString()));
                    //rbUserType.SelectedValue = user.Rows[0]["UserType"].ToString();
                }
            }

        }

    }
    public void checkSession(int UserId)
    {
        if (UserId != null)
        {
            Session.Clear();
            Session.Add("UserId", UserId.ToString());
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataTable dtSiteSetting = SiteSetting.SelectRow();

       

        int province = 0;
        if (drpCity.SelectedValue != "")
            province = Convert.ToInt32(drpCity.SelectedValue.ToString());

        string msg = "ثبت اطلاعات ناموفق بود";
        int Id = 0;

        if (Session["UserId"] != null && Request.QueryString["Reg"] != null)
        {
            Id = Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]);
        }

        try
        {

            //  DataRow Dr_Save = CMSUser.InsertRow(Convert.ToInt32(rbUserType.SelectedValue),txtName.Text, txtFamily.Text, txtUserName.Text, txtPassword.Text, province, txtEmail.Text, txtMobile.Text, txtTell.Text, txtAddress.Text, txtpostalcode.Text, true, DateTime.Now, "", new object[] { "Id", Id });
            //DataRow Dr_Save = CMSUser.InsertRow(txtName.Text, txtFamily.Text, txtUserName.Text, txtPassword.Text, province, txtEmail.Text, txtMobile.Text, txtTell.Text, txtAddress.Text, txtpostalcode.Text, true, DateTime.Now, "", new object[] { "Id", Id });

           

            DataRow Dr_Save = CMSUser.InsertRow(txtName.Text, txtFamily.Text, txtPassword.Text, province, txtEmail.Text, txtMobile.Text, txtTell.Text, txtAddress.Text, txtpostalcode.Text, true, DateTime.Now, "", new object[] { "Id", Id, "AdminId", null,   });

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    SendSms();
                  
                    checkSession(Convert.ToInt32(Dr_Save["UserId"].ToString()));
                    txtName.Text = "";
                    txtFamily.Text = "";
                    txtAddress.Text = "";
                    txtEmail.Text = "";
                    txtMobile.Text = "";
                    txtTell.Text = "";
                    txtpostalcode.Text = "";

                    drpProvince.ClearSelection();
                    drpCity.ClearSelection();

                    lblMassage.Visible = true;
                    lblMassage.Text = "ثبت اطلاعات با موفقیت انجام شد";

                    // ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد')", true);
                    Response.Redirect("~/Default.aspx");

                }

                else
                {
                    lblMassage.Visible = true;
                    lblMassage.Text = Dr_Save[1].ToString();
                    lblMassage.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
                }
            }
        }

        catch
        {
            lblMassage.Visible = true;
            lblMassage.Text = " لطفا با مدیریت سایت تماس حاصل فرمایید و بعدا مراجعه کنید";
            lblMassage.ForeColor = System.Drawing.Color.Red;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  لطفا با مدیریت سایت تماس حاصل فرمایید و بعدا مراجعه کنید"), true);
        }
    }

   
    #region BindProvince

    public void BindProvince()
    {
        try
        {

            DataTable Dt_Province = Province.SelectParent(0);
            drpProvince.DataSource = Dt_Province;
            drpProvince.DataTextField = "Name";
            drpProvince.DataValueField = "Id";
            drpProvince.DataBind();
            drpProvince.Items.Insert(0, new ListItem("استان را انتخاب کنید", ""));
            drpCity.Items.Insert(0, new ListItem("استان را انتخاب کنید", ""));
        }
        catch { }
    }

    #endregion BindProvince

    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProvince.SelectedValue != "")
        {
            var ProvinceVar = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
            drpCity.DataSource = ProvinceVar;
            drpCity.DataTextField = "Name";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
        }
        else
        {
            drpCity.Items.Clear();
        }

    }

    private void SendSms()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(18, false);

            if (dtDescription.Rows.Count > 0)
            {
                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }
                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{3}", txtPassword.Text).Replace("{2}", txtEmail.Text).Replace("{1}", SiteName);

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], txtMobile.Text);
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
                            _Sb.Append("<root><item><IdUser></IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 4);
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
        //Regex r = new Regex(@"/<[^>]*>/g", RegexOptions.IgnoreCase); return r.Replace(html, " ");
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
        //[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]
    }
}