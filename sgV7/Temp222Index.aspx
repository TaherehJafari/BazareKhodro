<%@ Page Title="" Language="C#" MasterPageFile="~/Temp222Master.master" AutoEventWireup="true" CodeFile="Temp222Index.aspx.cs" Inherits="Temp222Index" %>

<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/BoxTemp222.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitle3.ascx" TagPrefix="ImageSmallTitle" TagName="ImageSmallTitle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="Themes/Temp222/js/jquery-3.6.0.min.js"></script>
    <link href="Themes/Temp222/css/c-slideshow.css" rel="stylesheet" />

    <script type="text/javascript">
        $(document).ready(function () { $(".aiu-news-small-img .news-title").ellipsis({ lines: 3, responsive: true }) });

    </script>
    <link href="Themes/Temp222/css/style.css" rel="stylesheet" />
    <style>
        #main img {
            background-color: rebeccapurple;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="portlet-layout">
        <div class="portlet-column portlet-column-only" id="column-1">
            <div class="portlet-dropzone portlet-column-content portlet-column-content-only"
                id="layout-column_column-1">
                <div id="p_p_id_118_INSTANCE_0uwLDewA8G9a_"
                    class="portlet-boundary portlet-boundary_118_ portlet-static portlet-static-end portlet-borderless portlet-nested-portlets ">
                    <span id="p_118_INSTANCE_0uwLDewA8G9a"></span>
                    <div class="portlet-body">
                        <div class="portlet-borderless-container">
                            <div class="portlet-body">
                                <div class="columns-2" id="_118_INSTANCE_0uwLDewA8G9a_main-content"
                                    role="main">
                                    <div class="portlet-layout">
                                        <div class="aui-w70 portlet-column portlet-column-first"
                                            id="_118_INSTANCE_0uwLDewA8G9a_column-1">
                                            <div class="portlet-dropzone portlet-column-content portlet-column-content-first"
                                                id="layout-column__118_INSTANCE_0uwLDewA8G9a__column-1">
                                                <div id="p_p_id_101_INSTANCE_RbQkLfy3BEHS_"
                                                    class="portlet-boundary portlet-boundary_101_ portlet-static portlet-static-end portlet-asset-publisher ">
                                                    <span id="p_101_INSTANCE_RbQkLfy3BEHS"></span>
                                                    <div class="portlet-body ">

                                                        <div class="portlet"
                                                            id="portlet_101_INSTANCE_RbQkLfy3BEHS">
                                                            <header class="portlet-topper">
                                                                <h1 class="portlet-title">
                                                                    <div
                                                                        class="icon-of-portlets-place-r3">
                                                                        <span>
                                                                            <img class="icon"
                                                                                id="dbam"
                                                                                src="Themes/Temp222/images/spacer.png"
                                                                                alt="بنر"
                                                                                title="بنر"
                                                                                style="background-image: url(&#x27;Themes/Temp222/images/_sprite.png&#x27;); background-position: 50% -112px; background-repeat: no-repeat; height: 16px; width: 16px;">
                                                                        </span>
                                                                    </div>
                                                                    <span
                                                                        class="portlet-title-text">بنر
                                                                    </span>
                                                                </h1>
                                                                <menu class="portlet-topper-toolbar"
                                                                    id="portlet-topper-toolbar_101_INSTANCE_RbQkLfy3BEHS"
                                                                    type="toolbar">
                                                                </menu>
                                                            </header>
                                                            <div class="portlet-content">
                                                                <div class="portlet-content-container">
                                                                    <div class="portlet-body">
                                                                        <!-- css -->

                                                                        <ImageSmallTitle:ImageSmallTitle runat="server" ID="ImageSmallTitle" PublicId="1" />

                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="p_p_id_56_INSTANCE_p967OVAIapgW_"
                                                    class="portlet-boundary portlet-boundary_56_ portlet-static portlet-static-end portlet-journal-content ">
                                                    <span id="p_56_INSTANCE_p967OVAIapgW"></span>
                                                    <Box:Box runat="server" ID="Box1" PlaceId="2" />


                                                </div>

                                            </div>
                                        </div>
                                        <div class="aui-w30 portlet-column portlet-column-last"
                                            id="_118_INSTANCE_0uwLDewA8G9a_column-2">
                                            <div class="portlet-dropzone portlet-column-content portlet-column-content-last"
                                                id="layout-column__118_INSTANCE_0uwLDewA8G9a__column-2">
                                                <div id="p_p_id_56_INSTANCE_l6bbQGNKGop5_"
                                                    class="portlet-boundary portlet-boundary_56_ portlet-static portlet-static-end portlet-journal-content ">
                                                    <span id="p_56_INSTANCE_l6bbQGNKGop5"></span>
                                                    <div class="portlet-body">
                                                        <section class="portlet"
                                                            id="portlet_56_INSTANCE_l6bbQGNKGop5"
                                                            xmlns="http://www.w3.org/1999/html">
                                                                            <header class="portlet-topper">
                                                                                <h1 class="portlet-title">
                                                                                    <div
                                                                                        class="icon-of-portlets-place-r3">
                                                                                        <span> <img class="icon"
                                                                                                id="owel"
                                                                                                src="Themes/Temp222/images/spacer.png"
                                                                                                alt="شعار سال"
                                                                                                title="شعار سال"
                                                                                                style="background-image: url(&#x27;Themes/Temp222/images/_sprite.png&#x27;); background-position: 50% -496px; background-repeat: no-repeat; height: 16px; width: 16px;">
                                                                                        </span> </div> <span
                                                                                        class="portlet-title-text">شعار
                                                                                        سال</span>
                                                                                </h1>
                                                                                <menu class="portlet-topper-toolbar"
                                                                                    id="portlet-topper-toolbar_56_INSTANCE_l6bbQGNKGop5"
                                                                                    type="toolbar"> </menu>
                                                                            </header>
                                                                            <div class="portlet-content">
                                                                                <div class=" portlet-content-container"
                                                                                    style>
                                                                                    <div class="portlet-body">
                                                                                        <div class="journal-content-article"
                                                                                            id="article_10155_110283_130095924_1.3">
                                                                                            <p>
                                                                                                 <Image:Image runat="server" ID="Image" PublicId="71" />
                                                                                               
                                                                                            </p>
                                                                                        </div>
                                                                                        <div class="entry-links"> </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        </section>
                                                    </div>
                                                </div>
                                                <div id="p_p_id_56_INSTANCE_px5cvTt2kFKU_"
                                                    class="portlet-boundary portlet-boundary_56_ portlet-static portlet-static-end portlet-journal-content ">
                                                    <span id="p_56_INSTANCE_px5cvTt2kFKU"></span>
                                                    <Box:Box runat="server" ID="Box" PlaceId="1" />


                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="portlet-layout">

        <%--<div class="aui-w50 portlet-column portlet-column-first" id="column-2">
                            <div class="portlet-dropzone portlet-column-content portlet-column-content-first"
                                id="layout-column_column-2">
                                <div id="p_p_id_101_INSTANCE_9QB3i3UrCkCF_"
                                    class="portlet-boundary portlet-boundary_101_ portlet-static portlet-static-end portlet-asset-publisher ">
                                    <span id="p_101_INSTANCE_9QB3i3UrCkCF"></span>
                                    <div class="portlet-body">
                                        <section class="portlet" id="portlet_101_INSTANCE_9QB3i3UrCkCF"
                                            xmlns="http://www.w3.org/1999/html">
                                            <header class="portlet-topper">
                                                <h1 class="portlet-title">
                                                    <div class="icon-of-portlets-place-r3"> <span> <img class="icon"
                                                                id="wpdq" src="images/spacer.png" alt="تبریک و تسلیت"
                                                                title="تبریک و تسلیت"
                                                                style="background-image: url(&#x27;images/_sprite.png&#x27;); background-position: 50% -112px; background-repeat: no-repeat; height: 16px; width: 16px;">
                                                        </span> </div> <span class="portlet-title-text">تبریک و
                                                        تسلیت</span>
                                                </h1>
                                                <menu class="portlet-topper-toolbar"
                                                    id="portlet-topper-toolbar_101_INSTANCE_9QB3i3UrCkCF"
                                                    type="toolbar"> </menu>
                                            </header>
                                            <div class="portlet-content">
                                                <div class=" portlet-content-container" style>
                                                    <div class="portlet-body">
                                                       
                                                        <div id="_101_INSTANCE_9QB3i3UrCkCF_vns" class="news-holder cf">
                                                            <ul class="news-headlines col-md-5 col-sm-12 col-xs-12">
                                                            </ul>
                                                            <div class="news-preview col-md-7 hidden-sm hidden-xs">
                                                                <div class="news-content top-content"> <a
                                                                        class="img-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-حیران"
                                                                        target="_blank"><img src="images/9-248.jpg"
                                                                            alt="تسلیت به خانواده حیران"></a> <a
                                                                        class="txt-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-حیران"
                                                                        target="_blank">تسلیت به خانواده حیران</a>
                                                                    <p> همکار ارجمند سرکار خانم صدیقه حیران معاون آموزشی
                                                                        دبستان بی بی معصومه سهیلی 2، در گذشت (خواهر)
                                                                        گرامیتان را به شما و خانوداه محترمتان تسلیت
                                                                        عرض...</p> <span>دوشنبه، ۱۹ دی ۱۴۰۱</span>
                                                                </div>
                                                                <div class="news-content"> <a class="img-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-گلزاده"
                                                                        target="_blank"><img src="images/9-247.jpg"
                                                                            alt="تسلیت به خانواده گلزاده"></a> <a
                                                                        class="txt-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-گلزاده"
                                                                        target="_blank">تسلیت به خانواده گلزاده</a>
                                                                    <p> در گذشت پیشکسوت فرهنگی مرحوم مهدی گلزاده را به
                                                                        خانوداه محترم گلزاده تسلیت عرض نموده، علو درجات
                                                                        برای آن مرحوم مغفور و صبر جمیل برایشان
                                                                        آرزومندیم. ...</p> <span>یک‌شنبه، ۱۸ دی
                                                                        ۱۴۰۱</span>
                                                                </div>
                                                                <div class="news-content"> <a class="img-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-رشیدی"
                                                                        target="_blank"><img src="images/9-246.jpg"
                                                                            alt="تسلیت به خانواده رشیدی"></a> <a
                                                                        class="txt-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-رشیدی"
                                                                        target="_blank">تسلیت به خانواده رشیدی</a>
                                                                    <p> همکار ارجمند سرکار خانم رشیدی مدیر دبستان 12
                                                                        بهمن ، در گذشت (مادر) گرامیتان را به شما و
                                                                        خانوداه محترمتان تسلیت عرض نموده، علو درجات برای
                                                                        آن...</p> <span>شنبه، ۱۷ دی ۱۴۰۱</span>
                                                                </div>
                                                                <div class="news-content"> <a class="img-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-مسلمی"
                                                                        target="_blank"><img src="images/9-245.jpg"
                                                                            alt="تسلیت به خانواده مسلمی"></a> <a
                                                                        class="txt-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-مسلمی"
                                                                        target="_blank">تسلیت به خانواده مسلمی</a>
                                                                    <p> همکار ارجمند جناب آقای مسلمی کارشناس مسئول
                                                                        پشتیبانی ناحیه یک ، در گذشت (خاله) گرامیتان را
                                                                        به شما و خانوداه محترمتان تسلیت عرض نموده، علو
                                                                        درجات...</p> <span>چهارشنبه، ۱۴ دی ۱۴۰۱</span>
                                                                </div>
                                                                <div class="news-content"> <a class="img-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-توک-1"
                                                                        target="_blank"><img
                                                                            src="images/%D8%AA%D8%B3%D9%84%DB%8C%D8%AA9-59.jpg"
                                                                            alt="تسلیت به خانواده توکلی"></a> <a
                                                                        class="txt-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-توک-1"
                                                                        target="_blank">تسلیت به خانواده توکلی</a>
                                                                    <p> همکار ارجمند جناب آقای توکلی مدیر سابق دبیرستان
                                                                        علی اردکانی، در گذشت (پدر) گرامیتان را به شما و
                                                                        خانوداه محترمتان تسلیت عرض نموده، علو درجات
                                                                        برای...</p> <span>یک‌شنبه، ۱۱ دی ۱۴۰۱</span>
                                                                </div>
                                                                <div class="news-content"> <a class="img-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-عظیمی"
                                                                        target="_blank"><img src="images/9-244.jpg"
                                                                            alt="تسلیت به خانواده عظیمی"></a> <a
                                                                        class="txt-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-عظیمی"
                                                                        target="_blank">تسلیت به خانواده عظیمی</a>
                                                                    <p> همکار ارجمند جناب آقای سید کمال الدین عظیمی، در
                                                                        گذشت (دختر عمو) گرامیتان را به شما و خانوداه
                                                                        محترمتان تسلیت عرض نموده، علو درجات برای آن
                                                                        مرحومه...</p> <span>سه‌شنبه، ۲۹ آذر ۱۴۰۱</span>
                                                                </div>
                                                                <div class="news-content"> <a class="img-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-فلاحی"
                                                                        target="_blank"><img src="images/9-243.jpg"
                                                                            alt="تسلیت به خانواده فلاحی"></a> <a
                                                                        class="txt-lnk"
                                                                        href="https://n1yazdedu.ir/-/تسلیت-به-خانواده-فلاحی"
                                                                        target="_blank">تسلیت به خانواده فلاحی</a>
                                                                    <p> همکار ارجمند سرکار خانم هستی فلاحی دبیر ریاضی
                                                                        ناحیه یک ، در گذشت (مادر) گرامیتان را به شما و
                                                                        خانوداه محترمتان تسلیت عرض نموده، علو درجات برای
                                                                        آن...</p> <span>سه‌شنبه، ۲۹ آذر ۱۴۰۱</span>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </section>
                                    </div>
                                </div>
                            </div>
                        </div>--%>
        <div class="aui-w50 portlet-column portlet-column-first" id="column-2">
            <div class="portlet-dropzone portlet-column-content portlet-column-content-first" id="layout-column_column-2">
                <div id="p_p_id_101_INSTANCE_9QB3i3UrCkCF_"
                    class="portlet-boundary portlet-boundary_101_ portlet-static portlet-static-end portlet-asset-publisher ">
                    <span id="p_101_INSTANCE_9QB3i3UrCkCF"></span>
                    <div id="_101_INSTANCE_9QB3i3UrCkCF_vns">
                        <Box:Box runat="server" ID="Box2" PlaceId="9" />
                    </div>


                </div>
            </div>
        </div>
        <script>$("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-content").each(function () { $(this).parent().siblings(".news-headlines").append("<li><a href='" + $(this).children(".txt-lnk").attr("href") + "' target='_blank'>" + $(this).children(".txt-lnk").text() + "</a></li>") }); $("#_101_INSTANCE_9QB3i3UrCkCF_vns ul.news-headlines li:first-of-type").addClass("selected"); $(function () { var c, h = $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-headlines"), l = $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-headlines li"), e = $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-headlines li:nth-child(1)"), o = $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-preview"), d = 5000, b = null, m = null, k = null, p = 1, g = null; h.append('<li class="highlight nh-anim"></li>'); c = $(".highlight"); l.addClass("nh-anim"); function j(i) { if (o.height() < h.height()) { o.height(h.height()) } else { if ((h.height() < o.height()) && (h.height() > parseInt(o.css("min-height").replace("px", ""), 10))) { o.height(h.height()) } } } function n() { b = setInterval(function () { if (($("#_101_INSTANCE_9QB3i3UrCkCF_vns .selected").index() + 1) === ($("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-headlines .mCSB_container").children().length - 1)) { e.click() } else { $("#_101_INSTANCE_9QB3i3UrCkCF_vns .selected").next(":not(.highlight)").click() } }, d) } $("#_101_INSTANCE_9QB3i3UrCkCF_vns").on("mouseover", function () { clearInterval(b) }); $("#_101_INSTANCE_9QB3i3UrCkCF_vns").on("mouseout", function () { n() }); function f() { l.on("click", function () { $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-headlines").mCustomScrollbar("scrollTo", $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-headlines .selected").next()) }); l.on("click mouseover", function () { l.removeClass("selected"); $(this).addClass("selected"); m = $(this).prevAll(); k = 0; p = $(this).index() + 1; $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-content:nth-child(" + p + ")").siblings().removeClass("top-content").finish(); $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-content:nth-child(" + p + ")").siblings().fadeOut("slow"); $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-content:nth-child(" + p + ")").addClass("top-content"); $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-content:nth-child(" + p + ")").fadeIn("slow"); clearInterval(b); n(); j(p) }) } function a() { $(window).resize(function () { clearInterval(b); $("#_101_INSTANCE_9QB3i3UrCkCF_vns .selected").click() }) } f(); a(); $("#_101_INSTANCE_9QB3i3UrCkCF_vns .selected").click() }); $(window).load(function () { $("#_101_INSTANCE_9QB3i3UrCkCF_vns .news-headlines").mCustomScrollbar({ autoHideScrollbar: false, mouseWheelPixels: 100, theme: "yazdrasa" }) });</script>


        <%-- <div class="aui-w50 portlet-column portlet-column-first" id="column-2">
                <div class="portlet-dropzone portlet-column-content portlet-column-content-first"
                    id="layout-column_column-2">
                    <div id="p_p_id_101_INSTANCE_9QB3i3UrCkCF_"
                        class="portlet-boundary portlet-boundary_101_ portlet-static portlet-static-end portlet-asset-publisher ">
                        <span id="p_101_INSTANCE_9QB3i3UrCkCF"></span>
                       <div id="_101_INSTANCE_9QB3i3UrCkCF_vns">
                            <Box:Box runat="server" ID="Box5" PlaceId="9" />
                            </div>
                        
                    </div>
                </div>
            </div>--%>
        <div class="aui-w50 portlet-column portlet-column-last" id="column-3">
            <div class="portlet-dropzone portlet-column-content portlet-column-content-last"
                id="layout-column_column-3">
                <div id="p_p_id_101_INSTANCE_gT89wuADKGPx_"
                    class="portlet-boundary portlet-boundary_101_ portlet-static portlet-static-end portlet-asset-publisher ">
                    <span id="p_101_INSTANCE_gT89wuADKGPx"></span>
                    <div id="_101_INSTANCE_gT89wuADKGPx_vns">
                        <Box:Box runat="server" ID="Box6" PlaceId="10" />
                    </div>


                </div>
            </div>
        </div>
    </div>
    <div class="portlet-layout">
        <div class="portlet-column portlet-column-only" id="column-4">
            <div class="portlet-dropzone portlet-column-content portlet-column-content-only"
                id="layout-column_column-4">
                <div id="p_p_id_101_INSTANCE_4qFbjHVLF3a2_"
                    class="portlet-boundary portlet-boundary_101_ portlet-static portlet-static-end portlet-asset-publisher ">
                    <span id="p_101_INSTANCE_4qFbjHVLF3a2"></span>

                    <Box:Box runat="server" ID="Box7" PlaceId="4" />


                </div>
            </div>
        </div>
    </div>

    <script src="Themes/Temp222/js/bootstrap.min.js"></script>
</asp:Content>
