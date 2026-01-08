<%@ Page Title="" Language="C#" MasterPageFile="~/Temp126Master.master" AutoEventWireup="true" CodeFile="Temp126Index.aspx.cs" Inherits="Temp126Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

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

        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12">
                <%--<h2 class="gray">
                    محصولات منتخب
                </h2>
                <div class="row">
                    <div class="col-md-4 col-sm-4">
                        <a href="#">
                            <img src="Themes/Temp126/images/2.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="col-md-8 col-sm-8">
                        <a href="#">
                            <img src="Themes/Temp126/images/1.jpg" class="block-img" />
                        </a>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-8 col-sm-8">
                        <a href="#">
                            <img src="Themes/Temp126/images/1.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="col-md-4 col-sm-4">
                        <a href="#">
                            <img src="Themes/Temp126/images/2.jpg" class="block-img" />
                        </a>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4 col-sm-4">
                        <a href="#">
                            <img src="Themes/Temp126/images/2.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="col-md-4 col-sm-4">
                        <a href="#">
                            <img src="Themes/Temp126/images/2.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="col-md-4 col-sm-4">
                        <a href="#">
                            <img src="Themes/Temp126/images/2.jpg" class="block-img" />
                        </a>
                    </div>
                </div>--%>
              
                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:panel runat="server" id="pnlTimer"></asp:panel>
        </div>
    </div>

    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>

    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

