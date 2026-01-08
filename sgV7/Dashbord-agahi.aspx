<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashbord-agahi.aspx.cs" Inherits="Dashbord_agahi" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title></title>
    <script src="Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>
    <link href="Themes/Template/css/demo.css" rel="stylesheet" />
    <link href="Themes/Template/css/component.css" rel="stylesheet" />
    <script src="Themes/Template/Js/snap.svg-min.js"></script>



</head>
<body>
    <form id="form1" runat="server">
     <%--   <script type="text/javascript">
            $('head').append(' <link href="Themes/Template/css/demo.css" rel="stylesheet" />');
        </script>
        <script type="text/javascript">
            $('head').append(' <link href="Themes/Template/css/component.css" rel="stylesheet" />');
        </script>
       <script src="Themes/Template/Js/snap.svg-min.js" type="text/javascript"></script>--%>
        <div class="row demo-1">
            <!-- Top Navigation -->

            <section id="grid" class="grid clearfix">
                <a href="http://senfagahi.com/Register.aspx?Reg=1" data-path-hover="m 180,34.57627 -180,0 L 0,0 180,0 z">
                    <figure>
                        <%--<img src="Themes/Template/Image/img/1.png" />--%>
                        <img src="Themes/Template/Image/img/edit-user.png" />
                        <svg viewBox="0 0 180 320" preserveAspectRatio="none">
                            <path d="M 180,160 0,218 0,0 180,0 z" />
                        </svg>
                        <figcaption>
                            <h2>ویرایش پروفایل</h2>
                         <%--   <p>از این قسمت می توانید اطلاعات پروفایل خود را که هنگام ثبت نام وارد کرده اید ویرایش کنید.</p>--%>
                            <button>مشاهده</button>
                        </figcaption>
                    </figure>
                </a>
                <a href="http://senfagahi.com/NewAdvertise.aspx" data-path-hover="m 180,34.57627 -180,0 L 0,0 180,0 z">
                    <figure>
                        <%--<img src="Themes/Template/Image/img/3.png" />--%>
                        <img src="Themes/Template/Image/img/add-advertise.png" />
                        <svg viewBox="0 0 180 320" preserveAspectRatio="none">
                            <path d="M 180,160 0,218 0,0 180,0 z" />
                        </svg>
                        <figcaption>
                            <h2>درج آگهی</h2>
                           <%-- <p>
                                از این قسمت می توانید آگهی مورد نظر خود را ثبت نمایید.
                            </p>--%>
                            <button>مشاهده</button>
                        </figcaption>
                    </figure>
                </a>
                <a href="http://senfagahi.com/SuggestedAdvertise.aspx" data-path-hover="m 180,34.57627 -180,0 L 0,0 180,0 z">
                    <figure>
                        <%--<img src="Themes/Template/Image/img/5.png" />--%>
                        <img src="Themes/Template/Image/img/Suggestion.png" />
                        <svg viewBox="0 0 180 320" preserveAspectRatio="none">
                            <path d="M 180,160 0,218 0,0 180,0 z" />
                        </svg>
                        <figcaption>
                            <h2>آگهی های پیشنهاد شده به من</h2>
                            <%--<p>
                                از این قسمت می توانید لیست آگهی های پیشنهادی به خود را مشاهده نمایید.			
                            </p>--%>
                            <button>مشاهده</button>
                        </figcaption>
                    </figure>
                </a>
                <a href="http://senfagahi.com/AdvertiseListuser.aspx" data-path-hover="m 180,34.57627 -180,0 L 0,0 180,0 z">
                    <figure>
                        <%--<img src="Themes/Template/Image/img/7.png" />--%>
                        <img src="Themes/Template/Image/img/mylist.png" />
                        <svg viewBox="0 0 180 320" preserveAspectRatio="none">
                            <path d="M 180,160 0,218 0,0 180,0 z" />
                        </svg>
                        <figcaption>
                            <h2>لیست آگهی های من</h2>
                           <%-- <p>
                                از این قسمت می توانید لیست آگهی های خود را مشاهد نمایید.			
                            </p>--%>
                            <button>مشاهده</button>
                        </figcaption>
                    </figure>
                </a>
                <a href="javascript:__doPostBack('ctl00$lbExit','')" data-path-hover="m 180,34.57627 -180,0 L 0,0 180,0 z">
                    <figure>
                        <%--<img src="Themes/Template/Image/img/2.png" />--%>
                        <img src="Themes/Template/Image/img/exit.png" />
                        <svg viewBox="0 0 180 320" preserveAspectRatio="none">
                            <path d="M 180,160 0,218 0,0 180,0 z" />
                        </svg>
                        <figcaption>
                            <h2>خروج</h2>
                           <%-- <p>
                                از این قسمت می توانید از پروفایل کاربری خود خارج شوید. 			
                            </p>--%>
                            <button>مشاهده</button>
                        </figcaption>
                    </figure>
                </a>

            </section>
        </div>
        <!-- /container -->
        <script>
            (function () {

                function init() {
                    var speed = 250,
                        easing = mina.easeinout;

                    [].slice.call(document.querySelectorAll('#grid > a')).forEach(function (el) {
                        var s = Snap(el.querySelector('svg')), path = s.select('path'),
                            pathConfig = {
                                from: path.attr('d'),
                                to: el.getAttribute('data-path-hover')
                            };

                        el.addEventListener('mouseenter', function () {
                            path.animate({ 'path': pathConfig.to }, speed, easing);
                        });

                        el.addEventListener('mouseleave', function () {
                            path.animate({ 'path': pathConfig.from }, speed, easing);
                        });
                    });
                }

                init();

            })();
		</script>
    </form>
</body>
</html>
