using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Net;
using System.Text;

public partial class ForgetPassword : System.Web.UI.Page
{
    private void UpdateCaptchaText()
    {
        Session["Captcha"] = Guid.NewGuid().ToString().Substring(0, 6);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            UpdateCaptchaText();
            DataTable dtCustomRegister = RegistrationSetting.SelectAll(null, null, new object[] { "FieldLevel", Convert.ToInt16(EnumHelper.EnumRegistrationLevel.Primery) });
            Int16 UID = Convert.ToInt16(EnumHelper.EnumRegisterField.UserName);
            var rowUser = dtCustomRegister.Select("FieldId=" + UID).FirstOrDefault();
            if (rowUser != null  && Session["UserId"] == null)
            {
                //lblRegUserName.Text = rowUser["UserShownText"].ToString();
                UserType = (EnumHelper.EnumUserType)(Convert.ToInt16(rowUser["UserType"].ToString()));
                switch (UserType)
                {
                    case EnumHelper.EnumUserType.ByUser:
                       
                        break;
                    case EnumHelper.EnumUserType.Email:
                        
                       
                      lblRegLoginBy.Text = Resources.Resource.Email;
                      
                        break;
                    case EnumHelper.EnumUserType.Mobile:
                       
                       lblRegLoginBy.Text =Resources.Resource.Mobile ;
                        //if (dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
                        //{
                        //    regexMobileValid.Enabled = true;
                        //    txtRegUserName.MaxLength = 11;
                        //    plcCountryCode.Visible = false;
                        //}
                        //else
                        //{
                        //    regexMobileValid.Enabled = false;
                        //    plcCountryCode.Visible = true;
                        //    Module_CountryPhoneNumberPrefix CountryPhoneNumberPrefix = (Module_CountryPhoneNumberPrefix)Page.LoadControl("~/Module/CountryPhoneNumberPrefix.ascx");
                        //    TextBox txt = txtRegUserName;
                        //    CountryPhoneNumberPrefix.txtCountryPhoneName = txt; ;
                        //    CountryPhoneNumberPrefix.DataBind();
                        //    plcCountryCode.Controls.Add(CountryPhoneNumberPrefix);
                        //}

                        break;
                }
            }
            else
            {
                //lblRegUserName.Text = Resources.Resource.User;
                //regexMobileValid.Enabled = false;
                //regexEmailValid.Enabled = false;
                //regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                //regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                //divUserSendPassInfo.Style.Add(HtmlTextWriterStyle.Display, "none");
            }
        }
    }

    protected void btRefresh_Click(object sender, ImageClickEventArgs e)
    {
        UpdateCaptchaText();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        LblMessage.Text = "";
        string message = "";
        if (txtCaptcha.Text.ToLower() != this.Session["Captcha"].ToString().ToLower())
            message += Resources.Resource.CaptchaError + "<br>";

        if (txtUserName.Text.Length == 0)
            message += Resources.Resource.UserNameRequired + "<br>";


        if (message.Length > 0)
        {
            LblMessage.Text = message;
            LblMessage.ForeColor = System.Drawing.Color.Red;
            UpdateCaptchaText();
            return;
        }
        else
        {
            bool status = false;
            DataTable Dt_UserInfo = Portal.CustomerDetail.SelectRowWithUserName(txtUserName.Text);
            if (Dt_UserInfo.Rows.Count > 0)
            {
                Random rnd = new Random();
                string Password = rnd.Next(123456, 999999).ToString();
                DataRow dr = ShopUser.ChangePassword(txtUserName.Text, Password);
                if (Convert.ToBoolean(dr["Valid"]))
                {
                    string mobile = Dt_UserInfo.Rows[0]["Mobile"].ToString();
                    string Email = Dt_UserInfo.Rows[0]["Email"].ToString();
                    
                    DataTable dtCustomRegister = RegistrationSetting.SelectAll(null, null, new object[] { "FieldLevel", Convert.ToInt16(EnumHelper.EnumRegistrationLevel.Primery) });
                    Int16 PID = Convert.ToInt16(EnumHelper.EnumRegisterField.Password);
                    var rowPass = dtCustomRegister.Select("FieldId=" + PID).FirstOrDefault();
                    if (dtCustomRegister.Rows.Count > 0 && rowPass!=null)
                    {
                        
                        EnumHelper.EnumPasswordType enumPassType = (EnumHelper.EnumPasswordType)Convert.ToInt16(rowPass["PasswordType"]);
                        switch (enumPassType)
                        {
                            case EnumHelper.EnumPasswordType.ByUser:
                                if (mobile.Length > 0)
                                    SendSMS(mobile, Password);
                                if (Email.Length > 0)
                                    SendEmail(Email);
                                break;
                            case EnumHelper.EnumPasswordType.Mobile:
                                if (mobile.Length > 0 || txtUserName.Text.Length > 0)
                                    SendSMS(mobile.Length > 0 ? mobile : txtUserName.Text, Password);
                                break;
                            case EnumHelper.EnumPasswordType.Email:
                                if (Email.Length > 0 || txtUserName.Text.Length > 0)
                                    SendEmail(Email.Length > 0 ? Email : txtUserName.Text);
                                break;
                        }
                    }
                    else
                    {
                        if (mobile.Length > 0)
                            SendSMS(mobile, Password);
                        if (Email.Length > 0)
                            SendEmail(Email);
                    }
                }
                else
                {
                    LblMessage.Text = Resources.Resource.PasswordChange;
                    LblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                LblMessage.Text = Resources.Resource.UserNameInvalid;
                LblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void SendEmail(string Email)
    {
        DataTable Dt_EmailInfo = Info.GetMessage(txtUserName.Text, 36);
        if (Dt_EmailInfo.Rows.Count > 0)
        {
            string emailmessage = Helper.getText2(Function.GetNullString(Dt_EmailInfo.Rows[0]["Description"].ToString()));
            emailmessage = Regex.Replace(emailmessage, @"<[^>]+>|&nbsp;", "").Trim();
            DataTable dt = SettingsPost.SelectRow(2);
            if (dt.Rows.Count > 0)
            {
                try
                {
                    bool StatusSend = Helper.SendMail(Resources.Resource.SendPassword, Email, emailmessage, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());
                    if (StatusSend)
                    {
                        LblMessage.Text += "<br>" + Resources.Resource.SendPassMessage;
                        LblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        LblMessage.Text += "<br>" + Resources.Resource.ErrorSendingPassMessage;
                        LblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    LblMessage.Text += "<br>" + Resources.Resource.ErrorSendingPassMessage + "<br>" + Resources.Resource.ContactManage;
                    LblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }

    private void SendSMS(string Mobile, string Password)
    {
        DataTable dtDescription = SmsInfo.SelectRowClient(33, false);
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
            if (dt != null && dt.Rows.Count > 0)
            {
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{3}", Password).Replace("{2}", txtUserName.Text).Replace("{1}", SiteName);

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
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser></IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 4);
                            divAll.Visible = false;
                            divMsg.Visible = true;
                            Lblok.Text = " "+Resources.Resource.SendPassMessageMobile;
                            Lblok.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                }
                //string smsmessage = Helper.getText2(Function.GetNullString(dtDescription.Rows[0]["Description"].ToString()));
                //smsmessage = Regex.Replace(smsmessage, @"<[^>]+>|&nbsp;", "").Trim();
                //if (Helper.SendSMS(smsmessage, mobile))
                //{
                //    
                //}
                //else
                //{
                //    LblMessage.Text = "خطا در ارسال رمز عبور بر روی تلفن همراه ";
                //    LblMessage.ForeColor = System.Drawing.Color.Red;
                //}
            }
            else
            {
                LblMessage.Text += "<br>" + Resources.Resource.NotPossibleSendMessage;
                LblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    public EnumHelper.EnumUserType? UserType
    {
        get
        {
            if (ViewState["UType"] != null)
                return (EnumHelper.EnumUserType)ViewState["UType"];
            else
                return null;
        }
        set
        {
            ViewState["UType"] = value;
        }
    }
}