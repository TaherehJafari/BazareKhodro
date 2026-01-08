<%@ Page Title="" Language="C#" MasterPageFile="~/Temp179Master.master" AutoEventWireup="true" CodeFile="Temp179Index.aspx.cs" Inherits="Temp179Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%-- <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>--%>
    
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 bg-img noPad">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 ">
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="background-color: #08426b;">
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
</div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

   
    <%--    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider({ effect: 'fade' });
            }
        });
    </script>--%>
    <script type="text/javascript">
        jQuery(function (n) { n(".main-news .content .info-box").responsiveEqualHeightGrid() });
    </script>
    <script type="text/javascript">
        jQuery(function (n) { n(".main-news .title-news").responsiveEqualHeightGrid() });
    </script>
     <script type="text/javascript">
         jQuery(function (n) { n(".same-h .thumbnail").responsiveEqualHeightGrid() });
    </script>

</asp:Content>

