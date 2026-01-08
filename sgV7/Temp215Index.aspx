<%@ Page Title="" Language="C#" MasterPageFile="~/Temp215Master.master" AutoEventWireup="true" CodeFile="Temp215Index.aspx.cs" Inherits="Temp215Index" %>


<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="Image" TagName="MenuMultipurpose" %>
<%@ Register Src="~/Module/BlogPosts.ascx" TagPrefix="Box" TagName="BlogPosts" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="Box" TagName="Concert_Event" %>
<%@ Register Src="~/Module/BlogPostsMultiSlide.ascx" TagPrefix="Box" TagName="BlogPostsMultiSlide" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp215/scripts/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script type="text/javascript">
        jQuery(function (n) { n(".concertEvent").responsiveEqualHeightGrid() });
    </script>
<style>
.concert-cat {
    display: none!important
}
</style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

 <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 slider-home noPad ">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
   
	
        
                             <Info:Info runat="server" ID="Info6" PublicId="8" />
							
							 
 <div class="col-md-12 col-sm-12 col-xs-12 sardabir " style="padding-right:6% ;padding-left:6%
">
            <Box:Box runat="server" ID="Box" PlaceId="8" />
        </div>
		<div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <div class="col-md-12 col-sm-12 col-xs-12 sardabir2" style="margin-top: 2%;background-color: #028c8c;padding-top: 21px;margin-bottom: 6%;
border-radius: 7px;">
       <Box:BlogPostsMultiSlide runat="server"  ID="BlogPostsMultiSlide"  PlaceId="29" />
	 </div>  </div>  
     <Info:Info runat="server" ID="Info7" PublicId="23" />
     
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>


   
   <script>
       loader = function () { $(".load").show(), $(".content").hide(), $(window).load(function () { $(".load").hide(), $(".content").show() }) }, loader();
    </script>
    <script>
        $(window).load(function () { $(".sld img").length > 0 && $(".sld").nivoSlider({ pauseTime: 5e3 }) });
    </script>

    <script>
        (new WOW).init();
    </script>
  
   
</asp:Content>