<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TabCategory.aspx.cs" Inherits="Themes_Template_TabCategory" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="../Public/scripts-main/jquery-1.11.1.js"></script>
    <link href="../Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="../Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>
    <link href="css/DarkBox.css" rel="stylesheet" />

    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="margin-top: 50px">
            <script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/DarkBox.css" rel="stylesheet" />');
            </script>
            <!-- Nav tabs -->
            <ul class="nav nav-tabs" role="tablist">
                <li role="presentation" class="active"><a href="#tab1" role="tab" data-toggle="tab">تب 1</a></li><!--نام دسته بندی اول-->
                <li role="presentation"><a href="#tab2" role="tab" data-toggle="tab">تب 2</a></li><!--نام دسته بندی دوم-->
                <li role="presentation"><a href="#tab3" role="tab" data-toggle="tab">تب 3</a></li><!--نام دسته بندی سوم-->
                <li role="presentation"><a href="#tab4" role="tab" data-toggle="tab">تب 4</a></li><!--نام دسته بندی چهارم-->
            </ul>
            <!-- Tab panes -->
            <div class="tab-content">
                <div role="tabpanel" class="tab-pane active" id="tab1">
                    <!--ردیف اول-->
                    <div class="row">
                        <!-- برای تکرار بلوک های بیشتر در ردیف اول از این قسمت کپی نمایید-->
                        <div class="col-md-3 col-sm-6 col-xs-12">
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad dark-block">
                                <img src="/Themes/Template/Image/icon-change.png" class="dark-img" /><!--آدرس عکس مورد نظر خود را اینجا وارد کنید-->
                                <h5>فروشگاه</h5>
                                <!--عنوان را اینجا وارد کنید-->
                                <hr />
                                <p>
                                    <!--متن را اینجا وارد کنید-->
                                    این متن تست است
                                </p>
                                <p>
                                    تست
                                </p>
                            </div>
                        </div>
                        <!--پایان قسمت تکرار بلوک های بیشتر-->
                    </div>
                    <!-- پایان ردیف اول-->
                </div>
                <div role="tabpanel" class="tab-pane" id="tab2">
                    <!--ردیف اول-->
                      <div class="row">
                        <!-- برای تکرار بلوک های بیشتر در ردیف اول از این قسمت کپی نمایید-->
                        <div class="col-md-3 col-sm-6 col-xs-12">
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad dark-block">
                                <img src="/Themes/Template/Image/icon-change.png" class="dark-img" /><!--آدرس عکس مورد نظر خود را اینجا وارد کنید-->
                                <h5>فروشگاه</h5>
                                <!--عنوان را اینجا وارد کنید-->
                                <hr />
                                <p>
                                    <!--متن را اینجا وارد کنید-->
                                    این متن تست است
                                </p>
                                <p>
                                    تست
                                </p>
                            </div>
                        </div>
                        <!--پایان قسمت تکرار بلوک های بیشتر-->
                    </div>
                    <!--پایان ردیف اول-->
                </div>
                <div role="tabpanel" class="tab-pane" id="tab3">
                    <!--ردیف اول-->
                      <div class="row">
                        <!-- برای تکرار بلوک های بیشتر در ردیف اول از این قسمت کپی نمایید-->
                        <div class="col-md-3 col-sm-6 col-xs-12">
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad dark-block">
                                <img src="/Themes/Template/Image/icon-change.png" class="dark-img" /><!--آدرس عکس مورد نظر خود را اینجا وارد کنید-->
                                <h5>فروشگاه</h5>
                                <!--عنوان را اینجا وارد کنید-->
                                <hr />
                                <p>
                                    <!--متن را اینجا وارد کنید-->
                                    این متن تست است
                                </p>
                                <p>
                                    تست
                                </p>
                            </div>
                        </div>
                        <!--پایان قسمت تکرار بلوک های بیشتر-->
                    </div>
                    <!--پایان ردیف اول-->
                </div>
                <div role="tabpanel" class="tab-pane" id="tab4">
                    <!--ردیف اول-->
                      <div class="row">
                        <!-- برای تکرار بلوک های بیشتر در ردیف اول از این قسمت کپی نمایید-->
                        <div class="col-md-3 col-sm-6 col-xs-12">
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad dark-block">
                                <img src="/Themes/Template/Image/icon-change.png" class="dark-img" /><!--آدرس عکس مورد نظر خود را اینجا وارد کنید-->
                                <h5>فروشگاه</h5>
                                <!--عنوان را اینجا وارد کنید-->
                                <hr />
                                <p>
                                    <!--متن را اینجا وارد کنید-->
                                    این متن تست است
                                </p>
                                <p>
                                    تست
                                </p>
                            </div>
                        </div>
                        <!--پایان قسمت تکرار بلوک های بیشتر-->
                    </div>
                    <!--پایان ردیف اول-->
                </div>
            </div>

        </div>
    </form>
</body>
</html>
