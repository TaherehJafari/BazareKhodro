<%@ Page Language="C#" AutoEventWireup="true" CodeFile="hexagon.aspx.cs" Inherits="Themes_Template_hexagon" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <%--  <link href="Themes/Template/css/txt-image.css" rel="stylesheet" />--%>
    <link href="Themes/Template/css/hexagon.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <%--<div class="container">
            <script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/txt-image.css" rel="stylesheet" />');
            </script>
            <!--برای تکرار ردیف های بیشتر از این قسمت تا انتهای قسمت مشخص شده را کپی نمایید -->
            <div class="row mb-25">
                <div class="col-md-4">
                    <h3>TITLE</h3><!--عنوان مطلب را اینجا وارد کنید-->
                    <p>test text</p> <!--متن را اینجا وارد کنید-->
                </div>
                <div class="col-md-8">
                    <!--برای تکرار تصاویر بیشتر از این قسمت تا انتهای قسمت مشخص شده را کپی نمایید -->
                    <img src="Themes/Template/Image/after.jpg" class="img-responsive-rp" /><!--لینک عکس مورد نظر خود را اینجا وارد کنید-->
                    <!--انتهای قسمت تکرار تصاویر بیشتر-->
                    
                </div>
            </div>
            <!--انتهای قسمت تکرار ردیف های بیشتر-->
        </div>--%>
        <div class="container">
            <%--<script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/hexagon.css" rel="stylesheet" />');
            </script>--%>
            <div class="col-md-12 content_box_hexagon">
                <!--قسمت شش ضلعی های ردیف بالا-->
                <section data-wow-duration="1.2s" class="wow fadeInRight animated" style=" animation-duration: 1.2s; animation-name: fadeInRight;">
                    <ul>
                        <li>
                            <div class="service-box hexagon">
                                <figure class="icon">
                                    <img class="img-responsive-hex" src="https://webnab.ir/Themes/Template/Image/after.jpg" /><!--لینک عکس آپلود شده خود را اینجا وارد کنید-->
                                </figure>
                                <div>
                                    <a href="#link" class="btn btn-inverse btn-normal btn-primary">
                                        <!--لینک صفحه ای که میخواهید به آن هدایت شود را اینجا وارد کنید-->
                                        <span>
                                            <!--عنوان مطلب خود را اینجا وارد کنید-->
                                            عنوان 1
                                        </span>
                                    </a>
                                </div>
                            </div>
                        </li>
                        <li>
                            <div class="service-box hexagon">
                                <figure class="icon">
                                    <img class="img-responsive-hex" src="https://webnab.ir/Themes/Template/Image/before.jpg" />
                                </figure>
                                <div>
                                    <a href="#link" class="btn btn-inverse btn-normal btn-primary">
                                        <span>عنوان 2
                                        </span>
                                    </a>
                                </div>
                            </div>
                        </li>
                        <li>
                            <div class="service-box hexagon">
                                <figure class="icon">
                                    <img class="img-responsive-hex" src="https://webnab.ir/Themes/Template/Image/img-before-text.png" />
                                </figure>
                                <div>
                                    <a href="#link" class="btn btn-inverse btn-normal btn-primary">
                                        <span>عنوان 3
                                        </span>
                                    </a>
                                </div>
                            </div>
                        </li>
                    </ul>
                </section>
                <!--پایان قسمت شش ضلعی های ردیف بالا-->
                <!--قسمت شش ضلعی های ردیف پایین-->
                <section data-wow-duration="1.2s" class="wow fadeIn animated" style=" animation-duration: 1.2s; animation-name: fadeIn;">
                    <ul>
                        <li>
                            <div class="service-box hexagon">
                                <figure class="icon">
                                    <img class="img-responsive-hex" src="https://webnab.ir/Themes/Template/Image/img-before-text.png" />
                                </figure>
                                <div>
                                    <a href="#link" class="btn btn-inverse btn-normal btn-primary">
                                        <span>عنوان 4
                                        </span>
                                    </a>
                                </div>
                            </div>
                        </li>
                        <li>
                            <div class="service-box hexagon">
                                <figure class="icon">
                                    <img class="img-responsive-hex" src="https://webnab.ir/Themes/Template/Image/img-before-text.png" />
                                </figure>
                                <div>
                                    <a href="#link" class="btn btn-inverse btn-normal btn-primary">
                                        <span>عنوان 5
                                        </span>
                                    </a>
                                </div>
                            </div>
                        </li>
                    </ul>
                </section>
                <!--پایان قسمت شش ضلعی های ردیف پایین-->
            </div>
        </div>
    </form>
</body>
</html>
