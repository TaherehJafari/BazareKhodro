<%@ Page Title="" Language="C#" MasterPageFile="~/Temp231Master.master" AutoEventWireup="true" CodeFile="Temp231Index.aspx.cs" Inherits="Temp231Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/SliderWithDescription.ascx" TagPrefix="Box" TagName="SliderWithDescription" %>
<%@ Register Src="~/Module/ImageWithDescription_V2.ascx" TagPrefix="Box" TagName="ImageWithDescription_V2" %>
<%@ Register Src="~/Module/Imageonly.ascx" TagPrefix="Box" TagName="Imageonly" %>
<%@ Register Src="~/Module/ImageWithDescription_V3.ascx" TagPrefix="Box" TagName="ImageWithDescription_V3" %>
<%@ Register Src="~/Module/BlogPosts-TopImage.ascx" TagPrefix="Box" TagName="BlogPostsTopImage" %>
<%@ Register Src="~/Module/BlogPosts-TopImageV2.ascx" TagPrefix="Box" TagName="BlogPostsTopImageV2" %>
<%@ Register Src="~/Module/BannerFulWith.ascx" TagPrefix="Box" TagName="BannerFulWith" %>
<%@ Register Src="~/Module/SliderHorizontal.ascx" TagPrefix="Box" TagName="SliderHorizontal" %>
<%@ Register Src="~/Module/SliderwithText.ascx" TagPrefix="Box" TagName="SliderwithText" %>
<%@ Register Src="~/Module/ImageWithCarouselbtn.ascx" TagPrefix="Box" TagName="ImageWithCarouselbtn" %>
<%@ Register Src="~/Module/ImageWithDescription.ascx" TagPrefix="Box" TagName="ImageWithDescription" %>
<%@ Register Src="~/Module/ImageWithDescription_swiper.ascx" TagPrefix="Box" TagName="ImageWithDescription_swiper" %>
<%@ Register Src="~/Module/ImageSmallTitl2.ascx" TagPrefix="Box" TagName="ImageSmallTitl2" %>
<%@ Register Src="~/Module/ImageSmallTitle3.ascx" TagPrefix="Box" TagName="ImageSmallTitle3" %>
<%@ Register Src="~/Module/ImageWithDescriptionCarousel.ascx" TagPrefix="Box" TagName="ImageWithDescriptionCarousel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <style>
        .nivo-main-image {
  height: 500px !important;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="no-padding">
        <div class="large-device">
            
        <div class="slider-wrapper theme-default">
            <div id="slider2" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image3" PublicId="1" ShowDes="true" />
            </div>
        </div>
   
         <%--   <div class="slider-wrapper theme-default">
                <div id="slider2" class="nivoSlider sld">--%>
                    <%--<Image:Image runat="server" ID="Image3" PublicId="1" ShowDes="true" />--%>
             <%--   </div>
            </div>--%>
            <%--<Box:SliderWithDescription runat="server" ID="SliderWithDescription" PublicId="1" />--%>

        </div>

        <div class="small-device">

            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider sld">
                    <Image:Image runat="server" ID="Image2" PublicId="84" />
                </div>
            </div>
            <%--<Box:ImageWithDescriptionCarousel runat="server" id="ImageWithDescriptionCarousel" PublicId="84" />--%>
        </div>
    </section>


    <section id="section1" runat="server" class="no-padding">
        <div class="description-container margin-top relative">

            <div class="container">
                <div class="description-inner-container">
                    <div class="description-image">
                        <Image:Image runat="server" ID="Image1" PublicId="79" />
                    </div>

                    <div class="description-text">
                        <div class="title-container">
                            <h2>
                                <Info:Info runat="server" ID="TitleInfo1" PublicId="57" />
                                <h2>
                                    <%-- عنوان بخش بندی 1--%>
                                </h2>
                        </div>

                        <p>
                            <Info:Info runat="server" ID="Info1" PublicId="60" />
                            <p>
                                <%--متن بخش بندی 1--%>
                            </p>
                    </div>

                </div>
            </div>
        </div>
    </section>

    <section id="Section2" runat="server" class="margin-top relative" style="overflow: hidden;">
        <div class="shattered-background">
            <span class="first-side"></span>
            <span class="second-side"></span>
        </div>
        <div class="shattered-background">
            <span class="third-side"></span>
            <span class="forth-side"></span>

            <span class="fifth-side"></span>
        </div>

        <div class="container" style="margin-bottom: 6rem;">
            <div class="title-container" style="margin: 3rem 0 1.5rem 0; padding-right: 2rem;">


                <h2 style="color: white; text-align: right; margin: 0;">
                    <Info:Info runat="server" ID="Info2" PublicId="58" />
                    <h2>
                        <%-- عنوان بخش بندی 2--%>
                    </h2>
            </div>

            <div class="top-services-container">
                <%--تصاویر بخش بندی2 --%>
                <Box:ImageWithDescription_V2 runat="server" ID="ImageWithDescription_V2" PublicId="80" Cssclass="" div1class="top-services-card" div2class="top-services-card" hypClass="top-services-body" />

            </div>
        </div>
    </section>

    <%--<section id="SectionProduct" class="margin-top">
        <div class="title-container">

            <h2>
                <Info:Info runat="server" ID="Info9" PublicId="67" />
        </div>

        <div class="container">
            <div class="products-slider">
                <div class="product-right-side">
                    <div>
                        <Image:Image runat="server" ID="Image3" PublicId="85" Cssclass="productSectionImg" />

                    </div>

                    <div>
                        <Image:Image runat="server" ID="Image4" PublicId="86" Cssclass="logoImg" />
                    </div>

                    <div class="see-all-url">
                        <a href="ListProduct.aspx">مشاهده همه 

                                <i class="fa fa-angle-left"></i>
                        </a>
                    </div>
                </div>

                <br />
                <Box:Box runat="server" ID="Box" PlaceId="8" />

            </div>
        </div>


    </section>--%>

    <section id="SectionProduct" class="margin-top">
        <div class="title-container">

            <h2>
                <Info:Info runat="server" ID="Info10" PublicId="67" />
            </h2>
        </div>

        <div>
            
         <Box:Box runat="server" ID="Box4" divoneClass="container"   PlaceId="4" />
             
           
        </div>

    </section>


    <section id="features" runat="server" class="features-area margin-top relative" style="overflow: hidden;">
        <div class="shattered-background-1">
            <span class="first-side"></span>
            <span class="second-side"></span>
        </div>
        <div class="shattered-background-1">
            <span class="third-side"></span>
            <span class="forth-side"></span>

            <span class="fifth-side"></span>
        </div>

        <div class="container" style="margin-bottom: 6rem;">
            <div class="title-container" style="margin: 3rem 0 1.5rem 0; padding-right: 2rem;">

                <h2 style="color: white; text-align: right; margin: 0;">
                    <Info:Info runat="server" ID="Info5" PublicId="63" />
                    <h2>
                        <%-- عنوان بخش بندی 3--%>
                    </h2>
            </div>

            <div class="row features-list">
                <div class="features-right-side">
                    <Info:Info runat="server" ID="Info3" PublicId="61" />

                </div>
                <div class="features-middle-side">
                    <div class="features-images tab-content wow fadeInUp" style="overflow: hidden !important;">
                        <div class="topswiper">
                            <div class="swiper-wrapper">
                                <Box:Imageonly runat="server" ID="Imageonly" PublicId="81" Cssclass="swiper-slide" />

                            </div>

                            <div class="swiper-pagination"></div>

                            <div class="swiper-button-prev"></div>
                            <div class="swiper-button-next"></div>
                        </div>
                    </div>
                </div>
                <div class="features-left-side">
                    <Info:Info runat="server" ID="Info4" PublicId="62" />

                </div>
            </div>
        </div>
    </section>

    <section id="Section4" runat="server" class="margin-top relative">
        <span class="title-background">
            <img src="Themes/Temp230/assets/images/main_page/pattern-3.png" alt="">
        </span>

        <div class="gallery title-container">

            <h2>
                <Info:Info runat="server" ID="Info6" PublicId="64" />
        </div>

        <div class="container">
            <div class="services-container aos-init aos-animate">
                <Box:ImageWithDescription_V3 runat="server" ID="ImageWithDescription_V3" PublicId="82" />

            </div>


        </div>
    </section>

    <%--<section class="margin-top relative">
        <span class="title-background">
            <img src="Themes/Temp230/assets/images/main_page/pattern-3.png" alt="">
        </span>

        <div class="gallery title-container">
            <p>
                ساب تایتل این بخش
            </p>

            <h2>تایتل این بخش
            </h2>
        </div>

        <div class="container">
            <div class="gallery-container">
                <div class="gallery-card">
                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/5.jpg" alt="">
                        </a>
                    </span>

                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/3.jpg" alt="">
                        </a>
                    </span>
                </div>

                <div class="gallery-card">
                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/3.jpg" alt="">
                        </a>
                    </span>

                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/5.jpg" alt="">
                        </a>
                    </span>
                </div>

                <div class="gallery-card">
                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/5.jpg" alt="">
                        </a>
                    </span>

                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/3.jpg" alt="">
                        </a>
                    </span>
                </div>

                <div class="gallery-card">
                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/3.jpg" alt="">
                        </a>
                    </span>

                    <span class="gallery-cover">
                        <a href="javascript:void(0)" class="openmodal">
                            <img src="Themes/Temp230/assets/images/main_page/5.jpg" alt="">
                        </a>
                    </span>
                </div>
            </div>
        </div>
    </section>--%>

    <%--<div class="self-modal">
        <div class="self-modal-header">
            <a href="javascript:void(0)" class="closemodal">
                <i class="fa fa-times"></i>
            </a>
        </div>

        <div class="self-modal-body">
            <div class="modalswiper">
                <div class="swiper-wrapper">
                    <div class="swiper-slide">
                        <img src="Themes/Temp230/assets/images/main_page/slide2-0.jpg" alt="" style="width: auto !important; height: auto !important; max-width: 100%; max-height: 100%">
                    </div>

                    <div class="swiper-slide">
                        <img src="Themes/Temp230/assets/images/features/contact-white-front.png" alt="" style="width: auto !important; height: auto !important; max-width: 100%; max-height: 100%">
                    </div>
                </div>

                <div class="swiper-pagination"></div>

                <div class="swiper-button-prev"></div>
                <div class="swiper-button-next"></div>
            </div>
        </div>
    </div>--%>

    <section id="SectionBlog" runat="server" class="margin-top relative">
        <span class="title-background">
            <img src="Themes/Temp230/assets/images/main_page/pattern-3.png" alt="">
        </span>

        <div class="feed gallery title-container">
            <h2>
                <Info:Info runat="server" ID="Info7" PublicId="65" />
        </div>

        <div class="container">
            <div class="feed-container">
                <Box:BlogPostsTopImageV2 runat="server" ID="BlogPostsTopImageV2" Top="3" />

            </div>
        </div>
    </section>

    <section id="Section5" runat="server" class="margin-top">
        <div class="title-container">

            <h2>
                <Info:Info runat="server" ID="Info8" PublicId="66" />
        </div>

        <div class="container">
            <div class="swiper">
                <div class="swiper-wrapper">

                    <Image:Image runat="server" ID="Image" PublicId="83" TagaClass="swiper-slide partner-logos" Cssclass="" />

                </div>

                <div class="swiper-pagination"></div>

                <div class="swiper-button-prev"></div>
                <div class="swiper-button-next"></div>
            </div>
        </div>
    </section>




    <script>
        $(window).load(function () { $(".sld img").length > 0 && $(".sld").nivoSlider({ pauseTime: 5e3 }) });
    </script>

    <script>
        (new WOW).init();
    </script>
</asp:Content>

