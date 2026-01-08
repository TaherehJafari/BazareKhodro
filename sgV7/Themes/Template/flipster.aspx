<%@ Page Language="C#" AutoEventWireup="true" CodeFile="flipster.aspx.cs" Inherits="Themes_Template_flipster" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<link href="../Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
     <script src="../Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="../Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>--%>
    <%-- <link href="css/jquery.flipster.css" rel="stylesheet" />  
    <script src="Js/jquery.flipster.min.js"></script>--%>
    <script type="text/javascript">
        $('head').append(' <link href="https://webnab.ir/Themes/Template/css/jquery.flipster.css" rel="stylesheet" />');
    </script>
    <script src="https://webnab.ir/Themes/Template/Js/jquery.flipster.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <article id="demo-default" class="demo">
                <div id="coverflow">
                    <ul class="flip-items">
                        <li>
                            <img src="https://webnab.ir/Themes/Template/Image/text1.gif" />
                        </li>
                        <li>
                             <img src="https://webnab.ir/Themes/Template/Image/text2.gif" />
                        </li>
                        <li>
                             <img src="https://webnab.ir/Themes/Template/Image/text3.gif" />
                        </li>
                        <li>
                             <img src="https://webnab.ir/Themes/Template/Image/text1.gif" />
                        </li>
                        <li>
                           <img src="https://webnab.ir/Themes/Template/Image/text2.gif" />
                        </li>                       
                    </ul>
                </div>

                <script>
                    var windowWidth = $(window).width();
                    if (windowWidth > 767) {
                        $(window).load(function () {
                            var coverflow = $("#coverflow").flipster();
                        });
                    }
                </script>

            </article>
        </div>

    </form>
</body>
</html>
