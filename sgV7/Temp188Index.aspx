<%@ Page Title="" Language="C#" MasterPageFile="~/Temp188Master.master" AutoEventWireup="true" CodeFile="Temp188Index.aspx.cs" Inherits="Temp188Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <%--   <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>--%>
    <script src='<%= ResolveUrl("Themes/Temp188/scripts/grids.js")%>' type="text/javascript"></script>
    <%-- <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />--%>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row mt-70">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad top-info-home">
        <%--<img src="Themes/Temp188/images/eyeem.jpg" class="img-responsive img-home" />--%>
         <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdtb-20">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
</div>
    <%--  <script type="text/javascript">
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>--%>

    <script type="text/javascript">
        (new WOW).init();
    </script>





</asp:Content>

