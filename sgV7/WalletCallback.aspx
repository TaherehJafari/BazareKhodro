<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WalletCallback.aspx.cs" Inherits="WalletCallback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Public/Paging/Bank.css" rel="stylesheet" />
    <link href="Themes/Concert/css/Chair.css" rel="stylesheet" />
    <script>

        function newtab(url) {
          
            var sURL = url;
            window.open(sURL, '_blank');
        }
    </script>
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
     <asp:Panel ID="pnlResult" runat="server" CssClass="alert" EnableViewState="false" />
     
        <div class="mt-3" style="text-align:center">
            <asp:Literal ID="lblMessage" Mode="PassThrough" runat="server"></asp:Literal>
            <br />
            <br />
            <asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="~/Wallet.aspx"
                           Text="بازگشت به کیف پول" CssClass="btn btn-primary" />
        </div>

    <div>
    </div>

</asp:Content>
