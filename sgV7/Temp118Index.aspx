<%@ Page Title="" Language="C#" MasterPageFile="~/Temp118Master.master" AutoEventWireup="true" CodeFile="Temp118Index.aspx.cs" Inherits="Temp118Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/ModuleJs/carousellBrands/jquery.jcarousellite.js")%>' type="text/javascript"></script>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="4" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <Box:Box runat="server" ID="Box" PlaceId="5" ColumCount="6" ColumCss="2"/>
       
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad img-block">
        <div class="col-md-12 col-sm-12 col-xs-12">
            <Image:Image runat="server" ID="Image1" PublicId="3" Top="1" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad block2">
            <Image:Image runat="server" ID="Image2" PublicId="17" Top="3" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad block3">
            <Image:Image runat="server" ID="Image3" PublicId="34" Top="2" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">

        <Box:Box runat="server" ID="Box1" PlaceId="6" ColumCount="6" ColumCss="2" />
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 img-block">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad block3">
            <Image:Image runat="server" ID="Image4" PublicId="35" Top="2" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <Box:Box runat="server" ID="Box2" PlaceId="4" ColumCount="6" ColumCss="2" />
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

