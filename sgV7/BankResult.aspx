<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="BankResult.aspx.cs" Inherits="BankResult" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="paymentp container bank-pg fullPage">
        <div class="finall text-center col-md-12 col-sm-12 col-xs-12 noPad">
            <img src="/Themes/Public/img/tikBank.png" style="width:32px;" />
            <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>
        </div>
    </div>
</asp:Content>
 