<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pgwslider.aspx.cs" Inherits="Themes_Public_Gallery_118_pgwslider" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="../../scripts-main/jquery-1.11.1.js"></script>
    <link href="../../bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="pgwslider.css" rel="stylesheet" />
    <script src="pgwslider.js"></script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="col-md-4">
            <ul class="pgwSlider">
                <li>
                    <a href="http://www.nyc.gov">
                        <img src="new-york.jpg" />
                    </a>
                </li>
                <li>
                    <a href="http://www.nyc.gov">
                        <img src="paris.jpg" />
                    </a>
                </li>
                <li>
                    <a href="http://www.nyc.gov">
                        <img src="montreal.jpg" />
                    </a>
                </li>
                <li>
                    <a href="http://www.nyc.gov">
                        <img src="shanghai.jpg" />
                    </a>
                </li>
            </ul>
        </div>
        <script type="text/javascript">
            $(document).ready(function () {
                $('.pgwSlider').pgwSlider({
                    autoSlide: false,
                    selectionMode: 'mouseOver',
                });

            });
        </script>
    </form>
</body>
</html>
