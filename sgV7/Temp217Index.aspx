<%@ Page Title="" Language="C#" MasterPageFile="~/Temp217Master.master" AutoEventWireup="true" CodeFile="Temp217Index.aspx.cs" Inherits="Temp217Index" %>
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
.post-main{margin-top: 15px;}
.Image-timer{border-radius: 10px;}
.product1 .title-box{
    padding-top: 12px;
    padding-bottom: 13px;
}
.product1 .body-box{

padding: 0px;}

.product1 .title-box span{
      border-bottom: solid 2px #e54f4f;
    padding-bottom: 3px;
}
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <div class="container slider-home H-same" style="">
     

                <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" /></div>
          
		 
       
                        <div class="container" >
                      <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12 rightSlide" style="position: relative;
right: -40px;" >
            <Box:Box runat="server" ID="Box" PlaceId="2" />

                      </div>
                              
 <div class="col-md-8 col-sm-8 col-xs-12 noPad">
    <Info:Info runat="server" ID="Info6" PublicId="3" />
        <asp:Panel runat="server" ID="pnlTimer">    </asp:Panel>
		<div class="product1">
		 <Box:Box runat="server" ID="Box1" PlaceId="1" /></div>
		 <div class="product1">
		 <Box:Box runat="server" ID="Box2" PlaceId="3" /></div>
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
 

</asp:Content>
