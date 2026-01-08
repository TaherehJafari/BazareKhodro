<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BankOnline.aspx.cs" Inherits="BankOnline" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="bankOnline-pg container fullPage">
        <div class="col-md-10 col-md-offset-1 alert alert-success text-center" style="margin-top: 40px; font-size: 20px;">
            <p>
                <asp:Label ID="lbltext" runat="server"></asp:Label>
            </p>
            <p>
                <asp:Label ID="lblMessage" runat="server" Text=" "></asp:Label>
            </p>
        </div>
    </div>
</asp:Content>
 