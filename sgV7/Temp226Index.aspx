<%@ Page Title="" Language="C#" MasterPageFile="~/Temp226Master.master" AutoEventWireup="true" CodeFile="Temp226Index.aspx.cs" Inherits="Temp226Index" %>

<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Box" TagName="Image" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="Box" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/ImageSmallTitle.ascx" TagPrefix="Box" TagName="ImageSmallTitle" %>
<%@ Register Src="~/Module/FilmsWithowlCarousel.ascx" TagPrefix="Box" TagName="FilmsWithowlCarousel" %>

<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithDescription.ascx" TagPrefix="Box" TagName="ImageWithDescription" %>
<%@ Register Src="~/Module/ImageWithDescription_swiper.ascx" TagPrefix="Box" TagName="ImageWithDescription_swiper" %>
<%@ Register Src="~/Module/ImageWithDescriptionCarousel.ascx" TagPrefix="Box" TagName="ImageWithDescriptionCarousel" %>








<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
      <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' async></script>
    <%--<script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' async></script>--%>
    <style>
        .owl-next {
            right: auto !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <%--<Info:Info runat="server" ID="Info13" PublicId="3" />--%>
    <%--<Box:Image runat="server" ID="Image4" PublicId="3" Cssclass="width-full" />--%>
    <%--<div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image4" PublicId="1" ShowTitle="true"/>
            </div>
        </div>
    </div>--%>
    <div class="col-md-12 col-sm-12 col-xs-12  noPad">
        <%--<Box:ImageWithDescription runat="server" ID="ImageWithDescription" PublicId="1" />--%>
        <Box:ImageWithDescriptionCarousel runat="server" ID="ImageWithDescriptionCarousel" PublicId="1" />
        </div>
     <div class="col-md-12 col-sm-12 col-xs-12 yekan-font ProductView" >
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 title-img">
            <img src="http://atarirani.com/Upload/FileUpload/dca69ecd-0543-497f-b308-52be3134e93e.png" class="img-responsive-title" />
            <Box:Box runat="server" ID="Box3" PlaceId="5" />
        </div>
    </div>
    <br />
    <br />
    <br />
    <div class="col-md-12 col-sm-12 col-xs-12" style="padding-top: 75px;">
    <%--<main>--%>
    <Info:Info runat="server" ID="Info1" PublicId="23" />
        </div>
    <br>
    <br>
    <br>
    <br>
    <Info:Info runat="server" ID="Info2" PublicId="24" />
    <br>
    <br>
    <br>
    <div class="container-blue">
        <div class="container">

            <Box:Box runat="server" ID="Box" PlaceId="3" PublicInfoId="39" CssClass="col-lg-7 col-md-7 col-sm-7 col-12 single-slide" OwlClass="owl-1 owl-carousel" VideoClass="slide-image" RowClass="row" />

        </div>
    </div>
    <br>
    <br>
    <br>
    <div class="container">
        <div class="row d-flex height-phone-fix" style="align-items: center;">
            <div class="col-lg-3 col-md-3 col-sm-12 col-12 zero-padding" style="text-align: center;">
                <Info:Info runat="server" ID="Info3" PublicId="25" />
            </div>
            <div class="col-lg-6 col-md-6 col-sm-12 col-12 zero-padding carpet-slider">
                <div class="owl-6 owl-carousel">
                    <Box:Image runat="server" ID="Image3" PublicId="77" TagaClass="item" />

                </div>
            </div>
            <div class="col-lg-3 col-md-3 col-sm-12 col-12 zero-padding" style="text-align: center;">
                <Info:Info runat="server" ID="Info4" PublicId="26" />
            </div>
        </div>
    </div>
    <div class="container showcases-container">
        <Box:Box runat="server" ID="Box1" PlaceId="6" PublicInfoId="40" CssClass="col-lg-5 col-md-5 col-sm-5 col-12 zero-padding why-novintech-banner-container" OwlClass="owl-2 owl-carousel" VideoClass="why-novintech-banner2 diff" RowClass="row showcase-slides" />

    </div>
    <br>
    <br>
    <div class="container-blue">
        <div class="container articles-container">
            <img src="Themes/Temp226/assets/images/icons/Rectangle-13.png" alt="" width="120" class="design-images">
            <img src="Themes/Temp226/assets/images/icons/Rectangle-13.png" alt="" width="120" class="design-images">
            <img src="Themes/Temp226/assets/images/icons/Rectangle-13.png" alt="" width="120" class="design-images">
            <img src="Themes/Temp226/assets/images/icons/Rectangle-13.png" alt="" width="120" class="design-images">
            <Info:Info runat="server" ID="Info9" PublicId="53" />
            <br>
            <div class="row">
                <Box:Box runat="server" ID="Box2" PlaceId="4" />

            </div>
        </div>
    </div>
    <div class="container">
        <h3 class="ordibehesht-font d-flex section-heading"><span style="margin-left: 1rem;">
            <img
                src="Themes/Temp226/assets/images/icons/archive.png" width="30" alt=""></span>
            آرشیو آخرین پروژه ها</h3>
        <br>
        <div class="triple-photos-container">
            <div
                style="width: 100%; height: 150px; background-image: url(Themes/Temp226/assets/images/pattern-copy-6.png); background-size: auto 100%; background-repeat: repeat; background-color: #002250;">
                <!-- Background   -->
            </div>
            <div class="owl-3 owl-carousel">
                <Box:Image runat="server" ID="Image" PublicId="74" Cssclass="temp226Image" />

            </div>

        </div>
    </div>
    <div class="container">
        <h3 class="ordibehesht-font d-flex section-heading brands-heading"><span style="margin-left: 1rem;">
            <img
                src="Themes/Temp226/assets/images/icons/collaboration.png" width="40" alt=""></span> افتخار همکاری با برندهای
                معتبر</h3>
        <br>
        <br>
        <div class="owl-5 owl-carousel">
            <Box:Image runat="server" ID="Image1" PublicId="75" Cssclass="BrandImage" CustomDesign="1" />

        </div>
    </div>
    <br>
    <br>
    <br>
    <div class="container-blue">
        <div class="container">
            <div class="managers-container" style="background-color: #002250; padding-top: 2rem;">
                <h3 class="ordibehesht-font d-flex text-white"
                    style="font-size: 3rem; justify-content: center; align-items: center; margin-bottom: 4rem;">
                    <span style="margin-left: 1rem;">
                        <img src="Themes/Temp226/assets/images/icons/managers.png" alt=""
                            width="30"></span>
                    مدیران شرکت نوین تکنیک</h3>
                <br>
                <br>
                <div class="owl-4 owl-carousel">
                    <Box:Image runat="server" ID="Image2" PublicId="76" ShowTitle="true" Cssclass="managers-div" TagaClass="nodecore" />

                </div>
                <img src="Themes/Temp226/assets/images/Layer-10-copy-6.png" alt="" class="width-full design-image">
            </div>
        </div>
    </div>
    <%-- </main>--%>
    <br />
    <br />
    <br />
    <br />
    <div class="modal fade" id="exampleModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title yekan-font" id="exampleModalLabel">مشاوره و معرفی</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <p class="yekan-font">جهت مشاوره و معرفی شماره تلفن همراه خود را ثبت نمایید</p>
                    <div id="divSuccess" style="display: none" class="alert alert-success">
                        <img src="/Themes/Admin/Image/tik-min.png" style="width: 17%" />
                        اطلاعات شما با موفقیت ثبت شد
                    </div>
                    <div id="divMobInf">

                        <input class="yekan-font number-input"   maxlength="11" onkeypress="return IsNumber(event)"  placeholder="09xx xxx xxxx" dir="ltr" name="" id="keywordSearch1" >
                         <input class="yekan-font number-submit-input2" type="button" onclick="onClick(this)" value="ثبت"  style="right: 21px !important;" />
                     

                    </div>
                </div>
              
            </div>
        </div>
    </div>
    <script>
        function onClick($this) {
            var val = $this.previousElementSibling.value;
            if (val == '') {
                alert('لطفا شماره موبایل خود را با فرمت صحیح وارد نمایید');
            } else {
                if (val != '' && val.match(/^09[0-9]{9}$/)) {
                    $.ajax({
                        type: 'POST', url: location.origin + '/WebMethods.aspx/SaveMobileInfo', data: '{"MobileNum":"' + val + '","URL":"' + window.location.href + '"}', contentType: 'application/json;charset=utf-8', dataType: 'json', success: function (data) {
                            if (data.d == '1') { $('#divMobInf').fadeOut(); $('#divSuccess').fadeIn(); }
                            else {
                               
                                alert('ثبت اطلاعات با خطا مواجه شد. در صورتیکه شماره شما قبلا در سیستم ثبت شده باشد امکان ثبت مجدد وجود ندارد');
                            }
                        }, error: function (error) { console.log(error); }
                    });
                }
                else {
                    alert('لطفا شماره موبایل خود را با فرمت صحیح وارد نمایید');
                }
            }
        }
         
        function isNumberKey(e) {
            var keycode;
            if (window.event) keycode = window.event.keyCode;
            else if (e) keycode = e.which;
            if (keycode > 31 && (keycode < 48 || keycode > 57))
                return false;
            return true;
        }
        $(document).ready(function () {

            $(".owl-1").owlCarousel({
                rtl: true,
                loop: true,
                margin: 10,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 1
                    },
                    1000: {
                        items: 1
                    }
                }
            });
            $(".owl-2").owlCarousel({
                rtl: true,
                loop: true,
                margin: 10,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 1
                    },
                    1000: {
                        items: 1
                    }
                }
            });
            $(".owl-3").owlCarousel({
                rtl: true,
                loop: true,
                margin: 10,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 2
                    },
                    1000: {
                        items: 3
                    }
                }
            });
            $(".owl-4").owlCarousel({
                rtl: true,
                loop: true,
                margin: 10,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 2
                    },
                    1000: {
                        items: 4
                    }
                }
            });
            $(".owl-5").owlCarousel({
                rtl: true,
                loop: true,
                margin: 10,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 2
                    },
                    1000: {
                        items: 4
                    }
                }
            });
            $(".owl-6").owlCarousel({
                rtl: true,
                loop: true,
                margin: 10,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 1
                    },
                    1000: {
                        items: 1
                    }
                }
            });

            $(".owl-1 .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45' style='fill: white;'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-2 .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45' style='fill: white;'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-3 .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='20' width='20' style='fill: white;'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-4 .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='20' width='20' style='fill: white;'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-5 .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='20' width='20' style='fill: white;'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $("[aria-label=Next]").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='20' width='20'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-6 .owl-next span").html("›");
        });
    </script>
      <%--<script>(new WOW).init();</script>--%>
    <script>
        $(window).load(function () { $(".sld img").length > 0 && $(".sld").nivoSlider({ pauseTime: 10e3 }) });

    </script>
</asp:Content>
