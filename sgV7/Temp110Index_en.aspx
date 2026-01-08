<%@ Page Title="" Language="C#" MasterPageFile="~/Temp110Master_en.master" AutoEventWireup="true" CodeFile="Temp110Index_en.aspx.cs" Inherits="Temp110Index_en" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/MenuMultiColum.ascx" TagPrefix="Image" TagName="MenuMultiColum" %>
<%@ Register Src="~/Module/imageWithHover.ascx" TagPrefix="Box" TagName="imageWithHover" %>
<%@ Register Src="~/Module/ImageSmallTitl2.ascx" TagPrefix="Box" TagName="ImageSmallTitl2" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
  
    <%--<script src="Themes/Admintheme/Js/jquery.min.js"></script>--%>
    <script src="Themes/ModuleJs/jquery-1.10.2.min.js"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp110en/scripts/slick.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("~/Themes/Temp110en/scripts/jquery-migrate-1.2.1.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp110en/scripts/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp110en/css/slick.css" rel="stylesheet" />
    <link href="Themes/Temp110en/css/slick-theme.css" rel="stylesheet" />

    <style>
        .slick-dots {
            dispaly: none !important
        }

        .h {
            display: block;
            margin: auto;
        }

        .carousel-inner {
            box-shadow: unset !important;
            padding-top: 12px;
        }

        .Blog1 .carousel {
            margin-bottom: 0;
            padding: 0 40px 0px 40px;
        }

        .Blog1 .carousel-control {
            width: 4%;
            font-size: 35px;
            color: #b30909;
            height: 0;
        }

        .slick-carousel {
            margin: 0 auto;
            width: auro;
        }

        /* The width of each slide */
        .slick-slide {
            width: 350px;
        }

        /* Color of the arrows */
        .slick-next::before, .slick-prev::before {
            color: blue;
        }

        .slick-slide img {
            width: 50%;
        }

        .slick-carousel {
            position: relative;
            display: block;
        }

        .border-brandslider {
            border: 2px solid #ecc165;
            padding: 10px 25px;
            border-radius: 25px;
            background-color: white;
        }

        #jcl-demo .carousel-b > ul > li > a > img {
            width: 100px !important;
            height: 100px !important;
            margin: 10px 40px !important
        }

        .carousel-b {
            width: auto !important
        }

        @media(max-width:992px) {
            .Blog1 {
                padding-top: 0px !important;
            }

            .border-brandslider {
                margin-bottom: 15px;
            }
        }
    </style>
    <style>
        .right.carousel-control {
            top: 35% !important;
        }

        .left.carousel-control {
            top: 35% !important;
        }

        .product-link.col-md-12.col-sm-12.col-xs-12.noPad {
            height: 100% !important;
        }

        .main-box2 {
            background-color: #fff;
            /*border: 1px solid #d5b55a;*/
            border-radius: 12px;
            -webkit-box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            -ms-box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            box-sizing: border-box;
            line-height: 22px;
            margin-bottom: 10px;
            padding: 0 10px;
            /* margin-top: 20px;*/
            min-height: 230px;
        }

        .col-xs-1, .col-sm-1, .col-md-1, .col-lg-1, .col-xs-2, .col-sm-2, .col-md-2, .col-lg-2, .col-xs-3, .col-sm-3, .col-md-3, .col-lg-3, .col-xs-4, .col-sm-4, .col-md-4, .col-lg-4, .col-xs-5, .col-sm-5, .col-md-5, .col-lg-5, .col-xs-6, .col-sm-6, .col-md-6, .col-lg-6, .col-xs-7, .col-sm-7, .col-md-7, .col-lg-7, .col-xs-8, .col-sm-8, .col-md-8, .col-lg-8, .col-xs-9, .col-sm-9, .col-md-9, .col-lg-9, .col-xs-10, .col-sm-10, .col-md-10, .col-lg-10, .col-xs-11, .col-sm-11, .col-md-11, .col-lg-11, .col-xs-12, .col-sm-12, .col-md-12, .col-lg-12 {
            min-height: 0px !important;
        }

        .carousel {
            direction: rtl !important;
        }

    .seprator-box > .col-md-12 {
            border: 2px solid black;
            background-color: white;
            padding-bottom: 12px;
            background-color: #fff;
            border: 1px solid #d5b55a;
            border-radius: 12px;
            -webkit-box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            -ms-box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            box-sizing: border-box;
            line-height: 22px;
            margin-bottom: 10px;
            padding: 0 10px;
        }


        /*.nivo-main-image {
  height: 350px !important;
}*/

        .col-md-12.col-sm-12.col-xs-12.noPad.product-hide {
            text-align: center !important;
        }



        .seprator-box > .col-md-12 > .col-md-12 {
            width: 20%;
        }

        /*div[id*="Box"] {
            width: 80% !important;
        }*/

      
        @media(min-width:900px) {
              .col-md-12.col-xs-12.body-box {
            width: 80% !important;
        }
        }

        @media(max-width:456px) {
            .seprator-box > .col-md-12 > .col-md-12 {
                width: 100%;
                

        }

        
    

           div[id*="Box"] {
            width: 100% !important;
        }
        .padding-offsset

        {
            padding-bottom: 46px;
        }

        }


        @media(min-width:900px) {
            .nivo-main-image {
                : block !important;
                position: relative !important;
                width: 100% !important;
                height: 382px !important;
            }

            .padding-offsset {
                padding-bottom: 46px;
            }

            .seprator-box > .col-md-12 {
                max-height: 260px !important;
                min-height: 260px !important;
            }
        }

        .product-link {
            display: table;
            width: 100%;
            background-color: yellow;
        }

        .row [class*="product-link col-md-12 noPad"] {
            margin-bottom: -99999px;
            padding-bottom: 99999px;
            background-color: gainsboro !important;
        }

        .row[class*="product-link col-md-12 noPad"] {
            overflow: hidden;
        }

        .container.noPad.enfooter {
            margin-left: 0px !important;
        }

        @media(min-width:900px) {
            .enfooter .col-md-4 {
                width: 24.333% !important;
            }

            @media(min-width:900px) {
                .brandslider {
                    width: 81%;
                    left: 17px;
                    margin-top: 20px;
                    margin-bottom: 20px;
                }
            }


            .col-md-12.col-md-offset-1.col-sm-12.col-xs-12.product-home {
                margin-top: 20px;
            }

            .seprator-box > .col-md-12 .col-md-12 span:first-child {
                font-size: 14px;
                /* font-weight: bold;*/
                /*padding: 4px;*/
                display: block;
                margin: 2px 0px 17px;
                /*text-decoration: underline;*/
                /*margin-top: 80px;*/
            }
        }

        .row [class*="product-link col-md-12 noPad"] {
            margin-bottom: -99999px;
            padding-bottom: 99999px;
            background-color: gainsboro !important;
        }

        .seprator-box > .col-md-12.col-xs-12.main-box {
            border: 2px solid black;
            background-color: white;
            padding-bottom: 12px;
            background-color: #fff;
            border: 1px solid #d5b55a;
            border-radius: 12px;
            -webkit-box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            -ms-box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            box-shadow: 0 1px 2px 0 rgba(0,0,0,.1);
            box-sizing: border-box;
            line-height: 22px;
            margin-bottom: 10px;
            padding: 0 10px;
        }

        .col-md-12.col-xs-12.title-box {
            font-size: 14px;
            font-weight: bold;
            padding: 4px;
            display: block;
            margin: 2px 0px 17px;
            margin-top: 2px;
            margin-top: 2px;
            text-decoration: underline;
            margin-top: 80px;
            text-align:center;
        }
        .enfooter> .seprator-box > .col-md-12.col-xs-12.main-box {
            background-color:inherit !important;
            border:inherit !important;
        }
    </style>
    <script>
        if ($.isFunction('owlCarousel')) {
            $("#owl-demo").owlCarousel({
                navigation: true
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="col-md-12 noPad part1">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </section>


    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12" style="width: 100%; height: 39px; background-image: url(/Themes/Temp110en/images/navar_talaiy3.png); background-repeat: no-repeat; background-size: 100% auto; left: 0; right: 0;">
    </div>
    <div class="Blog1  col-lg-12 noPad fix-h" id="foot1" style="border-radius: 5px; padding-bottom: 10px; padding-top: 12px;">

        <div class="col-md-12 col-sm-12 col-xs-12 noPad " style="padding-top: 15px;">

            <Box:Box runat="server" ID="Box" PlaceId="5" />


        </div>
        <div class="col-md-12 col-md-offset-1 col-sm-12 col-xs-12 product-home">

            <div class="col-md-12 col-sm-12 col-xs-12 noPad ">
                <Box:Box runat="server" ID="Box2" PlaceId="6" />
            </div>


        </div>
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 padding-offsset" style="width: 100%; height: 39px; background-image: url(/Themes/Temp110en/images/navar_talaiy3.png); background-repeat: no-repeat; background-size: 100% auto; left: 0; right: 0;">
        </div>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 border-brandslider brandslider">
            <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="3" />

            <div class="slick-carousel" style="dispaly: none">
                <asp:Repeater ID="rpImageSmall" runat="server" Visible="false">
                    <ItemTemplate>


                        <div>
                            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>



                            </asp:HyperLink>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>


            </div>


        </div>

    </div>
    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(window).load(function () {
            $('#slider').nivoSlider();

        });
        $(document).ready(function () {

            $('.slick-carousel').slick({

                autoplaySpeed: 1000,
                speed: 1000,
                slidesToShow: 6,
                slidesToScroll: 1,
                infinite: false,
                arrows: true,
                pauseOnHover: true,

                responsive: [
                    {
                        breakpoint: 1024,
                        settings: {
                            slidesToShow: 5,
                            slidesToScroll: 5,
                        }
                    },
                    {
                        breakpoint: 600,
                        settings: {
                            slidesToShow: 3,
                            slidesToScroll: 3
                        }
                    },
                    {
                        breakpoint: 480,
                        settings: {
                            slidesToShow: 2,
                            slidesToScroll: 2
                        }
                    }

                ]


            });
        });
    </script>
</asp:Content>




















