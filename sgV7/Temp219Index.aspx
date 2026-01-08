<%@ Page Title="" Language="C#" MasterPageFile="~/Temp219Master.master" AutoEventWireup="true" CodeFile="Temp219Index.aspx.cs" Inherits="Temp219Index" %>
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="Image" TagName="MenuMultipurpose" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<style>
    
.product3{
background-color: #b6a496;
}
.Image-timer{margin-top: -2px;
margin-bottom: -2px;}
.product3 .img-product{width:345px;height:459px;}
.product3 .title-box{
padding-right: 32px;
font-size: 27px;
padding-bottom: 32px;
color: white;
font-weight: 600;}

.product3 .title-box span{border-bottom: solid;}</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     
    <div class="col-lg-12 col-sm-12 col-xs-12 slider-home H-same" style="padding: 0px;">
                <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
    </div>
        <div class="col-lg-12 col-sm-12 col-xs-12" style=" display:flex;background-color: #B6A496;padding: 0px;
padding-top: 63px;
padding-bottom: 63px;">
       <Image:Image runat="server" ID="Image1" PublicId="3" />              
            </div>                  
 <div class="col-md-12  col-lg-12 col-sm-12 col-xs-12 noPad product3">
<Box:Box runat="server" ID="Box1" PlaceId="4" />
 </div>
<asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider({ effect: 'fade' });
            }
        });
    </script>
 

</asp:Content>