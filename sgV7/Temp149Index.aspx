<%@ Page Title="" Language="C#" MasterPageFile="~/Temp149Master.master" AutoEventWireup="true" CodeFile="Temp149Index.aspx.cs" Inherits="Temp149Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate.ascx" TagPrefix="Concert" TagName="Concert_Event_TicketRate" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Concert" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp149/scripts/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp149/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp149/scripts/lightslider.js")%>' type="text/javascript"></script>

    <script type="text/javascript">
        jQuery(function ($) {
            $('.main-news .content').responsiveEqualHeightGrid();
        });
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="col-md-7 col-md-offset-1 col-sm-8 col-xs-8 slider-home noPad  mt-15">
        <Concert:ImageWithTimer runat="server" PublicId="1" />
    </div>
   <%-- <div class="col-md-7 col-md-offset-1 col-sm-8 col-xs-8 slider-home1 noPad visible-xs visible-sm mt-15">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="29" />
            </div>
        </div>
    </div>--%>
    <div class="col-md-3 col-sm-4 col-xs-4 slider-home2 pdl-0 mt-15">
        <div class="slider-wrapper theme-default">
            <div id="slider1" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image2" PublicId="4" />
            </div>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 block-sug">
        <%--<h3 class="title-Sug">برنامه های پیشنهادی گردش امروز</h3>
        <ul id="lightSlider">
            <li>
                <a href="#">
                    <span class="text-img">ساعت 13 تا 14</span>
                    <img src="Themes/Temp149/images/ax1.jpg" class="img-responsive-slider" alt="test" />
                    <span class="text-img">پارک دلفین ها و باغ پرندگان </span>
                </a>
            </li>
            <li>
                <a href="#">
                    <span class="text-img">ساعت 13 تا 14</span>
                    <img src="Themes/Temp149/images/ax1.jpg" class="img-responsive-slider" alt="test" />
                    <span class="text-img">پارک دلفین ها و باغ پرندگان </span>
                </a>
            </li>
            <li>
                <a href="#">
                    <span class="text-img">ساعت 13 تا 14</span>
                    <img src="Themes/Temp149/images/ax1.jpg" class="img-responsive-slider" alt="test" />
                    <span class="text-img">پارک دلفین ها و باغ پرندگان </span>
                </a>
            </li>
            <li>
                <a href="#">
                    <span class="text-img">ساعت 13 تا 14</span>
                    <img src="Themes/Temp149/images/ax1.jpg" class="img-responsive-slider" alt="test" />
                    <span class="text-img">پارک دلفین ها و باغ پرندگان </span>
                </a>
            </li>
            <li>
                <a href="#">
                    <span class="text-img">ساعت 13 تا 14</span>
                    <img src="Themes/Temp149/images/ax1.jpg" class="img-responsive-slider" alt="test" />
                    <span class="text-img">پارک دلفین ها و باغ پرندگان </span>
                </a>
            </li>
        </ul>--%>
         <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load" style="padding: 15px">
        <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 content bg-orange">
        <div class="col-md-12 col-sm-12 col-xs-12 pdtb-15">
            <h2 class="h2-programs">لیست برنامه های پربازدید
            </h2>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad main-list-concert content">
            <Concert:Concert_Event_TicketRate runat="server" ID="Concert_Event_TicketRate" ShowMainPage="true" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad bg-img">
        <div class="col-md-2 col-md-offset-1 col-sm-3 col-xs-12 noPad">
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <%--weather--%>
                <a href="https://www.accuweather.com/en/ir/kish/208797/current-weather/208797" class="aw-widget-legal"></a>
                <div id="awtd1523169959421" class="aw-widget-36hour" data-locationkey="" data-unit="c" data-language="en-us" data-useip="true" data-uid="awtd1523169959421" data-editlocation="true"></div>
                <script type="text/javascript" src="https://oap.accuweather.com/launch.js"></script>
                <%--weather--%>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 block-newsletter">
                <p class="color-orange">از تخفیف های ما زودتر از بقیه باخبر شوید.</p>
                 <Newsletter:Newsletter runat="server" ID="Newsletter" />
            </div>
        </div>
        <div class="col-md-8 col-sm-9 col-xs-12 pdl-0">
            <Info:Info runat="server" ID="Info1" PublicId="8" />
        </div>
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script>
        loader = function () {
            $('.load').show();
            $('.content').hide();
            $(window).load(function () {
                $('.load').hide();
                $('.content').show();
            });
        }
        loader();
    </script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>

    <script>
        $(document).ready(function () {
            $("#lightSlider").lightSlider({
                item: 4,
                rtl: true,
                controls: false,

            });
        });
    </script>
    <script>
        (new WOW).init();
    </script>





</asp:Content>

