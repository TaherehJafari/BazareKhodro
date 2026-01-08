<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfFetchInfoDemo.aspx.cs" Inherits="Admin_SenfFetchInfoDemo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body dir="rtl">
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
        </asp:Panel>
        <asp:Panel GroupingText="فیلدهای پویا" Direction="RightToLeft" ID="pnlDynamic" runat="server">
        </asp:Panel>
    </form>
</body>
</html>
