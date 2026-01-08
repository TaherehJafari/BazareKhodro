<%@ Page Title="" Language="C#" MasterPageFile="~/Temp178Master.master" AutoEventWireup="true" CodeFile="Temp178Index.aspx.cs" Inherits="Temp178Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/SearchShop.ascx" TagPrefix="SearchShop" TagName="SearchShop" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <%-- <div class="col-md-12 col-sm-12 col-xs-12 noPad bg-red">
        <div class="col-md-6 col-sm-6 col-xs-12">
             <Info:Info runat="server" ID="Info" PublicId="3" />
        </div>
        <div class="col-md-2 col-md-offset-4 col-sm-6 col-xs-12">
            <SearchShop:SearchShop runat="server" ID="SearchShop" />
        </div>      
    </div>--%>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-2 col-sm-4 col-xs-6 block1">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>               
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad bg-gray">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>
     <div class="col-md-12 col-sm-12 flex col-xs-12 noPad">
         <div class="col-md-4 col-sm-4 col-xs-12 ">
             <Info:Info runat="server" ID="Info2" PublicId="23" />
         </div>
         <div class="col-md-8 col-sm-8 col-xs-12 slider-home noPad">
             <div class="slider-wrapper theme-default">
            <div id="slider1" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image2" PublicId="29" />
            </div>
        </div>
         </div>       
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Info:Info runat="server" ID="Info3" PublicId="24" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script>(new WOW).init();</script>
        <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider({ effect: 'fade' });
            }
        });
    </script>
    <%-- <script type="text/javascript">
        $(document).ready(function () { $(".H-same").responsiveEqualHeightGrid() });
    </script>--%>
</asp:Content>

