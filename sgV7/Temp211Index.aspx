<%@ Page Title="" Language="C#" MasterPageFile="~/Temp211Master.master" AutoEventWireup="true" CodeFile="Temp211Index.aspx.cs" Inherits="Temp211Index" %>
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="Image" TagName="MenuMultipurpose" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<style>    .product1 {
   background-image: url(Themes/Temp211/images/pish1.png);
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
   background-image: url(Themes/Temp211/images/alokashi.png);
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
</style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <div class="row">
            <div class="col-md-12   col-sm-12 col-xs-12" style="text-align:center;">
              <Info:Info runat="server" ID="Info5" PublicId="3" />
        </div>
          
          
         <div class="col-md-12 col-sm-12 col-xs-12 noPad mahsoul product1" style="margin-top: 1%;margin-bottom: 1%;">
   
		<div class="container" >
            <Box:Box runat="server" ID="Box2" PlaceId="3" />

		</div>
               </div>
      <div  class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
          </div>

   

             <div class="col-md-12 col-sm-12 col-xs-12 noPad  mahsoul product2" style="margin-top: 1%;margin-bottom: 1%;">
                 
		<div class="container" >
            <Box:Box runat="server" ID="Box1" PlaceId="6" />
            </div>
		</div>
   <div  class="col-md-12 col-sm-12 col-xs-12 noPad"><Info:Info runat="server" ID="Info2" PublicId="23"  style="margin-top: 1%;"/></div>
    <div  class="col-md-12 col-sm-12 col-xs-12 noPad"><Info:Info runat="server" ID="Info3" PublicId="24" style="margin-top: 1%;" /></div>  
	
     
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div></div>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider({ effect: 'fade' });
            }
        });
    </script>
  

</asp:Content>
