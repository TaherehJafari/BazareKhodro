<%@ Page Title="" Language="C#" MasterPageFile="~/Temp221Master.master" AutoEventWireup="true" CodeFile="Temp221Index.aspx.cs" Inherits="Temp221Index" %>
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="Image" TagName="MenuMultipurpose" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
<link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/jquery-1.11.1.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<style>
  div.cartButton {position: unset!important;
        }
	.matn1{display:block}
.Sp{display:none}
</style>
	<style> 

  </style>
</asp:Content>

  <asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder5" runat="Server">
  <Info:Info runat="server" ID="Info7" PublicId="23" /></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
      <div class="container">
            <div class="row ">
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top: -7px;">
                           <div class="col-md-3 col-sm-3 col-xs-3" id="instagram" >
				<Info:Info runat="server" ID="Info6" PublicId="3" />
              </div>
                             <div class="col-md-9 col-sm-8 col-xs-12 slider-home  H-same" style="margin-right: -28px;
width: 77%;height:509px!important">
                <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
            </div>
                           
                        </div>

                    </div>
            <div>
              
                  <div class="col-md-9 col-sm-9 col-xs-9" style="" id="boxUnderslider" >
  <Info:Info runat="server" ID="Info4" PublicId="7" />
                  </div>

            </div>
           <div class="">
          
            <Info:Info runat="server" ID="Info10" PublicId="8" />
        </div>
        <div class="col-md-12  col-sm-12 col-xs-12 product-home" style="display:none">
          
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>
         
		  <div class="col-md-12 col-sm-12 col-xs-12" style="padding: 3px;
    padding-right: 2px;">
              <div class="col-md-6 col-sm-6 col-xs-12  product-home product1" style="margin-top: 39px;">
             <Box:Box runat="server" ID="Box3" PlaceId="2" /></div>
              <div class="col-md-6 col-sm-6 col-xs-12  product-home product2" style="margin-top: 39px;">
             <Box:Box runat="server" ID="Box4" PlaceId="4" /></div>
        </div>
             <div class="col-md-12  col-sm-12 col-xs-12 " style="padding-right: 17px;
    padding-left: 4px;">
     <div class="col-md-2  col-sm-2 col-xs-12 border-brandslider" style="border: solid 1px #d9d7d7;border-radius: 11px;">
              <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="3" />

     </div>
          <div class="col-md-10  col-sm-10 col-xs-12 product-home">
            <Box:Box runat="server" ID="Box2" PlaceId="6" /></div>
        </div>
		 
        <div class="col-md-12  col-sm-12 col-xs-12 product-home pro4">
            <Box:Box runat="server" ID="Box7" PlaceId="5" /></div>
            <div class="col-md-12 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info1" PublicId="34" />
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
        $(".product1 .product").removeClass("col-md-3 col-sm-3 col-xs-6");
        $(".product1 .product").addClass("col-md-6 col-sm-6 col-xs-12");
        $(".product2 .product").removeClass("col-md-3 col-sm-3 col-xs-6");
        $(".product2 .product").addClass("col-md-6 col-sm-6 col-xs-12");
        $("#menucloum li").css("width", "100%");
    </script>
  <script type="text/javascript">
        $(document).ready(function () {
            $("#lightSlider").lightSlider({
                item: 4,
                rtl: true,
                controls: false,

            });
        });
    </script>
</asp:Content>