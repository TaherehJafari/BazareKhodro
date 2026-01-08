<%@ Page Title="" Language="C#" MasterPageFile="~/Temp93Master.master" AutoEventWireup="true" CodeFile="Temp93Index.aspx.cs" Inherits="Temp93Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageSmallTitle.ascx" TagPrefix="ImageSmallTitle" TagName="ImageSmallTitle" %>
<%@ Register Src="~/Module/SpecialNews93.ascx" TagPrefix="specialnews93" TagName="SpecialNews93" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 slider-home bg-slider">       
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>       
    </div>
    <div class="col-md-12 advertpicture">
        <div class="container noPad">
            <ImageSmallTitle:ImageSmallTitle runat="server" ID="ImageSmallTitle" PublicId="4" />
        </div>
    </div>
    <div class="col-md-12 noPad bigpict">
        <Image:Image runat="server" PublicId="3" />
    </div>
    <div class="col-md-12 news-slider">
        <div class="container">
            <h3 class="ttl"><span>مقالات علمی</span></h3>
            <specialnews93:SpecialNews93 runat="server" ID="SpecialNews1" Param=",Summary" Top="8" />
        </div>
    </div>
    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $(window).load(function () {
            $('#slider').nivoSlider();
        });
    </script>
</asp:Content>

