<%@ Page Title="" Language="C#" MasterPageFile="~/Temp212Master.master" AutoEventWireup="true" CodeFile="Temp212Index.aspx.cs" Inherits="Temp212Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>


<%@ Register Src="~/Module/News_TitleAndImage.ascx" TagPrefix="Box" TagName="News_TitleAndImage" %>
<%@ Register Src="~/Module/News-TopImage.ascx" TagPrefix="Box" TagName="NewsTopImage" %>
<%@ Register Src="~/Module/NewsSlide.ascx" TagPrefix="Box" TagName="NewsSlide" %>
<%@ Register Src="~/Module/News.ascx" TagPrefix="Box" TagName="News" %>
<%@ Register Src="~/Module/BlogPosts_TitleAndImage.ascx" TagPrefix="Box" TagName="BlogPosts_TitleAndImage" %>

<%@ Register Src="~/Module/BlogPostsTitleAndDate.ascx" TagPrefix="Box" TagName="BlogPostsTitleAndDate" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp212/css/style.css" rel="stylesheet" />

    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<style> 

@font-face {
    font-family: iransans;
    src: url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.woff) format('woff'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf) format('truetype')
}
.title-Menu {
    background: unset!important;}
 div.cartButton {position: unset!important;}
.bg-white {
    background: #000;
    border-bottom: solid 1px #000;
}
.navbar-default {
   background-color: unset!important;}
  .carousel-inner {
   
    box-shadow: unset;
}
    .icon-menu {width:15%;
    }

    .icon-menu:hover {
         transform: rotate(360deg);
    }
.link-yellow{text-align:center}
body{font-family: iransans;}
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

       
      <div class="slider-home H-same" >
                <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
				</div>

 <Info:Info runat="server" ID="Info1" PublicId="3" />
        
          <div class="col-md-12 col-sm-12 col-xs-12 " >
      
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>
          
     
          <div class="col-md-12 col-sm-12 col-xs-12 ">

               <Box:Box runat="server" ID="Box1" PlaceId="6" />
		</div>
		<div class="col-md-12 col-sm-12 col-xs-12 ">
             <div class="col-md-12 col-sm-12 col-xs-12 "> 
                         <div class="col-md-12 col-sm-12 col-xs-12 "> 
                               <div class="col-md-12 col-sm-12 col-xs-12 ">
        <Info:Info runat="server" ID="Info3" PublicId="23" />
                 </div>    </div></div>
        </div>
    <div class="col-md-12 col-sm-12 col-xs-12 " >

         <Box:Box runat="server" ID="Box2" PlaceId="4" />
		</div>
		
          <div class="col-md-12 col-sm-12 col-xs-12 " >
  
 <Info:Info runat="server" ID="Info2" PublicId="8" />
        </div>
		
		<div class="col-md-12 col-sm-12 col-xs-12 ">
		<div class="col-md-12 col-sm-12 col-xs-12 ">
		<div class="col-md-12 col-sm-12 col-xs-12 ">
		  <Info:Info runat="server" ID="Info9" PublicId="24" />
		  </div>
		  </div>
		  </div>
            <div class="" style="text-align:center;margin-top:5%;font-size: 21px;">مقالات پربازدید</div>
			<br>
        <div class="col-md-12 col-sm-12 col-xs-12 "  style="margin-top: 4%;"> 
                 <div class="col-md-12 col-sm-12 col-xs-12 ">   
                    
                          
								  
 <Box:Box runat="server" ID="Box6" PlaceId="5" />
 <div><div class="matn4" style="text-align:center;font-size: 21px;margin-top: 50px;margin-bottom: 50px;">
    <a>برای دیدن مقالات قدیمی تر کلیک کنید</a>
</div></div></div>
         </div>
      
            <div class="col-md-12 col-sm-12 col-xs-12 ">
        <Info:Info runat="server" ID="Info8" PublicId="9" />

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
        $(".service-box img").removeClass(" img-respnsive-blog");
        $(".service-box img").addClass("img-circle");

    </script>

</asp:Content>



