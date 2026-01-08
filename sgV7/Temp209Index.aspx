<%@ Page Title="" Language="C#" MasterPageFile="~/Temp209Master.master" AutoEventWireup="true" CodeFile="Temp209Index.aspx.cs" Inherits="Temp209Index" %>
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="Image" TagName="MenuMultipurpose" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<style>
	#logoAsli{
	display:block}
	.Image{background-color: #3c3838;}
	.logo2{display:none}
	.logo1{display:block}
    div.cartButton {position: unset!important;
        }
    #menuFull {
        display:none;
    }
@media(max-width:992px){.image3{padding-left: 0px!important;}
.image5{}
.image6{}}
	.matn1{display:block}
.Sp{display:none}
</style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    

          
		 
            <div class="image3" style="padding-left: 26px;">
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top: -7px;">
                            <div class="col-md-3 col-sm-4 col-xs-4"   >
                              <div id="menucloum">
                                <Image:MenuMultipurpose runat="server" ID="MenuMultipurpose1" PublicId="1" /></div>
								 <div class=" rightSlide" >
            <Box:Box runat="server" ID="Box" PlaceId="2" />
        </div>
			  </div>			
                            </div>
                             <div class="col-md-9 col-sm-12 col-xs-12" style="">
<div class="slider-home H-same" style="position: relative;
right: 0%;

top: 18px;
">
                <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" /></div>
				<div class="imgw" style="margin-top:2%;   margin-right: -16px;
    margin-left: -12px;">
				  <Info:Info runat="server" ID="Info3" PublicId="3" /></div>
				   <div class="product-home"> <Box:Box runat="server" ID="Box3" PlaceId="3" /></div>
            </div>
                           
                        </div>

                    </div>
        
                

         <div class="col-md-12 col-xs-12 col-sm-12">
		   <div class="col-md-3 col-xs-3 col-sm-3">
 </div>
    <div class="col-md-9 col-xs-9 col-sm-9" style="margin-top: 37px;margin-right: -20px;
">
              <div class="">
          
        </div>
  </div>
      
	  <div class="col-md-9 col-xs-9 col-sm-9">
              <div class="col-md-12  col-sm-12 col-xs-12 ">
          
  </div>
                
         <%--  <div class="col-md-9  col-sm-9 col-xs-9 ">
          
          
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
        $(".rightSlide .product-item").removeClass("col-md-3 col-xs-3 col-sm-3");
        $(".rightSlide .product-item").removeClass("col-xs-6");
        $(".rightSlide .product-item").addClass("col-xs-12");
        $(".rightSlide .product-item").addClass("col-md-12 col-xs-12 col-sm-12");
        $(".rightSlide .pr-mod .product").removeClass("col-md-3 col-sm-3 col-xs-6 mb-15");
        $(".rightSlide .pr-mod .product-hide").removeClass("col-md-12 col-sm-12 col-xs-12");
        $(".rightSlide .pr-mod .product-hide").addClass("col-md-8 col-sm-8 col-xs-8");
        $(".rightSlide .block-img-product").removeClass("col-md-12 col-sm-12 col-xs-12");
        $(".rightSlide .block-img-product").addClass("col-md-3 col-sm-3 col-xs-3");
        $(".rightSlide .main-box").removeClass("col-md-12 col-xs-12");
        $(".rightSlide .body-box").removeClass("col-md-12 col-xs-12");
        $("#menucloum li").css("width", "100%");
    </script>

</asp:Content>
