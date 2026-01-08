<%@ Page Language="C#" AutoEventWireup="true" CodeFile="exibition.aspx.cs" Inherits="Themes_Template_exibition" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="Themes/Template/css/exibition.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <script type="text/javascript">
                $('head').append(' <link href="https://webnab.ir/Themes/Template/css/exibition.css" rel="stylesheet" />');
            </script>
            <!-- برای تکرار ردیف های بیشتر از ایجا تا انتهای قسمت مشخص شده کپی نمایید -->
            <div class="row mb-25" style="padding-left: 20px;">
                <div class="col-md-4">
                    <h3 class="font-franklin-heave exb-h3">Title</h3><!-- عنوان مطلب را اینجا وارد کنید -->
                </div>
                <div class="col-md-8">
                    <p class="font-franklin-Medium">
                        <span class="bold">Name of exhibition:</span>
                        <span>Pain and Gain</span>
                    </p>
                    <p class="font-franklin-Medium">
                        <span class="bold">Date:</span>
                        <span>December 24, 2016</span>
                    </p>
                    <p class="font-franklin-Medium">
                        <span class="bold">Number of Photos:</span>
                        <span>19</span>
                    </p>
                    <p>
                        <img src="https://webnab.ir/Themes/Template/Image/after.jpg" class="img-responsive-rp" alt="" /><!-- لینک عکس مورد نظر خود را اینجا وارد کنید -->
                        <a href="#" class="black bold">click for more...</a><!-- لینک صفحه ای که میخواهید این قسمت به آنجا برود را بجای # بنویسید -->
                    </p>
                </div>
            </div>
            <!-- انتهای بخش کپی تکرار ردیفهای بیشتر -->
        </div>
    </form>
</body>
</html>
