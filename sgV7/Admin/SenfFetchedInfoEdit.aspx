<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfFetchedInfoEdit.aspx.cs" Inherits="Admin_SenfFetchedInfoEdit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
      <div>
            نمونه اطلاعات واکشی شده از سایت
            <asp:Label ID="lblSiteName" runat="server" Text="---"></asp:Label>
        </div>
        <asp:Panel GroupingText="فیلدهای ثابت" Direction="RightToLeft" ID="Panel3" runat="server">
            آدرس سایت : 
            <asp:HyperLink ID="lblUrl" runat="server" Text="---"></asp:HyperLink> <br />
             عنوان : 
            <asp:Label ID="lblTitle" runat="server" Text="---"></asp:Label> <br />
             تاریخ : 
            <asp:Label ID="lblDate" runat="server" Text="---"></asp:Label> <br />
             مبلغ : 
            <asp:Label ID="lblPrice" runat="server" Text="---"></asp:Label> <br />
             موجود بودن کالا : 
            <asp:Label ID="lblHasProduct" runat="server" Text="---"></asp:Label> <br />
             تصویر : 
            <asp:Image ID="Image1" ImageUrl="~/Themes/Public/img/no-image-icon-13.png" runat="server" Width="100" Height="100" /><br />
        </asp:Panel>
        <asp:Panel GroupingText="فیلدهای اضافه شده توسط کاربر" Direction="RightToLeft" ID="pnlExtera" runat="server">
            <div id="divExtera" runat="server" style="margin-right:35px;margin-left:15px"></div>
        </asp:Panel><br />
        <asp:Panel GroupingText="فیلدهای پویا" Direction="RightToLeft" ID="pnlDynamic" runat="server">
            <div id="divDynamic" runat="server" style="margin-right:35px;margin-left:15px"></div>
        </asp:Panel>
        <div style="text-align:center">
            <asp:Button ID="btnOk" runat="server" Text="تایید" OnClick="btnOk_Click" />
        </div>
    </form>
</body>
</html>
