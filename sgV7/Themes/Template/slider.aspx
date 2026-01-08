<%@ Page Language="C#" AutoEventWireup="true" CodeFile="slider.aspx.cs" Inherits="Themes_Template_slider" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Public/scripts-main/jquery-1.11.1.js"></script>
    <link href="../Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="../Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>
    <link href="css/slider.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="container">


            <script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/slider.css" rel="stylesheet" />');
            </script>
            <!-- ردیف اول-برای تکرار ردیفهای بیشتر از این قسمت کپی نمایید -->
            <div class="row">
                <!-- برای تکرار اسلایدرهای بیشتر در ردیف اول از این قسمت کپی نمایید -->
                <div id="carousel-example-generic" class="carousel slide col-md-3 mb-15" data-ride="carousel">
                    <ol class="carousel-indicators top">
                        <li data-target="#carousel-example-generic" data-slide-to="0" class="active"></li>
                        <li data-target="#carousel-example-generic" data-slide-to="1"></li>
                        <li data-target="#carousel-example-generic" data-slide-to="2"></li>
                    </ol>
                    <div class="carousel-inner">
                         <!-- برای تکرار عکسهای بیشتر در اسلایدر از این قسمت کپی نمایید -->
                        <div class="item active">
                            <img src="http://unsplash.s3.amazonaws.com/batch%209/barcelona-boardwalk.jpg"/><!-- آدرس عکس مورد نظر خود را اینجا وارد نمایید -->
                            <div class="header-text col-md-12">
                                <div class="pdt-25 text-center"><!--متن مورد نظر خود را اینجا وارد نمایید -->
                                    <p>
                                        Welcome to LOREM IPSUM
                                    </p>
                                    <p>
                                        Lorem ipsum dolor sit amet, consectetur adipiscing elit.
                                    </p>

                                </div>
                            </div>                       
                        </div>
                        <!-- پایان قسمت تکرار عکسهای بیشتر در اسلایدر -->
                        <div class="item">
                            <img src="http://unsplash.s3.amazonaws.com/batch%209/barcelona-boardwalk.jpg"/>
                            <div class="header-text col-md-12">
                                <div class="pdt-25 text-center">
                                    <p>
                                        <span>Welcome to LOREM IPSUM</span>
                                    </p>
                                    <p>
                                        <span>Lorem ipsum dolor sit amet, consectetur adipiscing elit.</span>
                                    </p>
                                </div>
                            </div>
                        </div>
                        <div class="item">
                            <img src="http://unsplash.s3.amazonaws.com/batch%209/barcelona-boardwalk.jpg"/>
                            <div class="header-text col-md-12">
                                <div class="pdt-25 text-center">
                                    <p>
                                        <span>Welcome to LOREM IPSUM</span>
                                    </p>
                                    <p>
                                        <span>Lorem ipsum dolor sit amet, consectetur adipiscing elit.</span>
                                    </p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- پایان قسمت تکرار اسلایدرهای بیشتر -->                
            </div>
            <!-- پایان ردیف اول -->
        </div>
    </form>
</body>
</html>
