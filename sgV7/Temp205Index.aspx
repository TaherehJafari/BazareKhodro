<%@ Page Title="" Language="C#" MasterPageFile="~/Temp205Master.master" AutoEventWireup="true" CodeFile="Temp205Index.aspx.cs" Inherits="Temp205Index" %>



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
.H-same {
  
    margin-top: 17px;
}
.proje .pr-mod{background-color: white;
}
.slidew .spn-title{font-size: 12px;}
.slidew .product_details{color: blue !important;
font-size: 12px !important;}
.proje .product_details{color: blue !important;
font-size: 12px !important;}
.proje .product-link{ margin-top: -7%;height: 87px !important;}
.slidew .product-link{height:322px!important;box-shadow: 0 8px 60px 0 rgb(103 151 255 / 11%), 0 12px 90px 0 rgb(103 151 255 / 11%) !important;padding: 15px;} 
.slidew .product-link:hover{box-shadow:0 10px 70px 0 rgb(103 151 255 / 22%), 0 15px 105px 0 rgb(103 151 255 / 22%) !important;}
.h:hover{box-shadow:0 10px 70px 0 rgb(103 151 255 / 22%), 0 15px 105px 0 rgb(103 151 255 / 22%) !important;}
.se:hover{box-shadow:0 10px 70px 0 rgb(103 151 255 / 22%), 0 15px 105px 0 rgb(103 151 255 / 22%) !important;}

