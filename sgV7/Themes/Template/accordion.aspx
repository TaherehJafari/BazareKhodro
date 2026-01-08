<%@ Page Language="C#" AutoEventWireup="true" CodeFile="accordion.aspx.cs" Inherits="Themes_Template_accordion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>
    <script src="Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <%--    <link href="Themes/Template/css/accordion.css" rel="stylesheet" />--%>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">


        <script type="text/javascript">
            $('head').append(' <link href="https://webnab.ir/Themes/Template/css/accordion.css" rel="stylesheet" />');
        </script>
        <div class="col-md-12 col-sm-12 col-xs-12 according">
            <div class="accordion"><span>لیست باز شو اول</span></div>
            <div class="panel">
                <p style="text-align: justify;">متن لیست بازشو اول</p>
            </div>

            <div class="accordion"><span>لیست باز شو دوم</span></div>
            <div class="panel">
                <p style="text-align: justify;">متن لیست بازشو دوم</p>
            </div>

            <div class="accordion"><span>لیست باز شو سوم</span></div>
            <div class="panel">
                <p style="text-align: justify;">متن لیست بازشو سوم</p>
            </div>
        </div>
        <script>
            var acc = document.getElementsByClassName("accordion");
            var i;

            for (i = 0; i < acc.length; i++) {
                acc[i].addEventListener("click", function () {
                    this.classList.toggle("active");
                    var panel = this.nextElementSibling;
                    if (panel.style.maxHeight) {
                        panel.style.maxHeight = null;
                    } else {
                        panel.style.maxHeight = panel.scrollHeight + "px";
                    }
                });
            }
        </script>

    </form>
</body>
</html>
