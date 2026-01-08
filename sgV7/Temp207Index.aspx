<%@ Page Title="" Language="C#" MasterPageFile="~/Temp207Master.master" AutoEventWireup="true" CodeFile="Temp207Index.aspx.cs" Inherits="Temp207Index" %>


<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>

<%@ Register Src="~/Module/BlogPostsMultiSlide.ascx" TagPrefix="Box" TagName="BlogPostsMultiSlide" %>
<%@ Register Src="~/Module/ContactUsf.ascx" TagPrefix="BlogPostSlider" TagName="ContactUsf" %>








<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
   
    
    <style>
	.middle-title {
  background-color: unset!important;
  text-align: center;
  padding: 12px;
  margin-top: 7px;
  height: 64px;
  color: white;
}
	.pr-mod .carousel {
  margin-bottom: 0;
  padding: 0 30px 0 40px;
  height: 330px;}
	@media(max-width:915px){
	.blok-hover {
   
   display:none!important;}}
	.product1 {
   background-image: url(Themes/Temp207/images/gorbe1.png);
background-repeat: no-repeat;
background-color: #458bc9;

background-position: right;
    }
	.product2 .img-product {
    margin: 0 auto;
        margin-top: 0px;
    margin-top: 3%;}
	.product1 .img-product {
    margin: 0 auto;
        margin-top: 0px;
    margin-top: 3%;}
      .product2 {
   background-image: url(Themes/Temp207/images/dog.png);
background-repeat: no-repeat;
background-color: #ef394e;
margin-bottom: 3%;
background-position: right;
    }
       .product2 .body-box {margin-right: 10%;margin-top: 1%;
        }
        .product2 .product-link {
     
border-radius: 7px;
 }
        .product2 .left {
        color:white!important}
          .product2 .right {
        color:white!important}
    
        .product1 .body-box {margin-right: 10%;margin-top: 1%;
        }
        .product1 .product-link {
     
border-radius: 7px;
 }
        .product1 .left {
        color:white!important}
          .product1 .right {
        color:white!important}

		   .product3 {
   background-image: url(Themes/Temp207/images/pish23.png);
background-repeat: no-repeat;
background-color: green;
margin-bottom: 3%;
background-position: right;
    }
       .product3 .body-box {margin-right: 10%;margin-top: 1%;
        }
        .product3 .product-link {
     
border-radius: 7px;
 }
        .product3 .left {
        color:white!important}
          .product3 .right {
        color:white!important}
    
        .product3 .body-box {margin-right: 10%;margin-top: 1%;
        }
        .product3 .product-link {
     
border-radius: 7px;
 }
        .product3 .left {
        color:white!important}
          .product3 .right {
        color:white!important}
	
		.product1 .main-box{
		background-color: unset !important;}
		.product1 .title-box{
		display:none!important}
		.product3 .title-box{
		display:none!important}
		.product2 .title-box{
		display:none!important}
		.product1 .body-box{
		display:block!important}
			.product2 .main-box{
		background-color: unset !important;}
		
		.product3 .title-box{
		display:none!important}
		.product3 .body-box{
		display:block!important}
			.product2 .body-box{
		display:block!important}
		.active{margin-top: -10px;}

.item{margin-left: 15px;margin-top: 25px;}
.modal-info {
    position: fixed;
    top: 0;
    right: 0;
    bottom: 0;
    left: 0;
    z-index: 1050;
    display: none;
    overflow: hidden;
    -webkit-overflow-scrolling: touch;
    background-color: rgba(0,0,0,0.5);
    outline: 0;
}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<div class="row modal-info">
        <div class="alert alert-warning modal-dialog modal-dialog-top">
            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
			<br/>
             <Info:Info runat="server" ID="Info13" PublicId="47" />
        </div>
    </div> 

   <div class="col-md-12 col-sm-12 col-xs-12 slider-home  H-same  p-15 mb-30">
                    <Image:ImageWithTimer runat="server" ID="ImageWithTimer1" PublicId="1" /> 
            </div>
   <div class="col-md-12 col-sm-12 col-xs-12 product-home " style="margin-top: 2%;">
             <Info:Info runat="server" ID="Info9" PublicId="13" />
            <Box:Box runat="server" ID="Box1" PlaceId="3" />
        </div>
		 
         <div class="col-md-12 col-sm-12 col-xs-12" style="margin-top: 2%;">
             <div class="col-md-6 col-sm-12 col-xs-12" >
    
 <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad" style="display: none;">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="29" />
            </div>
        </div>
             </div>
         </div>

                 <div class="col-md-6 col-sm-12 col-xs-12 s" style="display: none;" >
      <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
	
        </div>
		 <div class="col-md-12 col-sm-12 col-xs-12" style="margin-top: 2%;">
		 <Info:Info runat="server" ID="Info10" PublicId="24" /></div> 
		 <div class="col-md-12 col-sm-12 col-xs-12" style="margin-top: 2%;">
		 <Info:Info runat="server" ID="Info11" PublicId="25" /></div>
           <%--//محصولات گربه--%>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad " style="margin-top: 0%;display:none">
      
        <Info:Info runat="server" ID="Info1" PublicId="3" />
		<div class="col-md-12 col-sm-12 col-xs-12">
            <Box:Box runat="server" ID="Box2" PlaceId="6" /></div>
    </div>
		 <div class="col-md-12 col-sm-12 col-xs-12 noPad  " style="margin-top: 1%;margin-bottom: 1%;display:none">
   
		<div class="container" >
            <Box:Box runat="server" ID="Box5" PlaceId="2" />

		</div></div>
   <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top: 2%;">
      
        <Info:Info runat="server" ID="Info4" PublicId="8" />
         
    </div>
        <div  class="col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top: 2%;">
            <%--//فروش ها--%>
<Box:Box runat="server" ID="Box3" PlaceId="4" /></div>


    <div  class="col-md-12 col-sm-12 col-xs-12 noPad ber" style="margin-top: 2%;">
    <%--//برندها--%>
	<div class="col-md-12 col-sm-12 col-xs-12">
       <Info:Info runat="server" ID="Info7" PublicId="23" /></div></div>
  
     <div class="col-md-12 col-sm-12 col-xs-12 sardabir" style="margin-top: 2%;background-color: #3b3b3b;padding-top: 27px;
border-radius: 7px;">
        <Box:BlogPostsMultiSlide runat="server"  ID="BlogPostsMultiSlide"  PlaceId="29" /></div> 
         
  </div>
        
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
      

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

</script>
 <script>
        $(window).load(function () {
            $('.modal-info').css("display", "block");
            $('.close').click(function () {
                $('.modal-info').css("display", "none");
            })

        });
    </script>
</asp:Content>
