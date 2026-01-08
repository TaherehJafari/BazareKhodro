<%@ Page Title="" Language="C#" AutoEventWireup="true" MasterPageFile="~/Temp221Master.master" CodeFile="MemoOrder.aspx.cs" Inherits="MemoOrder" %>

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
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("~/Themes/Public/Paging/login.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="always" ChildrenAsTriggers="true">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Wizard1" EventName="NextButtonClick" />
            <asp:AsyncPostBackTrigger ControlID="Wizard1" EventName="PreviousButtonClick" />
            <%--<asp:PostBackTrigger ControlID="ucRegistration" />--%>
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
                                    <asp:Button ID="btnWizardNext1" runat="server" ValidationGroup="vgName" CssClass="Submit btn btn-success" Text="مرحله ی بعد" CommandName="MoveNext" />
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
                                <asp:WizardStep ID="WizardStep2" runat="server" Title="انتخاب پکیج">
                                    <asp:Label ID="lblPackage" runat="server"></asp:Label>
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep3" runat="server" Title="ثبت اطلاعات اولیه">
                                    <div>
                                        <div>
                                            نام و نام خانوادگی :
                                            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ControlToValidate="txtName" ValidationGroup="vgName" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                                        </div>
                                        <div>
                                            جنسیت :
                                            <asp:RadioButtonList runat="server">
                                                <asp:ListItem Text="مرد" Selected="True" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="زن" Value="0"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div>
                                            تاریخ وفات :
                                            <rhp:DatePicker ID="CreateDate" runat="server" DatePersian="" LabelText=""
                                                lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                                ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                        </div>
                                        <div>
                                            انتخاب تصاویر کالا :<br />
                                            <input type="file" onchange="SetImg(this);" class="upload" id="f_UploadImage" />
                                            <div class="profile_image" id="profile_image" style="background: url(../Themes/Public/img/Blackrose.jpg);background-size: cover; width: 100px; height: 100px; border-radius: 50%; border: 2px dashed rgba(128, 128, 128, 0.57); display: block; margin: auto; box-sizing: border-box;" alt="تصویر پروفایل">
                                                <input type="hidden" name="upcaption" class=" upcaption demo-card-image__filename" placeholder="توضیحات">
                                                <div class="mdl-icon-toggle__label material-icons" style="position: relative; top: 73px; left: 3px; background: #79848a; font-size: 15px; box-shadow: 1px 1px 3px grey; border-radius: 50%; height: 25px; width: 25px; min-width: 10px; line-height: 24px; color: #fafafa;">
                                                    edit
                                                </div>
                                                <input id="file_picker_profile" style="display: none" type="file" accept=".jpeg, .jpg, .png">
                                                <input id="profile_image_blob" class="image_file_to_upload" type="hidden">
                                                <input id="profile_image_caption" class="imcaption" type="hidden" value="profile_image">
                                            </div>


                                        </div>
                                    </div>
                                </asp:WizardStep>
                                <asp:WizardStep ID="WizardStep4" runat="server" Title="تایید نهایی">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>نام متوفی</td>
                                            <td>تاریخ</td>
                                            <td>زمان</td>
                                            <td>مبلغ</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblName" runat="server" Text=""></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblDate" runat="server" Text=""></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblTime" runat="server" Text=""></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblPrice" runat="server" Text=""></asp:Label></td>
                                        </tr>
                                    </table>
                                </asp:WizardStep>
                            </WizardSteps>
                        </asp:Wizard>
                    </div>
                </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
</asp:Content>