div.cartButton {position: unset!important;
        }
		.textw .imgFilm img {
    position: relative;
    top: 13px!important;
    right: 47%!important;}
		.textw .link-film{background: unset !important;height: 134px !important;}
		 .film-h{background: radial-gradient(#d8c8c8, #9296be);margin-right: 2.1%;
    /* background-size: 100%; */
    /* height: 200px; */
    padding-top: 13px;
    border-radius: 5px;
    padding-bottom: 13px;}
.video-play-button {
  position: absolute;
  z-index: 10;
  top: 50%;
  left: 50%;
  transform: translateX(-50%) translateY(-50%);
  box-sizing: content-box;
  display: block;
  width: 32px;
  height: 44px;
  /* background: #fa183d; */
  border-radius: 50%;
  padding: 18px 20px 18px 28px;
}

.video-play-button:before {
  content: "";
  position: absolute;
  z-index: 0;
  left: 50%;
  top: 50%;
  transform: translateX(-50%) translateY(-50%);
  display: block;
  width: 80px;
  height: 80px;
      background: radial-gradient(#49218a, #9198e5);
  border-radius: 50%;
  animation: pulse-border 1500ms ease-out infinite;
}

.video-play-button:after {
  content: "";
  position: absolute;
  z-index: 1;
  left: 50%;
  top: 50%;
  transform: translateX(-50%) translateY(-50%);
  display: block;
  width: 80px;
  height: 80px;
      background: radial-gradient(#49218a, #9198e5);
  border-radius: 50%;
  transition: all 200ms;
}

.video-play-button:hover:after {
  background-color: darken(#fa183d, 10%);
}
.d img{width: 971px;}
.video-play-button img {
  position: relative;
  z-index: 3;
  max-width: 100%;
  width: auto;
  height: auto;
}

.video-play-button span {
  display: block;
  position: relative;
  z-index: 3;
  width: 0;
  height: 0;
  border-left: 32px solid #fff;
	border-top: 22px solid transparent;
	border-bottom: 22px solid transparent;
}

@keyframes pulse-border {
  0% {
    transform: translateX(-50%) translateY(-50%) translateZ(0) scale(1);
    opacity: 1;
  }
  100% {
    transform: translateX(-50%) translateY(-50%) translateZ(0) scale(1.5);
    opacity: 0;
  }
}



.video-overlay {
  position: fixed;
  z-index: -1;
  top: 0;
  bottom: 0;
  left: 0;
  right: 0;
  background: rgba(0,0,0,0.80);
  opacity: 0;
  transition: all ease 500ms;
}

.video-overlay.open {
  position: fixed;
  z-index: 1000;
  opacity: 1;
}

.video-overlay-close {
  position: absolute;
  z-index: 1000;
  top: 15px;
  right: 20px;
  font-size: 36px;
  line-height: 1;
  font-weight: 400;
  color: #fff;
  text-decoration: none;
  cursor: pointer;
  transition: all 200ms;
}

.video-overlay-close:hover {
  color: #fa183d;
}

.video-overlay iframe {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translateX(-50%) translateY(-50%);
  /* width: 90%; */
  /* height: auto; */
  box-shadow: 0 8px 60px 0 rgb(103 151 255 / 11%), 0 12px 90px 0 rgb(103 151 255 / 11%) !important;
}
.product-link.col-md-12.col-sm-12.col-xs-12.noPad{border: none !important;}
.slidew .product_titlepr{text-align:right!important;padding-right: 10px;} 
.slidew .product_details{text-align:right!important;padding-right: 10px;} 
.khabar .owl-carousel{box-shadow: 0 8px 60px 0 rgb(103 151 255 / 11%), 0 12px 90px 0 rgb(103 151 255 / 11%) !important;border-radius: 5px;
background-color: white;border: unset!important;}
.khabar .owl-carousel:hover{box-shadow:0 10px 70px 0 rgb(103 151 255 / 22%), 0 15px 105px 0 rgb(103 151 255 / 22%) !important;}
.khabar .post-description {font-size: 13px!important;
font-weight: 400;
text-align: right;
line-height: 2.5!important;}
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
      <div class="container " >

            <div class=" ">            
<div class="col-md-12 col-sm-12 col-xs-12 slider-home  H-same  p-15 mb-30" style="height: 500px !important;
width: 1310px;
margin-right: -91px;
padding-left: unset;
padding-right: unset;" >
                <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
            </div>
                           
                       
           <div id="main-content">
                  <div class="col-md-3 col-sm-3 col-xs-3 sidebar" id="menucloum"  style="margin-right: -104px;    width: 335px;border-radius: 5px !important;margin-top: 0px;">
                     <Image:MenuMultipurpose runat="server" ID="MenuMultipurpose1" PublicId="1" /> <div style="" >  <Info:Info runat="server" ID="Info3" PublicId="6" /></div></div>
                       
                 <div class="col-md-9 col-sm-9 col-xs-9 rightProduct" style="float:left;padding: 0px;" >

            <Info:Info runat="server" ID="Info4" PublicId="7" />
        </div>
     

        
         
                 
   
			
                   
                
           
            
        
         

         </div>
            <div class="col-md-12 col-sm-12 col-xs-12 " style="

" ><div>
            <Info:Info runat="server" ID="Info1" PublicId="8" /></div>
			<div class="col-md-9 col-sm-9 col-xs-9 khabar" style="width:71%;margin-right: 23px;" >
			  <Box:Box runat="server" ID="Box" PlaceId="3" /></div>
        </div>
		    <div class="col-md-12 col-sm-12 col-xs-12 " style="

" >
		 <div class="col-md-3 col-sm-3 col-xs-3 proje" id="proje" style="margin-right: -148px;
position: relative;
top: -331px;width: 347px;height: 479px !important;
margin-bottom: 27px;" >
<div class="col-md-12 col-xs-12 col-sm-6 " style="position: relative;
font-size: 18px;
font-weight: 500;
line-height: 40px;
color: #666;
margin: 0 0 10px;
    margin-top: 0px;
    margin-right: 0px;
padding: 0 8px 0 0;
padding-right: 42px;
margin-top: -2%;
width: 257px;
background-color: white;
margin-right: 30px;
margin-top: 52px;
position: relative;
top: 44px;
box-shadow: 0 8px 60px 0 rgb(103 151 255 / 11%), 0 12px 90px 0 rgb(103 151 255 / 11%) !important;">
                <!-- Controls -->
              
            </div>
		 
     <Box:Box runat="server" ID="Box1" PlaceId="2" />
            </div>
				<div class="col-md-9 col-sm-9 col-xs-9 slidew" style="width: 1071px;
    margin-right: -172px;
    margin-bottom: 30px;
    position: relative;
    right: 13%;
    top: 23px;" ><div class="col-md-12 col-xs-12 col-sm-6 " style="    position: relative;
    font-size: 18px;
    font-weight: 500;
    line-height: 40px;
    color: #666;
    margin: 0 0 10px;
    padding: 0 8px 0 0;
    padding-right: 43px;
    margin-top: -17px;position: relative;
    top: 7px;">
                <!-- Controls -->
                <div>
                       <span><img src="/Upload/Info/Untitled-2122222222222(1).png" alt="">محصولات پیشنهادی</span>
                </div>
            </div>
				<Box:Box runat="server" ID="Box2" PlaceId="1" /></div>
				</div>
				
				    <div class="col-md-12 col-sm-12 col-xs-12 " style="margin-top: -215px;

" >
		 <div class="col-md-3 col-sm-3 col-xs-3 " style="margin-right: -118px;margin-top: -85px;" >
		   <Info:Info runat="server" ID="Info7" PublicId="25" />
     
            </div>
				<div class="col-md-9 col-sm-9 col-xs-9 d" style="margin-right: 11px;margin-bottom: 30px;margin-top: 118px;" >
				<Box:Box runat="server" ID="Box3" PlaceId="6" /></div>
				</div>
				 <div class="col-md-12 col-sm-12 col-xs-12 " style="margin-top: 0px;">
				 <div class="col-md-3 col-sm-3 col-xs-3 se"
				 style="     margin-right: -103px;
    width: 305px;
    background-color: white;
    padding: 10px;
    box-shadow: 0 8px 60px 0 rgb(103 151 255 / 11%), 0 12px 90px 0 rgb(103 151 255 / 11%);
    border-radius: 5px;
    position: relative;
    top: -229px;
    padding-bottom: 188px;
    padding-top: 143px;
    margin-bottom: 17px;" >
		   <Box:Box runat="server" ID="Box4" PlaceId="5" />
     
            </div>
				<div class="col-md-9 col-sm-9 col-xs-9 textw" style="width:870px;margin-bottom: 30px;margin-right: -32px;" >
				<Box:Box runat="server" ID="Box5" PlaceId="4" /></div>
				  <div class="col-md-12 col-sm-12 col-xs-12 top-footer" style="position: relative;top: -17%;border-top:none!important;padding: none!important;margin-bottom:22%;">
                    <Info:Info runat="server" ID="Info8" PublicId="9" />
                </div>
				</div>
				
          <div class="col-md-12 col-sm-12 col-xs-12" style="margin-right: -119px;
    width: 120.5%;margin-top: -19%;"  >
            <Info:Info runat="server" ID="Info5" PublicId="23" />
        </div>
    </div>  </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
	<div class=" " style="">
              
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

        $(".product").removeClass("col-md-2 col-sm-2 col-xs-6 mb-15");
        $("#menucloum li").css("width", "100%");
        $(".proje .block-img-product").removeClass("col-md-12 col-sm-12 col-xs-12");
        $(".proje .block-img-product").addClass("col-md-3 col-sm-3 col-xs-3");
        $(".proje .block-img-product").css("margin-top", "11px");
        $(".proje .product-hide").removeClass("col-md-12 col-sm-12 col-xs-12");
        $(".proje .product-hide").addClass("col-md-8 col-sm-8 col-xs-8");
        $(".proje .spn-title").css("padding", "unset");
        $(".proje .spn-title").css("font-size", "11px");
        $(".proje .product_titlepr").css("text-align", "right");
        $(".proje .div-price").css("text-align", "right");
        $(".proje .pr-mod").css("box-shadow", "0 8px 60px 0 rgb(103 151 255 / 11%), 0 12px 90px 0 rgb(103 151 255 / 11%) !important");
        $(".proje .pr-mod").css("width", "305px");
        $(".proje .pr-mod").css("border-radius", "5px");
        $(".proje .div-price").removeClass("col-md-12 col-sm-12 col-xs-12");
        $(".proje .div-price").addClass("col-md-9 col-sm-9 col-xs-9");
        $(".proje .product_details").css("top", "-28px");
        $(".proje .product_details").css("right", "-16px");
        $(".proje .product_details").css("font-size", "12px");
        $(".proje .img-product").css("border", "1px solid #dee2e6");
        $(".proje .img-product").css("padding", "2px");
        $(".proje .product-link").css("padding-right", "29px");
        $(".slidew .product-link").css("border-radius", "5px");

        $(".slidew .product-link").css("width", "235px");

        $("#news-slider").css("padding", "51px");
        $("#news-slider").css("width", "975px");
        $(".textw .film-h ").css("width", "971px");
        $(".textw .film-h ").css("height", "162px");
        $(".proje .pr-mod").before("<div class='col-md-12 col-xs-12 col-sm-6 ' style='position: relative;font-size: 18px;font-weight: 500;line-height: 40px;margin: 0 0 10px;padding-right: 11px;margin-top: -2%;top: 12px;position: relative;'> <div> <span style='    font-size: 16px;    color: #7d7d7d;'>پرفروش‌ترین محصولات</span><img src='/Upload/Info/11111111111.png'  style='position: relative;right: -5%;margin-top: -14%;'/></div>");
    </script>

</asp:Content>


