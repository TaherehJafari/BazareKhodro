<%@ Page Language="C#" AutoEventWireup="true" CodeFile="test-zoomwall.aspx.cs" Inherits="Themes_Template_test_zoomwall" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" />
    <title></title>
    <link href="Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="Themes/zoomwall.js-master/zoomwall.css" rel="stylesheet" />
    <script src="Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="Themes/zoomwall.js-master/zoomwall.js"></script>
    <script>
        window.onload = function () {
            zoomwall.create(document.getElementById('gallery'), true);
        };
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="gallery" class="zoomwall">
                <img src="Themes/zoomwall.js-master/img/01_250.jpg" data-highres="Themes/zoomwall.js-master/img/01_250.jpg" />
                <img src="Themes/zoomwall.js-master/img/02_1280.jpg" data-highres="Themes/zoomwall.js-master/img/02_1280.jpg" />
                <img src="Themes/zoomwall.js-master/img/02_250.jpg" data-highres="Themes/zoomwall.js-master/img/02_250.jpg" />
                <img src="Themes/zoomwall.js-master/img/03_250.jpg" data-highres="Themes/zoomwall.js-master/img/03_250.jpg" />
                <img src="Themes/zoomwall.js-master/img/04_250.jpg" data-highres="Themes/zoomwall.js-master/img/04_250.jpg" />
                <img src="Themes/zoomwall.js-master/img/05_250.jpg" data-highres="Themes/zoomwall.js-master/img/05_250.jpg" />
                <img src="Themes/zoomwall.js-master/img/03_250.jpg" data-highres="Themes/zoomwall.js-master/img/03_250.jpg" />
              <%--  <img src="Themes/zoomwall.js-master/img/06_250.jpg" data-highres="Themes/zoomwall.js-master/img/06_250.jpg" />--%>
            </div>
        </div>
    </form>


</body>
</html>