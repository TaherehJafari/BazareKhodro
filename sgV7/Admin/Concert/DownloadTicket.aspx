<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DownloadTicket.aspx.cs" Inherits="Admin_Concert_DownloadTicket" %>

<%@ Register Src="~/Module/ShowConcertTicket.ascx" TagPrefix="uc1" TagName="ShowConcertTicket" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

     <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Concert/css/Chair.css" rel="stylesheet" />
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        </script>
</head>
<body>
    <form id="form1" runat="server">
    <div dir="rtl">
        <uc1:ShowConcertTicket runat="server" ID="ShowConcertTicket" />
    </div>
    </form>
</body>
</html>
