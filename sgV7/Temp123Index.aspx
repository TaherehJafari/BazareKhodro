<%@ Page Title="" Language="C#" MasterPageFile="~/Temp123Master.master" AutoEventWireup="true" CodeFile="Temp123Index.aspx.cs" Inherits="Temp123Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageSmallTitle.ascx" TagPrefix="ImageSmallTitle" TagName="ImageSmallTitle" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Login.ascx" TagPrefix="Login" TagName="Login" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/ModuleCss/multipleSlider.css" rel="stylesheet" />
    <script src='<%# ResolveUrl("Themes/ModuleJs/multipleSlider.js")%>' type="text/javascript"></script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad main-body">
        <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
        <div class="col-md-8 col-md-offset-2">
            <ImageSmallTitle:ImageSmallTitle runat="server" ID="ImageSmallTitle" PublicId="17" Top="3" />
        </div>
        <div class="col-md-12 two-slide">
            <div class="container noPad">
                <div class="slides" id="slides">
                    <Image:Image runat="server" ID="Image1" PublicId="29" />
                    <a href="#" class="slidesjs-previous slidesjs-navigation"><i class="glyphicon glyphicon-chevron-right"></i></a>
                    <a href="#" class="slidesjs-next slidesjs-navigation"><i class="glyphicon glyphicon-chevron-left"></i></a>
                </div>
                <div class="slides2" id="slides2">
                    <Image:Image runat="server" ID="Image2" PublicId="30" />
                    <a href="#" class="slidesjs-previous slidesjs-navigation"><i class="glyphicon glyphicon-chevron-right"></i></a>
                    <a href="#" class="slidesjs-next slidesjs-navigation"><i class="glyphicon glyphicon-chevron-left"></i></a>
                </div>
            </div>
        </div>
        <div class="col-md-8 col-md-offset-2">
            <h2 class="text-center"><strong><%--دوره های آموزش شغلی--%>
                <Info:Info runat="server" ID="Info" PublicId="3" />
             </strong>
            </h2>
            <ImageSmallTitle:ImageSmallTitle runat="server" ID="ImageSmallTitle1" PublicId="34" Top="3" />
        </div>
        <div class="col-md-10 col-md-offset-1 noPad">
            <div class="col-md-4 log">
                <div class="col-md-12 col-xs-12 title-news">
                    <h3>ورود | عضویت</h3>
                </div>
                <div class="col-md-12 content pd-15">
                    <Login:Login runat="server" ID="Login" />
                </div>
            </div>
            <div class="col-md-8 col-sm-12 col-xs-12 noPad">
                <Box:Box runat="server" ID="Box1" PlaceId="3" />
            </div>
        </div>

         <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    </div>
    <script>
        $(function () {
            $('#slides').slidesjs({
                width: 940,
                height: 528,
                navigation: false,
                interval: 4e3,
                play: {
                    auto: true
                }

            });

            /*
              To have multiple slideshows on the same page
              they just need to have separate IDs
            */
            $('#slides2').slidesjs({
                width: 940,
                height: 528,
                navigation: false,
                //start: 3,
                interval: 5e3,
                play: {
                    auto: true
                }
            });

        });
    </script>
    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

