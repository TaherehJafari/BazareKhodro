<%@ Page Language="C#" AutoEventWireup="true" CodeFile="before-after-img.aspx.cs" Inherits="Themes_Template_before_after_img" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <link href="Themes/Template/css/cocoen.min.css" rel="stylesheet" />
    <script src="Themes/Template/Js/before-after-img/requestAnimationFrame.min.js"></script>
    <script src="Themes/Template/Js/before-after-img/cocoen.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <script type="text/javascript">
            $('head').append(' <link href="https://webnab.ir/Themes/Template/css/cocoen.min.css" rel="stylesheet" />');
        </script>
        <script src="https://webnab.ir/Themes/Template/Js/before-after-img/requestAnimationFrame.min.js" type="text/javascript"></script>
        <script src="https://webnab.ir/Themes/Template/Js/before-after-img/cocoen.min.js" type="text/javascript"></script>
        <!--برای تکرار تصاویر بیشتر از این قسمت تا انتهای قسمت ذکر شده را کپی نمایید-->
        <div class="row" style="position: relative;">
            <div class="col-md-10 col-md-offset-1">
                <!--برای کوچک کردن اندازه عکس ،عدد10 مقابل را کمتر کنید-->
                <div class="cocoen">
                    <img src="/Themes/Template/Image/before.jpg" alt="" /><!--عکس قبل-->
                    <img src="/Themes/Template/Image/after.jpg" alt="" /><!--عکس بعد-->
                </div>
            </div>
        </div>
        <!--انتهای قسمت کپی تصاویر بیشتر-->
        <script>
            $(function () {
                $('.cocoen').cocoen();
            });
        </script>
    </form>
</body>
</html>
