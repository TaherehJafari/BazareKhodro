<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShowPrice.aspx.cs" Inherits="Admin_Concert_ShowPrice" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div dir="rtl">
        <asp:Panel ID="pnlChairType" GroupingText="راهنمای نوع قیمت ها" runat="server">
            <asp:Table ID="tbcolor" runat="server">
                <asp:TableRow ID="TableRow1" runat="server">
                    <asp:TableCell ID="TableCell1" runat="server"></asp:TableCell>
                    <asp:TableCell ID="TableCell2" runat="server"></asp:TableCell>
                </asp:TableRow>

            </asp:Table>
        </asp:Panel>
            </div>
    </form>
</body>
</html>
