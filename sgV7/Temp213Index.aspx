<%@ Page Title="" Language="C#" MasterPageFile="~/Temp213Master.master" AutoEventWireup="true" CodeFile="Temp213Index.aspx.cs" Inherits="Temp213Index" %>
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="Image" TagName="MenuMultipurpose" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
 <link href="Themes/Temp213/css/superslides.css" rel="stylesheet" />
	   <link href="Themes/Temp213/css/animations.css" rel="stylesheet" />
	   
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
	 <script src='<%= ResolveUrl("Themes/Temp213/scripts/jquery.easing.1.3.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp213/scripts/jquery.animate-enhanced.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp213/scripts/jquery.superslides.js")%>' type="text/javascript"></script>
	
<style>  
	.text {
    padding-bottom: 17px;
    margin-bottom: 31px;
    color: white;font-size: 38px;
text-align: center;
border-bottom: solid 1px #8f8d8d;
}
.parallax1 {

padding: 30px;
  background-image: url(/Upload/Info/1548692551_men%20wallet2.jpg);

margin-bottom: 17px;
  min-height: 763px; 
position: relative;
right:0px;

  background-attachment: fixed;
  background-position: center;
  background-repeat: no-repeat;
  background-size: cover;
}
</style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

       
      <div class="slider-home H-same" >
          
          <Info:Info runat="server" ID="Info6" PublicId="24" />
      </div>
             <div class="col-md-12   col-sm-12 col-xs-12" style="text-align:center;margin-bottom: 4%;margin-top: 4%;">
              <Info:Info runat="server" ID="Info5" PublicId="3" />
        </div>
          
            <div  class="col-md-12 col-sm-12 col-xs-12 noPad" >
       <Info:Info runat="server" ID="Info2" PublicId="23"  style="margin-top: 1%;"/>

   </div>
        
     	<div class="parallax1 col-lg-12 col-xs-12 col-sm-12">
	 <div class="col-md-12" style="padding: 0px;margin-top: 8%;
">  <Box:Box runat="server" ID="Box" PlaceId="3" />
 
            </div></div>

   

           
 
   
	
     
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
  

</asp:Content>