<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfNewProduct.aspx.cs" Inherits="SenfNewProduct" %>

<%@ Register Src="~/Module/Registration.ascx" TagPrefix="uc1" TagName="Registration" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("~/Themes/Public/Paging/login.css")%>' rel="stylesheet" />
    <style>
        .aspNetDisabled {
            background-color: #f00;
            border: 1px solid #bdb6b6 !important;
        }

        .levelofshop {
            float: none !important;
            padding: unset !important;
        }

        .tree {
            left: unset !important;
        }

        @media only screen and (max-width: 504px) {
            .tree table td a {
                font-size: 10px !important;
            }
        }

        legend {
            width: unset !important;
            margin-bottom: 0px !important;
            font-size: 18px;
            line-height: inherit;
            border-bottom: unset !important;
        }

        .padding {
            padding-right: 7px;
            padding-left: 7px;
            font-size: 12px;
        }

        .pagesettings fieldset {
            border: solid 1px #cecece !important;
            padding: 19px;
            border-radius: 4px;
        }

        .table > tbody > tr > td {
            padding: unset !important;
        }

        .tree {
            left: unset !important;
            width: 694px !important;
        }

        @media(max-width:1444px) {
            .tree {
                width: 660px !important;
            }
        }

        @media(max-width:1360px) {
            .tree {
                width: 616px !important;
            }
        }

        @media(max-width:1314px) {
            .tree {
                width: 594px !important;
            }
        }

        @media(max-width:1276px) {
            .tree {
                width: 576px !important;
            }
        }

        @media(max-width:1226px) {
            .tree {
                width: 552px !important;
            }
        }

        @media(max-width:1181px) {
            .tree {
                width: 528px !important;
            }
        }

        @media(max-width:1141px) {
            .tree {
                width: 508px !important;
            }
        }

        @media(max-width:1095px) {
            .tree {
                width: 486px !important;
            }
        }

        @media(max-width:1058px) {
            .tree {
                width: 476px !important;
            }
        }

        @media(max-width:1035px) {
            .tree {
                width: 456px !important;
            }
        }

        @media(max-width:991px) {
            .tree {
                width: 432px !important;
            }
        }

        @media(max-width:945px) {
            .tree {
                width: 409px !important;
            }
        }

        @media(max-width:726px) {
            .tree {
                width: 626px !important;
            }
        }

        @media(max-width:628px) {
            .tree {
                width: 537px !important;
            }
        }

        @media(max-width:582px) {
            .tree {
                width: 488px !important;
            }
        }

        @media(max-width:542px) {
            .tree {
                width: 449px !important;
            }
        }

        @media(max-width:502px) {
            .tree {
                width: 408px !important;
            }
        }

        @media(max-width:456px) {
            .tree {
                width: 363px !important;
            }
        }

        @media(max-width:410px) {
            .tree {
                width: 316px !important;
            }
        }

        @media(max-width:365px) {
            .tree {
                width: 270px !important;
            }
        }

        @media(max-width:321px) {
            .tree {
                width: 229px !important;
            }
        }

        @media(max-width:1221px) {
            label {
                font-size: 11px !important;
            }
        }

        @media(max-width:1048px) {
            label {
                font-size: 10px !important;
            }
        }

        @media(max-width:992px) {
            label {
                font-size: 13px !important;
            }
        }
    </style>
    <script type="text/javascript">
        function uploadComplete(sender) {
            $("#imgOk").css('display', 'inline');
            $("#imgErr").css('display', 'none');
        }
        function uploadError(sender) {
            $("#imgErr").css('display', 'inline');
            $("#imgOk").css('display', 'none');
        }

       function isNumber(e) {
            var ptype = $('#<%=rdbPrice.ClientID %> input:checked').val();
            if (ptype == 0 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                return false;
            }
        }
        function LoadNewTree(searchString) {
            $("#<%= btnHidden.ClientID %>").click();
        }
        function showProductPopup() {
            var input = $("#<%=txtSelecedProduct.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
        }
        function LoadNewCategoryTree(searchString) {
            $("#<%= btnLoadCatHidden.ClientID %>").click();
        }
        function showThePopup() {
            var input = $("#<%=txtSelecedCategory.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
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
        function CheckItem(checkBoxList, rowIndex) {
            var options = checkBoxList.getElementsByTagName('input');
            var arrayOfCheckBoxLabels = checkBoxList.getElementsByTagName("label");
            var s = "";
            var Id = "";

            for (i = 0; i < options.length; i++) {
                var opt = options[i];
                if (opt.checked) {
                    s = s + ", " + arrayOfCheckBoxLabels[i].innerText;
                    Id = Id + ", " + opt.value;
                }
            }
            if (s.length > 0) {
                s = s.substring(2, s.length);
                Id = Id.substring(2, Id.length);
            }
            var indx = checkBoxList.attributes["RepeatIndex"].value;
            $("input[name$='txtSelecedProperty']").eq(indx).val(s);
            $("input[name$='hidVal']").eq(indx).value = Id;
            $("input[name$='hidVal']").eq(indx).val(Id);
        }
        <%--$(document).click(function () {
            var popup = $('#<%=rpParent.ClientID %>').find(".txtSP");
            try {
                popup.hidePopup();
            } catch (ex) { }
        });
        $('#<%=rpParent.ClientID %>').find(".pnlV").click(function (e) {
            e.stopPropagation(); // This is the preferred method.
            return false;        // This should not be used unless you do not want
            // any click events registering inside the div
        });--%>
        function SetHeight() {
            return "150px";
        }
        function SetWidth() {
            return "750px";
        }
        function SetMarginRight() {
            return "50px";
        }
        function SetLeft() {
            return "auto !important";
        }
        function SetScroll() {
            return "scroll";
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
        function pageLoad() {
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <asp:HiddenField ID="hfImagename" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Wizard1" EventName="NextButtonClick" />
            <asp:AsyncPostBackTrigger ControlID="Wizard1" EventName="PreviousButtonClick" />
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
            <asp:Panel ID="PanelGrid" runat="server">
                <div class="col-md-12 col-sm-12 col-xs-12 noPad ProductOrder-main">
                    <div class="">
                        <div id="alarmmsg" style="display: none" class="alert alert-warning col-md-12 col-sm-12 col-xs-12"></div>
                        <asp:Wizard ID="Wizard1" runat="server" ActiveStepIndex="0" OnActiveStepChanged="Wizard1_ActiveStepChanged" CssClass="table"
                            OnNextButtonClick="Wizard1_NextButtonClick" OnFinishButtonClick="Wizard1_FinishButtonClick" DisplaySideBar="false"
                            StartNextButtonStyle-CssClass="Submit continu" StepPreviousButtonStyle-CssClass="Submit pervbt" StepPreviousButtonText="مرحله ی قبلی"
                            StartNextButtonText="مرحله ی بعد" StepNextButtonStyle-CssClass="Submit continu" StepNextButtonText="مرحله ی بعد"
                            FinishCompleteButtonText="ثبت نهایی" FinishPreviousButtonStyle-CssClass="Submit pervbt" FinishCompleteButtonStyle-CssClass="Submit continu"
                            FinishPreviousButtonText="مرحله ی قبلی" OnPreviousButtonClick="Wizard1_PreviousButtonClick"
                            OnPreRender="Wizard1_PreRender">
                            <FinishCompleteButtonStyle CssClass="Submit continu" />
                            <FinishPreviousButtonStyle CssClass="Submit pervbt" />
                            <HeaderTemplate>
                                <div class="levelofshop">
                                    <ul id="wizHeader" class="wizHeader col-md-10 col-md-offset-2 col-sm-12 col-xs-12 noPad" style="list-style-type: none">
                                        <div class="berder"></div>
                                        <asp:Repeater ID="SideBarList" runat="server">
                                            <ItemTemplate>
                                                <li class="<%# GetClassForWizardStep(Container.DataItem) %>">
                                                    <div class="berder pervbor"></div>
                                                    <div class="leveltitle">
                                                        <span class="top-menuicon"><i></i></span>
                                                        <a title="<%#Eval("Name")%>">
                                                            <%# Eval("Name")%></a>
                                                    </div>
                                                </li>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        <div class="berder"></div>
                                    </ul>
                                </div>
                            </HeaderTemplate>
                            <StartNextButtonStyle CssClass="Submit continu" />
                            <StepNextButtonStyle CssClass="Submit continu" />
                            <StepPreviousButtonStyle CssClass="Submit pervbt" />
                            <StartNavigationTemplate>
                                <div style="float: right; padding-top: 3px; padding-left: 3px">
                                    <asp:Button ID="btnWizardNext" CssClass="Submit btn btn-success" runat="server" Text="مرحله ی بعد" CommandName="MoveNext" />
                                </div>
                            </StartNavigationTemplate>
                            <StepNavigationTemplate>
                                <div style="float: right; padding-top: 3px; padding-left: 3px">
                                    <asp:Button ID="btnWizardNext1" runat="server" ValidationGroup="vgFillInfo" CssClass="Submit btn btn-success" Text="مرحله ی بعد" CommandName="MoveNext" />
                                </div>
                                <div style="float: right; padding-top: 3px; padding-left: 3px">
                                    <asp:Button ID="btnWizardPrevious1" CausesValidation="false" CssClass="Submit btn btn-primary" runat="server" Text="مرحله ی قبل" CommandName="MovePrevious" />
                                </div>
                            </StepNavigationTemplate>
                            <FinishNavigationTemplate>
                                <div style="float: right; padding-top: 3px; padding-left: 3px">
                                    <asp:Button ID="FinishButton" CssClass="Submit btn btn-success" runat="server" Text="ثبت نهایی" CommandName="MoveComplete" />
                                </div>
                                <div style="float: right; padding-top: 3px; padding-left: 3px">
                                    <asp:Button ID="Button1" CausesValidation="false" CssClass="Submit btn btn-primary" runat="server" Text="مرحله ی قبل" CommandName="MovePrevious" />
                                </div>
                            </FinishNavigationTemplate>
                            <WizardSteps>
                                <asp:WizardStep ID="WizardStep1" runat="server" Title="ورود به سایت">
                                    <div id="divNotLogedIn" runat="server" class="col-md-12 col-sm-12 col-xs-12  noPad">
                                        <div class="col-md-6 col-sm-6 col-xs-12 seprate-L" id="divRegister" runat="server" style="padding: 15px">
                                            <uc1:Registration runat="server" ID="ucRegistration" />
                                        </div>
                                        <div class="col-md-6 col-sm-6 col-xs-12">
                                            <Info:Info runat="server" ID="Info" PublicId="16" />
                                            <p>
                                                <asp:HyperLink ID="lblShop" Text="<%$Resources:Resource, Register %>" NavigateUrl="Register.aspx" Visible="false" runat="server" CssClass="btn btn-success reg-btn"> </asp:HyperLink>
                                            </p>
                                        </div>
                                    </div>
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep2" runat="server" Title="ثبت اطلاعات شغلی">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="ddlProvience" />
                                        </Triggers>
                                        <ContentTemplate>
                                            <div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    نام فروشگاه:
                                                <asp:RequiredFieldValidator ID="RFV1" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                    ControlToValidate="txtTitle"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    نام مدیر فروشگاه:
                                            <asp:RequiredFieldValidator ID="rfv2" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                ControlToValidate="txtManager"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtManager" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4  col-xs-12 form-group">
                                                    استان:
                                            <asp:RequiredFieldValidator ID="rfv3" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                                                ForeColor="Red" ControlToValidate="ddlProvience"></asp:RequiredFieldValidator>
                                                    <asp:DropDownList ID="ddlProvience" CssClass="form-control" runat="server"
                                                        OnSelectedIndexChanged="drpProvience_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    شهر:
                                            <asp:RequiredFieldValidator ID="rfv4" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                                                ForeColor="Red" ControlToValidate="drpCity"></asp:RequiredFieldValidator>
                                                    <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    گروه:
                                            <asp:RequiredFieldValidator ID="rfv5" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                                                ForeColor="Red" ControlToValidate="drpCategory"></asp:RequiredFieldValidator>
                                                    <asp:DropDownList ID="drpCategory" CssClass="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                                <div class="col-sm-6 col-md-4  col-xs-12 form-group">
                                                    آدرس: 
                                            <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    توضیحات: 
                                            <asp:TextBox ID="txtDescription" CssClass="form-control" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    لوگو:
                                                    <img id="imgOk" width="25" height="25" style="display: none" src="Themes/Public/img/tick-icon.png"></img>
                                                    <img id="imgErr" width="25" height="25" style="display: none" src="Themes/Public/img/no.png"></img>
                                                    <asp:Image ID="ImageLogo" runat="server" Width="55px" Height="55px" ImageUrl="~/Themes/Public/img/NoImageIcon-6.png" />
                                                    <ajaxToolkit:AsyncFileUpload ID="AsyncFileUpload1" OnClientUploadComplete="uploadComplete"
                                                        OnClientUploadError="uploadError" runat="server" Width="200px" UploaderStyle="Traditional" CompleteBackColor="White"
                                                        UploadingBackColor="#fbfbfb" BackColor="Transparent"
                                                        OnUploadedComplete="AsyncFileUpload1_UploadedComplete" />
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    سایت: 
                                            <asp:TextBox ID="txtWebsite" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4  col-xs-12 form-group">
                                                    ایمیل: 
                                            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    تلفن ثابت: 
                                            <asp:TextBox ID="txtPhone" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12  form-group">
                                                    موبایل: 
                                            <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    آدرس اینستاگرام: 
                                            <asp:TextBox ID="txtInstagram" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    شماره واتساپ: 
                                            <asp:TextBox ID="txtWhatsApp" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    شماره تلگرام: 
                                            <asp:TextBox ID="txtTelegram" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>

                                                <asp:Panel ID="Panel1" runat="server">
                                                    <div class="col-md-12 col-xs-12" style="padding: 4px">
                                                        نحوه ارتباط با مشتری
                                                    </div>
                                                    <div class="col-md-12" style="display: block;">
                                                        <asp:CheckBoxList ID="lstContactBy" RepeatDirection="Horizontal" runat="server">
                                                            <asp:ListItem Text="موبایل" Value="1" class="padding"></asp:ListItem>
                                                            <asp:ListItem Text="ایمیل" Value="2" class="padding"></asp:ListItem>
                                                            <asp:ListItem Text="اینستاگرام" Value="3" class="padding"></asp:ListItem>
                                                            <asp:ListItem Text="تلفن ثابت" Value="4" class="padding"></asp:ListItem>
                                                            <asp:ListItem Text="واتساپ" Value="5" class="padding"></asp:ListItem>
                                                            <asp:ListItem Text="تلگرام" Value="6" class="padding"></asp:ListItem>
                                                            <asp:ListItem Text="فرم ثبت سفارش" Value="7" class="padding"></asp:ListItem>
                                                        </asp:CheckBoxList>
                                                </asp:Panel>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep3" runat="server" Title="مجوز استفاده از سرویس تامین کننده">
                                    کاربر گرامی :<br />
                                    در حال حاضر این سرویس بصورت رایگان برای شما فعال میباشد
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep4" runat="server" Title="ورود اطلاعات محصول">
                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                        <ContentTemplate>
                                            <div class="col-sm-6">
                                                <div class="col-sm-12 col-xs-12">
                                                    <asp:Button ID="btnLoadCatHidden" onfocus="this.value = this.value;" Style="display: none" runat="server" OnClick="btnLoadCatHidden_Click" />
                                                    انتخاب گروه کالا:
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                        ControlToValidate="hfCatId"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtSelecedCategory" AutoCompleteType="Disabled" runat="server" CssClass="form-control" onkeyup="LoadNewCategoryTree(this.value)" />
                                                    <ajaxToolkit:PopupControlExtender ID="popupTree" runat="server" BehaviorID="catPopBehave"
                                                        TargetControlID="txtSelecedCategory" PopupControlID="tvCategory" Position="Bottom">
                                                        <Animations>
                                                                  <OnShow>
                                                                    <Sequence>
                                                                        <StyleAction Attribute="width" ValueScript="SetWidth();"/>  
                                                                        <StyleAction Attribute="height" ValueScript="SetHeight();"/>   
                                                                        <StyleAction Attribute="overflow" ValueScript="SetScroll();"/>   
                                                                        <StyleAction Attribute="left" ValueScript="SetLeft();"/>   
                                                                        <StyleAction Attribute="margin-right" ValueScript="SetMarginRight();"/>  
                                                                        <HideAction Visible="true" />   
                                                                        <FadeIn duration="0.2" fps="20"></FadeIn> 
                                                                    </Sequence>
                                                                 </OnShow>
                                                        </Animations>
                                                    </ajaxToolkit:PopupControlExtender>
                                                    <asp:TreeView ID="tvCategory" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCategory_SelectedNodeChanged"
                                                        BackColor="#fcfcfc" CssClass="tree" PopulateNodesFromClient="true" OnTreeNodePopulate="PopulateCategoryNode" EnableClientScript="true">
                                                    </asp:TreeView>
                                                    <asp:Label ID="lblCatError" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه های اصلی دارای زیرمجموعه وجود ندارد</asp:Label>
                                                    <asp:TextBox ID="hfCatId" Style="display: none" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-12 col-xs-12">
                                                    عنوان کالا :
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                        ControlToValidate="txtProductTitle"></asp:RequiredFieldValidator><br />
                                                    <asp:TextBox ID="txtProductTitle" placeholder="نام کالا" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-12 col-xs-12">
                                                    توضیحات کوتاه :
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                        ControlToValidate="txtProDesc"></asp:RequiredFieldValidator><br />
                                                    مختصری در مورد کالا
                                                    <asp:TextBox ID="txtProDesc" TextMode="MultiLine" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-12 col-xs-12">
                                                    توضیحات کامل :<br />
                                                    اطلاعات کاملی در مورد محصول
                                                    <asp:TextBox ID="txtProFullInfo" TextMode="MultiLine" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-12 col-xs-12">
                                                    پیشنهاد ویرایش :<br />
                                                    <asp:TextBox ID="txtSuggestion" PlaceHolder="در این کادر اگر پیشنهادی برای اضافه کردن پارامتر به فیلدهای بالا دارید و یا هر پیشنهادی برای تغییر کالا، درخواست خود را وارد نمایید" TextMode="MultiLine" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-sm-6 col-xs-12">
                                                <asp:Label ID="lblPrice" runat="server" Text=""></asp:Label>
                                                <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                                                    <ItemTemplate>
                                                        <div class="Clear" id="Chield">
                                                            <div class="divRight" style="width: 100%">
                                                                <div class="DivFieldSection">
                                                                    <asp:Repeater ID="rpChild" OnItemCommand="rpChild_ItemCommand" runat="server" OnItemDataBound="rpChild_ItemDataBound">
                                                                        <ItemTemplate>
                                                                            <div class="Clear" style="border-bottom-width: medium; border-bottom-style: ridge; margin-top: 10px; padding-bottom: 10px" runat="server" id="dvMain" visible="false">
                                                                                <div class="divRight">
                                                                                    <div class="DivFieldSection">
                                                                                        <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                                                        <asp:HiddenField ID="hfTextType" Value='<%#Eval("TextType")%>' runat="server" />
                                                                                        <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />
                                                                                        <asp:HiddenField ID="hfDependeci" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                                        <asp:Label ID="Label1" runat="server" Style="color: #43778f; width: 120px; float: right; font-weight: bold; font-size: 14px;"
                                                                                            Text='<%# Container.ItemIndex + 1 +")"+Eval("Title")%>'></asp:Label>
                                                                                        <asp:TextBox ID="txtValue" CssClass="Pric form-control" Text='<%#Eval("TextValue")%>' runat="server" Visible="false"></asp:TextBox>
                                                                                        <asp:RequiredFieldValidator runat="server" ID="rqtxtValue" ControlToValidate="txtValue"
                                                                                            ErrorMessage="*" Visible="false" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                        <asp:RegularExpressionValidator ID="rqmob" runat="server" ControlToValidate="txtValue" Visible="false" Display="Dynamic"
                                                                                            ErrorMessage="تلفن همراه وارد شده صحیح نیست" ForeColor="Red" ValidationExpression="^\d{1,12}"> </asp:RegularExpressionValidator>
                                                                                        <asp:RegularExpressionValidator Visible="false" runat="server" ID="rqEmail" ForeColor="Red" Display="Dynamic"
                                                                                            ControlToValidate="txtValue" ErrorMessage="فرمت ایمیل صحیح نیست" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                                                        <asp:RegularExpressionValidator ID="rqNumber" runat="server" ControlToValidate="txtValue" Display="Dynamic"
                                                                                            Visible="false" ErrorMessage="عدد وارد شود" ForeColor="Red" ValidationExpression="^\d{1,200}"> </asp:RegularExpressionValidator>
                                                                                        <asp:CheckBox ID="chbValue" Visible="false" Checked='<%#Eval("ChbValue").ToString()==""?false:Eval("ChbValue")%>' runat="server" />
                                                                                    </div>
                                                                                </div>
                                                                                <div class="Clear" id="Value">
                                                                                    <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("Id")%>' runat="server" />
                                                                                    <asp:HiddenField ID="Dependence" Value='<%#Eval("Dependece")%>' runat="server" />
                                                                                    <asp:Label ID="lblPDId" runat="server" Visible="false" Text='<%#Eval("PDId")%>'></asp:Label>
                                                                                    <asp:TextBox ID="txtSelecedProperty" CssClass="form-control" runat="server" Visible="false" Font-Size="Small"></asp:TextBox>
                                                                                    <ajaxToolkit:PopupControlExtender ID="popupExtValues" runat="server"
                                                                                        TargetControlID="txtSelecedProperty" PopupControlID="pnlChkValues" Position="Bottom">
                                                                                    </ajaxToolkit:PopupControlExtender>
                                                                                    <asp:Panel ID="pnlChkValues" Visible="false" CssClass="pnlV" runat="server" ScrollBars="Vertical" Width="250" Height="150"
                                                                                        BackColor="AliceBlue" BorderColor="Gray" BorderWidth="1">
                                                                                        <asp:CheckBoxList ID="chbSelect" OnSelectedIndexChanged="chbSelect_SelectedIndexChanged" runat="server" Height="150"
                                                                                            onclick='<%# "CheckItem(this," + (Container.ItemIndex) +")"%>'>
                                                                                        </asp:CheckBoxList>
                                                                                        <asp:HiddenField ID="hidVal" runat="server" />
                                                                                    </asp:Panel>
                                                                                    <br />
                                                                                </div>
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:Repeater>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnLoadCatHidden" EventName="Click" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep5" runat="server" Title="تصاویر کالا">
                                    <div class="col-sm-6">
                                        انتخاب تصاویر کالا :<br />
                                        <input type="file" onchange="SetImg(this);" class="upload" id="f_UploadImage" />
                                        <br />
                                        <br />
                                        <div id="image_container" runat="server"></div>
                                        <div class="first-image col-md-12 col-sm-12 col-xs-12" style="padding: 5px;">
                                            <img width="100" height="100" src="Themes/Public/img/addPicture.png" alt="" onclick="OpenFileUpload();" style="max-width: 100%; border: 1px dashed #bdbdbd; padding: 15px;">
                                        </div>
                                    </div>
                                    <div class="col-sm-6 col-xs-12">
                                        <div style="padding: 12px; line-height: 2.5; border: solid 1px green; margin-top: 1%; margin-bottom: 1%;">
                                            ابعاد تصویر بایستی در بازه ۶۰۰x۶۰۰ تا ۲۵۰۰x۲۵۰۰ و حجم آن باید کمتر از ۶ مگابایت باشد.<br />
                                            کالا باید ۸۵٪ کل تصویر را در برگیرد و پس زمینه تصویر اصلی ترجیحا سفید باشد.<br />
                                            تصویر باید فقط کالایی که قصد فروش آن را دارید نمایش دهد و بدون هیچ لوگو، نوشته و یا واترمارکی باشد.<br />
                                            تصویر شما باید مربعی باشد یا ابعاد یک در یک داشته باشد.<br />
                                            فرمت تصاویر بایستی JPG باشد<br />
                                            امکان آپلود چندین تصویر به صورت همزمان وجود دارد
                                        </div>
                                    </div>
                                </asp:WizardStep>
                               
                             <asp:WizardStep ID="WizardStep6" runat="server" Title="ثبت قیمت برای کالا">
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                           
                                          <div class="col-sm-12">
                                                <div class="col-sm-6">
                                                  <div  style="margin-top: 34px;">   انتخاب محصول:</div>
                                                    <asp:Button ID="btnHidden" Style="display: none" runat="server" OnClick="btnHidden_Click" />
                                                    <asp:TextBox ID="txtSelecedProduct" AutoCompleteType="Disabled" runat="server" CssClass="form-control" onkeyup="LoadNewTree(this.value)" />
                                                    <ajaxToolkit:PopupControlExtender ID="popProduct" runat="server" BehaviorID="ProdPopBehave"
                                                        TargetControlID="txtSelecedProduct" PopupControlID="tvCatPro" Position="Bottom">
                                                        <Animations>
                                                                  <OnShow>
                                                                    <Sequence>
                                                                        <StyleAction Attribute="width" ValueScript="SetWidth();"/>  
                                                                        <StyleAction Attribute="height" ValueScript="SetHeight();"/>   
                                                                        <StyleAction Attribute="overflow" ValueScript="SetScroll();"/>   
                                                                        <StyleAction Attribute="left" ValueScript="SetLeft();"/>   
                                                                        <StyleAction Attribute="margin-right" ValueScript="SetMarginRight();"/>  
                                                                        <HideAction Visible="true" />   
                                                                        <FadeIn duration="0.2" fps="20"></FadeIn> 
                                                                    </Sequence>
                                                                 </OnShow>
                                                        </Animations>
                                                    </ajaxToolkit:PopupControlExtender>
                                                    <asp:TreeView ID="tvCatPro" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCatPro_SelectedNodeChanged"
                                                        CssClass="tree" BackColor="#fcfcfc" PopulateNodesFromClient="true" OnTreeNodePopulate="PopulateNode" EnableClientScript="true">
                                                    </asp:TreeView>
                                                    <asp:Label ID="Label2" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه کالاها وجود ندارد</asp:Label>
                                                    <asp:HiddenField ID="hfPId" runat="server" />
                                                    <asp:HiddenField ID="hfPPId" runat="server" />
                                                </div>
                                                <div class="col-sm-6">
                                                    توضیح اصلی :<br />
                                                 <div style="margin-top: 7px;margin-bottom: 7px;"> بعنوان مثال میتوانید درجه و یا کیفیت کالا را به کادر زیر اضافه نمایید</div>
                                                    <asp:TextBox ID="txtMainDesc" placeholder="نام کالا" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-lg-12">
                                                <div class="col-sm-6">
                                                    توضیح فرعی :
                                                    <asp:TextBox ID="txtSecondDesc" TextMode="MultiLine" placeholder="بعنوان مثال دارای گارانتی" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 pagesettings" style="margin-top: 7px;">
                                                    <asp:Panel runat="server" GroupingText="قیمت گذاری رو محصول">
                                                                                                  <div class="col-sm-12 col-md-12" style="margin-bottom: 10px;"><span style="font-weight:600">تذکر:</span>درصورت نوسانات قیمت می توانید قیمت خود را به صورت توضیحی  درکادرمشخص شده بنویسید</div>
                                                        <div class="col-sm-12 col-md-5 col-xs-12">
                                                            <asp:RadioButtonList ID="rdbPrice" AutoPostBack="true" OnSelectedIndexChanged="rdbPrice_SelectedIndexChanged" runat="server">
                                                                <asp:ListItem Text="درج قیمت به تومان" Value="0" Selected="True"></asp:ListItem>
                                                                <asp:ListItem Text="درج قیمت به صورت توضیحی" Value="1"></asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </div>
                                                        <div class="col-sm-12 col-md-7 col-xs-12">
                                                            <span style="display:flex;margin-bottom: 10px;"><asp:TextBox ID="txtPriceNum" runat="server" onkeyup="this.value=price(this.value);" CssClass="form-control" />
                                                     <span style="margin-top: 15px;"> تومان</span></span>
                                                            <asp:TextBox ID="txtPriceText" runat="server" Enabled="false" placeholder="مثلا توافقی" TextMode="MultiLine" CssClass="form-control" />
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                                <div class="col-sm-6 linkkharid" style="position: relative;top: -55px;">
                                                    لینک خرید اینترنتی محصول در سایت تامین کننده:
                                                    <asp:TextBox ID="txtLink" placeholder="اجباری نیست" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnHidden" EventName="Click" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </asp:WizardStep>
                            </WizardSteps>
                        </asp:Wizard>
                    </div>
                    <asp:HiddenField ID="drpSelectValue" runat="server" />
                    <asp:HiddenField ID="chbSelectValue" runat="server" />
                    <asp:HiddenField ID="hfDefault" runat="server" />
                    <asp:HiddenField ID="hfProductDetailAddId" runat="server" />
                    <asp:Label ID="lblError" runat="server" Text="" CssClass="errororder"></asp:Label>
                    <asp:Panel ID="pnlInfo" Style="text-align: justify" Visible="false" runat="server">
                        تامین کننده گرامی:<br />
                        - درخواست شمادر سایت ثبت شد. پس از بررسی مدیرسایت و تایید آن شما در قسمت تامین کنندگان کالای مورد نظر قرار میگیرید.<br />
                        برای قرار گرفتن در صدر جدول تامین کنندگان میتوانید روزانه وارد پنل کاربری خود شوید و قیمت های خود را بروز نمایید. درصورت عدم بروزرسانی قیمت برای کالا بصورت اتوماتیک 1 ماه بعد از ثبت قیمت، شمااز لیست تامین کنندگان آن کالا حذف خواهید شد.
                    </asp:Panel>
                </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function OpenFileUpload() {
            document.getElementById("f_UploadImage").click();
        }
        function DeleteImage(Imagename) {
            $("#progressBar > .ui-progressbar-value").width(0)
            $("#WaitUpload").show();
            $.ajax({
                type: "POST",
                url: '<%: this.ResolveClientUrl("~/SenfNewProduct.aspx/DeleteImage") %>',
                data: "{Name:'" + Imagename + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                cache: false,
                success: function (data) {
                    $("#" + Imagename).parent().hide();
                    stop();
                }
            });
        }

        function sendFile(file) {
            var formData = new FormData();
            formData.append('file', $('#f_UploadImage')[0].files[0]);
            formData.append('PublicId', 13);
            $.ajax({
                type: 'post',
                url: '<%: this.ResolveClientUrl("~/fileUploaderAdSite.ashx") %>',
                data: formData,
                success: function (status) {
                    if (status.split(',')[0] == 'Ok') {
                        var my_path = "Upload/Image/Small/" + status.split(',')[1];
                        $('#<%=image_container.ClientID %>').append('<div class="upload_thumbnail upload_thumbnail_temp first-image col-md-6 col-sm-6 col-xs-12" style="padding: 5px;"><input id="rbSetDefault" onclick="SetDefault(this)" name="grpDefault" runat="server" type="radio" />انتخاب بعنوان پیش فرض<a style="cursor:pointer;position: absolute;"  id="' +
                            status.split(',')[1].split(".")[0] + '"  onclick="DeleteImage(this.id)"><img src="Themes/Admintheme/Image/Grid/deletet.png" class="btn-delete" title="حذف" style="padding: 2px;"></a> <img width="100" height="100" src=' +
                            my_path + ' alt="" style="max-width: 100%;border: 1px solid #bf1f1f;" ></div>')
                        chek = true;
                    }
                    else {
                        stop();
                        alert(status.split(',')[1])
                    }
                },
                processData: false,
                contentType: false,
                error: function () {
                    alert("ارتباط با سرور قطع می باشد دوباره تلاش کنید");
                }
            });
        }
        function SetDefault(cntRadio) {
            var imgName = cntRadio.nextElementSibling.nextElementSibling.src.split('/');
            $("#<%=hfDefault.ClientID %>").val(imgName[(imgName.length) - 1]);
        }
        function SetImg(fUImg) {
            $("#progressBar > .ui-progressbar-value").width(0)
            $("#WaitUpload").show();
            var file, img;
            if ((file = fUImg.files[0])) {
                img = new Image();
                sendFile(file);
            }
        }
    </script>
</asp:content>

