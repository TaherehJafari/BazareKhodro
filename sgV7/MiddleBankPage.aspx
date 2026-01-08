<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MiddleBankPage.aspx.cs" Inherits="MiddleBankPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <script type="text/javascript" src='<%= ResolveUrl("~/Themes/Public/Paging/js/jquery.js")%>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Themes/Public/Paging/js/easySlider1.7.js")%>'></script>

    <script type="text/javascript">
        $(document).ready(function () {
            document.forms["frmBank"].submit();
        });
    </script>
</head>
<body>
    <form id="frmBank" runat="server"  action="https://pg.tejaratbank.net/paymentGateway/page" method="post">
    <div>
            <input type='hidden' name='merchantId' id="merchantId" value='920624' />
            <input type='hidden' runat="server" name='amount' id="amount"/>
            <input type='hidden' runat="server" name='revertURL' id="revertURL"/>
            <input type='hidden' runat="server" name='paymentId' id="paymentId"/>
    </div>
    </form>
</body>
</html>
