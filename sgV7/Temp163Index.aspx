<%@ Page Title="" Language="C#" MasterPageFile="~/Temp163Master.master" AutoEventWireup="true" CodeFile="Temp163Index.aspx.cs" Inherits="Temp163Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="ImageWithTimer" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <ImageWithTimer:ImageWithTimer runat="server" ID="ImageWithTimer1"  publicid="1" />
    </div>
   <%-- <div class="col-md-12 col-sm-12 col-xs-12 slider-home1 noPad visible-xs visible-sm">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="29" />
            </div>
        </div>
    </div>--%>
     <div class="row">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
     <div class="row brand">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="4" />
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
</asp:Content>

