<%@ Page Title="" Language="C#" MasterPageFile="~/Temp225Master.master" AutoEventWireup="true" CodeFile="Temp225Index.aspx.cs" Inherits="Temp225Index" %>

<%@ Register Src="~/Module/Galleryswiperslide.ascx" TagPrefix="Image" TagName="Galleryswiperslide" %>

<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitle3.ascx" TagPrefix="ImageSmallTitle" TagName="ImageSmallTitle" %>
<%@ Register Src="~/Module/FilmsList_PlayonSelf.ascx" TagPrefix="Film" TagName="FilmsList_PlayonSelf" %>
<%@ Register Src="~/Module/Product_Design1.ascx" TagPrefix="Product" TagName="Product_Design1" %>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="Box" TagName="Product" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
   
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder5" runat="Server">
     <%--<div class="preeloader">
        <div class="preloader-spinner"></div>
    </div>--%>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder4" runat="Server">
    <div class="top-area-bg"></div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
      
    <!--HOME STATIC TEXT AREA-->
    <div class="welcome-text-area">
        <div class="container">
            <div class="row">
                
                <div class="col-md-7 col-lg-7 welcome-slider hidden-xs">
                    <div class="home-slider">
                        <Image:Image runat="server" ID="Image3" Cssclass="" PublicId="7" />
                        
                    </div>
                </div>
                <div class="col-md-6 col-lg-6 col-sm-12 col-xs-12 welcome-Description">
                    <div class="welcome-text">
                        <Info:Info runat="server" ID="Info3" PublicId="49" />

                    </div>
                </div>
            </div>
        </div>
        <div class="home-button">
            <a href="#about"><i class="animated fadeInDown icofont icofont-bubble-down"></i></a>
        </div>
    </div>
    <!--END HOME STATIC TEXT AREA-->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!--ABOUT AREA-->

   <section class="about-area gray-bg section-padding" id="about">
        <div class="container">
            <Box:Box runat="server" ID="Box2" divoneClass="seprator-box col-md-12 col-sm-12 col-xs-12 no-pad" InfoBoxClass="col-md-12 col-sm-12 col-xs-12 info-box no-pad" PlaceId="3" />


        </div>
    </section>
    <!--ABOUT AREA END-->

    <!--FEATURES AREA-->
     <section class="features-area padding-top" id="features">
        <div class="container">
            <Box:Box runat="server" ID="Box1" PlaceId="6" divoneClass="seprator-box col-md-12 col-sm-12 col-xs-12 no-pad" InfoBoxClass="col-md-12 col-sm-12 col-xs-12 info-box no-pad" />
        </div>
    </section>
    <!--FEATURES AREA END-->

    <!--PRODUCT AREA-->
    <section class="product-area gray-bg section-padding" id="product">
        <div class="container">
            <div class="row">
                <div class="col-md-6 col-lg-6 col-md-offset-3 col-lg-offset-3 col-sm-12 col-xs-12">
                    <div class="area-title text-center wow fadeIn">
                        <Info:Info runat="server" ID="Info2" PublicId="47" />

                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                                        
                    <div class="row product-list text-center">
                        <Product:Product_Design1 runat="server" ID="Product_Design1" />
                        
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!--PRODUCT AREA END-->

    <!--SUBSCRIBER AND CONTACT FROM AREA-->
   <section class="subscriber-area section-padding" id="subscriber">
      <div class="subscriber-area-bg" data-stellar-background-ratio="0.6"></div>
        <div class="subscriber-bg-left" data-parallax='{"x":0}'>
            <Image:Image runat="server" ID="Image1" PublicId="73" />
        </div>
          <div class="container">
            <div class="row">
                
                <div class="col-md-6 col-lg-6 col-sm-12 col-xs-12">
                    <Info:Info runat="server" ID="Info5" PublicId="52" />
                </div>
                <div class="col-md-6 col-lg-6 col-sm-12 col-xs-12 myclass1">
                    <div class="subscriber-left-content wow fadeIn">

                        <div style="padding-right: 80px;">
                            <Info:Info runat="server" ID="Info4" PublicId="51" />

                        </div>
                    </div>
                </div>
            </div>

        </div>
    </section>
    <!--SUBSCRIBER AND CONTACT FROM AREA END-->

    <!--GALLERY AREA-->
    <section class="gallery-area section-padding" id="gallery">
        <div class="container">
            <div class="row">
                <div class="col-md-6 col-lg-6 col-md-offset-3 col-lg-offset-3 col-sm-12 col-xs-12">
                    <div class="area-title text-center wow fadeIn">
                        <Info:Info runat="server" ID="Info1" PublicId="48" />

                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12">
                    <div class="swiper-container gallery-swiper">
                        <div class="swiper-wrapper">
                            <asp:PlaceHolder ID="plcGallery" runat="server"></asp:PlaceHolder>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!--GALLERY AREA END-->

    <!--VIDEO STREAMING AREA-->
    <section class="video-area section-padding" id="video">
        <%--<Box:Box runat="server" ID="Box3" PlaceId="4" />--%>

        <Film:FilmsList_PlayonSelf runat="server" ID="FilmsList_PlayonSelf" />
        
    </section>

   

        <!--===== ACTIVE JS=====-->
      <%--  <script src="Themes/Temp224/js/main.js"></script>
        <script type="text/javascript">
            $('.player').mb_YTPlayer();
        </script>--%>


</asp:Content>
