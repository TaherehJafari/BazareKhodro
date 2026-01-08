<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BankForm.aspx.cs" Inherits="BankForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="paymentp container bank-pg fullPage">
        <div class="finall text-center col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>
        </div>
        <asp:PlaceHolder ID="PlcDownload" runat="server" Visible="false">
            <asp:Panel ID="Panel2" runat="server" Direction="RightToLeft" GroupingText="<%$Resources:Resource, Download %>" CssClass="download">

            </asp:Panel>
        </asp:PlaceHolder>
    </div>
</asp:Content>
 