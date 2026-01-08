
using System;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;
using System.IO;
using System.Drawing.Imaging;
using Portal;

public partial class Default9 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var dt = ReservationSetting.SelectAll(null, null, null);
        Literal1.Text = "";
        foreach (DataRow row in dt.Rows)
        {
            var UserType = (EnumHelper.EnumReservationField)(Convert.ToInt16(row["FieldId"].ToString()));

            switch (UserType)
            {
                case EnumHelper.EnumReservationField.Name:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";

                    Literal1.Text += @"<span id = 'TxtName'> نام </span>
                                        <input id='txtName' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.LastName:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @"<span id = 'lblFamil'> نام خانوادگی </span>
                                        <input id='txtLastName' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.Mobile:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <span id = 'lblMobile'> تلفن همراه </span>
                                        <input id='TxtMobile' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.NationalCode:
                    Literal1.Text += @"<div id='divShowNationCode' style='display: none' class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <span id = 'lblNationalCode'> کد ملی </span>
                                        <input id='txtNationalCode' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.Email:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <span id = 'lblEmail'> ایمیل </span>
                                        <input id='txtEmail' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                
                case EnumHelper.EnumReservationField.EnglishName:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"<span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <span id = 'lblEnglishName'> نام به انگلیسی </span>
                                        <input id='txtEnglishName' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.EnglishFamily:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @"<span id = 'lblEnglishFamily'> نام خانوادگی به انگلیسی </span>
                                        <input id='txtEnglishFamily' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.CompanyName:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @"<span id = 'lblCompanyName'> نام شرکت </span>
                                        <input id='txtCompanyName' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.EnglishCompanyName:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <span id = 'lblEnglishCompanyName'> نام شرکت به انگلیسی </span>
                                        <input id='txtEnglishCompanyName' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.CompanyPhone:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @"<span id = 'lblCompanyPhone'> تلفن شرکت </span>
                                        <input id='txtCompanyPhone' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.PositionInTheCompany:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @"<span id = 'lblPositionInTheCompany'> سمت در شرکت </span>
                                        <input id='txtPositionInTheCompany' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.CompanyAddress:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <span id = 'lblCompanyAddress'> آدرس شرکت </span>
                                        <input id='txtCompanyAddress' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                case EnumHelper.EnumReservationField.Sex:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @"  <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <label for='male'>مرد</label>
                                        <input type = 'radio' id = 'male' name = 'gender' value = '0' >
                                        <label for= 'female' > زن </ label >
                                        <input type = 'radio' id = 'female' name = 'gender' value = '1' >
                                         </div>";
                    break;
                case EnumHelper.EnumReservationField.Password:
                    Literal1.Text += @"<div class='col-md-6 col-sm-6 col-xs-12 form-group form-wrapper'>
                                       <span class='block'></span>";
                    if (Convert.ToBoolean(row["IsMandatory"].ToString()))
                        Literal1.Text += @" <span class='FB-Rq' style='color: Red'>*</span>";
                    Literal1.Text += @" <span id = 'lblPassword'> Password </span>
                                        <input id='txtPassword' class='form-control' type='text' value=''/>
                                        </div>";
                    break;
                    //case EnumHelper.EnumUserType.Email:
                    //    regexMobileValid.Enabled = false;
                    //    regexEmailValid.Enabled = true;
                    //    regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                    //    regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    //    divUserSendPassInfo.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    //    lblRegSendPassSuccess.Text = Resources.Resource.Email;
                    //    lblRegLoginBy.Text = string.Format(Resources.Resource.ToJoinTheSite, Resources.Resource.Email);
                    //    plcCountryCode.Visible = false;
                    //    break;
                    //case EnumHelper.EnumUserType.Mobile:
                    //    regexEmailValid.Enabled = false;
                    //    regexMobileValid.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    //    regexEmailValid.Style.Add(HtmlTextWriterStyle.Display, "none");
                    //    divUserSendPassInfo.Style.Add(HtmlTextWriterStyle.Display, "inline");
                    //    lblRegSendPassSuccess.Text = Resources.Resource.Mobile;
                    //    lblRegLoginBy.Text = string.Format(Resources.Resource.ToJoinTheSite, Resources.Resource.Mobile);
                    //    if (dtMobileFormat[0]["Value"].ToString() == "1") //نمایش به فرمت رسمی کشور
                    //    {
                    //        regexMobileValid.Enabled = true;
                    //        txtRegUserName.MaxLength = 11;
                    //        plcCountryCode.Visible = false;
                    //    }
                    //    else
                    //    {
                    //        regexMobileValid.Enabled = false;
                    //        plcCountryCode.Visible = true;
                    //        Module_CountryPhoneNumberPrefix CountryPhoneNumberPrefix = (Module_CountryPhoneNumberPrefix)Page.LoadControl("~/Module/CountryPhoneNumberPrefix.ascx");
                    //        TextBox txt = txtRegUserName;
                    //        CountryPhoneNumberPrefix.txtCountryPhoneName = txt; ;
                    //        CountryPhoneNumberPrefix.DataBind();
                    //        plcCountryCode.Controls.Add(CountryPhoneNumberPrefix);
                    //    }

                    //break;
            }
            //if (row["FieldId"].ToString() == "1")
            //    Literal1.Text = @"
            //                        <div id='divShowNationCode'  class='col-md-6 col-sm-6 col-xs-12 form-wrapper form-group '>
            //                                    <span class='block'></span>
            //                    <span class='FB-Rq' style='color: Red;'>*</span>
            //                    <span id = 'lblNationalCode' > کد ملی</span>
            //                    <input id = 'txtNationalCode' maxlength='10' class='form-control' type='text' />
            //                </div>
            //                                                               ";
            //Literal1.DataBind();
        }

    }





}