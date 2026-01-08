<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfProducerEditInfo.aspx.cs" Inherits="SenfProducerEditInfo" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function success(msg) {
            alert(msg);
        }
    </script>
    <style>
	input[type="checkbox"], input[type="radio"] {
    margin: 6px 8px 5px!important;}
	@media(max-width:555px){
	input[type="checkbox"], input[type="radio"] {
    margin: 6px 6px 5px!important;}
	label {
    margin-right: -4px!important;
    font-size: 11px;
}}
@media(max-width:462px){
	input[type="checkbox"], input[type="radio"] {
    margin: 6px 6px 5px!important;}
	label {
    margin-right: -4px!important;
    font-size: 10px;
}}
@media(max-width:435px){
	input[type="checkbox"], input[type="radio"] {
    margin: 6px 5px 5px!important;}
	label {
    margin-right: -4px!important;
    font-size: 10px;
}}
@media(max-width:421px){
	input[type="checkbox"], input[type="radio"] {
    margin: 6px 5px 5px!important;}
	label {
    margin-right: -3px!important;
    font-size: 9px;
}}
@media(max-width:402px){
	input[type="checkbox"], input[type="radio"] {
    margin: 6px 5px 5px!important;}
	label {
    margin-right: -3px!important;
    font-size: 8px;
}}
@media(max-width:377px){
	input[type="checkbox"], input[type="radio"] {
    margin: 6px 5px 5px!important;}
	label {
    margin-right: -3px!important;
    font-size: 7px;
}}
	label{margin-right: -6px;}
	.insert{background-color: green;
color: white;
border-radius: 8px;padding: 6px;width: 32%;

margin-right: 13px;}</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div>
        <div class="col-sm-6 col-md-4 form-group">
            نام فروشگاه:
                                                <asp:RequiredFieldValidator ID="RFV1" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                    ControlToValidate="txtTitle"></asp:RequiredFieldValidator>
            <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            نام مدیر فروشگاه:
                                            <asp:RequiredFieldValidator ID="rfv2" runat="server" ErrorMessage="*" ValidationGroup="vgFillInfo" ForeColor="Red"
                                                ControlToValidate="txtManager"></asp:RequiredFieldValidator>
            <asp:TextBox ID="txtManager" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            استان:
                                            <asp:RequiredFieldValidator ID="rfv3" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                                                ForeColor="Red" ControlToValidate="ddlProvience"></asp:RequiredFieldValidator>
            <asp:DropDownList ID="ddlProvience" CssClass="form-control" runat="server"
                OnSelectedIndexChanged="drpProvience_SelectedIndexChanged" AutoPostBack="true">
            </asp:DropDownList>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            شهر:
                                            <asp:RequiredFieldValidator ID="rfv4" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                                                ForeColor="Red" ControlToValidate="drpCity"></asp:RequiredFieldValidator>
            <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server"></asp:DropDownList>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            گروه:
                                            <asp:RequiredFieldValidator ID="rfv5" runat="server" InitialValue="-1" ErrorMessage="*" ValidationGroup="vgFillInfo"
                                                ForeColor="Red" ControlToValidate="drpCategory"></asp:RequiredFieldValidator>
            <asp:DropDownList ID="drpCategory" CssClass="form-control" runat="server"></asp:DropDownList>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            آدرس: 
            <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            توضیحات: 
            <asp:TextBox ID="txtDescription" CssClass="form-control" TextMode="MultiLine" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            لوگو:
            <img id="imgOk" width="25" height="25" style="display: none" src="Themes/Public/img/tick-icon.png"></img>
            <img id="imgErr" width="25" height="25" style="display: none" src="Themes/Public/img/no.png"></img>
            <asp:Image ID="ImageLogo" runat="server" Width="55px" Height="55px" ImageUrl="~/Themes/Public/img/NoImageIcon-6.png" />
            <ajaxToolkit:AsyncFileUpload ID="AsyncFileUpload1" OnClientUploadComplete="uploadComplete"
                OnClientUploadError="uploadError" runat="server" Width="400px" UploaderStyle="Traditional" CompleteBackColor="White"
                UploadingBackColor="#fbfbfb" BackColor="Transparent"
                OnUploadedComplete="AsyncFileUpload1_UploadedComplete" />
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            سایت: 
                                            <asp:TextBox ID="txtWebsite" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            ایمیل: 
                                            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            تلفن ثابت: 
                                            <asp:TextBox ID="txtPhone" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            موبایل: 
                                            <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            آدرس اینستاگرام: 
                                            <asp:TextBox ID="txtInstagram" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            شماره واتساپ: 
                                            <asp:TextBox ID="txtWhatsApp" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-6 col-md-4 form-group">
            شماره تلگرام: 
                                            <asp:TextBox ID="txtTelegram" CssClass="form-control" runat="server"></asp:TextBox>
        </div>
        <div class="col-sm-12 col-md-12 form-group" style="">
            <asp:Panel ID="Panel1" runat="server">
                نحوه ارتباط با مشتری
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
       		<div class="container-fluid noPad fix-h">
        <asp:Button ID="btnOk" runat="server" Text="ذخیره" class="col-sm-6 col-md-4 form-group insert" OnClick="btnOk_Click" /></div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
</asp:Content>

