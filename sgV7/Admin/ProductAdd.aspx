<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductAdd.aspx.cs" Inherits="Admin_Product" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2" Namespace="DevExpress.Web" TagPrefix="dx" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <title></title>
    <style>
        #wizHeader li .prevStep {
            background-color: #669966;
        }

            #wizHeader li .prevStep:after {
                border-left-color: #669966 !important;
            }

        #wizHeader li .currentStep {
            background-color: #50849C;
        }

            #wizHeader li .currentStep:after {
                border-left-color: #50849C !important;
            }

        #wizHeader li .nextStep {
            background-color: #C2C2C2;
        }

            #wizHeader li .nextStep:after {
                border-left-color: #C2C2C2 !important;
            }

        #wizHeader {
            list-style: none;
            overflow: hidden;
            font: 18px Helvetica, Arial, Sans-Serif;
            margin: 0px;
            padding: 0px;
        }

            #wizHeader li {
                float: left;
            }

                #wizHeader li a {
                    color: white;
                    text-decoration: none;
                    padding: 10px 0 10px 55px;
                    background: brown; /* fallback color */
                    background: hsla(34,85%,35%,1);
                    position: relative;
                    display: block;
                    float: left;
                }

                    #wizHeader li a:after {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent; /* Go big on the size, and let overflow hide */
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid hsla(34,85%,35%,1);
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        left: 100%;
                        z-index: 2;
                    }

                    #wizHeader li a:before {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent;
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid white;
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        margin-left: 1px;
                        left: 100%;
                        z-index: 1;
                    }

                #wizHeader li:first-child a {
                    padding-left: 10px;
                }

                #wizHeader li:last-child {
                    padding-right: 50px;
                }

                #wizHeader li a:hover {
                    background: #FE9400;
                }

                    #wizHeader li a:hover:after {
                        border-left-color: #FE9400 !important;
                    }

        .content {
            height: 150px;
            padding-top: 75px;
            text-align: center;
            background-color: #F9F9F9;
            font-size: 48px;
        }


        .prlable {
            background-color: pink !important;
        }
    </style>
    <script type="text/javascript">
        function SuccessSubmit() {
            var cId = document.getElementById("hfCat").value;
            window.top.window.RefreshPage(cId);
        }

        function fail(Msg) {
            alert(Msg);
        }

        function OpenValue(Id, PositionId, FieldId) {

            var p = $("#" + PositionId);
            var position = p.offset();

            $('#AddProduct').dialog({
                position: ['top', position.top]
            });

            $("#AddProduct").empty();
            $("#AddProduct").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=DetailValuesAdd.aspx?Id=' + Id + '&FieldId=' + FieldId + '></iframe>');
            $("#AddProduct").dialog('open');
        }

        function isNumber(e) {
            if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                //display error message
                return false;
            }
        }

        function price(p) {
            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                p = '' + p
                var p2 = ''
                p = p.substr(0, 14)
                var j = 0
                for (var i = p.length - 1; i >= 0; i--) {
                    j++
                    p2 = p.charAt(i) + p2
                    if (j == 3 && i != 0) {
                        p2 = ',' + p2
                        j = 0
                    }
                }
            }
            return p2
        }

        function CheckCheckBox() {
            $(".Price").each(function () {
                ShowPrice($(this).find("input").attr("id"));
            });
        }

        function visibleCount(Id) {
            if ($('#' + Id).is(':checked')) {
                if ($('#' + Id).parent().parent().find(".Price").find("input").is(':checked')) {
                    $('#' + Id.replace("chbSelect", "txtPrice")).show();
                    $('#' + Id.replace("chbSelect", "txtcount")).show();
                    $('#' + Id.replace("chbSelect", "ddlPriceChange")).show();
                }
            }
            else {
                $('#' + Id.replace("chbSelect", "txtPrice")).val("");
                $('#' + Id.replace("chbSelect", "txtPrice")).hide();
                $('#' + Id.replace("chbSelect", "txtcount")).hide();
                $('#' + Id.replace("chbSelect", "txtcount")).val("");
                $('#' + Id.replace("chbSelect", "ddlPriceChange")).hide();
                $('#' + Id.replace("chbSelect", "ddlPriceChange")).val("");
            }
        }

        function visibledrpCount(Id) {
            if ($('#' + Id).is(':checked')) {
                if ($('#' + Id).parent().parent().find(".Price").find("input").is(':checked')) {
                    $('#' + Id.replace("drpSelect", "txtPrice")).show();
                    $('#' + Id.replace("drpSelect", "txtcount")).show();
                    $('#' + Id.replace("drpSelect", "ddlPriceChange")).show();

                }
            }
            else {
                $('#' + Id.replace("drpSelect", "txtPrice")).val("");
                $('#' + Id.replace("drpSelect", "txtPrice")).hide();
                $('#' + Id.replace("drpSelect", "txtcount")).hide();
                $('#' + Id.replace("drpSelect", "txtcount")).val("");
                $('#' + Id.replace("drpSelect", "ddlPriceChange")).hide();
                $('#' + Id.replace("drpSelect", "ddlPriceChange")).val("");
            }
        }

        function ShowCount(Id) {
            if ($('#' + Id).is(':checked')) {
                $('#' + Id).parent().parent().parent().parent().find("#Value").find("input").each(function () {
                    if ($(this).is(':checked')) {
                        $('#' + this.id.replace("chbSelect", "txtcount")).show();
                        $('#' + Id.replace("chbSelect", "txtPrice")).show();

                    }
                });
            }
            else {
                $('#' + Id).parent().parent().parent().parent().find("#Value").find("input").each(function () {
                    if ($(this).is(':checked'))
                        $('#' + this.id.replace("chbSelect", "txtcount")).hide();
                    $('#' + this.id.replace("chbSelect", "txtcount")).hide();
                });
            }
        }

        function ShowDrpPrice(Id) {
            if ($('#' + Id).is(':checked')) {
                $('#' + Id.replace("chbEffect", "txtPrice")).show();
                $('#' + Id.replace("chbEffect", "txtcount")).show();
                $('#' + this.id.replace("chbEffect", "ddlPriceChange")).show();
            }
            else {
                $('#' + Id.replace("chbEffect", "txtPrice")).hide();
                $('#' + Id.replace("chbEffect", "txtcount")).hide();
                $('#' + this.id.replace("chbEffect", "ddlPriceChange")).hide();
            }
        }

        function ShowPrice(Id) {
            if ($('#' + Id).is(':checked')) {
                $('#' + Id).parent().parent().parent().parent().find("#Value").find("input").each(function () {
                    if ($(this).is(':checked')) {
                        $('#' + this.id.replace("chbSelect", "txtPrice")).show();
                        $('#' + this.id.replace("chbSelect", "txtcount")).show();
                        $('#' + this.id.replace("chbSelect", "ddlPriceChange")).show();
                    }
                });
            }
            else {
                $('#' + Id).parent().parent().parent().parent().find("#Value").find("input").each(function () {
                    if ($(this).is(':checked')) {
                        $('#' + this.id.replace("chbSelect", "txtPrice")).hide();
                        $('#' + this.id.replace("chbSelect", "txtcount")).hide();
                        $('#' + this.id.replace("chbSelect", "ddlPriceChange")).show();
                    }
                });
            }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="uplHiddens" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <asp:HiddenField ID="hfCat" runat="server" />
                <asp:HiddenField ID="drpSelectValue" runat="server" />
                <asp:HiddenField ID="chbSelectValue" runat="server" />
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:Wizard ID="Wizard1" runat="server" ActiveStepIndex="0" OnFinishButtonClick="Wizard1_FinishButtonClick" OnNextButtonClick="Wizard1_NextButtonClick" OnPreviousButtonClick="Wizard1_PreviousButtonClick" Width="100%" DisplaySideBar="false" StartNextButtonStyle-CssClass="Submit" StartNextButtonText="مرحله ی بعد" StepNextButtonStyle-CssClass="Submit" StepNextButtonText="مرحله ی بعد" StepPreviousButtonStyle-CssClass="Submit" StepPreviousButtonText="مرحله ی قبلی" FinishCompleteButtonText="ثبت نهایی" FinishPreviousButtonStyle-CssClass="Submit" FinishCompleteButtonStyle-CssClass="Submit" FinishPreviousButtonText="مرحله ی قبلی" Font-Names="Verdana" Font-Size="1.0em">
            <HeaderTemplate>
                <ul id="wizHeader">
                    <asp:Repeater ID="SideBarList" runat="server">
                        <ItemTemplate>
                            <li>
                                <a class="<%# GetClassForWizardStep(Container.DataItem) %>" title="<%#Eval("Name")%>">
                                    <%# Eval("Name")%></a> </li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
            </HeaderTemplate>
            <WizardSteps>
                <asp:WizardStep ID="WizardStep1" runat="server" Title="ثبت کالا">
                    <div class="DivFieldsContainerSection" style="margin-top: 20px">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label Label1">فعال بودن دکمه خرید</div>
                                </div>
                                <asp:CheckBox ID="ChbActivebuy" Checked="true" OnCheckedChanged="ChbActivebuy_CheckedChanged" AutoPostBack="true" runat="server" />
                                (با غیر فعال بودن این گزینه دکمه خرید و افزودن به سبد کالا نمایش داده نخواهد شد )
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 800px">
                                <div class="DivFieldSection">
                                    <asp:CheckBox ID="chkLogIn" runat="server" Text="نمایش فقط به کاربرانی که در سایت login کرده اند" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">گروه کالا </div>
                                    <asp:Label ID="lblGroup" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">عنوان</div>
                                    <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 800px">
                                <div class="DivFieldSection">
                                    <div class="Label">توضیحات  </div>
                                    <asp:TextBox ID="txtSummery" Width="600px" Height="80px" TextMode="MultiLine" Rows="6" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtSummery" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear" id="divPrice" runat="server">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">قیمت</div>
                                    <asp:TextBox runat="server" ID="txtPrice" onkeyup="this.value=price(this.value);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:Label ID="lblPrice" runat="server" Text=""></asp:Label>
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RqvPrice" Display="Dynamic" ControlToValidate="txtPrice" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 700px">
                                <div class="DivFieldSection">
                                    <div class="Label">تعداد</div>
                                    <asp:TextBox runat="server" ID="txtProductCount" onkeypress="return isNumber(event)" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:Label runat="server" ID="lblOrderCountMsg" ForeColor="Red"></asp:Label>
                                    <asp:HiddenField runat="server" ID="HfOrderCountMsg" Visible="false" />
                                    (در صورت مشخص نکردن تعداد کالا به صورت نامحدود در نظر گرفته می شود)
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 700px">
                                <div class="DivFieldSection">
                                    <div class="Label">واحد شمارش</div>
                                    <asp:DropDownList ID="drpUnitOfProduct" runat="server" Font-Names="Tahoma" Width="400px">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblValidationUnitProdct" runat="server" ForeColor="Red" Visible="false" Text="*"></asp:Label>
                                    <%--<asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="drpUnitOfProduct" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">نظر دهی</div>
                                    <asp:DropDownList ID="drpComment" runat="server" Font-Names="Tahoma" Width="400px">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqComentId" Display="Dynamic" ControlToValidate="drpComment" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 800px">
                                <div class="DivFieldSection">
                                    <div class="Label">کلمات کلیدی</div>
                                    <asp:TextBox runat="server" ID="txtKeyword" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    کلمات کلیدی با کاما از هم جداکنید مثال(شرکت،دانلود) 
       <%-- <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div id="divLevels" runat="server" class="Clear">
                            <div class="divRight" style="width: 500px">
                                <div class="Label">نمایش برای سطوح عضویت</div>
                                <div class="DivFieldSection">
                                    <asp:CheckBox ID="chkAll" PublicID='-1' Text='همه موارد' runat="server" onclick="javascript:SelectAllLevels(this);" />
                                    <asp:CheckBoxList ID="lstLevels" runat="server">
                                    </asp:CheckBoxList>

                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear" id="divShowPro" runat="server">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">نمایش کالا</div>
                                    <asp:CheckBox ID="ChbIsActive" runat="server" />(در صورت غیر  فعال کردن این گزینه کالا شما در لیست کالاها نمایش داده نمی شود)
                                </div>
                            </div>
                            <div class="divRight" style="width: 700px">
                                <div class="DivFieldSection">
                                    <div class="Label">مالیات</div>
                                    <asp:CheckBox ID="ChbIsgild" Checked="false" runat="server" />(در صورت تعریف کردن مبلغ مالیات در قسمت تنظیمات در قیمت کالا زمان خرید یا سفارش موثر می باشد)
                                </div>
                            </div>
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">کالا از نوع خدماتی</div>
                                </div>
                                <asp:CheckBox ID="ChbIsServices" Checked="false" runat="server" />(در صورت انتخاب این گزینه قسمت ارسال کالا زمان خرید حذف خواهد شد)
                            </div>
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">ویژه </div>
                                </div>
                                <asp:CheckBox ID="ChbSpecial" Checked="false" runat="server" />(در صورت انتخاب این گزینه روی کالا برچسب پیشنهاد ویژه نمایش داده می شود)
                            </div>
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">به زودی </div>
                                </div>
                                <asp:CheckBox ID="ChbComingSoon" Checked="false" runat="server" />(در صورت انتخاب این گزینه درصورت موجود نبودن کالا به جای موجود نیست برچسب به زودی نمایش داده میشود )
                            </div>
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">نمایش دوره آموزشی </div>
                                </div>
                                <asp:CheckBox ID="ChbFileMode" Checked="false" runat="server" />(در صورت انتخاب این گزینه نحوه نمایش بصورت فروش دوره آموزشی میشود )
                            </div>
                        </div>
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">سفارش فعال شود </div>
                                </div>
                                <asp:CheckBox ID="chbOrderIsActive" Checked="false" runat="server" OnClick="CheckOrderIsActive();" />(در صورت انتخاب این گزینه در صورت موجود نبودن کالا سفارش فعال میشود)
                            </div>
                            <div class="divRight OrderIsActive" style="width: 300px">
                                <div class="DivFieldSection">
                                    <div class="Label">مدت زمان تحویل سفارش </div>
                                </div>
                                <asp:TextBox ID="txtprepareTime" runat="server" />روز
                                <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" Style="color: red" ID="CompareValidator2"
                                    ControlToValidate="txtprepareTime" ErrorMessage="فقط عدد وارد کنید" />
                                <br />
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">حداقل تعداد سفارش </div>
                                </div>
                                <asp:TextBox ID="txtMinOrder" runat="server" />
                                <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" Style="color: red" ID="CompareValidator1"
                                    ControlToValidate="txtMinOrder" ErrorMessage="فقط عدد وارد کنید" />
                            </div>
                        </div>
                        <div class="Clear" visible="false" id="divStatus" runat="server">
                            <div class="divRight" style="width: 600px">
                                وضعیت :
                            <asp:RadioButtonList ID="rdbStatus" runat="server">
                                <asp:ListItem Text="در انتظار تایید" Value="2"></asp:ListItem>
                                <asp:ListItem Text="تایید" Selected="True" Value="1"></asp:ListItem>
                                <asp:ListItem Text="عدم تایید" Value="0"></asp:ListItem>
                            </asp:RadioButtonList>
                            </div>
                            <div class="divRight" style="width: 600px">
                                پیشنهاد ویرایش فیلدهای محصول  :
                            <asp:TextBox TextMode="MultiLine" ID="txtEditSugg" runat="server"></asp:TextBox>
                            </div>
                            <div class="divRight" style="width: 600px">
                                توضیحات مدیر  :
                            <asp:TextBox TextMode="MultiLine" ID="txtAdminDesc" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <br />
                    <asp:Button runat="server" ID="btnConfirm" Text="ثبت نهایی" OnClick="btnConfirm_Click" Visible="false" CssClass="Submit" />
                </asp:WizardStep>
                <asp:WizardStep ID="WizardStep2" runat="server" Title="توضیحات تکمیلی">
                    <div class="Clear">
                        <div class="divRight" style="color: #447744; font-size: large; font-weight: bold; margin-top: 20px; width: 800px;">
                            **پر کردن اطلاعات این مرحله اختیاری می باشد
      <div class="DivFieldSection">
          <dx:ASPxHtmlEditor ID="txtDescriptin" ClientInstanceName="HtmlEditor"
              Width="600px" RightToLeft="True" runat="server">
              <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
              <%--  Dialog Template--%>
              <CustomDialogs>
                  <dx:HtmlEditorCustomDialog Caption="نمونه قالب" Name="InsertTemplate" FormPath="InsertTemplateForm.ascx" OkButtonText="تبت" CancelButtonText="لغو"></dx:HtmlEditorCustomDialog>
              </CustomDialogs>
              <ClientSideEvents CustomDialogOpened="OnCustomDialogOpened" CustomDialogClosed="OnCustomDialogClosed"
                  CustomDialogClosing="OnCustomDialogClosing" />
              <%--  Dialog Template--%>
              <SettingsDialogs>
                  <InsertImageDialog ShowStyleSettingsSection="true">
                      <SettingsImageSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small" />
                          <PermissionSettings>
                              <AccessRules>
                                  <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                  <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                              </AccessRules>
                          </PermissionSettings>
                      </SettingsImageSelector>
                      <SettingsImageUpload UploadFolder="~/Upload/Image/small">
                          <ValidationSettings AllowedFileExtensions=".jpe,.jpeg,.jpg,.gif,.png" MaxFileSize="500000">
                          </ValidationSettings>
                      </SettingsImageUpload>
                  </InsertImageDialog>
              </SettingsDialogs>
              <Toolbars>
                  <dx:HtmlEditorToolbar>
                      <Items>
                          <dx:ToolbarInsertFlashDialogButton BeginGroup="true">
                          </dx:ToolbarInsertFlashDialogButton>
                          <dx:ToolbarInsertVideoDialogButton>
                          </dx:ToolbarInsertVideoDialogButton>
                          <dx:ToolbarInsertAudioDialogButton>
                          </dx:ToolbarInsertAudioDialogButton>
                          <dx:ToolbarInsertYouTubeVideoDialogButton>
                          </dx:ToolbarInsertYouTubeVideoDialogButton>
                          <dx:ToolbarCutButton />
                          <dx:ToolbarCopyButton />
                          <dx:ToolbarPasteButton />
                          <dx:ToolbarUndoButton BeginGroup="True" />
                          <dx:ToolbarRedoButton />
                          <dx:ToolbarRemoveFormatButton BeginGroup="True" />
                          <dx:ToolbarSuperscriptButton BeginGroup="True" />
                          <dx:ToolbarSubscriptButton />
                          <dx:ToolbarInsertOrderedListButton BeginGroup="True" />
                          <dx:ToolbarInsertUnorderedListButton />
                          <dx:ToolbarIndentButton BeginGroup="True" />
                          <dx:ToolbarOutdentButton />
                          <dx:ToolbarInsertLinkDialogButton BeginGroup="True" />
                          <dx:ToolbarUnlinkButton />
                          <dx:ToolbarInsertImageDialogButton />
                          <dx:ToolbarTableOperationsDropDownButton BeginGroup="True">
                              <Items>
                                  <dx:ToolbarInsertTableDialogButton BeginGroup="True" ViewStyle="ImageAndText">
                                  </dx:ToolbarInsertTableDialogButton>
                                  <dx:ToolbarTablePropertiesDialogButton BeginGroup="True">
                                  </dx:ToolbarTablePropertiesDialogButton>
                                  <dx:ToolbarTableRowPropertiesDialogButton>
                                  </dx:ToolbarTableRowPropertiesDialogButton>
                                  <dx:ToolbarTableColumnPropertiesDialogButton>
                                  </dx:ToolbarTableColumnPropertiesDialogButton>
                                  <dx:ToolbarTableCellPropertiesDialogButton>
                                  </dx:ToolbarTableCellPropertiesDialogButton>
                                  <dx:ToolbarInsertTableRowAboveButton BeginGroup="True">
                                  </dx:ToolbarInsertTableRowAboveButton>
                                  <dx:ToolbarInsertTableRowBelowButton>
                                  </dx:ToolbarInsertTableRowBelowButton>
                                  <dx:ToolbarInsertTableColumnToLeftButton>
                                  </dx:ToolbarInsertTableColumnToLeftButton>
                                  <dx:ToolbarInsertTableColumnToRightButton>
                                  </dx:ToolbarInsertTableColumnToRightButton>
                                  <dx:ToolbarSplitTableCellHorizontallyButton BeginGroup="True">
                                  </dx:ToolbarSplitTableCellHorizontallyButton>
                                  <dx:ToolbarSplitTableCellVerticallyButton>
                                  </dx:ToolbarSplitTableCellVerticallyButton>
                                  <dx:ToolbarMergeTableCellRightButton>
                                  </dx:ToolbarMergeTableCellRightButton>
                                  <dx:ToolbarMergeTableCellDownButton>
                                  </dx:ToolbarMergeTableCellDownButton>
                                  <dx:ToolbarDeleteTableButton BeginGroup="True">
                                  </dx:ToolbarDeleteTableButton>
                                  <dx:ToolbarDeleteTableRowButton>
                                  </dx:ToolbarDeleteTableRowButton>
                                  <dx:ToolbarDeleteTableColumnButton>
                                  </dx:ToolbarDeleteTableColumnButton>
                              </Items>
                          </dx:ToolbarTableOperationsDropDownButton>
                      </Items>
                  </dx:HtmlEditorToolbar>
                  <dx:HtmlEditorToolbar>
                      <Items>
                          <dx:ToolbarFontNameEdit>
                              <Items>
                                  <dx:ToolbarListEditItem Value="Times New Roman" Text="Times New Roman"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="Tahoma" Text="Tahoma"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="Verdana" Text="Verdana"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="Arial" Text="Arial"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="MS Sans Serif" Text="MS Sans Serif"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="Courier" Text="Courier"></dx:ToolbarListEditItem>
                              </Items>
                          </dx:ToolbarFontNameEdit>
                          <dx:ToolbarFontSizeEdit>
                              <Items>
                                  <dx:ToolbarListEditItem Value="1" Text="1 (8pt)"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="2" Text="2 (10pt)"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="3" Text="3 (12pt)"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="4" Text="4 (14pt)"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="5" Text="5 (18pt)"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="6" Text="6 (24pt)"></dx:ToolbarListEditItem>
                                  <dx:ToolbarListEditItem Value="7" Text="7 (36pt)"></dx:ToolbarListEditItem>
                              </Items>
                          </dx:ToolbarFontSizeEdit>
                          <dx:ToolbarBoldButton BeginGroup="True" />
                          <dx:ToolbarItalicButton />
                          <dx:ToolbarUnderlineButton />
                          <dx:ToolbarStrikethroughButton />
                          <dx:ToolbarJustifyLeftButton BeginGroup="True" />
                          <dx:ToolbarJustifyCenterButton />
                          <dx:ToolbarJustifyRightButton />
                          <dx:ToolbarJustifyFullButton />
                          <dx:ToolbarBackColorButton BeginGroup="True" />
                          <dx:ToolbarFontColorButton />
                          <dx:ToolbarCustomDialogButton Name="InsertTemplate" BeginGroup="True" ToolTip="نمونه قالب (Ctrl+Shift+I)">
                              <Image Url="../Themes/Template/Image/Template.png">
                              </Image>
                          </dx:ToolbarCustomDialogButton>
                      </Items>
                  </dx:HtmlEditorToolbar>
              </Toolbars>
              <SettingsDialogs>
                  <InsertFlashDialog>
                      <SettingsFlashUpload UploadFolder="~/Upload/Image/small">
                          <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                          </ValidationSettings>
                      </SettingsFlashUpload>
                      <SettingsFlashSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                              InitialFolder="" />
                      </SettingsFlashSelector>
                  </InsertFlashDialog>
                  <InsertVideoDialog>
                      <SettingsVideoUpload UploadFolder="~/Upload/Image/small">
                          <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                          </ValidationSettings>
                      </SettingsVideoUpload>
                      <SettingsVideoSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                              InitialFolder="" />
                      </SettingsVideoSelector>
                  </InsertVideoDialog>
                  <InsertAudioDialog>
                      <SettingsAudioUpload UploadFolder="~/Upload/Image/small">
                          <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                          </ValidationSettings>
                      </SettingsAudioUpload>
                      <SettingsAudioSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                              InitialFolder="" />
                      </SettingsAudioSelector>
                  </InsertAudioDialog>
              </SettingsDialogs>
              <Styles>
                  <ViewArea Font-Names="Tahoma">
                  </ViewArea>
              </Styles>
              <SettingsHtmlEditing EnablePasteOptions="true" AllowedDocumentType="Both" AllowHTML5MediaElements="true" AllowIFrames="true" AllowScripts="true" AllowStyleAttributes="true" PasteMode="PlainText"></SettingsHtmlEditing>
          </dx:ASPxHtmlEditor>
      </div>
                        </div>
                    </div>
                    <asp:Button runat="server" ID="btnConfirmDesc" Text="ثبت نهایی" OnClick="btnConfirm_Click" Visible="false" CssClass="Submit" />
                </asp:WizardStep>
                <asp:WizardStep ID="WizardStep3" runat="server" Title="مشخصات کالا">
                    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                        </Triggers>
                        <ContentTemplate>
                            <asp:HiddenField ID="hfProductDetailAddId" runat="server" />
                            <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                                <ItemTemplate>
                                    <div class="Clear" id="Parent" style="background-color: #669966  !important; margin-top: 10px">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label" style="font-size: 14pt; color: white"><%#Eval("Title")%></div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="Clear" id="Chield" style="background-color: #EEF4F4 !important;">
                                        <div class="divRight" style="width: 100%">
                                            <div class="DivFieldSection">
                                                <asp:Repeater ID="rpPChield" OnItemCommand="rpPChield_ItemCommand" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                                                    <ItemTemplate>
                                                        <div class="Clear" style="border-bottom-width: medium; border-bottom-style: ridge; margin-top: 10px; padding-bottom: 10px" runat="server" id="dvMain" visible="false">
                                                            <div class="divRight" style="width: 600px">
                                                                <div class="DivFieldSection">
                                                                    <%--   <%#Eval("Id")%>
                                                                    <%#Eval("TextType")%>--%>
                                                                    <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                                    <asp:HiddenField ID="hfTextType" Value='<%#Eval("TextType")%>' runat="server" />
                                                                    <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />
                                                                    <asp:HiddenField ID="hfDependeci" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                    <asp:HiddenField ID="hfChbValue" Value='<%#Eval("ChbValue")%>' runat="server" />
                                                                    <asp:Label ID="Label1" runat="server" Style="color: #43778f; width: 120px; float: right; font-size: 12pt; font-weight: bold;"
                                                                        Text='<%# Container.ItemIndex + 1 +")"+Eval("Title")%>'></asp:Label>
                                                                    <asp:ImageButton ID="btnAdd" Visible='<%# Convert.ToInt16( Eval("Type")) ==3 || Convert.ToInt16( Eval("Type")) ==5 %>' runat="server"
                                                                        CommandName="Add" CommandArgument='<%#Eval("Id")%>' Width="20" Height="20" ImageUrl="~/Themes/Admin/Image/Grid/plus.png" />
                                                                    <asp:CheckBox ID="chbImactPrice" Text="تاثیر در فیلتر خرید - قابل تغییر توسط نماینده" CssClass="Price" runat="server"
                                                                        Checked='<%#Eval("ImpactBuy").ToString()==""?false:Eval("ImpactBuy")%>' Style="color: #43778f; font-size: 12pt; font-weight: bold;"
                                                                        onclick="ShowPrice(this.id);" Visible='<%# Convert.ToInt16( Eval("Type")) ==3 || Convert.ToInt16( Eval("Type")) ==5 %>' />
                                                                    <asp:TextBox ID="txtValue" CssClass="Pric" Text='<%#Eval("TextValue")%>' runat="server" Visible="false"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator runat="server" ID="rqtxtValue" ControlToValidate="txtValue"
                                                                        ErrorMessage="*" Visible="false" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                    <asp:RegularExpressionValidator ID="rqmob" runat="server" ControlToValidate="txtValue" Visible="false" Display="Dynamic"
                                                                        ErrorMessage="تلفن همراه وارد شده صحیح نیست" ForeColor="Red" ValidationExpression="^\d{1,12}"> </asp:RegularExpressionValidator>
                                                                    <asp:RegularExpressionValidator Visible="false" runat="server" ID="rqEmail" ForeColor="Red" Display="Dynamic"
                                                                        ControlToValidate="txtValue" ErrorMessage="فرمت ایمیل صحیح نیست" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                                    <asp:RegularExpressionValidator ID="rqNumber" runat="server" ControlToValidate="txtValue" Display="Dynamic"
                                                                        Visible="false" ErrorMessage="عدد وارد شود" ForeColor="Red" ValidationExpression="^\d{1,200}"> </asp:RegularExpressionValidator>
                                                                    <asp:CheckBox ID="chbValue" Visible="false" Checked='<%#Eval("ChbValue").ToString()==""?false:Eval("ChbValue")%>' runat="server" />
                                                                    <asp:DropDownList ID="drpValue" Visible="false" runat="server">
                                                                        <asp:ListItem Text="بدون مقدار" Value=""></asp:ListItem>
                                                                        <asp:ListItem Text="دارد" Value="1"></asp:ListItem>
                                                                        <asp:ListItem Text="ندارد" Value="0"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="Clear" id="Value">
                                                                <asp:Repeater ID="rpValue" runat="server" OnItemDataBound="rpValue_ItemDataBound">
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("Id")%>' runat="server" />
                                                                        <asp:HiddenField ID="Dependence" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                        <asp:Label ID="lblPDId" runat="server" Visible="false" Text='<%#Eval("PDId")%>'></asp:Label>
                                                                        <asp:CheckBox ID="chbSelect" EnableViewState="true" onclick="visibleCount(this.id);" Checked='<%#((Eval("PDId").ToString()==""?false:true))%>' runat="server" OnCheckedChanged="chbSelect_CheckedChanged" />
                                                                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("ValueName")%>'></asp:Label>
                                                                        <asp:DropDownList ID="ddlPriceChange" runat="server" DataSource='<%# Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumProductPriceChange)) %>'
                                                                            DataValueField="Id" DataTextField="Desc" SelectedValue='<%# Eval("ChangeType") %>'>
                                                                        </asp:DropDownList>
                                                                        <asp:TextBox ID="txtPrice" Style='<%#Eval("PDId").ToString()==""?"display:none": "display:Inline" %>' PlaceHolder='<%#  " قیمت به "+lblPrice.Text %>'
                                                                            CssClass="Pric prlable" Text='<%#Eval("Price")%>' onkeyup="this.value=price(this.value);" runat="server"></asp:TextBox>
                                                                        <asp:TextBox ID="txtcount" PlaceHolder="تعداد " Style='<%#Eval("PDId").ToString()==""?"display:none": "display:Inline"   %>' Text='<%#Eval("Count")%>' runat="server"></asp:TextBox>
                                                                        <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" Style="color: red" ID="CompareValidator2" ControlToValidate="txtcount" ErrorMessage="فقط عدد وارد کنید" />
                                                                        <br />
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:ImageButton ID="btnRefresh" OnClick="btnRefresh_Click" Style="display: none" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:WizardStep>
            </WizardSteps>
        </asp:Wizard>
        <div id="AddProduct" style="overflow: none; display: none">
        </div>
    </form>
    <script type="text/javascript">
        $(document).ready(function () {
            if ($('#<%=chbOrderIsActive.ClientID %>').is(':checked'))
                $(".OrderIsActive").show();
            else
                $(".OrderIsActive").hide();
        });

        function CheckOrderIsActive() {
            if ($('#<%=chbOrderIsActive.ClientID %>').is(':checked'))
                $(".OrderIsActive").show();
            else
                $(".OrderIsActive").hide();
        }

        $(document).ready(function () {
            $("#AddProduct").dialog({
                autoOpen: false,
                close: function (event, ui) {
                    RefreshPage();
                },
                width: 800,
                modal: true
            });
        });

        function ShowMsg(Msg) {
            alert("safd");
            alert(Msg);
        }

        function checkPrice(cont) {
            var qq = document.getElementById("#<%=txtPrice.ClientID %>").value;
            var pp = $('#<%=form1.FindControl("Wizard1").FindControl("txtPrice").ClientID %>');
            var productPrice = $("#<%=txtPrice.ClientID %>").text();
            var type = -1;
            var propPrice = 0;
            if (cont.id.indexOf("ddlPriceChange") >= 0) {
                type = $('#' + cont.id + ' :selected').val();
                propPrice = $('#' + cont.id)[0].nextElementSibling.val();
            }
            else if (cont.id.indexOf("txtPrice") >= 0) {
                propPrice = $('#' + cont.id).val();
                type = $('#' + cont.id)[0].previousElementSibling.val();
            }
            alert(propPrice);
            alert(type);
            alert(productPrice);
        }

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#AddProduct").dialog({
                    autoOpen: false,
                    close: function (event, ui) {
                        RefreshPage();
                    },
                    width: 800,
                    modal: true
                });
            }
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
        }

        function SelectAllLevels(chk) {
            $('#<%=lstLevels.ClientID %>').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</body>
</html>
