<%@ Page Title="" Language="C#" MasterPageFile="~/Temp206Master.master" AutoEventWireup="true" CodeFile="Temp206Index.aspx.cs" Inherits="Temp206Index" %>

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
    <link href="Themes/Temp206/css/style.css" rel="stylesheet" />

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

       
      
      
            <Info:Info runat="server" ID="Info4" PublicId="3" />
      

      <div class="row">
            <div class="col-md-12   col-sm-12 col-xs-12" style="">
              <Info:Info runat="server" ID="Info5" PublicId="8" />
        </div>
          
        
          <div class="col-md-12 col-sm-12 col-xs-12 product-home">
             <Info:Info runat="server" ID="Info9" PublicId="13" />
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>
          
     
          <div class="col-md-12 col-sm-12 col-xs-12">
		  <div class="col-md-12 col-sm-12 col-xs-12">
		  <h3 style="text-align:center ;margin-bottom: 26px;margin-top: -4%;">
        اخبار
    </h3>
        <div class="col-md-12 col-sm-12 col-xs-12">

            
<Box:NewsTopImage runat="server" ID="NewsTopImage" />
          
      </div>
         
    </div></div>
          <div class="col-md-12 col-sm-12 col-xs-12 " style="margin-top: -3%;">
  
 <Info:Info runat="server" ID="Info2" PublicId="23" />
        </div>
            <div class="col-md-12 col-sm-12 col-xs-12 ">
           <Info:Info runat="server" ID="Info3" PublicId="24" />

        </div>
         
            <div class="col-md-12 col-sm-12 col-xs-12 ">
 
   <Info:Info runat="server" ID="Info6" PublicId="25" />
        </div>
         
            <div class="col-md-12 col-sm-12 col-xs-12 ">
        <Info:Info runat="server" ID="Info8" PublicId="9" />

        </div>
          <%-- <div class="col-md-12 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info2" PublicId="3" />
        </div>--%>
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



