<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ScriptManagment.aspx.cs" Inherits="Admin_ScriptManagment" %>

<%@ Register Src="~/Module/GenerateShareLink.ascx" TagName="ShareLinkGenerator" TagPrefix="ShareLinkGenerator" %>
<%@ Register Src="~/Module/FreeConsultationCodeGenerator.ascx" TagPrefix="ShareLinkGenerator" TagName="FreeConsultationCodeGenerator" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="DivSearchRight" style="clear: both; width: 100%">
        <ShareLinkGenerator:ShareLinkGenerator runat="server" id="ucSGenerator" /><br />
        <ShareLinkGenerator:FreeConsultationCodeGenerator runat="server" ID="ucFreeConsultationCodeGenerator" />
    </div>
</asp:Content>

