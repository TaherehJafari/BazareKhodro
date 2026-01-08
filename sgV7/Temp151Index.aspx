<%@ Page Title="" Language="C#" MasterPageFile="~/Temp151Master.master" AutoEventWireup="true" CodeFile="Temp151Index.aspx.cs" Inherits="Temp151Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate_TopImage.ascx" TagPrefix="Concert" TagName="Concert_Event_TicketRate_TopImage" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Cinema_Event_TopImage.ascx" TagPrefix="Cinema" TagName="Cinema_Event_TopImage" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Cinema" TagName="Box" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <%--<link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />--%>
    <%--<link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />--%>
    <%--<script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>--%>
   <link href="/Themes/Temp151/css/jssorSlider.css" rel="stylesheet" />
    
    <script src='<%= ResolveUrl("/Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
   <script src='<%= ResolveUrl("/Themes/Temp151/scripts/jssorSliderNew.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("/Themes/Public/scripts-main/date.js")%>' type="text/javascript"></script>
    
    <script type="text/javascript">
        jQuery(function (n) { n(".film-main").responsiveEqualHeightGrid() });
    </script>
    <style>
        .title-box {
            background-image: none !important;
            margin-bottom:0px !important;
            margin-top:0px !important;
        }
        #jssor_1 > div:nth-child(1) > div:nth-child(1) > div:nth-child(2) {
            position: inherit !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div id="jssor_1" style="position: relative; margin: 0 auto; top: 0px; left: 0px;  height: 320px; overflow: hidden; visibility: hidden;">
            <div data-u="slides0" style="cursor: default; position: inherit; top: 0px; left: 0px; height: 320px; overflow: hidden;">
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div data-p="112.50" style="display: none;" class="baner-jsor">
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <asp:Image ID="Image1" data-u="image" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                                <%--<span class="text-baner"><%#Eval("Title")%></span>--%>
                            </asp:HyperLink>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <span data-u="arrowleft" class="jssora13l" style="top: 0px; left: 30px; width: 40px; height: 50px;" data-autocenter="2"></span>
            <span data-u="arrowright" class="jssora13r" style="top: 0px; right: 30px; width: 40px; height: 50px;" data-autocenter="2"></span>
        </div>
    </div>
     <%--<div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="36" />
            </div>
        </div>
    </div>--%>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load" style="padding: 15px">
        <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
    </div>
     <div class="col-md-12 col-sm-12 col-xs-12 content bg-black">
        <div class="col-md-12 col-sm-12 col-xs-12 main-list-concert">
           <div class="col-md-12 line"><%--new151--%>
                <span class="list-program">لیست فیلم ها</span>
               
            </div>
            <Cinema:Box runat="server" ID="Box2" PlaceId="5" />
          
        </div>
    </div>
   <%-- <div class="col-md-12 col-sm-12 col-xs-12 content bg-black">
        <div class="col-md-12 col-sm-12 col-xs-12 main-list-concert">
           <%-- <div class="col-md-12 line">
                <span class="list-program">لیست همایش ها</span>               
            </div>--%>
            <%--<Cinema:Box runat="server" ID="Box" PlaceId="3" />
          
        </div>
    </div>--%>
     <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
    </div>
    <%-- <div class="col-md-12 col-sm-12 col-xs-12 content bg-black">
        <div class="col-md-12 col-sm-12 col-xs-12 main-list-concert">--%>
             <%--<div class="col-md-12 line">
                <span class="list-program">لیست استخر ها</span>
            </div>--%>
          <%--  <Cinema:Box runat="server" ID="Box4" PlaceId="6" />
        </div>
    </div>--%>
   
    <div class="col-md-12 col-sm-12 col-xs-12 content bg-black">
        <div class="col-md-12 col-sm-12 col-xs-12 main-list-concert">
            <div class="col-md-12 line">
                <span class="list-program">لیست کنسرت ها</span>
            </div>
            <Cinema:Box runat="server" ID="Box1" PlaceId="4" />
        </div>
    </div>
    <%--<div class="col-md-12 col-sm-12 col-xs-12 content bg-black">
        <div class="col-md-12 col-sm-12 col-xs-12 main-list-concert">
                <Cinema:Box runat="server" ID="Box3" PlaceId="8" />
        </div>
    </div>--%>
    <div class="col-md-12 col-sm-12 col-xs-12  main-list-film hidden-xs">
        <Info:Info runat="server" ID="Info" PublicId="3" />
        <%-- <div class="col-md-6 col-sm-6 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12 film-main" style="background-image: url(/Themes/Temp151/images/axback.jpg);">
                <div class="col-md-9 col-sm-8 col-xs-12 noPad">
                    <h4 class="gold-color">تگزاس</h4>
                    <p>
                        تست تست تست تست تست تست تست تست تست تست تست تست تست تست تست 
                    </p>
                </div>
                <div class="col-md-3 col-md-offset-0 col-sm-4 col-sm-offset-0 col-xs-6 col-xs-offset-3">
                    <img src="Themes/Temp151/images/ax22.jpg" class="teaser-img" />
                    <a href="#" class="veiw-teaser">تماشای تیزر</a>
                    <a href="#" class="veiw-ticket">خرید بلیت</a>
                </div>
            </div>
        </div>
        <div class="col-md-6 col-sm-6 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12 film-main" style="background-image: url(/Themes/Temp151/images/axback.jpg);">
                <div class="col-md-9 col-sm-8 col-xs-12 noPad">
                    <h4 class="gold-color">تگزاس</h4>
                    <p>
                        تست تست تست تست تست تست تست تست تست تست تست تست تست تست تست 
                    </p>
                </div>
                <div class="col-md-3 col-md-offset-0 col-sm-4 col-sm-offset-0 col-xs-6 col-xs-offset-3">
                    <img src="Themes/Temp151/images/ax22.jpg" class="teaser-img" />
                    <a href="#" class="veiw-teaser">تماشای تیزر</a>
                    <a href="#" class="veiw-ticket">خرید بلیت</a>
                </div>
            </div>
        </div>
        <div class="col-md-6 col-sm-6 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12 film-main" style="background-image: url(/Themes/Temp151/images/axback.jpg);">
                <div class="col-md-9 col-sm-8 col-xs-12 noPad">
                    <h4 class="gold-color">تگزاس</h4>
                    <p>
                        تست تست تست تست تست تست تست تست تست تست تست تست تست تست تست 
                    </p>
                </div>
                <div class="col-md-3 col-md-offset-0 col-sm-4 col-sm-offset-0 col-xs-6 col-xs-offset-3">
                    <img src="Themes/Temp151/images/ax22.jpg" class="teaser-img" />
                    <a href="#" class="veiw-teaser">تماشای تیزر</a>
                    <a href="#" class="veiw-ticket">خرید بلیت</a>
                </div>
            </div>
        </div>
        <div class="col-md-6 col-sm-6 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12 film-main" style="background-image: url(/Themes/Temp151/images/axback.jpg);">
                <div class="col-md-9 col-sm-8 col-xs-12 noPad">
                    <h4 class="gold-color">تگزاس</h4>
                    <p>
                        تست تست تست تست تست تست تست تست تست تست تست تست تست تست تست 
                    </p>
                </div>
                <div class="col-md-3 col-md-offset-0 col-sm-4 col-sm-offset-0 col-xs-6 col-xs-offset-3">
                    <img src="Themes/Temp151/images/ax22.jpg" class="teaser-img" />
                    <a href="#" class="veiw-teaser">تماشای تیزر</a>
                    <a href="#" class="veiw-ticket">خرید بلیت</a>
                </div>
            </div>
        </div>--%>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">jssor_1_slider_init();</script>
    <script>
        loader = function () { $(".load").show(), $(".content").hide(), $(window).load(function () { $(".load").hide(), $(".content").show() }) }, loader();
    </script>
   <script>
        //$(window).load(function () { $(".sld img").length > 0 && $(".sld").nivoSlider({ pauseTime: 10e3 }) });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>





</asp:Content>

