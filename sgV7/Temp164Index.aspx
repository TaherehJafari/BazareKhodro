<%@ Page Title="" Language="C#" MasterPageFile="~/Temp164Master.master" AutoEventWireup="true" CodeFile="Temp164Index.aspx.cs" Inherits="Temp164Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
     <div class="col-md-12 col-sm-12 col-xs-12 callout noPad">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>
     <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Info:Info runat="server" ID="Info2" PublicId="23" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout1 noPad">
        <h3>عضویت در خبرنامه</h3>
        <Newsletter:Newsletter runat="server" ID="Newsletter" />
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
                $('.sld').nivoSlider();
            }
        });
    </script>
</asp:Content>

