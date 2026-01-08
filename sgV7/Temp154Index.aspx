<%@ Page Title="" Language="C#" MasterPageFile="~/Temp154Master.master" AutoEventWireup="true" CodeFile="Temp154Index.aspx.cs" Inherits="Temp154Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function (n) { n(".post-home").responsiveEqualHeightGrid() });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="col-md-12 col-sm-12 col-xs-12 noPad background-top">
        <div class="col-md-4 col-sm-6 col-xs-6 text-center">
            <Info:Info runat="server" ID="Info" PublicId="3" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 img-patern">
        <h3>خدمات ویژه</h3>
        <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12">
            <ImageSmallTitl:ImageSmallTitl runat="server" ID="ImageSmallTitl" PublicId="3" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
       <%-- <div class="col-md-6 col-sm-6 col-xs-12 noPad">
            <img src="Themes/Temp154/images/ax2-min.jpg" class="img-responsive" />
        </div>
        <div class="col-md-5 col-sm-6 col-xs-12 main-matn">
            <h2>همه چیزدرباره گربه</h2>
            <p>
                گربه‌ عضو خانواده‌ گربه‌سانان‌ بوده‌ و حیوانی گوشتخوار می‌باشد. از خصوصیات‌ گربه‌سانان‌ یكی پوشش‌ راه‌راه‌ یا لكه‌ای تیره‌ در زمینه‌ای روشن‌تر بوده‌ كه‌ این‌ لكه‌ها و خطوط از هم‌ جدا می‌باشند. خصوصیت‌ دیگر داشتن‌ پوزه‌ كوتاه‌ ودندانهایی است‌ كه‌ برای بریدن‌ و پاره‌كردن‌ تخصصی شده‌اند.

گربه‌ اهلی با سگ‌ متفاوت‌ است‌. سگ‌ اجتماعی تر و با وفا بوده‌ ولی گربه‌ منزوی و خودخواه‌ می‌باشد. بیش‌ از ۱۰۰ نژاد شناخته‌ شده‌ گربه‌ وجود دارد اگر چه‌ بیشتر گربه‌ها دورگه‌ میباشند. گربه‌ها را میتوان‌ در ۲ گروه‌ كلی مو كوتاه‌ و مو بلندتقسیم‌ بندی نمود. گربه‌ بالغ‌ ۳۰ دندان‌ دارد.

فكهای گربه‌ حركت‌ جانبی ندارند تا غذا آسیاب‌ شوند، ضمنا دندانهای آسیا نیز دارای سطح‌آسیاب‌كردن‌ نیستند، در عوض‌ زبان‌ سوهان‌ مانند گربه‌ توانایی جداكردن‌ گوشت‌ از استخوان‌ (ونیز تیمار كردن‌ بدن‌) رادارد.

گربه‌ها بطور طبیعی شبگرد هستند و در طول‌ روز بیشتر اوقات‌ را استراحت‌ می‌كنند. اینكه‌ گفته‌ می‌شود گربه‌ها درتاریكی میبینند صحت‌ ندارد، ولی‌ در نور كم‌ قادر به‌ دیدن‌ میباشند.
            </p>
        </div>--%>
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Box:Box runat="server" ID="Box" PlaceId="3" ColumCount="6" ColumCss="2" />
    </div>

    <div class="col-md-12 col-xs-12 title-box"><span>برند ها</span></div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">       
        <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="7" />
    </div>


    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad">
        <h3 class="text-center"><b>جدیدترین مقالات</b></h3>
        <asp:Repeater ID="RpBlogpost" OnItemCreated="RpBlogpost_ItemCreated" runat="server">
            <ItemTemplate>
                <asp:HyperLink runat="server" ID="Url" CssClass="col-md-4 col-sm-4 col-xs-12 post-homeLink">
                    <div class="post-home col-md-12 col-sm-12 col-xs-12">
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                            <asp:Image ID="Image1" CssClass="img-responsive-post" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%#"~/Upload/BlogPosts/large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                        </div>
                        <div class="post-content-home col-md-12 col-sm-12 col-xs-12 noPad">
                            <div class="post-title-home col-md-12 col-sm-12 col-xs-12 noPad">
                                <h4>
                                    <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                </h4>
                            </div>
                            <div class="post-text-home col-md-12 col-sm-12 col-xs-12 noPad">
                                <p class="descnews">
                                    <div><%#Eval("Summary")%> </div>
                                </p>
                            </div>
                        </div>
                    </div>
                </asp:HyperLink>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad mtb-20">
        <div class="col-md-6 col-sm-6 col-xs-12 according">
            <%--<div class="accordion"><span>تجهیزات پیشرفته</span></div>
            <div class="panel">
                <p style="text-align: justify;">شرکت سپاهان گستر به عنوان یکی از مراجع جمع آوری و به روز رسانی بانک اطلاعات مشاغل ایران ، تحت پرتال www.senf.ir امکان ارسال پیامک گروهی به اصناف کشور به تفکیک صنف، رسته، استان و شهر را فراهم نموده است. قطعا تبلیغات به صورت هدفمند و برای جامعه هدف مشخص تاثیر چشمگیری در جذب مخاطب خواهد داشت.</p>
            </div>

            <div class="accordion"><span>بخش داخلی</span></div>
            <div class="panel">
                <p style="text-align: justify;">ارسال پیامک از طریق بی تی اس ایرانسل یا همان دکل های مخابراتی ایرانسل یک روش کاملا موثر و کاربردی برای کسانی است که می خواهند پیامک تبلیغاتی خود را به افرادی که در حال تردد در یک منطقه خاص هستند برسانند.</p>
            </div>

            <div class="accordion"><span>بخش جراحی</span></div>
            <div class="panel">
                <p style="text-align: justify;">
                    اینترنت به عنوان محیطی همه گیر درسالیان اخیر فضائی شده درجهت ایجادموقعیت های پول ساز و درآمد زا.  یکی از این موقعیت ها و روش ها، پرتال های نمایندگی ارسال پیامک گروهی است.
این ابزار قدرتمند میتواند باعث تحول اساسی در تجارت شود به ویژه برای کسانی که در زمینه تبلیغات و اطلاع رسانی مشغول به فعالیت هستن
                </p>
            </div>
             <div class="accordion"><span>تصوبربرداری تشخیصی</span></div>
            <div class="panel">
                <p style="text-align: justify;">
                    اینترنت به عنوان محیطی همه گیر درسالیان اخیر فضائی شده درجهت ایجادموقعیت های پول ساز و درآمد زا.  یکی از این موقعیت ها و روش ها، پرتال های نمایندگی ارسال پیامک گروهی است.
این ابزار قدرتمند میتواند باعث تحول اساسی در تجارت شود به ویژه برای کسانی که در زمینه تبلیغات و اطلاع رسانی مشغول به فعالیت هستن
                </p>
            </div>--%>
            <Info:Info runat="server" ID="Info2" PublicId="23" />
        </div>
        <div class="col-md-6 col-sm-6 col-xs-12">
           <%-- <img src="Themes/Temp154/images/ax3-min.jpg" class="img-responsive" />--%>
            <Info:Info runat="server" ID="Info3" PublicId="24" />
        </div>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
    <script>
        var acc = document.getElementsByClassName("accordion");
        var i;

        for (i = 0; i < acc.length; i++) {
            acc[i].addEventListener("click", function () {
                this.classList.toggle("active");
                var panel = this.nextElementSibling;
                if (panel.style.maxHeight) {
                    panel.style.maxHeight = null;
                } else {
                    panel.style.maxHeight = panel.scrollHeight + "px";
                }
            });
        }
    </script>
</asp:Content>

