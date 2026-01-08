<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ChangePass.aspx.cs" Inherits="ChangePass" %>
<%@ Register Src="~/Module/ChangePass.ascx" TagName="RetrivePass" TagPrefix="NN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("~/Themes/ModuleCss/ChangePass.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="pass-pg container fullPage">
        <div id="register" class="col-md-12 col-sm-12 col-xs-12 noPad ChangePass">
            <NN:RetrivePass runat="server" ID="RetrivePassUser" />
        </div>
    </div>
</asp:Content>

