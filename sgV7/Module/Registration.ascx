<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Registration.ascx.cs" Inherits="Module_Registration" %>

<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Src="~/Module/CountryPhoneNumberPrefix.ascx" TagPrefix="uc1" TagName="CountryPhoneNumberPrefix" %>
<style>
    .divUserName .bootstrap-select:not([class*=col-]):not([class*=form-control]):not(.input-group-btn) {
        width: 74px;
    }

    .divUserName .bootstrap-select > .dropdown-toggle {
        padding-right: 25px;
        padding-left: 25px;
    }
</style>
<script>
    function pageLoad() {
    }
</script>
<asp:Panel ID="pnlRegister" runat="server">
    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">

        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnRegSubmit" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnRegLogin" EventName="Click" />
        </Triggers>
        <ContentTemplate>

            <asp:UpdateProgress ID="updateProgress" runat="server">
                <ProgressTemplate>
                    <div class="divWaiting2" id="divWaiting">
                        <div class="loadmtn">
                            <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server"
                                ImageAlign="Middle" ImageUrl="/Themes/Admintheme/Image/ajax-loader.gif" />
                        </div>
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
            <%--   <div id="divDefualt" runat="server">--%>
            <asp:PlaceHolder ID="PlcLogin" runat="server" Visible="true">
                <div id="divUserSendPassInfo" runat="server" class="col-md-12 col-sm-12 col-xs-12">
                    <p style="white-space: initial;">
                        <em class="fas fa-user-plus fa-2x"></em>
                        <%--  <span>برای عضویت در سایت </span>--%>
                        <%--<span</span>--%>
                        <asp:Label ID="lblRegLoginBy" runat="server" Text=""></asp:Label>
                        <%-- <span>خود را وارد نمایید تا رمز عبور برای شما ارسال شود.</span>--%>
                    </p>
                </div>
                <div runat="server" id="divPrice" visible="false" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <div>
                        <asp:Label ID="lblRegLevel" runat="server" Text=""></asp:Label>
                        <asp:DropDownList ID="ddlLevels" runat="server" CssClass="form-control"></asp:DropDownList>
                        <br />
                    </div>
                    <div>
                        <%=Resources.Resource.SelectBank %>
                        <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" class="form-control">
                        </asp:DropDownList>
                    </div>
                </div>
                <div runat="server" id="divUserName" class="form-group col-md-7 col-sm-10 col-xs-10">
                    <asp:RequiredFieldValidator ID="rfvUser" runat="server"
                        ControlToValidate="txtRegUserName" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1">
                    </asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegUserName" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegUserName" Style="direction: ltr;" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regexMobileValid" ForeColor="Red" runat="server" ValidationExpression="^09[0-9]{9}$" ValidationGroup="validationSave1"
                        ControlToValidate="txtRegUserName" ErrorMessage="فرمت شماره موبایل صحیح نمی باشد" Style="font-size: 12px;"></asp:RegularExpressionValidator>
                    <asp:RegularExpressionValidator ID="regexEmailValid" runat="server" ValidationGroup="validationSave1" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                        ControlToValidate="txtRegUserName" ForeColor="Red" ErrorMessage="فرمت ایمیل صحیح نمی باشد" Style="font-size: 12px;"></asp:RegularExpressionValidator>


                </div>
                <div class="form-group col-md-2 col-sm-2 col-xs-2 noPad" style="margin-top: 20px;">
                    <asp:PlaceHolder ID="plcCountryCode" Visible="false" runat="server"></asp:PlaceHolder>
                </div>
                <div class="form-group col-md-7 col-sm-10 col-xs-12" id="divPass" runat="server">
                    <asp:RequiredFieldValidator ID="rfvPass" runat="server"
                        ControlToValidate="txtRegPassword" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <label>
                        <asp:Label ID="lblRegPassword" runat="server" Text=""></asp:Label>
                    </label>
                    <asp:TextBox ID="txtRegPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                </div>
                <div class="form-group col-md-7 col-sm-10 col-xs-12" id="divPassTwo" runat="server">
                    <asp:RequiredFieldValidator ID="rfvRePass" runat="server"
                        ControlToValidate="txtRegPassword" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <label><%=Resources.Resource.ConfirmPass %></label>
                    <asp:TextBox ID="txtRegPasswordTwo" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator1" runat="server"
                        ControlToCompare="txtRegPassword" ControlToValidate="txtRegPasswordTwo"
                        Display="Dynamic" ErrorMessage="<%$Resources:Resource, Confirmpassword %>"
                        ForeColor="Red" ValidationGroup="validationSave1"
                        Font-Size="9pt"></asp:CompareValidator>
                </div>
                <div class="form-group col-md-7 col-sm-10 col-xs-12" id="divIntMethod" runat="server">
                    <asp:RequiredFieldValidator ID="rfvIMethod" runat="server" InitialValue=" "
                        ControlToValidate="drpIntroductionMehthod" Display="Dynamic"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegIntroductionMehthod" runat="server" Text=""></asp:Label>
                    <asp:DropDownList ID="drpIntroductionMehthod" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </div>
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="plcComplate" runat="server">
                <div class="form-group col-md-7 col-sm-10 col-xs-12" id="divMarketer" runat="server">
                    <div runat="server" id="divMarketerEmail">
                        <asp:RequiredFieldValidator ID="RqMarketerIsRequired" runat="server"
                            ControlToValidate="txtRegMarketerCode" Display="Dynamic" ErrorMessage="*"
                            ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                        <label><%=Resources.Resource.ReagentsID %></label>
                        <asp:HiddenField runat="server" Visible="false" ID="hfRegisterType" />
                        <asp:TextBox ID="txtRegMarketerCode" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group col-md-7 col-sm-10 col-xs-12" runat="server" id="divPrivateCod">
                    <asp:RequiredFieldValidator ID="rfvPCode" runat="server" ErrorMessage="*"
                        ControlToValidate="txtRegPrivateCod" Display="Dynamic"
                        ForeColor="Red" ValidationGroup="validationSave1">
                    </asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegRegistrationcode" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegPrivateCod" runat="server" CssClass="form-control"></asp:TextBox>

                </div>
                <div id="divName" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <asp:RequiredFieldValidator ID="rfvName" runat="server"
                        ControlToValidate="txtRegName" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1">
                    </asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegName" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegName" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div id="divFamily" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <asp:RequiredFieldValidator ID="rfvFamily" runat="server"
                        ControlToValidate="txtRegFamily" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1">
                    </asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegLastName" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegFamily" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div id="divNationalCode" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <asp:RequiredFieldValidator ID="rfvNationalCode" runat="server"
                        ControlToValidate="txtRegNationalCode" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1">
                    </asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegNationalCode" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegNationalCode" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div id="divBirthDay" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <div>
                        <asp:Label ID="lblRegBirthDay" runat="server" Text=""></asp:Label>
                    </div>
                    <rhp:DatePicker ID="dpBirthDay" runat="server" DatePersian="" LabelText=""
                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                    <asp:RequiredFieldValidator ID="rfvBirthDay" runat="server" ControlToValidate="dpBirthDay" Display="Dynamic"
                        ErrorMessage="*" ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                </div>
                <asp:UpdatePanel ID="UpProvince" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <div id="divProvince" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                            <asp:Label ID="lblRegProvince" runat="server" Text=""></asp:Label>
                            <asp:DropDownList ID="drpProvince" onchange="FillCityList(this);"
                                CssClass="form-control" runat="server">
                                <asp:ListItem Selected="True" Value=""></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvProvince" runat="server" InitialValue=" "
                                ControlToValidate="drpProvince" Display="Dynamic"
                                ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                        </div>
                        <div id="divCity" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                            <asp:Label ID="lblRegCity" runat="server" Text=""></asp:Label>
                            <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server" onchange="GetCityValue(this);" DataTextField="Name" DataValueField="Id">
                            </asp:DropDownList>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div class="form-group col-md-7 col-sm-10 col-xs-12" id="divPostalcode" runat="server">
                    <asp:RequiredFieldValidator ID="rfvPostalCode" runat="server"
                        ControlToValidate="txtRegpostalcode" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegPostalcode" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegpostalcode" runat="server" MaxLength="10" CssClass="form-control"></asp:TextBox>
                    <asp:RegularExpressionValidator ValidationGroup="validationSave1" ID="RgPostalcode" runat="server" ControlToValidate="txtRegpostalcode" Display="Dynamic" ForeColor="Red"
                        ErrorMessage="کد پستی وارد شده صحیح نیست" ValidationExpression="^\d{10}"> </asp:RegularExpressionValidator>
                </div>
                <div id="divPhonenumber" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <asp:RequiredFieldValidator ID="rfvPhoneNum" runat="server"
                        ControlToValidate="txtRegTell" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegPhonenumber" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegTell" runat="server" CssClass="form-control"></asp:TextBox>

                    <asp:RegularExpressionValidator ValidationGroup="validationSave1" ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtRegTell" Display="Dynamic" ForeColor="Red"
                        ErrorMessage="لطفا عدد وارد نمایید" ValidationExpression="^\d+$"> </asp:RegularExpressionValidator>
                </div>
                <div class="form-group col-md-7 col-sm-10 col-xs-12" id="divMobile" runat="server">
                    <asp:RequiredFieldValidator ID="rfvMobile" runat="server"
                        ControlToValidate="txtRegMobile" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegMobilePhone" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegMobile" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RegularExpressionValidator ValidationGroup="validationSave1" ID="RgMobile" runat="server" ControlToValidate="txtRegMobile" Display="Dynamic" ForeColor="Red"
                        ErrorMessage="تلفن همراه وارد شده صحیح نیست" ValidationExpression="^09[0-9]{9}$"> </asp:RegularExpressionValidator>
                </div>
                <div class="form-group col-md-7 col-sm-10 col-xs-12" runat="server" id="divEmail">
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                        ControlToValidate="txtRegEmail" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegEmail" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegEmail" runat="server" CssClass="form-control"></asp:TextBox>

                </div>
                <div id="divAccountnumber" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <asp:RequiredFieldValidator ID="rfvAccNum" runat="server"
                        ControlToValidate="txtRegAccountNum" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegAccountnumber" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegAccountNum" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>

                </div>
                <div id="divAdress" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                    <asp:RequiredFieldValidator ID="rfvAddress" runat="server"
                        ControlToValidate="txtRegAddress" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegAdress" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegAddress" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                </div>
                <div id="divCaptcha" runat="server" class="col-md-7 col-sm-10 col-xs-12 form-group">
                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="validationSave1" ClientIDMode="Static" ID="rfvCaptcha"
                        Display="Dynamic" ControlToValidate="txtRegCaptcha" ErrorMessage="*"></asp:RequiredFieldValidator>
                    <asp:Label ID="lblRegCaptcha" runat="server" Text=""></asp:Label>
                    <asp:TextBox ID="txtRegCaptcha" runat="server" CssClass="form-control form-group"></asp:TextBox>
                    <asp:Image ID="Img_Captcha" runat="server" CssClass="chapta" onclick="CaptchaClick(this);" />
                    <p>در صورت ناخوانا بودن روی تصویر کلیک کنید.</p>
                </div>
            </asp:PlaceHolder>
            <div id="divButtons" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                 <asp:Button ID="btnRegSubmit" CssClass="btn btn-primary center-block  Registrationbtn" UseSubmitBehavior="false"  runat="server" Text="<%$Resources:Resource, Save %>"
                    OnClick="btnRegSubmit_Click" ValidationGroup="validationSave1" />
                <%--<asp:LinkButton ID="btnRegSubmit"  CssClass="btn btn-primary center-block  Registrationbtn" OnClick="btnRegSubmit_Click" ValidationGroup="validationSave1"  Text="<%$Resources:Resource, Save %>"  runat="server">                                              
                </asp:LinkButton>--%>
            </div>
            <div id="divRecivedPass" runat="server" class="form-group col-md-7 col-sm-10 col-xs-12">
                <asp:Label ID="lblRegRecivedPass" runat="server" Text="<%$Resources:Resource, EnterRecivedPass %>"></asp:Label>

                <asp:TextBox ID="txtRegRecivedPass" runat="server" Rows="3" CssClass="form-control"></asp:TextBox>
                <%--<asp:RequiredFieldValidator ID="rfvRecivedPass" runat="server"
                ControlToValidate="txtRegRecivedPass" Display="Dynamic" ErrorMessage="*"
                ForeColor="Red" ValidationGroup="validationSave1"></asp:RequiredFieldValidator><br />--%>

                <asp:Button ID="btnRegLogin" CssClass="btn btn-primary center-block " runat="server" Text="<%$Resources:Resource, Login %>" OnClick="btnRegLogin_Click" Style="margin-top: 15px" />
               <%--<asp:LinkButton ID="btnRegLogin" CssClass="btn btn-primary center-block " runat="server" Text="<%$Resources:Resource, Login %>" OnClick="btnRegLogin_Click" Style="margin-top: 15px"></asp:LinkButton>--%>
            </div>
            <div id="divMsg" class="col-md-12 col-sm-12 col-xs-12">
                <asp:Label ID="lblRegMassage" runat="server" Visible="false" ForeColor="red"></asp:Label>
            </div>
            <div id="divRegisterSuccess" runat="server" visible="false" class="col-md-12 col-sm-12 col-xs-12 alert alert-info">
                ثبت نام شما با موفقیت انجام شد، رمز عبور شما تا دقایقی دیگر به
            <asp:Label ID="lblRegSendPassSuccess" runat="server" Text=""></asp:Label>
                شما ارسال خواهد شد.<br />
                برای ورود به سایت
                <a href="login.aspx" class="alert-link">اینجا</a>
                را کلیک کنید.
            </div>
            <div id="divSuccessEdit" runat="server" visible="false" class="col-md-12 col-sm-12 col-xs-12 alert alert-success">
                تعییرات با موفقیت اعمال شد
            </div>
            <asp:HiddenField ID="hfSelectedCity" runat="server" />
            <%--  </div>--%>
        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Panel>

