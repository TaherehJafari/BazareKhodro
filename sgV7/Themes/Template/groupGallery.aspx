<%@ Page Language="C#" AutoEventWireup="true" CodeFile="groupGallery.aspx.cs" Inherits="Themes_Template_groupGallery" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="Themes/Template/css/groupGallery.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container gallery-menu">
            <h1>ARCHITECTURAL PROJECTS</h1>
            <div class="col-md-9 noPad">
                <div class="col-md-3 noPad">
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/1.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/6acd5eab-92cd-4de4-bdae-5a0689fd0ab3.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                </div>
                <div class="col-md-3 noPad">
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/33174.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/8.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                </div>
                <div class="col-md-3 noPad">
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/5.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/32227.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                </div>
                <div class="col-md-3 noPad">
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/5.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                    <div class="col-md-12 pd-5">
                        <a href="#" class="link-gly">
                            <img src="Themes/Temp113/images/32227.jpg" class="img-responsive-menu" />
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">test test</span>
                                <span class="date-link">2013.06</span>
                            </span>
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
            </div>
        </div>


        <%--<script type="text/javascript">
            $('head').append(' <link href="https://webnab.ir/Themes/Template/css/groupGallery.css" rel="stylesheet" />');
        </script>
        <div class="col-md-12 gallery-menu">
            <h1>PAGE TITLE</h1>
            <!--عنوان صفحه دسته بندی گالری تصاویر را اینجا وارد نمایید-->
            <div class="col-md-9 noPad">
                <!--ستون اول-->
                <div class="col-md-3 noPad">
                    <!--برای تکرار تصاویر بیشتر در ستون اول از این قسمت کپی نمایید-->
                    <div class="col-md-12 pd-5">
                        <a href="#link" class="link-gly">
                            <!--آدرس لینک صفحه ای که میخواهید این دسته به آن هدایت شود را اینجا وارد نمایید-->
                            <img src="https://webnab.ir/Themes/Template/Image/6acd5eab-92cd-4de4-bdae-5a0689fd0ab3.jpg" class="img-responsive-menu" /><!--لینک تصویر آپلود شده را اینجا وارد نمایید-->
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">CaTEGORY TITLE</span><!--عنوان دسته مورد نظر را اینجا وارد نمایید -->
                                <span class="date-link">2013.06</span><!--تاریخ ایجاد دسته را بجای تاریخ روبرو وارد نمایید -->
                            </span>
                        </a>
                    </div>
                    <!--پایان قسمت کپی تصاویر  بیشتر-->

                </div>
                <!-- پایان ستون اول-->
                <!--ستون دوم-->
                <div class="col-md-3 noPad">
                    <!--برای تکرار تصاویر بیشتر در ستون اول از این قسمت کپی نمایید-->
                    <div class="col-md-12 pd-5">
                        <a href="#link" class="link-gly">
                            <!--آدرس لینک صفحه ای که میخواهید این دسته به آن هدایت شود را اینجا وارد نمایید-->
                            <img src="https://webnab.ir/Themes/Template/Image/33174.jpg" class="img-responsive-menu" /><!--لینک تصویر آپلود شده را اینجا وارد نمایید-->
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">CaTEGORY TITLE</span><!--عنوان دسته مورد نظر را اینجا وارد نمایید -->
                                <span class="date-link">2013.06</span><!--تاریخ ایجاد دسته را بجای تاریخ روبرو وارد نمایید -->
                            </span>
                        </a>
                    </div>
                    <!--پایان قسمت کپی تصاویر  بیشتر-->
                </div>
                <!--پایان ستون دوم-->
                <!--ستون سوم-->
                <div class="col-md-3 noPad">
                    <div class="col-md-12 pd-5">
                        <a href="#link" class="link-gly">
                            <!--آدرس لینک صفحه ای که میخواهید این دسته به آن هدایت شود را اینجا وارد نمایید-->
                            <img src="https://webnab.ir/Themes/Template/Image/5.jpg" class="img-responsive-menu" /><!--لینک تصویر آپلود شده را اینجا وارد نمایید-->
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">CaTEGORY TITLE</span><!--عنوان دسته مورد نظر را اینجا وارد نمایید -->
                                <span class="date-link">2013.06</span><!--تاریخ ایجاد دسته را بجای تاریخ روبرو وارد نمایید -->
                            </span>
                        </a>
                    </div>
                </div>
                <!--پایان ستون سوم-->
                <!--ستون چهارم-->
                <div class="col-md-3 noPad">
                    <div class="col-md-12 pd-5">
                        <a href="#link" class="link-gly">
                            <!--آدرس لینک صفحه ای که میخواهید این دسته به آن هدایت شود را اینجا وارد نمایید-->
                            <img src="https://webnab.ir/Themes/Template/Image/5.jpg" class="img-responsive-menu" /><!--لینک تصویر آپلود شده را اینجا وارد نمایید-->
                            <span class="hover-link">
                                <span class="col-md-10 noPad text-link">CaTEGORY TITLE</span><!--عنوان دسته مورد نظر را اینجا وارد نمایید -->
                                <span class="date-link">2013.06</span><!--تاریخ ایجاد دسته را بجای تاریخ روبرو وارد نمایید -->
                            </span>
                        </a>
                    </div>
                </div>
                <!--انتهای ستون چهارم-->
            </div>
            <!--ستون پنجم-->
            <div class="col-md-3">
                <!--متن مورد نظر خود را اینجا وارد نمایید-->
                content
            </div>
            <!--انتهای ستون پنجم-->
        </div>--%>
    </form>
</body>
</html>
