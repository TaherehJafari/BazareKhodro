<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfProducer.aspx.cs" Inherits="SenfProducer" %>

<%@ Register Src="~/Module/Registration.ascx" TagPrefix="uc1" TagName="Registration" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("~/Themes/Public/Paging/login.css")%>' rel="stylesheet" />
    <style>
        .aspNetDisabled {
    background-color: #f00;
    border: 1px solid #bdb6b6!important;}
        legend {
            width: unset !important;
            margin-bottom: 0px !important;
            font-size: 18px;
            line-height: inherit;
            border-bottom: unset !important;
        }

        .levelofshop {
            float: none !important;
            padding: unset !important;
        }

        .pagesettings fieldset {
            border: solid 1px #cecece !important;
            padding: 19px;
            border-radius: 4px;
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
        @media(max-width:767px) {
            .linkkharid {
                top: unset !important;
            }
        }

        @media only screen and (max-width: 504px) {
            .tree table td a {
                font-size: 10px !important;
            }
        }

        .padding {
            
            padding-left: 7px;
            font-size: 12px;
        }

        .table > tbody > tr > td {
            padding: unset !important;
        }
        @media(max-width:1221px){
      label {
        font-size:11px!important; }
        }
         @media(max-width:1048px){
      label {
        font-size:10px!important; }
        }
         @media(max-width:992px){
      label {
        font-size:13px!important; }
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

        function showProductPopup() {
            var input = $("#<%=txtSelecedProduct.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
        }
        function LoadNewTree(searchString) {
            $("#<%= btnHidden.ClientID %>").click();
        }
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
                        <asp:Wizard ID="Wizard1" runat="server" ActiveStepIndex="0" OnActiveStepChanged="Wizard1_ActiveStepChanged" CssClass="table "
                            OnNextButtonClick="Wizard1_NextButtonClick" OnFinishButtonClick="Wizard1_FinishButtonClick" DisplaySideBar="false"
                            StartNextButtonStyle-CssClass="Submit continu" StepPreviousButtonStyle-CssClass="Submit pervbt" StepPreviousButtonText="مرحله ی قبلی"
                            StartNextButtonText="مرحله ی بعد" StepNextButtonStyle-CssClass="Submit continu" StepNextButtonText="مرحله ی بعد"
                            FinishCompleteButtonText="ثبت نهایی" FinishPreviousButtonStyle-CssClass="Submit pervbt" FinishCompleteButtonStyle-CssClass="Submit continu"
                            FinishPreviousButtonText="مرحله ی قبلی" OnPreviousButtonClick="Wizard1_PreviousButtonClick"
                            OnPreRender="Wizard1_PreRender">
                            <FinishCompleteButtonStyle CssClass="Submit continu" />
                            <FinishPreviousButtonStyle CssClass="Submit pervbt" />
                            <HeaderTemplate>
                                <div class=" levelofshop">
                                    <ul id="wizHeader" class="wizHeader col-md-8 col-md-offset-2 col-sm-12 col-xs-12 noPad" style="list-style-type: none">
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
                                        <div class="col-md-6 col-sm-6 col-xs-12 senfi">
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
                                                <div class="col-sm-6 col-md-4 col-xs-12 ">
                                                    نام فروشگاه:
                                                <asp:RequiredFieldValidator ID="RFV1" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                    ControlToValidate="txtTitle"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4  col-xs-12 form-group">
                                                    نام مدیر فروشگاه:
                                            <asp:RequiredFieldValidator ID="rfv2" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                ControlToValidate="txtManager"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtManager" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    استان:
                                            <asp:RequiredFieldValidator ID="rfv3" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                                                ForeColor="Red" ControlToValidate="ddlProvience"></asp:RequiredFieldValidator>
                                                    <asp:DropDownList ID="ddlProvience" CssClass="form-control" runat="server"
                                                        OnSelectedIndexChanged="drpProvience_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-sm-6 col-md-4  col-xs-12 form-group">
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
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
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
                                                <div class="col-sm-6 col-md-4  col-xs-12 form-group">
                                                    سایت: 
                                            <asp:TextBox ID="txtWebsite" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    ایمیل: 
                                            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
                                                    تلفن ثابت: 
                                            <asp:TextBox ID="txtPhone" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-6 col-md-4 col-xs-12 form-group">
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
                                                <div class="col-sm-6 col-md-4 col-xs-12  form-group">
                                                    شماره تلگرام: 
                                            <asp:TextBox ID="txtTelegram" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>

                                                <asp:Panel ID="Panel1" runat="server">
                                                    <div class="col-sm-12 col-md-12 col-xs-12 form-group">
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
                                            </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep3" runat="server" Title="مجوز استفاده از سرویس تامین کننده">
                                    کاربر گرامی :<br />
                                    در حال حاضر این سرویس بصورت رایگان برای شما فعال میباشد
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep4" runat="server" Title="ثبت قیمت برای کالا">
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <div class="col-sm-12">
                                                <div class="col-sm-6 ">
                                                   <div  style="margin-top: 34px;"> انتخاب محصول:</div>
													 <div >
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
                                                         <div class="col-md-6 col-sm-6 col-xs-12">
                                                         <asp:TreeView ID="tvCatPro" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCatPro_SelectedNodeChanged"
                                                             BackColor="#fcfcfc" PopulateNodesFromClient="true" CssClass="tree  col-md-6 col-xs-9 col-sm-6" OnTreeNodePopulate="PopulateNode" EnableClientScript="true">
                                                         </asp:TreeView>
                                                         <asp:Label ID="Label1" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه کالاها وجود ندارد</asp:Label>
                                                         <asp:HiddenField ID="hfPId" runat="server" />
                                                         <asp:HiddenField ID="hfPPId" runat="server" />
                                                     </div></div>
                                                </div>
                                                <div class="col-sm-6">
                                                    توضیح اصلی :<br />
                                                    <div style="margin-top: 7px;margin-bottom: 7px;">  بعنوان مثال میتوانید درجه و یا کیفیت کالا را به کادر زیر اضافه نمایید</div>

                                                  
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
                                                        <div class="col-sm-12 col-md-5 col-xs-12 ">
                                                            <asp:RadioButtonList ID="rdbPrice" AutoPostBack="true" OnSelectedIndexChanged="rdbPrice_SelectedIndexChanged" runat="server">
                                                                <asp:ListItem Text="درج قیمت به تومان" Value="0" Selected="True" cssClass="piceghaymat"></asp:ListItem>
                                                                <asp:ListItem Text="درج قیمت به صورت توضیحی" Value="1" cssClass="piceghaymat"></asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </div>
                                                        <div class="col-sm-12 col-md-7 col-xs-12">
                                                            <span style="display:flex;margin-bottom: 10px;"><asp:TextBox ID="txtPriceNum" runat="server" onkeyup="this.value=price(this.value);" CssClass="form-control" /><span style="margin-top: 15px;"> تومان</span></span>
                                                            <asp:TextBox ID="txtPriceText" runat="server" Enabled="false" placeholder="مثلا توافقی" TextMode="MultiLine" CssClass="form-control" />
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                                <div class="col-sm-6 linkkharid" style="position: relative;top: -55px;"> 

                                                    لینک خرید اینترنتی محصول در سایت تامین کننده:
                                                    <asp:TextBox ID="txtLink" placeholder="اجباری نیست" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div><div class="col-sm-6 "></div>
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
                    <asp:Label ID="lblError" runat="server" Text="" Visible="false" CssClass="errororder"></asp:Label>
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
</asp:content>
