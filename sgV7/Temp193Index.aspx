<%@ Page Title="" Language="C#" MasterPageFile="~/Temp193Master.master" AutoEventWireup="true" CodeFile="Temp193Index.aspx.cs" Inherits="Temp193Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/SliderHorizontal.ascx" TagPrefix="SliderHorizontal" TagName="SliderHorizontal" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 info-home">
        <Info:Info runat="server" ID="Info1" PublicId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <SliderHorizontal:SliderHorizontal runat="server" ID="SliderHorizontal" PublicId="1" Top="4" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 pdtb-15 box-adv">
        <Box:Box runat="server" ID="Box" PlaceId="3" />
    </div>
    <div class="col-md-12 fix-home">
        <Box:Box runat="server" ID="Box1" PlaceId="2" />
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

