<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MultiMiniSlider.aspx.cs" Inherits="Themes_Template_MultiMiniSlider" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Template/css/MultiMiniSlider.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <script src="https://webnab.ir/Themes/Template/Js/jquery.nivo.slider.js" type="text/javascript"></script>
            <script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/nivo-slider.css" rel="stylesheet" />');
            </script>
            <script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/default.css" rel="stylesheet" />');
            </script>
            <script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/MultiMiniSlider.css" rel="stylesheet" />');
            </script>

            <!-- ردیف اول-برای تکرار ردیفهای بیشتر از این قسمت کپی نمایید-->
            <div class="row">
                <!-- برای تکرار اسلایدرهای بیشتر در ردیف اول از این قسمت کپی نمایید-->
                <div class="col-md-3 col-sm-6 col-xs-12 slider-menu">
                    <div class="slider-wrapper theme-default">
                        <div id="slider" class="nivoSlider">
                            <!-- برای تکرار عکسهای بیشتر در اسلایدر از این قسمت کپی نمایید-->
                            <img src="Themes/Template/Image/toystory.jpg" title="<p>تست 1</p><p>تست 2</p>"<!--آدرس عکس مورد نظر خود را اینجا وارد نمایید-->
                            <!-- پایان قسمت تکرار عکسهای بیشتر در اسلایدر-->
                        </div>
                    </div>
                </div>
                <!--پایان قسمت تکرار اسلایدرهای بیشتر-->
            </div>
            <!--پایان ردیف اول-->
        </div>
        <script type="text/javascript">
            $(window).load(function () {
                $(".nivoSlider").nivoSlider({
                    effect: 'fade',
                    pauseTime: 3500,
                })
            });
        </script>
    </form>
</body>
</html>