<script type="text/javascript">
    function FillCityList(e) {
        var selectedProvince = $('#<%=drpProvince.ClientID %> option:selected').val();
        if (selectedProvince == '') {
            $('#<%=drpCity.ClientID %>').find('option').remove().end().append('<option value="0"></option>');
        }
        else {
            var mURL = '<%: this.ResolveClientUrl("Registration.ascx") %>' + '/GetCityList';
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "Register.aspx/GetCityList",
                data: '{"ProvinceID":"' + selectedProvince + '"}',
                dataType: "json",
                success: function (data) {
                    var jsonostr = data.d;
                    var jsonobj = eval('(' + jsonostr + ')');
                    $('#<%=drpCity.ClientID %>').find('option').remove().end();
                    for (i in jsonobj) {
                        $('#<%=drpCity.ClientID %>').append('<option value="' + jsonobj[i]["Id"] + '">' + jsonobj[i]["Name"] + '</option>');
                    }
                    GetCityValue();
                },
                error: function (result) {
                    alert(result);
                    alert('عملیات با خطا مواجه شد');
                }
            });
        }
    }

    function CaptchaClick(e) {
        var randomnumber = Math.floor(Math.random() * (1000 + 1) + 1); // la fonction magique
        e.setAttribute('src', '<%: this.ResolveClientUrl("~/GenerateCaptcha.ashx") %>' + "?c=" + randomnumber.toString());
    }

    function CheckEmailIsValid() {
        if ($(".MarketerEmail").val() != "") {

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "Register.aspx/CheckEmailIsValid",
                data: '{"Email":"' + $(".MarketerEmail").val() + '"}',
                dataType: "json",
                success: function (data) {
                    if (data.d == false) {
                        alert('معرفی با شناسه وارد شده در سیستم وجود ندارد');
                        // event.preventDefault();
                        return false;
                    }
                },
                error: function (result) {
                    //alert("Error");
                }
            });
        }
    }

    function CheckPrivateCod() {
        if ($(".PrivateCod").val() != "") {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "Register.aspx/CheckPrivateCod",
                data: '{"PrivateCod":"' + $(".PrivateCod").val() + '"}',
                dataType: "json",
                success: function (data) {
                    if (data.d == false) {
                        alert('کد وارد شده نامعتبر است ');
                        // event.preventDefault();
                        return false;
                    }
                },
                error: function (result) {
                    //alert("Error");
                }
            });
        }
    }

    function GetCityValue(e) {
        var SelectedCity = $("#<%=drpCity.ClientID %> option:selected").val();
        $("#<%=hfSelectedCity.ClientID %>").val(SelectedCity);
    }

    function ShowMsg(Msg, redirect, url) {
        alert(Msg);
        if (redirect)
            window.location.href = url;
    }

    function ParentOpration() {
        window.top.window.AfterLoginOp();
    }
</script>
