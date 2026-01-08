<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SampleCode.aspx.cs" Inherits="Admin_SampleCode" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="/Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="/Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="padding:20px 15px">
        <div class="panel panel-primary">
            <div class="panel-heading">
                نمونه قالب
            </div>
            <div class="panel-body">
                <div class="col-md-12 col-sm-12 col-xs-12 text-center center-block">
                    <asp:Label ID="LblCode" runat="server" Text=""></asp:Label>
                </div>
            </div>
        </div>
     
             <div class="panel panel-primary">
            <div class="panel-heading">
            توضیحات
            </div>
            <div class="panel-body">
                <div class="col-md-12 col-sm-12 col-xs-12 text-center center-block">
                    <asp:Label ID="LblDescription" runat="server" Text=""></asp:Label>
                </div>
            </div>
        </div>
</div>
    </form>
</body>
</html>
