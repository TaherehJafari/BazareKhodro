<%@ Page Title="" Language="C#" MasterPageFile="~/Temp108Master.master" AutoEventWireup="true" CodeFile="Temp108Index.aspx.cs" Inherits="Temp108Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%--<%@ Register Src="~/Module/Box.ascx" TagName="Box" TagPrefix="Box" %>--%>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/imageWithHover.ascx" TagPrefix="Image" TagName="imageWithHover" %>
<%@ Register Src="~/Module/News.ascx" TagPrefix="Image" TagName="News" %>
<%@ Register Src="~/Module/infoRepeat.ascx" TagPrefix="info" TagName="infoRepeat" %>

<%@ Register Src="~/Module/Login.ascx" TagPrefix="Image" TagName="Login" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%# ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section id="page-top" class="col-md-12 noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </section>
    <section class="col-md-12 txt-fade">
        <info:infoRepeat runat="server" ID="infoRepeat" PublicId="5" />
    </section>
    <section id="portfolio" class="portfolio-section-1 col-md-12">
        <div class="col-md-8 content mg-3">
            <ul id="portfolio-list">
                <Image:imageWithHover runat="server" ID="imageWithHover" PublicId="17" />
            </ul>
        </div>
        <div class="col-md-3">
            <div class="row">
                <div class="col-md-12">
                    <div class="col-md-12 title-news">
                        <h3><i class="fas fa-sign-in-alt pull-left" aria-hidden="true"></i>ورود _ عضویت</h3>
                    </div>
                    <div class="col-md-12 content pd-15">
                        <Image:Login runat="server" ID="Login" />
                    </div>
                </div>
                <div class="col-md-12">
                    <%--<div class="col-md-12 title-news">
                        <h3><i class="fas fa-newspaper pull-left" aria-hidden="true"></i>اخبار و اطلاعیه ها</h3>
                    </div>
                    <div class="col-md-12 content">
                        <marquee behavior="scroll" direction="up" width="100%" height="166px" scrollamount="2" scrolldelay="80" onmouseover="this.stop();" onmouseout="this.start();" id="MARQUEE3" class="scrolling">
                            <Image:News runat="server" ID="News1" Top="8" />
                        </marquee>
                    </div>--%>
                    <Box:Box runat="server" ID="Box" PlaceId="3"/>
                </div>
            </div>
        </div>
    </section>
    <section class="col-md-12 two-slide">
        <div class="container noPad">
            <%--<Image:multipleSlider runat="server" ID="multipleSlider" />--%>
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
    </section>
    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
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
        $(window).load(function () {
            $('#slider').nivoSlider();
        });
    </script>
</asp:Content>

