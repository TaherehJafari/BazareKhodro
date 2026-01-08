<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgetPassword.aspx.cs" Inherits="ForgetPassword" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/ContactUs.css")%>' rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="ContactUs-pg container fullPage">
        <div class="ContactUs col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-12 col-sm-12 col-xs-12 noPad cnt-display">
                <h3 class="title-ContactUs titr-pg"><%=Resources.Resource.ForgetPassword %></h3>
            </div>
            <div id="divAll" runat="server">
            <div class="col-md-12">
                <p><%=Resources.Resource.ForgetPassDes %> .</p>
            </div>
            <div class="col-md-12 noPad">
                <div class="form-group col-md-4">
                    <span> <asp:Label ID="lblRegLoginBy" runat="server" Text=""></asp:Label></span>
                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-12 noPad">
                <div class="form-group col-md-4 noPad">
                    <div class="col-md-12">
                        <%=Resources.Resource.Captcha %>  :
                    </div>
                    <div class="col-md-10 form-group">
                        <img src="GenerateCaptcha.ashx" style="width: 100%; border: 1px solid #a6a6a6;" />
                    </div>
                    <div class="col-md-2" style="padding: 0">
                        <asp:ImageButton ID="btRefresh" ImageUrl="~/Themes/Admintheme/Image/refresh.png" runat="server" OnClick="btRefresh_Click" CausesValidation="false" />
                    </div>

                    <div class="col-md-12">
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator3" Display="Dynamic" ValidationGroup="RegisterSave" ControlToValidate="txtCaptcha" ErrorMessage="*" Style="position: absolute; right: 1px; top: 6px;"></asp:RequiredFieldValidator>
                        <asp:TextBox ID="txtCaptcha" runat="server" CssClass="form-control"></asp:TextBox>

                    </div>
                    <div class="col-md-12">
                         <%=Resources.Resource.CaptchaRequired %> 
                               
                    </div>
                </div>
            </div>
            <div class="col-md-12 noPad">
                <asp:Label ID="LblMessage" runat="server" Text=""></asp:Label>
            </div>
            <div class="form-group col-md-4">
                <asp:Button ID="btnSubmit" runat="server" Text="<%$Resources:Resource, GetPassword %>"
                    ValidationGroup="RegisterSave" CssClass="btn btn-success center-block" OnClick="btnSubmit_Click" />
            </div>
            </div>
            <div class="col-md-6 col-sm-6 col-xs-12 alert alert-success " visible="false"  id="divMsg" runat="server">

                <img src="/Themes/Admin/Image/tik-min.png" alt="" style="width: 50px;">
                <asp:Label ID="Lblok" runat="server" Text=""></asp:Label>
            </div>
        </div>
    </div>

</asp:content>


