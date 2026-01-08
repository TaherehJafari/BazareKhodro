<%@ Page Title="" Language="C#" MasterPageFile="~/Temp210Master.master" AutoEventWireup="true" CodeFile="Temp210Index.aspx.cs" Inherits="Temp210Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>


<%@ Register Src="~/Module/News_TitleAndImage.ascx" TagPrefix="Box" TagName="News_TitleAndImage" %>
<%@ Register Src="~/Module/News-TopImage.ascx" TagPrefix="Box" TagName="NewsTopImage" %>
<%@ Register Src="~/Module/NewsSlide.ascx" TagPrefix="Box" TagName="NewsSlide" %>
<%@ Register Src="~/Module/News.ascx" TagPrefix="Box" TagName="News" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp210/css/style.css" rel="stylesheet" />

    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<style>  div.cartButton {position: unset!important;}

    .icon-menu {width:15%;
    }

    .icon-menu:hover {
         transform: rotate(360deg);
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

       
      
 
      

      <div class="row">
            <div class="col-md-12   col-sm-12 col-xs-12" style="text-align:center;margin-top:10%">
              <Info:Info runat="server" ID="Info5" PublicId="3" />
        </div>
          
        
         <div class="col-md-12 col-sm-12 col-xs-12 noPad mahsoul" style="margin-top: 7%;margin-bottom: 3%;">
      
        <Info:Info runat="server" ID="Info1" PublicId="8" />
		<div class="container" >
            <Box:Box runat="server" ID="Box2" PlaceId="3" /></div>
    </div>
          
     
          
      
           
         
          
      
          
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
    <script type="text/javascript">
        $(document).ready(function () { $(".H-same").responsiveEqualHeightGrid() });
        $(".topPost").removeClass("col-md-12 col-sm-12");
        $(".topPost").addClass("col-md-3 col-sm-3");

        $(".topPost").parent().removeClass("row");

    </script>

</asp:Content>
