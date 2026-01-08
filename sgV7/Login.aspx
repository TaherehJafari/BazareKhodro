<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<%@ Register Src="~/Module/Login.ascx" TagName="login" TagPrefix="NN" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/login.css")%>' rel="stylesheet" />
     
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="Login-pg container fullPage">
        <div id="register" class="col-md-12 col-sm-12 col-xs-12 noPad login">
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <h3 class="title-Login titr-pg"><%=Resources.Resource.Login %></h3>
            </div>
            <div class="col-md-6 col-sm-6 col-xs-12 brL-log">
                <NN:login runat="server" IsLoginPage="1" ID="loginUser" />
            </div>
            <div class="col-md-6 col-sm-6 col-xs-12 border1" style="
padding: 26px;
border-radius: 2px;
">
             <Info:Info runat="server" ID="Info" PublicId="16" />
                <p>
                    <asp:HyperLink ID="lblShop" Text="<%$Resources:Resource, Register %>" NavigateUrl="Register.aspx" visible="false" runat="server" CssClass="btn btn-success reg-btn"> </asp:HyperLink>
                </p>
            </div>
        </div>
    </div>
</asp:content>
