<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="BankTicket.aspx.cs" Inherits="BankTicket" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
<link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="paymentp container bank-pg fullPage">
        <div class="finall text-center col-md-12 col-sm-12 col-xs-12 noPad">
            <img src="/Themes/Public/img/tikBank.png" style="width:32px;" />
            <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>
        </div>
    </div>
</asp:content>

 