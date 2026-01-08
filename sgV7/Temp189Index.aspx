<%@ Page Title="" Language="C#" MasterPageFile="~/Temp189Master.master" AutoEventWireup="true" CodeFile="Temp189Index.aspx.cs" Inherits="Temp189Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/Temp189/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp189/scripts/lightslider.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad bg-gray">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad">
         <%-- <div class="col-md-3 col-sm-3 col-xs-12 text-center pd-15 wow fadeInDown animated" data-wow-delay="0.1s" data-wow-duration="1.5s">
                <img src="/Upload/Info/1.png" class="img-responsive-block1"/>
                <h4 class="h4-title">اخبار</h4>
                <a href="#">برای مشاهده آخرین اخبار مهاجرتی کلیک کنید.
                </a>
            </div>
             <div class="col-md-3 col-sm-3 col-xs-12 text-center pd-15 wow fadeInDown animated" data-wow-delay="0.4s" data-wow-duration="1.5s">
                <img src="/Upload/Info/2.png" class="img-responsive-block1"/>
                <h4 class="h4-title">مشاوره حقوقی</h4>
                <a href="#">سوال حقوقی یا کیفری خود را از مشاورین موسسه بپرسید.
                </a>
            </div>
             <div class="col-md-3 col-sm-3 col-xs-12 text-center pd-15 wow fadeInDown animated" data-wow-delay="0.7s" data-wow-duration="1.5s">
                <img src="/Upload/Info/3.png" class="img-responsive-block1"/>
                <h4 class="h4-title">فرم ارزیابی مهاجرت</h4>
                <a href="#">اطلاعات اولیه خود را وارد و منتظر تماس مشاورین موسسه باشید.
                </a>
            </div>
             <div class="col-md-3 col-sm-3 col-xs-12 text-center pd-15 wow fadeInDown animated" data-wow-delay="1.0s" data-wow-duration="1.5s">
                <img src="/Upload/Info/4.png" class="img-responsive-block1"/>
                <h4 class="h4-title">امور نمایندگی</h4>
                <a href="#">برای مشاهده شرایط امور نمایندگی کلیک کنید.
                </a>
            </div>--%>
              <Info:Info runat="server" ID="Info1" PublicId="3" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad nav-tab-home">
            <Info:Info runat="server" ID="Info" PublicId="8" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad bg-gray">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <ul id="lightSlider">
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <li>
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive-slider"></asp:Image>
                                <span class="text-img">
                                    <%#Eval("Title")%>
                                </span>
                            </asp:HyperLink>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad pdrl-40">
            <Info:Info runat="server" ID="Info2" PublicId="23" />
           <%-- <div class="col-md-4 col-sm-4 col-xs-12 wow flipInX animated" data-wow-delay="0.3s" data-wow-duration="1.5s">
                <div class="thumbnail">
                    <img src="/Upload/Info/11.png"/>
                    <div class="caption">
                        <a href="#">
                            <h4>ایجاد حساب کاربری با شماره همراه</h4>
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 wow flipInX animated" data-wow-delay="0.4s" data-wow-duration="1.5s">
                <div class="thumbnail">
                    <img src="/Upload/Info/10.png"/>
                    <div class="caption">
                        <a href="#">
                            <h4>طرح پرسش،ارسال مدارک و پرداخت مطمئن</h4>
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 wow flipInX animated" data-wow-delay="0.3s" data-wow-duration="1.5s">
                <div class="thumbnail">
                    <img src="/Upload/Info/12.png"/>
                    <div class="caption">
                        <a href="#">
                            <h4>حداکثر 3 تا 12 ساعت بعد:ارائه پاسخ دقیق،به موقع و معرفی وکلای متخصص</h4>
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12">
                <hr/>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 text-center">
                <a href="#" class="btn btn-darkblue">طرح پرسش حقوقی</a>
            </div>--%>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad baner2">
        <Image:Image runat="server" ID="Image2" PublicId="17" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info3" PublicId="24" />
           <%-- <div class="col-md-3 col-sm-3 col-xs-6 pd-15 block2 wow zoomIn animated" data-wow-delay="0.3s" data-wow-duration="2s">
              <div class="same-height">
               <img src="/Upload/Info/14.png" class="img-responsive-block2"/>
                    <h4 class="h4-title">مشاوره حقوقی</h4>
                    <p>
                        با بهترین وکیل در موضوع مربوطه مشاوره بگیرید .امکان رزرو مشاوره حقوقی به صورت تلفنی ،حضوری و آنلاین امکان پذیر است .
                    </p>
                </div>
                <a href="#" class="link-block2">رزرو مشاوره
                </a>
            </div>
             <div class="col-md-3 col-sm-3 col-xs-6 pd-15 block2 wow zoomIn animated" data-wow-delay="0.6s" data-wow-duration="2s">
                <div class="same-height">
                    <img src="/Upload/Info/15.png" class="img-responsive-block2"/>
                    <h4 class="h4-title">جستجوی وکیل</h4>
                    <p>
                          وکیل متخصص را با توجه به تخصص،سابقه،زن یامرد،موقعیت جغرافیایی و حق الوکاله جستجو و انتخاب کنید.
                    </p>
                </div>
                <a href="#" class="link-block2">شروع جستجو
                </a>
            </div>
             <div class="col-md-3 col-sm-3 col-xs-6 pd-15 block2 wow zoomIn animated" data-wow-delay="0.9s" data-wow-duration="2s">
                <div class="same-height">
                    <img src="/Upload/Info/16.png" class="img-responsive-block2"/>
                    <h4 class="h4-title">تنظیم اوراق قضایی</h4>
                    <p>
                    دادخواست،شکواییه و لایحه را با وکیل مربوطه و بصورت تخصصی تنظیم وارجاع دهید.با قیمت ثابتاقدام کنید.
                    </p>
                </div>
                <a href="#" class="link-block2">درخواست تنظیم
                </a>
            </div>
             <div class="col-md-3 col-sm-3 col-xs-6 pd-15 block2 wow zoomIn animated" data-wow-delay="1.2s" data-wow-duration="2s">
                <div class="same-height">
                    <img src="/Upload/Info/17.png" class="img-responsive-block2"/>
                    <h4 class="h4-title">ارزیابی و بررسی پرونده</h4>
                    <p>
                       پرونده و نیاز حقوقی را ارسال و منتظر دریافت پیشنهادی های کاری و مالی از طرف وکلا باشید.
                    </p>
                </div>
                <a href="#" class="link-block2">شروع ارزیابی
                </a>
            </div>--%>
        </div>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad callout">
        <Info:Info runat="server" ID="Info4" PublicId="25" />
        <h2 class="text-center">سید ناصر شجاعی</h2>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad flex">
            <div class="counter col-md-3 col-sm-3 col-xs-3 text-center">
                <div class="timer-size color-darkblue">
                    <span>%</span>
                    <span class="timer count-title count-number" data-to="97" data-speed="1500"></span>
                </div>
                <p class="count-text ">مشتریان راضی</p>
            </div>
            <div class="counter col-md-3 col-sm-3 col-xs-3 text-center">
                <div class="timer-size">
                    <span class="timer count-title count-number" data-to="9048" data-speed="1500"></span>
                </div>
                <p class="count-text ">نتایج آرا</p>
            </div>
            <div class="counter col-md-3 col-sm-3 col-xs-3 text-center">
                <div class="timer-size color-darkblue">
                    <span class="timer count-title count-number color-darkblue" data-to="1200" data-speed="1500"></span>
                </div>
                <p class="count-text ">وکیل پایه یک</p>
            </div>
            <div class="counter col-md-3 col-sm-3 col-xs-3 text-center">
                <div class="timer-size">
                    <span class="timer count-title count-number" data-to="7342" data-speed="1500"></span>
                    <span>+</span>
                </div>
                <p class="count-text ">پرونده</p>
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Info:Info runat="server" ID="Info5" PublicId="26" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(document).ready(function () { $(".pdrl-40 .thumbnail").responsiveEqualHeightGrid() });
    </script>
     <script type="text/javascript">
         $(document).ready(function () { $(".block2 .same-height").responsiveEqualHeightGrid() });
    </script>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#lightSlider").lightSlider({
                item: 5,
                rtl: true,
                controls: false,

            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            (function ($) {
                $.fn.countTo = function (options) {
                    options = options || {};

                    return $(this).each(function () {
                        // set options for current element
                        var settings = $.extend({}, $.fn.countTo.defaults, {
                            from: $(this).data('from'),
                            to: $(this).data('to'),
                            speed: $(this).data('speed'),
                            refreshInterval: $(this).data('refresh-interval'),
                            decimals: $(this).data('decimals')
                        }, options);

                        // how many times to update the value, and how much to increment the value on each update
                        var loops = Math.ceil(settings.speed / settings.refreshInterval),
                            increment = (settings.to - settings.from) / loops;

                        // references & variables that will change with each update
                        var self = this,
                            $self = $(this),
                            loopCount = 0,
                            value = settings.from,
                            data = $self.data('countTo') || {};

                        $self.data('countTo', data);

                        // if an existing interval can be found, clear it first
                        if (data.interval) {
                            clearInterval(data.interval);
                        }
                        data.interval = setInterval(updateTimer, settings.refreshInterval);

                        // initialize the element with the starting value
                        render(value);

                        function updateTimer() {
                            value += increment;
                            loopCount++;

                            render(value);

                            if (typeof (settings.onUpdate) == 'function') {
                                settings.onUpdate.call(self, value);
                            }

                            if (loopCount >= loops) {
                                // remove the interval
                                $self.removeData('countTo');
                                clearInterval(data.interval);
                                value = settings.to;

                                if (typeof (settings.onComplete) == 'function') {
                                    settings.onComplete.call(self, value);
                                }
                            }
                        }

                        function render(value) {
                            var formattedValue = settings.formatter.call(self, value, settings);
                            $self.html(formattedValue);
                        }
                    });
                };

                $.fn.countTo.defaults = {
                    from: 0,               // the number the element should start at
                    to: 0,                 // the number the element should end at
                    speed: 1000,           // how long it should take to count between the target numbers
                    refreshInterval: 100,  // how often the element should be updated
                    decimals: 0,           // the number of decimal places to show
                    formatter: formatter,  // handler for formatting the value before rendering
                    onUpdate: null,        // callback method for every time the element is updated
                    onComplete: null       // callback method for when the element finishes updating
                };

                function formatter(value, settings) {
                    return value.toFixed(settings.decimals);
                }
            }(jQuery));

            jQuery(function ($) {
                // custom formatting example
                $('.count-number').data('countToOptions', {
                    formatter: function (value, options) {
                        return value.toFixed(options.decimals).replace(/\B(?=(?:\d{3})+(?!\d))/g, ',');
                    }
                });

                // start all the timers
                $(document).on('scroll', function () {
                    $('.timer').each(count).isOnScreen();
                });


                function count(options) {
                    var $this = $(this);
                    options = $.extend({}, options || {}, $this.data('countToOptions') || {});
                    $this.countTo(options);
                }
            });


            // check if element visible in viewport
            $.fn.isOnScreen = function () {
                var win = $(window);
                var viewport = {
                    top: win.scrollTop(),
                    left: win.scrollLeft()
                };
                viewport.right = viewport.left + win.width();
                viewport.bottom = viewport.top + win.height();

                var bounds = this.offset();
                bounds.right = bounds.left + this.outerWidth();
                bounds.bottom = bounds.top + this.outerHeight();

                return (!(viewport.right < bounds.left || viewport.left > bounds.right || viewport.bottom < bounds.top || viewport.top > bounds.bottom));

            };
        });
    </script>
</asp:Content>

