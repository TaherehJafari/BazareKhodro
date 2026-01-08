<%@ Page Title="" Language="C#" MasterPageFile="~/Temp200Master.master" AutoEventWireup="true" CodeFile="Temp200Index.aspx.cs" Inherits="Temp200Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/SearchShop.ascx" TagPrefix="SearchShop" TagName="SearchShop" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <%--<script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>--%>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <link href="Themes/Temp200/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp200/scripts/lightslider.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="1" />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad searchTop search-home">
            <div class="col-md-6 col-md-offset-3 col-sm-12 col-xs-12 noPad categery-img">
                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
            <div class="col-md-6 col-md-offset-3 col-sm-12 col-xs-12 noPad text-center mt-5">
                <SearchShop:SearchShop runat="server" ID="SearchShop" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 lightSlider1">
        <ul id="lightSlider">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <li>
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                            <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive-slider"></asp:Image>
                            <span class="text-img">
                                <%#Eval("Title")%>
                            </span>
                        </asp:HyperLink>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 pd-50">
        <div class=" col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info1" PublicId="8" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <Box:Box runat="server" ID="Box" PlaceId="3" />
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <%--  <script type="text/javascript">
        $(document).ready(function () { $(".categery-img .block-img").responsiveEqualHeightGrid() });
    </script>--%>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#lightSlider").lightSlider({
                item: 6,
                rtl: true,
                controls: false,
                auto: true,
                loop: true,
                pauseOnHover: true,
                pager: false,
                slideMargin: 20,
            });
        });
    </script>
</asp:Content>

