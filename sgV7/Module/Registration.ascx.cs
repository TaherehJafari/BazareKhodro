using Portal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Module_Registration : System.Web.UI.UserControl
{
    public delegate void UserParentLoadEvent();
    public UserParentLoadEvent reloadModalBox;
    public UserParentLoadEvent CloseModal;
    public static DataTable MobileFormat = null;
    public static DataRow[] dtMobileFormat = null;
    public bool IsModal
    {
        get {
            if (ViewState["IsModal"] != null)
                return Convert.ToBoolean(ViewState["IsModal"]);
            else
                return false;
        }
        set
        {
            ViewState["IsModal"] = value;
        }
    }
    //هنگام صدا کردن چندین نمونه از این usercontrol در یک صفحه، برای غیر فعال کردن بقیه تا در هنگام لازم فعال شوند
    public bool Enabled
    {
        get
        {
            return pnlRegister.Enabled;
        }
        set
        {
            pnlRegister.Enabled = value;
            pnlRegister.Visible = value;
        }
    }
    public EnumHelper.EnumPasswordType? PassType
    {
        get
        {
            if (ViewState["PType"] != null)
                return (EnumHelper.EnumPasswordType)ViewState["PType"];
            else
                return null;
        }
        set
        {
            ViewState["PType"] = value;
        }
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
    public bool HasLevel
    {
        get
        {
            if (ViewState["HasLevel"] != null)
                return (bool)ViewState["HasLevel"];
            else
                return false;
        }
        set
        {
            ViewState["HasLevel"] = value;
        }
    }
    //هنگام فراخوانی usercontrol بجای ارسال query string این پارامتر ست میشود
    public string EditMode
    {
        get
        {
            if (ViewState["Reg"] != null)
                return ViewState["Reg"].ToString();
            else
                return string.Empty;
        }
        set
        {
            ViewState["Reg"] = value;
        }
    }
    //اطلاعات جدید برای کاربر جاری ذخیره شود
    public bool IsNewInfoForCurrentUser
    {
        get
        {
            if (ViewState["IsNew"] != null)
                return (bool)ViewState["IsNew"];
            else
                return false;
        }
        set
        {
            ViewState["IsNew"] = value;
        }
    }   
    //پس از اتمام عملیات redirect شود یا نه
    public bool SuccessRedirect
    {
        get
        {
            if (ViewState["SuccessRedirect"] != null)
                return (bool)ViewState["SuccessRedirect"];
            else
                return true;
        }
        set
        {
            ViewState["SuccessRedirect"] = value;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        lblRegMassage.Text = "";
        if (!IsPostBack && Enabled)
        {
            MobileFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "MobileFormat" });
            dtMobileFormat = MobileFormat.Select("Value1=True");

            if (Request["mc"] != null && Request["mc"].ToString() != string.Empty)
            {
                Response.Cookies["cMarketerCode"].Value = Request["mc"].ToString();
                Response.Cookies["cMarketerCode"].Expires = DateTime.Now.AddDays(1);
            }
            LoadPageInfo();
            
            DataTable dtSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "RegisterType" });
            if (dtSetting.Rows[0]["Value"].ToString() == "1")//ورود با رمز عبور یکبار مصرف
                txtRegRecivedPass.TextMode = TextBoxMode.Password;
            //    txtRegPassword.TextMode = TextBoxMode.SingleLine;

            //if (dtSetting.Rows[0]["Value"].ToString() == "1")// ثبت نام و دریافت رمز دائمی
            //{
            //    divDefualt.Visible = true;
            //    divPublic.Visible = false;
            //}
            //else
            //{
            //    divDefualt.Visible = false;
            //    divPublic.Visible = true;
            //}
        }
        ////if (dtMobileFormat[0]["Value"].ToString() == "2") //نمایش به فرمت رسمی کشور
        ////{
        ////    plcCountryCode.Visible = true;
        ////    Module_CountryPhoneNumberPrefix CountryPhoneNumberPrefix = (Module_CountryPhoneNumberPrefix)Page.LoadControl("~/Module/CountryPhoneNumberPrefix.ascx");
        ////    TextBox txt = txtRegUserName;
        ////    CountryPhoneNumberPrefix.txtCountryPhoneName = txt; ;
        ////    CountryPhoneNumberPrefix.DataBind();
        ////    plcCountryCode.Controls.Add(CountryPhoneNumberPrefix);
        ////}
        ////else
        ////{
        ////    plcCountryCode.Visible = false;
        ////}
    }     
    public void LoadPageInfo()
    {
        divRecivedPass.Visible = false;
        
        DataTable dtCustomRegister = RegistrationSetting.SelectAll(null, null, new object[] { "FieldLevel", Convert.ToInt16(EnumHelper.EnumRegistrationLevel.Primery) });
        BindIntroductionMethod();
        BindProvince();
        UpdateCaptchaText();
        Img_Captcha.ImageUrl = "~/GenerateCaptcha.ashx";

        if (dtCustomRegister != null && dtCustomRegister.Rows.Count > 0 && EditMode == string.Empty)
        {
            SetControls(dtCustomRegister);
        }
        else
        {
            lblRegUserName.Text = Resources.Resource.User;
            regexMobileValid.Enabled = false;
            regexEmailValid.Enabled = false;
            regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "none");
            regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "none");
            lblRegPassword.Text = Resources.Resource.Password;
            lblRegCaptcha.Text = Resources.Resource.Captcha;
            lblRegAccountnumber.Text = Resources.Resource.Accountnumber;
            lblRegAdress.Text = Resources.Resource.Adress;
            lblRegRegistrationcode.Text = Resources.Resource.Registrationcode;
            lblRegCity.Text = Resources.Resource.City;
            lblRegEmail.Text = Resources.Resource.Email;
            lblRegIntroductionMehthod.Text = Resources.Resource.IntroductionMehthod;
            lblRegLastName.Text = Resources.Resource.LastName;
            lblRegMobilePhone.Text = Resources.Resource.Mobile;
            lblRegName.Text = Resources.Resource.Name;
            lblRegNationalCode.Text = Resources.Resource.NationalCode;
            lblRegPhonenumber.Text = Resources.Resource.Phonenumber;
            lblRegPostalcode.Text = Resources.Resource.Postalcode;
            lblRegProvince.Text = Resources.Resource.Province;
            //lblRegReagentsID.Text = Resources.Resource.ReagentsID;
            lblRegLevel.Text = Resources.Resource.MembershipFee;
            lblRegBirthDay.Text = Resources.Resource.BrithDay;
        }

        if ((Request["mc"] != null && Request["mc"].ToString() != string.Empty) || (Request.Cookies["cMarketerCode"] != null))
        {
            divMarketer.Visible = true;
            if (Request["mc"] != null)
                txtRegMarketerCode.Text = Request["mc"].ToString();
            if (txtRegMarketerCode.Text == string.Empty)
                txtRegMarketerCode.Text = Request.Cookies["cMarketerCode"].Value.ToString();
            txtRegMarketerCode.Enabled = false;
        }

        if (HasLevel)
        {
            DataTable dtLevel = Levels.SelectAll(null, null);
            if (dtLevel.Rows.Count > 0)
            {
                Int64 Price = dtLevel.AsEnumerable().Where(r => r.Field<bool>("IsDefault") == true).Select(l => l.Field<Int64>("StartPrice")).FirstOrDefault();
                if (Price > 0)
                {
                    divPrice.Visible = true;
                    ddlLevels.DataSource = dtLevel;
                    ddlLevels.DataTextField = "Info";
                    ddlLevels.DataValueField = "Id";
                    ddlLevels.DataBind();
                }

                drpPayment.DataSource = Payment.SelectBank(1);
                drpPayment.DataBind();
            }
        }

        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        if (currentCulture.Name != "fa-IR")
        {
            RgMobile.Enabled = false;
            RgPostalcode.Enabled = false;
        }

        #region  CommentByMaryam
        //DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "PageRegister", true);
        //if (dtsetting.Rows.Count > 0)
        //{
        //    int Type = Convert.ToInt32(dtsetting.Rows[0]["Value"].ToString());
        //    ViewState["Type"] = Type;
        //    if (Type == 1)
        //    {
        //        lblRegUserName.Text = Resources.Resource.Email;
        //        regexEmailValid.Enabled = true;
        //        Email.Visible = false;
        //    }
        //    else
        //    {
        //        lblRegUserName.Text = Resources.Resource.User;
        //        regexEmailValid.Enabled = false;
        //        Email.Visible = true;
        //    }
        //}
        #endregion CommentByMaryam

        DataTable dtSiteSetting = SiteSetting.SelectRow();
        if (dtSiteSetting.Rows.Count > 0)
        {
            if (!Convert.ToBoolean(dtSiteSetting.Rows[0]["IsReagent"]))//اگر سیستم دارای معرف است
            {
                divMarketer.Visible = false;
            }
            if (Convert.ToBoolean(dtSiteSetting.Rows[0]["ReagentIsRequired"]) && divMarketer.Visible && string.IsNullOrEmpty(txtRegMarketerCode.Text))
            {
                RqMarketerIsRequired.Visible = true;
            }
            else
                RqMarketerIsRequired.Visible = false;
        }
        else
        {
            RqMarketerIsRequired.Visible = false;
            divMarketerEmail.Attributes["Style"] = "display:none;";
        }

        DataTable PrivateUser = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PrivateUser" });
        if (PrivateUser.Rows.Count > 0)
            if (Convert.ToBoolean(PrivateUser.Rows[0]["Value1"].ToString()))
                divPrivateCod.Visible = true;

        if (Request["ref"] != null)
        {
            if (CheckEmailIsValid(Request["ref"]))
            {
                txtRegMarketerCode.Text = Request["ref"].ToString();
                divMarketerEmail.Attributes["Style"] = "display:none;";
                lblRegMassage.Visible = false;
                //------------save reagent in cookie
                HttpCookie MyCookie = new HttpCookie("ReagentCookie", Request["ref"].ToString());
                MyCookie.Expires = DateTime.Now.AddDays(20);
                Response.Cookies.Add(MyCookie);
                //------------save reagent in cookie
            }
            else
            {
                lblRegMassage.Visible = true;
                lblRegMassage.Text = Resources.Resource.IncorrectLink;
            }
        }
        else if (Request.Cookies["ReagentCookie"] != null)
        {
            if (Request.Cookies["ReagentCookie"].Value != null)
            {
                if (CheckEmailIsValid(Request.Cookies["ReagentCookie"].Value.ToString()))
                {
                    txtRegMarketerCode.Text = Request.Cookies["ReagentCookie"].Value.ToString();
                    divMarketerEmail.Attributes["Style"] = "display:none;";
                }
            }
        }

        if (EditMode != string.Empty)
        {
            if (Session["UserId"] != null)
            {
                dtCustomRegister = RegistrationSetting.SelectAll(null, null);
                if (dtCustomRegister != null && dtCustomRegister.Rows.Count > 0)
                    SetControls(dtCustomRegister);

                plcComplate.Visible = true;
                PlcLogin.Visible = false;
                divPrivateCod.Visible = false;
                         
                if (!IsNewInfoForCurrentUser)
                {
                    string[] infoSession = { };
                    if (Session["UserId"] != null)
                        infoSession = Session["UserId"].ToString().Split('~'); //  برای کنسرت سشن شامل 2 مقدار می باشد که مقدار اول همان آی دی کاربر و مقدار دوم کد ملی هست
                       
                    

                    DataTable user = ShopUser.SelectRow(Int32.Parse(infoSession[0].ToString()));
                    if (user.Rows.Count > 0)
                    {
                        txtRegAddress.Text = user.Rows[0]["Adress"].ToString();
                        txtRegFamily.Text = user.Rows[0]["LastName"].ToString();
                        txtRegMobile.Text = user.Rows[0]["Mobile"].ToString();
                        txtRegName.Text = user.Rows[0]["Name"].ToString();
                        txtRegNationalCode.Text = user.Rows[0]["NationalCode"].ToString();
                        if (user.Rows[0]["BrithDayDate"].ToString() != string.Empty)
                            dpBirthDay.Text = Function.ConvertToShamsi(DateTime.Parse(user.Rows[0]["BrithDayDate"].ToString()));
                        if (user.Rows[0]["ProvinceId"].ToString() != string.Empty)
                        {
                            drpProvince.SelectedValue = user.Rows[0]["ProvinceId"].ToString();
                            drpProvince_SelectedIndexChanged(null, null);
                            drpCity.SelectedValue = user.Rows[0]["CityId"].ToString();
                            hfSelectedCity.Value = user.Rows[0]["CityId"].ToString();
                        }
                        txtRegTell.Text = user.Rows[0]["Tell"].ToString();
                        txtRegEmail.Text = user.Rows[0]["Email"].ToString();
                        //txtRegEmail.Enabled = false;//ایمیل بعنوان نام کاربری ست نباید تغییر کند
                        hfRegisterType.Value = user.Rows[0]["RegisterType"].ToString();
                        txtRegMarketerCode.Text = user.Rows[0]["MarketerCode"].ToString();
                        txtRegAccountNum.Text = user.Rows[0]["AccountNumber"].ToString();
                        //lblRegHeader.Text = Resources.Resource.ChangeProfile;
                        if (dtSiteSetting.Rows.Count > 0 && dtSiteSetting.Rows[0]["ReagentEditable"].ToString() != string.Empty && !Convert.ToBoolean(dtSiteSetting.Rows[0]["ReagentEditable"]))//اگر معرف قابل ویرایش است
                        {
                            txtRegMarketerCode.Enabled = false;
                        }
                        if (hfRegisterType.Value == "2")//اگر ثبت نام از طریق لینک است نباید اطلاعات معرف را ببیند و ویرایش کند
                            divMarketerEmail.Attributes["Style"] = "display:none;";//.Visible = false;

                        txtRegpostalcode.Text = user.Rows[0]["PostalCode"].ToString();
                        txtRegPassword.Text = user.Rows[0]["Password"].ToString();
                        // pass.Attributes["style"] = "visibility: hidden";
                        // passtwo.Attributes["style"] = "visibility: hidden";
                        divPass.Visible = false;
                        divPassTwo.Visible = false;
                    }
                }
                else
                {
                    divName.Visible = divFamily.Visible = false;
                    txtRegAddress.Text = txtRegFamily.Text = txtRegMobile.Text = txtRegName.Text = txtRegNationalCode.Text = dpBirthDay.Text = string.Empty;
                    drpProvince.SelectedIndex = 0;
                    drpProvince_SelectedIndexChanged(null, null);
                    txtRegTell.Text = txtRegEmail.Text = string.Empty;
                    txtRegEmail.Enabled = false;//ایمیل بعنوان نام کاربری ست نباید تغییر کند
                    hfRegisterType.Value = string.Empty;
                    txtRegMarketerCode.Text = txtRegAccountNum.Text = string.Empty;
                    if (!Convert.ToBoolean(dtSiteSetting.Rows[0]["ReagentEditable"]))//اگر معرف قابل ویرایش است
                    {
                        txtRegMarketerCode.Enabled = false;
                    }
                    if (hfRegisterType.Value == "2")//اگر ثبت نام از طریق لینک است نباید اطلاعات معرف را ببیند و ویرایش کند
                        divMarketerEmail.Attributes["Style"] = "display:none;";//.Visible = false;

                    txtRegpostalcode.Text = txtRegPassword.Text = string.Empty;
                    divPass.Visible = false;
                    divPassTwo.Visible = false;
                }
            }
            else
            {
                dtCustomRegister = RegistrationSetting.SelectAll(null, null, new object[] { "FieldLevel", Convert.ToInt16(EnumHelper.EnumRegistrationLevel.Primery) });
                if (dtCustomRegister != null && dtCustomRegister.Rows.Count > 0)
                    SetControls(dtCustomRegister);
            }
        }
    }
    protected void SetControls(DataTable dtCustomRegister)
    {
        Int16 UID = Convert.ToInt16(EnumHelper.EnumRegisterField.UserName);
        var rowUser = dtCustomRegister.Select("FieldId=" + UID).FirstOrDefault();
        if (rowUser != null && EditMode == string.Empty && Session["UserId"] == null)
        {
            lblRegUserName.Text = rowUser["UserShownText"].ToString();
            UserType = (EnumHelper.EnumUserType)(Convert.ToInt16(rowUser["UserType"].ToString()));
            switch (UserType)
            {
                case EnumHelper.EnumUserType.ByUser:
                    regexMobileValid.Enabled = false;
                    regexEmailValid.Enabled = false;
                    regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                    regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                    divUserSendPassInfo.Style.Add(HtmlTextWriterStyle.Display, "none");
                    plcCountryCode.Visible = false;
                    break;
                case EnumHelper.EnumUserType.Email:
                    regexMobileValid.Enabled = false;
                    regexEmailValid.Enabled = true;
                    regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                    regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    divUserSendPassInfo.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    lblRegSendPassSuccess.Text =  Resources.Resource.Email;
                    lblRegLoginBy.Text = string.Format(Resources.Resource.ToJoinTheSite, Resources.Resource.Email);
                    plcCountryCode.Visible = false;
                    break;
                case EnumHelper.EnumUserType.Mobile:                  
                    regexEmailValid.Enabled = false;
                    regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                    divUserSendPassInfo.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    lblRegSendPassSuccess.Text =  Resources.Resource.Mobile;
                    lblRegLoginBy.Text = string.Format(Resources.Resource.ToJoinTheSite, Resources.Resource.Mobile);
                    if (dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
                    {
                        regexMobileValid.Enabled = true;
                        txtRegUserName.MaxLength = 11;
                        plcCountryCode.Visible = false;
                    }
                    else
                    {
                        regexMobileValid.Enabled = false;
                        plcCountryCode.Visible = true;
                        Module_CountryPhoneNumberPrefix CountryPhoneNumberPrefix = (Module_CountryPhoneNumberPrefix)Page.LoadControl("~/Module/CountryPhoneNumberPrefix.ascx");
                        TextBox txt = txtRegUserName;
                        CountryPhoneNumberPrefix.txtCountryPhoneName = txt; ;
                        CountryPhoneNumberPrefix.DataBind();
                        plcCountryCode.Controls.Add(CountryPhoneNumberPrefix);
                    }
                      
                    break;
            }
        }
        else
        {
            lblRegUserName.Text = Resources.Resource.User;
            regexMobileValid.Enabled = false;
            regexEmailValid.Enabled = false;
            regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "none");
            regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "none");
            divUserSendPassInfo.Style.Add(HtmlTextWriterStyle.Display, "none");
        }

        Int16 IMID = Convert.ToInt16(EnumHelper.EnumRegisterField.IntroductionMehthod);
        var rowIMethod = dtCustomRegister.Select("FieldId=" + IMID).FirstOrDefault();
        if (rowIMethod != null)
        {
            lblRegIntroductionMehthod.Text = rowIMethod["UserShownText"].ToString();
            divIntMethod.Visible = true;
            if (Convert.ToBoolean(rowIMethod["IsMandatory"].ToString()))
                rfvIMethod.Enabled = true;
            else
                rfvIMethod.Enabled = false;
        }
        else
        {
            rfvIMethod.Enabled = false;
            divIntMethod.Visible = false;
            rfvIMethod.Enabled = false;
        }

        Int16 CaID = Convert.ToInt16(EnumHelper.EnumRegisterField.Captcha);
        var rowCaptcha = dtCustomRegister.Select("FieldId=" + CaID).FirstOrDefault();
        if (rowCaptcha != null)
        {
            lblRegCaptcha.Text = rowCaptcha["UserShownText"].ToString();
            divCaptcha.Visible = true;
            if (Convert.ToBoolean(rowCaptcha["IsMandatory"].ToString()))
                rfvCaptcha.Enabled = true;
            else
                rfvCaptcha.Enabled = false;

            if (Session["UserId"] != null && Convert.ToInt32(rowCaptcha["FieldLevel"].ToString()) == 1)
            {
                divCaptcha.Visible = false;
                rfvCaptcha.Enabled = false;
            }
        }
        else
        {
            rfvCaptcha.Enabled = false;
            divCaptcha.Visible = false;
            rfvCaptcha.Enabled = false;
        }

        Int16 PID = Convert.ToInt16(EnumHelper.EnumRegisterField.Password);
        var rowPass = dtCustomRegister.Select("FieldId=" + PID).FirstOrDefault();
        if (EditMode == string.Empty && Session["UserId"] == null && rowPass != null)
        {
            lblRegPassword.Text = rowPass["UserShownText"].ToString();
            PassType = (EnumHelper.EnumPasswordType)Convert.ToInt16(rowPass["PasswordType"]);
            if (Convert.ToInt16(rowPass["PasswordType"]) != Convert.ToInt16(EnumHelper.EnumPasswordType.ByUser))
            {
                //    divAccountnumber.Visible = divAdress.Visible = divCity.Visible = divEmail.Visible = divFamily.Visible = false;
                //    divIntMethod.Visible = divMobile.Visible = divName.Visible = divNationalCode.Visible = divPrivateCod.Visible = false;
                //    divPay.Visible = divPhonenumber.Visible = divPostalcode.Visible = divPrice.Visible = false;
                //    divProvince.Visible = divReagent.Visible = divReagentEmail.Visible = false;
                divPass.Visible = divPassTwo.Visible = false;
                //return;
            }
        }
        else
            lblRegPassword.Text = Resources.Resource.Password;

        if (EditMode != string.Empty && Session["UserId"] != null)
        {
            divPass.Visible = divPassTwo.Visible = false;
            divUserName.Visible = false;
            rfvPass.Enabled = false;
            rfvRePass.Enabled = false;
            rfvUser.Enabled = false;
        }

        Int16 ANumID = Convert.ToInt16(EnumHelper.EnumRegisterField.Accountnumber);
        var rowAccNum = dtCustomRegister.Select("FieldId=" + ANumID).FirstOrDefault();
        if (rowAccNum != null)
        {
            lblRegAccountnumber.Text = rowAccNum["UserShownText"].ToString();
            divAccountnumber.Visible = true;
            if (Convert.ToBoolean(rowAccNum["IsMandatory"].ToString()))
                rfvAccNum.Enabled = true;
            else
                rfvAccNum.Enabled = false;
        }
        else
        {
            rfvAccNum.Enabled = false;
            divAccountnumber.Visible = false;
            rfvAccNum.Enabled = false;
        }

        Int16 MLID = Convert.ToInt16(EnumHelper.EnumRegisterField.MembershipLevels);
        var rowLevel = dtCustomRegister.Select("FieldId=" + MLID).FirstOrDefault();
        if (rowLevel != null)
        {
            lblRegLevel.Text = rowLevel["UserShownText"].ToString();
            divPrice.Visible = true;
            HasLevel = true;
        }
        else
        {
            divPrice.Visible = false;
            HasLevel = false;
        }

        Int16 AddrID = Convert.ToInt16(EnumHelper.EnumRegisterField.Address);
        var rowAddr = dtCustomRegister.Select("FieldId=" + AddrID).FirstOrDefault();
        if (rowAddr != null)
        {
            lblRegAdress.Text = rowAddr["UserShownText"].ToString();
            divAdress.Visible = true;
            if (Convert.ToBoolean(rowAddr["IsMandatory"].ToString()))
                rfvAddress.Enabled = true;
            else
                rfvAddress.Enabled = false;
        }
        else
        {
            rfvAddress.Enabled = false;
            divAdress.Visible = false;
            rfvAddress.Enabled = false;
        }

        Int16 FNID = Convert.ToInt16(EnumHelper.EnumRegisterField.FirstName);
        var rowFName = dtCustomRegister.Select("FieldId=" + FNID).FirstOrDefault();
        if (rowFName != null)
        {
            lblRegName.Text = rowFName["UserShownText"].ToString();
            divName.Visible = true;
            if (Convert.ToBoolean(rowFName["IsMandatory"].ToString()))
                rfvName.Enabled = true;
            else
                rfvName.Enabled = false;
        }
        else
        {
            rfvName.Enabled = false;
            divName.Visible = false;
            rfvName.Enabled = false;
        }

        Int16 LNID = Convert.ToInt16(EnumHelper.EnumRegisterField.LastName);
        var rowLName = dtCustomRegister.Select("FieldId=" + LNID).FirstOrDefault();
        if (rowLName != null)
        {
            lblRegLastName.Text = rowLName["UserShownText"].ToString();
            divFamily.Visible = true;
            if (Convert.ToBoolean(rowLName["IsMandatory"].ToString()))
                rfvFamily.Enabled = true;
            else
                rfvFamily.Enabled = false;
        }
        else
        {
            rfvFamily.Enabled = false;
            divFamily.Visible = false;
            rfvFamily.Enabled = false;
        }

        Int16 MobID = Convert.ToInt16(EnumHelper.EnumRegisterField.MobileNumber);
        var rowMob = dtCustomRegister.Select("FieldId=" + MobID).FirstOrDefault();
        if (rowMob != null)
        {
            lblRegMobilePhone.Text = rowMob["UserShownText"].ToString();
            divMobile.Visible = true;
            if (Convert.ToBoolean(rowMob["IsMandatory"].ToString()))
                rfvMobile.Enabled = true;
            else
                rfvMobile.Enabled = false;
        }
        else
        {
            rfvMobile.Enabled = false;
            divMobile.Visible = false;
            rfvMobile.Enabled = false;
        }

        Int16 NCID = Convert.ToInt16(EnumHelper.EnumRegisterField.NationalCode);
        var rowNCode = dtCustomRegister.Select("FieldId=" + NCID).FirstOrDefault();
        if (rowNCode != null)
        {
            lblRegNationalCode.Text = rowNCode["UserShownText"].ToString();
            divNationalCode.Visible = true;
            if (Convert.ToBoolean(rowNCode["IsMandatory"].ToString()))
                rfvNationalCode.Enabled = true;
            else
                rfvNationalCode.Enabled = false;
        }
        else
        {
            rfvNationalCode.Enabled = false;
            divNationalCode.Visible = false;
            rfvNationalCode.Enabled = false;
        }

        Int16 EID = Convert.ToInt16(EnumHelper.EnumRegisterField.Email);
        var rowEmail = dtCustomRegister.Select("FieldId=" + EID).FirstOrDefault();
        if (rowEmail != null)
        {
            lblRegEmail.Text = rowEmail["UserShownText"].ToString();
            divEmail.Visible = true;
            if (Convert.ToBoolean(rowEmail["IsMandatory"].ToString()))
                rfvEmail.Enabled = true;
            else
                rfvEmail.Enabled = false;
        }
        else
        {
            rfvEmail.Enabled = false;
            divEmail.Visible = false;
            rfvEmail.Enabled = false;
        }

        Int16 PoID = Convert.ToInt16(EnumHelper.EnumRegisterField.Postalcode);
        var rowPCode = dtCustomRegister.Select("FieldId=" + PoID).FirstOrDefault();
        if (rowPCode != null)
        {
            lblRegPostalcode.Text = rowPCode["UserShownText"].ToString();
            divPostalcode.Visible = true;
            if (Convert.ToBoolean(rowPCode["IsMandatory"].ToString()))
                rfvPostalCode.Enabled = true;
            else
                rfvPostalCode.Enabled = false;
        }
        else
        {
            rfvPostalCode.Enabled = false;
            divPostalcode.Visible = false;
            rfvPostalCode.Enabled = false;
        }

        Int16 RegID = Convert.ToInt16(EnumHelper.EnumRegisterField.RegistrationCode);
        var rowRegistrationCode = dtCustomRegister.Select("FieldId=" + RegID).FirstOrDefault();
        if (rowRegistrationCode != null)
        {
            lblRegRegistrationcode.Text = rowRegistrationCode["UserShownText"].ToString();
            divPrivateCod.Visible = true;
            if (Convert.ToBoolean(rowRegistrationCode["IsMandatory"].ToString()))
                rfvPCode.Enabled = true;
            else
                rfvPCode.Enabled = false;
        }
        else
        {
            rfvPCode.Enabled = false;
            divPrivateCod.Visible = false;
            rfvPCode.Enabled = false;
        }

        Int16 ProID = Convert.ToInt16(EnumHelper.EnumRegisterField.Province);
        var rowProvince = dtCustomRegister.Select("FieldId=" + ProID).FirstOrDefault();
        if (rowProvince != null)
        {
            lblRegProvince.Text = rowProvince["UserShownText"].ToString();
            divProvince.Visible = true;
            divCity.Visible = true;
            if (Convert.ToBoolean(rowProvince["IsMandatory"].ToString()))
                rfvProvince.Enabled = true;
            else
                rfvProvince.Enabled = false;
        }
        else
        {
            rfvProvince.Enabled = false;
            divProvince.Visible = false;
            divCity.Visible = false;
            rfvProvince.Enabled = false;
        }

        Int16 PhID = Convert.ToInt16(EnumHelper.EnumRegisterField.Phonenumber);
        var rowPhonenumber = dtCustomRegister.Select("FieldId=" + PhID).FirstOrDefault();
        if (rowPhonenumber != null)
        {
            lblRegPhonenumber.Text = rowPhonenumber["UserShownText"].ToString();
            divPhonenumber.Visible = true;
            if (Convert.ToBoolean(rowPhonenumber["IsMandatory"].ToString()))
                rfvPhoneNum.Enabled = true;
            else
                rfvPhoneNum.Enabled = false;
        }
        else
        {
            rfvPhoneNum.Enabled = false;
            divPhonenumber.Visible = false;
            rfvPhoneNum.Enabled = false;
        }

        Int16 BDayID = Convert.ToInt16(EnumHelper.EnumRegisterField.BrithDay);
        var rowBDay = dtCustomRegister.Select("FieldId=" + BDayID).FirstOrDefault();
        if (rowBDay != null)
        {
            lblRegBirthDay.Text = rowBDay["UserShownText"].ToString();
            divBirthDay.Visible = true;
            if (Convert.ToBoolean(rowBDay["IsMandatory"].ToString()))
                rfvBirthDay.Enabled = true;
            else
                rfvBirthDay.Enabled = false;
        }
        else
        {
            rfvBirthDay.Enabled = false;
            divBirthDay.Visible = false;
            rfvBirthDay.Enabled = false;
        }

        //Int16 DescID = Convert.ToInt16(EnumHelper.EnumRegisterField.Description);
        //var rowDesc = dtCustomRegister.Select("FieldId=" + DescID).FirstOrDefault();
        //if (rowDesc != null)
        //{
        //    lblRegd.Text = rowDesc["UserShownText"].ToString();
        //    divD.Visible = true;
        //}
        //else
        //    divD.Visible = false;
    }
    [WebMethod(EnableSession = true)]
    public static void UpdateCaptchaText()
    {
        var GuID = Guid.NewGuid().ToString().Substring(0, 6);

        while (GuID == Guid.Empty.ToString())
            GuID = Guid.NewGuid().ToString().Substring(0, 6);

        HttpContext.Current.Session["captcha"] = GuID;
    }
    public void BindIntroductionMethod()
    {
        try
        {
            DataTable IntroductionMehthod = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "IntroductionMehthod" });
            if (IntroductionMehthod.Rows.Count > 0)
            {
                drpIntroductionMehthod.DataSource = IntroductionMehthod;
                drpIntroductionMehthod.DataTextField = "Name";
                drpIntroductionMehthod.DataValueField = "Value";
                drpIntroductionMehthod.DataBind();
                drpIntroductionMehthod.Items.Insert(0, new ListItem("انتخاب کنید", ""));
            }
        }
        catch { }
    }
    public void checkSession(int UserId)
    {
        if (UserId != null)
        {
            Session.Clear();
            Session.Add("UserId", UserId.ToString());
        }
    }

    public  string toEnglishNumber(string input)
    {
        string EnglishNumbers = "";
        for (int i = 0; i < input.Length; i++)
        {
            if (Char.IsDigit(input[i]))
            {
                EnglishNumbers += char.GetNumericValue(input, i);
            }
            else
            {
                EnglishNumbers += input[i].ToString();
            }
        }
        return EnglishNumbers;
    }

    protected void btnRegLogin_Click(object sender, EventArgs e)
    {
        DataTable userok = Portal.ShopUser.SelectUser(UserType == EnumHelper.EnumUserType.Mobile? toEnglishNumber(GetMobileNumber(txtRegUserName.Text)) : toEnglishNumber(txtRegUserName.Text), toEnglishNumber(txtRegRecivedPass.Text));

       

        if (userok.Rows.Count == 0 || ((userok.Rows[0]["Active"].ToString().Length==0) &&(userok.Rows[0]["Id"].ToString().Length==0)))
        {
            lblRegMassage.Visible = true;
            lblRegMassage.Text = Resources.Resource.InvalidUserOrPass;
        }
        else
        {
           
            if (Convert.ToBoolean(userok.Rows[0]["Active"].ToString()) == true)
            {
                checkSession(Convert.ToInt32(userok.Rows[0]["Id"].ToString()));
                lblRegMassage.Visible = true;
                if(Session["UserId"] != null && IsModal)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpOfParent", string.Format("ParentOpration()"), true);
                    CloseModal();
                    return;
                }
                if (!SuccessRedirect && Session["UserId"] != null)
                {
                    if (Request.Cookies["RefererBackCookie"] != null)
                    {
                        string Referer = Server.UrlDecode(Request.Cookies["RefererBackCookie"].Value.ToString());
                        Response.Cookies["RefererBackCookie"].Expires = DateTime.Now.AddDays(-1);
                        Response.Redirect(Referer);
                    }
                    else
                        Response.Redirect("~/Default.aspx");
                }
                if (SuccessRedirect)
                {
                    if (Request.Cookies["RefererCookie"] != null)
                    {
                        string Referer = Server.UrlDecode(Request.Cookies["RefererCookie"].Value.ToString());
                        Response.Cookies["RefererCookie"].Expires = DateTime.Now.AddDays(-1);
                        Response.Redirect(Referer);
                    }
                    else
                    {
                        DataTable dt = Portal.SiteSetting.SelectRow();
                        if (dt.Rows.Count > 0)
                        {
                            if (dt.Rows[0]["PagerRedirectUser"].ToString() != "")
                                Response.Redirect("~/" + dt.Rows[0]["PagerRedirectUser"].ToString());
                        }
                        else
                            Response.Redirect("~/Default.aspx");
                    }
                }
                //else
                //    doPageLoad();
            }
            else
                lblRegMassage.Text = Resources.Resource.DeactiveUserName;
        }
    }
    protected void btnRegSubmit_Click(object sender, EventArgs e)
    {
        if (divCaptcha.Visible && txtRegCaptcha.Text.ToLower() != this.Session["Captcha"].ToString().ToLower())
        {
            lblRegMassage.Visible = true;
            lblRegMassage.Text = Resources.Resource.CaptchaError;
            if (IsModal)
                try
                {
                    reloadModalBox();
                }
                catch
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpOfParent", string.Format("ParentOpration()"), true);
                }

            var GuID = Guid.NewGuid().ToString().Substring(0, 6);
            HttpContext.Current.Session["captcha"] = GuID;
            Img_Captcha.Attributes.Add("src", "../GenerateCaptcha.ashx?c=" + GuID);
            return;
        }

        DataTable dtSiteSetting = SiteSetting.SelectRow();
        if (dtSiteSetting.Rows.Count > 0)
        {
            if (Convert.ToBoolean(dtSiteSetting.Rows[0]["ReagentIsRequired"]) && divMarketer.Visible && string.IsNullOrEmpty(txtRegMarketerCode.Text))
            {
                lblRegMassage.Visible = true;
                lblRegMassage.Text = Resources.Resource.ReagentstobeEntered;
                return;
            }
        }
       DataTable dtSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "RegisterType" });
        string strPassWord = Function.GetNullString(txtRegPassword.Text);
        string MobileNum = txtRegMobile.Text;
        string Email = txtRegEmail.Text;
        string UserName = "";
        if (Session["UserId"] == null && EditMode == string.Empty)
        {
            if (UserType == EnumHelper.EnumUserType.Mobile)
            {
                MobileNum= GetMobileNumber(txtRegUserName.Text);
         
                if (txtRegMobile.Text == string.Empty)
                    txtRegMobile.Text = GetMobileNumber(txtRegUserName.Text);
            }
            else if (UserType == EnumHelper.EnumUserType.Email)
            {
                Email = txtRegEmail.Text = txtRegUserName.Text;
                if (txtRegEmail.Text == string.Empty)
                    txtRegEmail.Text = txtRegUserName.Text;
            }
            if (PassType != EnumHelper.EnumPasswordType.ByUser)
                strPassWord = GeneratePassword();
        }
        if (PassType == EnumHelper.EnumPasswordType.Mobile)
        {
            MobileNum = GetMobileNumber(txtRegUserName.Text);


        }
            
        if (PassType == EnumHelper.EnumPasswordType.Email)
            Email = txtRegUserName.Text;

        int? province = null;
        if (hfSelectedCity.Value != "")
            province = Convert.ToInt32(hfSelectedCity.Value);

        string msg = Resources.Resource.ErrorRegistration;
        int Id = 0;

        if (Session["UserId"] != null && EditMode != string.Empty)
        {
            Id = Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]);
        }
        DataRow Dr_Save = null;
        try
        {
            short Type = 1;

            if (hfRegisterType.Value != "")
                Type = Convert.ToInt16(hfRegisterType.Value);

            if (Response.Cookies["ReagentCookie"] != null)
            {
                Type = 2;
            }
            if (Request["ref"] != null)
            {
                Type = 2;
                if (CheckEmailIsValid(Request["ref"]))
                    txtRegMarketerCode.Text = Request["ref"].ToString();
                else
                {
                    lblRegMassage.Visible = true;
                    lblRegMassage.Text = Resources.Resource.IncorrectLink; return;
                }
            }

            if (hfRegisterType.Value != "")
                Type = Convert.ToInt16(hfRegisterType.Value);

            if (Session["UserId"] != null)
                if (ViewState["Type"] == "1")
                    txtRegEmail.Text = txtRegUserName.Text;

            Int16? IntroductionMehthod = null;
            if (drpIntroductionMehthod != null && drpIntroductionMehthod.SelectedValue != string.Empty && Int16.Parse(drpIntroductionMehthod.SelectedValue) != 0)
                IntroductionMehthod = Int16.Parse(drpIntroductionMehthod.SelectedValue);

            string Xml = null;
            if (Session["UserId"] == null)
            {
                SateManagment stateManagement = new SateManagment();
                Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
            }

            string CampaignId = null;
            if (Response.Cookies["cCampaign"] != null)
            {
                SateManagment stateManagement = new SateManagment();
                CampaignId = stateManagement.GetIndividualCookies("cCampaign");
                if (CampaignId == string.Empty)
                    CampaignId = null;
            }

          
            Dr_Save = ShopUser.InsertRow(txtRegName.Text, txtRegFamily.Text, strPassWord, province, Email, MobileNum, txtRegTell.Text, txtRegAddress.Text,
            txtRegpostalcode.Text, true, DateTime.Now, "", IntroductionMehthod, -2, Xml, new object[] { "Id", Id, "AdminId", null,
               "PrivateCod", Function.GetNullString(txtRegPrivateCod.Text), "MarketerCode", Function.GetNullString(txtRegMarketerCode.Text),
               "Type", Type, "AccountNumber", Function.GetNullString(txtRegAccountNum.Text), "UserName",(UserType == EnumHelper.EnumUserType.Mobile?MobileNum:txtRegUserName.Text) , "NationalCode", txtRegNationalCode.Text,
               "BrithDayDate", Function.ConvertToMiladi(dpBirthDay.Text.ToString()), "CampaignId", CampaignId});

            if (Dr_Save != null)
            {

                if (Convert.ToBoolean(Dr_Save[0]) || ((Dr_Save[4].ToString() == "3") && (Dr_Save[5].ToString() == "2")))
                {
                    int TypeSms = 18;
                    //Dr_Save[4].ToString() == "3" نام کاربری تکراری است
                    //dtSetting.Rows[0]["Value"].ToString() == "2" ورود با رمز یک بار مصرف
                    if (((Dr_Save[4].ToString() == "3") && (Dr_Save[5].ToString() == "2")))
                        TypeSms = 34;

                    if (EditMode == string.Empty)
                    {
                        if (PassType == EnumHelper.EnumPasswordType.Mobile)
                            SendSms(toEnglishNumber(strPassWord), toEnglishNumber(MobileNum), TypeSms);
                        if (PassType == EnumHelper.EnumPasswordType.Email)
                        {
                            DataTable Dt_EmailInfo = Info.GetMessage(txtRegUserName.Text, 36);
                            DataTable dtDescription = SmsInfo.SelectRowClient(5, true);
                            if (Dt_EmailInfo.Rows.Count > 0)
                            {
                                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                                string MySite = "http://" + url.Authority;
                                string SiteName = "";
                                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                                {
                                    DataTable dtsetting = SiteSetting.SelectRow();
                                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                                }
                                string emailmessage = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{3}", strPassWord).Replace("{2}", txtRegUserName.Text).Replace("{1}", SiteName);

                                DataTable dt = SettingsPost.SelectRow(2);
                                if (dt.Rows.Count > 0)
                                {
                                    bool StatusSend = Helper.SendMail("ارسال رمز عبور", Email, emailmessage, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());
                                    if (StatusSend)
                                    {
                                        lblRegMassage.Text += "<br>" + "کاربر گرامی ،رمز عبور شما به آدرس ایمیلتان ارسال شد ";
                                        lblRegMassage.ForeColor = System.Drawing.Color.Red;
                                    }
                                    else
                                    {
                                        lblRegMassage.Text += "<br>" + "خطا در ارسال رمز عبور به آدرس ایمیل";
                                        lblRegMassage.ForeColor = System.Drawing.Color.Red;
                                    }
                                }
                            }
                        }
                    }
                    SateManagment stateManagement = new SateManagment();/////////
                    stateManagement.DeleteCooki("Basket");/////////////



                    DataTable dtLevel = Levels.SelectAll(null, null);
                    if (dtLevel.Rows.Count > 0 && HasLevel)
                    {
                        Int64 Price = dtLevel.AsEnumerable().Where(r => r.Field<bool>("IsDefault") == true).Select(l => l.Field<Int64>("StartPrice")).FirstOrDefault();
                        if (Price > 0)
                        {
                            DataRow drRet = ShopUser.LevelUpgrade(Convert.ToInt32(ddlLevels.SelectedItem.Value),
                                Convert.ToInt32(Dr_Save["UserId"].ToString()),
                                Function.GetNotNullIntegerValue(drpPayment.SelectedItem.Value),
                                "تغییر سطح کاربری به " + dtLevel.AsEnumerable().Where(r => r.Field<int>("Id") == Convert.ToInt32(ddlLevels.SelectedItem.Value))
                                                                                 .Select(l => l.Field<string>("Title")).FirstOrDefault());
                            try
                            {
                                OnlinePayment(Convert.ToInt32(drpPayment.SelectedValue), Convert.ToInt32(drRet["IdOrderPayment"].ToString()), Convert.ToInt64(drRet["Price"]), Convert.ToInt32(Dr_Save["UserId"].ToString()));
                            }
                            catch (Exception ex)
                            {
                                if (Dr_Save != null && Convert.ToInt32(Dr_Save["UserId"].ToString()) > 0)
                                    ShopUser.DeleteRow(Convert.ToInt32(Dr_Save["UserId"].ToString()));
                                lblRegMassage.Visible = true;
                                lblRegMassage.Text = ex.Message;
                                lblRegMassage.ForeColor = System.Drawing.Color.Red;
                                if (IsModal)
                                    try
                                    {
                                        reloadModalBox();
                                    }
                                    catch
                                    {
                                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpOfParent", string.Format("ParentOpration()"), true);
                                    }
                            }
                        }
                        else
                            EndOpration(Convert.ToInt32(Dr_Save["UserId"].ToString()));

                    }
                    else
                    {
                        EndOpration(Convert.ToInt32(Dr_Save["UserId"].ToString()));
                    }
                }
                else
                {
                    lblRegMassage.Visible = true;
                    lblRegMassage.Text = Dr_Save[1].ToString();
                    lblRegMassage.ForeColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
                    if (IsModal)
                        try
                        {
                            reloadModalBox();
                        }
                        catch
                        {
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpOfParent", string.Format("ParentOpration()"), true);
                        }
                }

                //خواندن آدرس برگشت به جایی که از آنجا اقدام به ثبت نام کرده ایم
                if (Session["UserId"] != null && Request.Cookies["RefererCookie"] != null)
                {
                    string Referer = Server.UrlDecode(Request.Cookies["RefererCookie"].Value.ToString());
                    Response.Cookies["RefererCookie"].Expires = DateTime.Now.AddDays(-1);
                    Response.Redirect(Referer);
                }
                else if (Session["UserId"] != null && Request.Cookies["RefererBackCookie"] != null && (EditMode == string.Empty))
                {
                    string Referer = Server.UrlDecode(Request.Cookies["RefererBackCookie"].Value.ToString());
                    Response.Cookies["RefererBackCookie"].Expires = DateTime.Now.AddDays(-1);
                    Response.Redirect(Referer);
                }
                else if (Session["UserId"] != null && Response.Cookies["ReagentCookie"] != null && Request.Cookies["ReagentCookie"].Value.ToString() != string.Empty && !IsModal)
                {
                    string Referer = Server.UrlDecode(Request.Cookies["ReagentCookie"].Value.ToString());
                    Response.Cookies["ReagentCookie"].Expires = DateTime.Now.AddDays(-1);
                    Response.Redirect(Referer);
                }
                //else
                //    Response.Redirect("~/Default.aspx");
                ///////////
            }
        }
        catch (Exception ex)
        {
            lblRegMassage.Visible = true;
            lblRegMassage.Text = Resources.Resource.ErrorRegistration;
            lblRegMassage.ForeColor = System.Drawing.Color.Red;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Resources.Resource.ErrorRegistration), true);
            if (IsModal)
                try
                {
                    reloadModalBox();
                }
                catch
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpOfParent", string.Format("ParentOpration()"), true);
                }
        }
    }
    protected string GeneratePassword()
    {
        Random rand = new Random();
        return rand.Next(100000, 999999).ToString();
    }
    #region OnlinePayment
    public void OnlinePayment(int PaymentId, int IdOrderPayment, long Price, int UserId)
    {
        string domain = "Bank.aspx";

        string callbackPage = "";
        DataTable dt = Portal.OrderPayment.UpgradeLevelOnlineSelect(IdOrderPayment, UserId);

        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + IdOrderPayment.ToString() + "&ui=" + Session["UserId"].ToString().Split('~')[0];

        if (dt.Rows.Count > 0)
        {
            long PriceRial = 0;
            long PriceToman = 0;

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
            {
                PriceRial = Price;
                PriceToman = Convert.ToInt64(Price.ToString().Substring(0, Price.ToString().Length - 1));
            }

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
            {
                PriceToman = Price;
                PriceRial = Convert.ToInt64(Price.ToString() + "0");
            }

            switch (Convert.ToInt32(dt.Rows[0]["BankId"].ToString()))
            {
                #region bank Parsian
                case 2://بانک پارسیان
                       ///گرفتن اطلاعات بانک پارسیان
                    BankParisan.SaleService bParsian = new BankParisan.SaleService();
                    BankParisan.ClientSaleRequestData requestData = new BankParisan.ClientSaleRequestData();
                    requestData.Amount = Convert.ToInt32(PriceRial);
                    requestData.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                    requestData.OrderId = IdOrderPayment;
                    requestData.CallBackUrl = callbackPage;
                    BankParisan.ClientSaleResponseData service = bParsian.SalePaymentRequest(requestData);
                    if (service.Status == 0 && service.Token > 0)
                    {
                        Response.Redirect("https://pec.shaparak.ir/NewIPG/?Token=" + service.Token.ToString());
                    }
                    else
                        throw (new Exception(" خطا در اتصال کد  خطا " + service.Status));

                    ///ثبت فیش جهت شارژ پنل
                    break;

                #endregion bank Parsian

                #region Mellat
                case 1:

                    try
                    {
                        string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                        string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
                        BankMelat.PaymentGatewayImplService service1 = new BankMelat.PaymentGatewayImplService();
                        string result = "";
                        try
                        {

                            result = service1.bpPayRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()),
                               dt.Rows[0]["PinCode"].ToString(),
                              dt.Rows[0]["Password"].ToString(),
                               IdOrderPayment,
                               PriceRial,
                               date,
                               time,
                               "Data",
                               callbackPage,
                               0);
                        }
                        catch (Exception ex)
                        {
                            lblRegMassage.Text = " خطا در اتصال کد   ";
                            lblRegMassage.Visible = true;
                        }


                        String[] resultArray = result.Split(',');

                        if (resultArray[0] == "0")
                        {

                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postRefId('" + resultArray[1].ToString() + "');</script> ", false);
                        }
                        else
                        {
                            lblRegMassage.Text = " خطا در اتصال کد  خطا " + resultArray[0];
                            lblRegMassage.Visible = true;
                        }

                    }
                    catch (Exception err)
                    {


                        lblRegMassage.Visible = true;
                        lblRegMassage.Text = "ملت خطا در برقراری ارتباط با بانک" + err.Message;

                    }

                    break;

                #endregion Mellat

                #region ZarinPal
                case 9:

                    try
                    {
                        System.Net.ServicePointManager.Expect100Continue = false;

                        Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                        string Authority;

                        int Status = zp.PaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman) + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString().Split('~')[0], "", "", callbackPage, out Authority);

                        if (Status == 100)
                        {
                            Response.Redirect("https://www.zarinpal.com/pg/StartPay/" + Authority);
                        }
                        else
                        {
                            lblRegMassage.Text = " خطا در اتصال کد خطا " + Status;
                            lblRegMassage.Visible = true;
                        }

                    }

                    catch (Exception err)
                    {

                        lblRegMassage.Text = " خطا در اتصال کد خطا " + err.Message;
                        lblRegMassage.Visible = true;
                    }

                    break;
                #endregion ZarinPal

                #region JahanPay
                case 10:
                    Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ servicejahan = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();

                    string statusjaha = servicejahan.requestpayment(dt.Rows[0]["PinCode"].ToString(), PriceToman.ToString(), callbackPage, IdOrderPayment.ToString(), "", "");

                    if (Convert.ToInt64(statusjaha) >= 0)
                        Response.Redirect("http://www.jahanpay.com/pay_invoice/" + statusjaha);
                    else
                    {

                        lblRegMassage.Text = " خطا در اتصال کد خطا " + statusjaha.ToString();
                        lblRegMassage.Visible = true;


                    }
                    break;
                #endregion JahanPay

                //تست نشده است

                #region IranZamin
                case 11:

                    string pgwPage = "https://sep.shaparak.ir/Payment.aspx";


                    try
                    {
                        // Session["ResNum"] = fish.ToString();
                        pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + IdOrderPayment + "&MID=" + dt.Rows[0]["PinCode"].ToString()
                                    + "&RedirectURL=" + callbackPage;

                        Response.Redirect(pgwPage, true);
                    }
                    catch (Exception err)
                    {
                        lblRegMassage.Text = "خطا در برقراری ارتباط با بانک";
                        lblRegMassage.Visible = true;

                    }


                    break;
                    #endregion IranZamin
            }
        }
    }
    #endregion OnlinePayment

    protected void EndOpration(int UserId)
    {
        if (Session["UserId"] == null)
        {
            if (PassType != EnumHelper.EnumPasswordType.ByUser)
            {
                //if (SuccessRedirect)
                //{
                //    divRegisterSuccess.Visible = true;
                //    return;
                //}
                //else
                //{
                    divAccountnumber.Visible = divAdress.Visible = divBirthDay.Visible = divCaptcha.Visible = divCity.Visible = divEmail.Visible = divFamily.Visible = false;
                    divIntMethod.Visible = divMobile.Visible = divName.Visible = divNationalCode.Visible = divPass.Visible = divPassTwo.Visible = divPhonenumber.Visible = false;
                    divPostalcode.Visible = divPrice.Visible = divPrivateCod.Visible = divProvince.Visible = divMarketer.Visible = divMarketerEmail.Visible = divRegisterSuccess.Visible = false;
                    divUserSendPassInfo.Visible = divButtons.Visible = false;
                    divRecivedPass.Visible = true;
                   
                    return;
                //}
            }

            checkSession(UserId);
            txtRegName.Text = "";
            txtRegFamily.Text = "";
            txtRegAddress.Text = "";
            txtRegEmail.Text = "";
            txtRegMobile.Text = "";
            txtRegTell.Text = "";
            txtRegpostalcode.Text = "";

            drpProvince.ClearSelection();
            drpCity.ClearSelection();

            lblRegMassage.Visible = true;
            lblRegMassage.Text = Resources.Resource.RegistrationWasSuccessful;

            if(IsModal)
            {
                CloseModal();
                return;
            }

            if (SuccessRedirect)
            {
                DataTable dt = Portal.SiteSetting.SelectRow();
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["PagerRedirectUser"].ToString() != "")
                        Response.Redirect("~/" + dt.Rows[0]["PagerRedirectUser"].ToString());
                    else
                        Response.Redirect("~/Default.aspx");
                }
                //else
            }
        }
        else
        {
            if (IsModal)
            {
                CloseModal();
                return;
            }
            else
            {
                plcComplate.Visible = false;
                PlcLogin.Visible = false;
                divButtons.Visible = false;
                divSuccessEdit.Visible = true;
            }
            //string strScript = "ShowMsg('" + Resources.Resource.RegistrationWasSuccessful + "', false, '');";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "message", strScript, true);
        }
    }

    [WebMethod]
    public static bool CheckEmailIsValid(string Email)
    {
        return (ShopUser.EmailIsValid(Email));
    }

    [WebMethod]
    public static bool CheckPrivateCod(string PrivateCod)
    {
        return (ShopUser.PrivateCodIsValid(PrivateCod));
    }

    #region BindProvince
    public void BindProvince()
    {
        try
        {
            DataTable Dt_Province = Province.SelectParent(0);
            if (Dt_Province.Rows.Count > 0)
            {
                UpProvince.Visible = true;
                drpProvince.DataSource = Dt_Province;
                drpProvince.DataTextField = "Name";
                drpProvince.DataValueField = "Id";
                drpProvince.DataBind();
                drpProvince.Items.Insert(0, new ListItem(Resources.Resource.Selectone, ""));
                drpCity.Items.Insert(0, new ListItem(Resources.Resource.Selectone, ""));
            }
            else
            {
                UpProvince.Visible = false;
            }
        }
        catch { }
    }
    #endregion BindProvince

    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.drpCity.Items.Clear();
        //drpCity.SelectedIndex = 0;
        if (drpProvince.SelectedValue != "")
        {
            DataTable dtProvinceVar = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
            DataRow drClone = dtProvinceVar.NewRow();
            dtProvinceVar.Rows.InsertAt(drClone, 0);
            this.drpCity.DataSource = dtProvinceVar;
            this.drpCity.DataTextField = "Name";
            this.drpCity.DataValueField = "Id";
            this.drpCity.DataBind();
        }
    }

    private void SendSms(string Password, string Mobile,int type)
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(type, false);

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

                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{3}", Password).Replace("{2}", txtRegUserName.Text).Replace("{1}", SiteName);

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
                            _Sb.Append("<root><item><IdUser></IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 4);
                            //if (dtSetting.Rows[0]["Value"].ToString() == "1")// ثبت نام و دریافت رمز دائمی
                            //{
                           
                            //}
                            //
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

    //private void SendEmail(object ob)
    //{
    //    if (ViewState["SelectedUser"] != null)
    //    {
    //        try
    //        {
    //            XmlDocument xmldoc = new XmlDocument();

    //            if (ViewState["SelectedUser"] == "")
    //                return;

    //            string[] arr = new string[] { };

    //            ArrayList input = (ArrayList)ob;
    //            StringBuilder _Sb = (StringBuilder)input[2];
    //            int sendId = (int)input[3];

    //            xmldoc.LoadXml(ViewState["SelectedUser"].ToString());

    //            XmlNodeList nodes = xmldoc.SelectNodes("root/Item");

    //            foreach (XmlNode node in nodes)
    //            {
    //                XmlNode nodeEmail = node.SelectSingleNode("Email");
    //                XmlNode nodeUser = node.SelectSingleNode("Id");

    //                ViewState["Upload"] = Convert.ToInt32(ViewState["Upload"]) + 1;
    //                //numbers.Add(nodeEmail.InnerText);
    //                //UserId.Add(nodeUser.InnerText);

    //                string SiteName = "";

    //                //if (txtRegDescription.Html.Contains("{1}"))
    //                //{
    //                //    DataTable dtsetting = SiteSetting.SelectRow();
    //                //    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
    //                //}

    //                //string pass = "";
    //                //string usernam = "";
    //                //if ((txtRegDescription.Html.Contains("{2}") || txtRegDescription.Html.Contains("{3}")) && rdUser.SelectedValue == "1") //کاربران عضو سایت کاربری و رمز عبور دارند فقط 
    //                //{
    //                //    DataTable dtShopUser = ShopUser.SelectRow(Convert.ToInt32(nodeUser.InnerText));
    //                //    pass = dtShopUser.Rows[0]["Password"].ToString();
    //                //    usernam = dtShopUser.Rows[0]["Email"].ToString();
    //                //}

    //                //string DESC = txtRegDescription.Html.Replace("{0}", input[5].ToString()).Replace("{3}", pass).Replace("{2}", usernam).Replace("{1}", SiteName);

    //                //bool statues = SendMail(txtRegTitle.Text, nodeEmail.InnerText, DESC, input[0].ToString(), input[1].ToString(), input[4].ToString());

    //                //_Sb.Append("<item><IdUser>" + nodeUser.InnerText + "</IdUser><SmsId></SmsId><S>" + Convert.ToInt32(statues) + "</S></item>");

    //            }

    //            _Sb.Append("</root>");

    //            //Send.InsertUser(_Sb.ToString(), sendId, Convert.ToInt16(rdUser.SelectedValue));

    //        }
    //        catch (Exception ex)
    //        {
    //        }
    //    }
    //}

    //private bool SendMail(string MailSubject, string ToMailAddress, string Body, string MailAddressName, string MailPassword, string SMTP)
    //{
    //    string Subj = MailSubject;
    //    SmtpClient smtp = new SmtpClient();
    //    MailMessage mal = new MailMessage();

    //    mal.To.Add(ToMailAddress);
    //    mal.Subject = MailSubject;
    //    mal.SubjectEncoding = Encoding.UTF8;
    //    mal.IsBodyHtml = true;
    //    mal.From = new MailAddress(MailAddressName, MailSubject);
    //    mal.BodyEncoding = Encoding.UTF8;
    //    mal.IsBodyHtml = true;

    //    mal.Body = Body;
    //    mal.Headers.Add("X-Subscribe-Email", MailAddressName);
    //    mal.Headers.Add("X-Abuse-Reports-To", MailAddressName);
    //    mal.Headers.Add("Errors-To", MailAddressName);
    //    mal.Headers.Add("List-Owner", MailAddressName);
    //    mal.Headers.Add("List-Help", "<mailto:" + MailAddressName + "(only enquiries only)");

    //    mal.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
    //    mal.Priority = MailPriority.High;

    //    smtp.UseDefaultCredentials = false;
    //    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

    //    NetworkCredential net = new NetworkCredential(MailAddressName, MailPassword);
    //    smtp.Credentials = net;
    //    smtp.Host = SMTP.ToString();//"Smtp.gmail.com";

    //    if (SMTP.ToLower().Contains("gmail.com") || SMTP.ToLower().Contains("yahoo.com"))
    //    {
    //        smtp.Port = 587;
    //        smtp.EnableSsl = true;
    //    }
    //    else
    //    {
    //        if (MailAddressName.ToString().ToLower().Contains("gmail.com"))
    //        {
    //            try
    //            {
    //                smtp.EnableSsl = true;
    //                smtp.Port = 587;
    //            }
    //            catch { }
    //        }
    //        else
    //        {
    //            try
    //            {
    //                smtp.EnableSsl = false;
    //                smtp.Port = 25;

    //            }
    //            catch { }
    //        }
    //    }

    //    try
    //    {
    //        smtp.Send(mal);
    //        return true;
    //    }
    //    catch (SmtpException ex)
    //    {
    //        return false;
    //    }
    //}

    [WebMethod]
    public static string GetCityList(string ProvinceID)
    {
        DataTable dtProvience =  Province.SelectParent(Convert.ToInt32(ProvinceID));
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dtProvience.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dtProvience.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return serializer.Serialize(rows);
    }

    //private void SendEmail(string Email)
    //{
    //    DataTable Dt_EmailInfo = Info.GetMessage(txtUserName.Text, 36);
    //    if (Dt_EmailInfo.Rows.Count > 0)
    //    {
    //        string emailmessage = Helper.getText2(Function.GetNullString(Dt_EmailInfo.Rows[0]["Description"].ToString()));
    //        emailmessage = Regex.Replace(emailmessage, @"<[^>]+>|&nbsp;", "").Trim();
    //        DataTable dt = SettingsPost.SelectRow(2);
    //        if (dt.Rows.Count > 0)
    //        {
    //            try
    //            {
    //                bool StatusSend = Helper.SendMail("ارسال رمز عبور", Email, emailmessage, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());
    //                if (StatusSend)
    //                {
    //                    LblMessage.Text += "<br>" + "کاربر گرامی ،رمز عبور شما به آدرس ایمیلتان ارسال شد ";
    //                    LblMessage.ForeColor = System.Drawing.Color.Red;
    //                }
    //                else
    //                {
    //                    LblMessage.Text += "<br>" + "خطا در ارسال رمز عبور به آدرس ایمیل";
    //                    LblMessage.ForeColor = System.Drawing.Color.Red;
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                LblMessage.Text += "<br>" + "خطا در ارسال رمز عبور به آدرس ایمیل" + "<br>" + "لطفا با مدیریت تماس بگیرید";
    //                LblMessage.ForeColor = System.Drawing.Color.Red;
    //            }
    //        }
    //    }
    //}

   private string GetMobileNumber(string mNumber)
    {
        string MobileNum = "";
        if (dtMobileFormat!=null && dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
        {
           // string str = mNumber.Replace(" ", String.Empty);
            //MobileNum = "0" + str.Substring(3, mNumber.Length - 3);
            MobileNum = mNumber;
        }
        else
        {

            System.Globalization.CultureInfo c = new System.Globalization.CultureInfo(CultureInfo.CurrentCulture.Name);
            var ri = new RegionInfo(c.Name);
            string countryAbbrivation = ri.TwoLetterISORegionName;
            string isoCountryCode = Helper.getCountryCode(countryAbbrivation);
            string str = mNumber.Replace(" ", String.Empty);
            MobileNum = "0" + str.Substring(isoCountryCode.Length, str.Length - isoCountryCode.Length);

        }

        return MobileNum; 
    }

    
}