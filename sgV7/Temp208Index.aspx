<%@ Page Title="" Language="C#" MasterPageFile="~/Temp208Master.master" AutoEventWireup="true" CodeFile="Temp208Index.aspx.cs" Inherits="Temp208Index" %>

 
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>


<%@ Register Src="~/Module/ContactUsf.ascx" TagPrefix="BlogPostSlider" TagName="ContactUsf" %>
<%@ Register Src="~/Module/SliderwithText.ascx" TagPrefix="BlogPostSlider" TagName="SliderwithText" %>

 <%@ Register Src="~/Module/BannerFulWith.ascx" TagName="BannerFulWith" TagPrefix="BannerFulWith" %>







<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
  <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
   
    <script type="text/javascript">
        jQuery(function (n) { n(".post-home").responsiveEqualHeightGrid() });
    </script>
    <style>
        .avia-slideshow-button {
        
        background-color: #755630;
color: white;border-radius: 21px;
margin: 14px;

padding-right: 35px;
padding-left: 29px;
padding-top: 9px;
padding-bottom: 9px;position: relative;
top: 20px;}
.slider{position:relative;top:-106px}
        
        #myCarousel{}
		.dropdown span:hover{border-bottom: solid 3px #8c6b42;}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

 
              
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad" style="height:452px!important"
>
        <div class="slider-wrapper theme-default">
        <div class="slider">
           <div class="large-device" oncontextmenu="return false;" >
        <BannerFulWith:BannerFulWith runat="server" PublicId="1" />
    </div>
    <div class="small-device" >
        <BannerFulWith:BannerFulWith runat="server" ID="BannerFulWith" PublicId="3"/>
    </div> 
        </div>
  </div>
  </div>
                 
       <div class="slideshow_align_caption" style="position: relative;
width: 50%;
top: -247px;
right: 35%;color:white"><h2 style="font-size:71px; " class="avia-caption-title  av-medium-font-size-overwrite av-medium-font-size-70 av-small-font-size-overwrite av-small-font-size-70 av-mini-font-size-overwrite av-mini-font-size-70" itemprop="name">کلینیک زیبایی روژا</h2><div class="avia-caption-content  av-medium-font-size-overwrite av-medium-font-size-24 av-small-font-size-overwrite av-small-font-size-24 av-mini-font-size-overwrite av-mini-font-size-24 av_inherit_color" itemprop="description" style="font-size:24px; "><p>شما شایسته زیبایی هستید …</p>
</div><a href="http://rojaclinic.ir/#contact" class="avia-slideshow-button avia-button avia-color-theme-color avia-multi-slideshow-button" style="    padding-top: 10px;
    padding-bottom: 12px;" data-duration="800" data-easing="easeInOutQuad">تماس باما </a><a href="http://rojaclinic.ir/#zibaei" class="avia-slideshow-button avia-button avia-color-light avia-multi-slideshow-button avia-slideshow-button-2" data-duration="800" data-easing="easeInOutQuad" style="background-color: unset !important;
color: white;
border: solid 2px white;">خدمات ما</a></div>
            </div>
   

      
     
    <div class="col-md-12 col-sm-12 col-xs-12 noPad " id="zibaei" >
      
        <Info:Info runat="server" ID="Info1" PublicId="3" />

    </div>
   <div class="col-md-12 col-sm-12 col-xs-12 noPad" id="laghari" >
      
        <Info:Info runat="server" ID="Info4" PublicId="8" />
         
    </div>
     
     <div class="col-md-12 col-sm-12 col-xs-12 noPad" id="layzer"   style="">
      
        <Info:Info runat="server" ID="Info2" PublicId="23" />
         </div>
		       <div class="col-md-12 col-sm-12 col-xs-12 noPad" id="botax"  >
      
        <Info:Info runat="server" ID="Info3" PublicId="24" />
         
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12"  id="contact">
             <Info:Info runat="server" ID="Info5" PublicId="9" />

        </div>
    </div>

             <div class="col-md-12 col-sm-12 col-xs-12"  >
      <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
	  

    <script>(new WOW).init();</script>
  
 
    <%--    </div>--%>
</asp:Content>