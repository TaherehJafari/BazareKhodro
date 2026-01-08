<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductDetail_SimpleVersion2.ascx.cs" Inherits="Module_ProductDetail_SimpleVersion2" %>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="com" TagName="ProductsListOfCategories" %>
<%@ Register Src="~/Module/Favorites.ascx" TagPrefix="uc1" TagName="Favorites" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="img" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithCarouselbtn.ascx" TagPrefix="com" TagName="ImageWithCarouselbtn" %>

<%--<link href='<%= ResolveUrl("~/Themes/Temp226/assets/css/product.css")%>' rel="stylesheet" />--%>


<div class="container">
    <asp:HiddenField ID="hfProducerId" runat="server" ClientIDMode="Static" />
    <div class="row">
        <div class="col-lg-4 col-md-4 col-sm-12 col-12 title-cont">
            <div class="product-title-container">
                <h1 class="ordibehesht-font text-white">
                    <asp:Label ID="lblTitle" ClientIDMode="Static" runat="server"></asp:Label></h1>
            </div>
        </div>
        <div class="col-lg-8 col-md-8 col-sm-12 col-12 product-left-image">
            <img src="/Themes/Temp226/assets/product-images/product-left-image.png" alt="">
        </div>

    </div>
    <br>
    <br>
    <div class="row">
        <div class="col-lg-6 col-md-6 col-sm-12 col-12 product-slider">
             <asp:PlaceHolder id="plcimage" runat="server"></asp:PlaceHolder>
                <%--<com:ImageWithCarouselbtn runat="server" ID="ImageWithCarouselbtn" PublicId="13" FkId='<%#HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"] %>' />--%>
         
        </div>
        <div class="col-lg-6 col-md-6 col-sm-12 col-12 product-desc">
            <div class="desc-cont">
                <h2 class="desc-title ordibehesht-font">توضیحات محصول</h2>
                <br>
                <div class="desc-desc-cont">
                    <p class="yekan-font">
                        <asp:Label ID="lblDescription" ClientIDMode="Static" runat="server"></asp:Label>
                    </p>
                    <br>
                    <span class="red-border product">
                        <!-- Red Border -->
                    </span>
                </div>
            </div>

        </div>

    </div>
</div>
<br>
<br>
<asp:Literal ID="ltrDescription" runat="server"></asp:Literal>

<div id="divProsuctImage" runat="server">
    <div class="container">
        <div>
            <h2 class="ordibehesht-font products-slider d-flex"><span>
                <img src="/Themes/Temp226/assets/images/icons/Layer-19.png"
                    alt="" width="40"></span> <span class="comments-heading">با محصولات نوین تکنیک بهتر دیده
                        شوید </span><span>
                            <img src="/Themes/Temp226/assets/images/icons/Layer-19-reverse.png" alt="" width="40"></span>
            </h2>
        </div>
        <br>
        <div class="owl-2-product owl-carousel">
            <img:Image runat="server" ID="Image" Cssclass="nodecore"/>

        </div>
    </div>
   
</div>
 <br>
    <div class="container">
        <div class="row">
            <div class="col-lg-3 col-md-3 col-sm-3 col-3 pattern-bottom-1">
                <div class="product-title-container pattern-bottom-head">
                    <h3 class="ordibehesht-font text-white">اطلاعات بیشتر </h3>
                     
                </div>
            </div>
            <div class="col-lg-9 col-md-9 col-sm-9 col-9 product-left-image pattern-bottom">
                <img src="/Themes/Temp226/assets/product-images/pattern-bottom.png" alt="">
            </div>
           
              
        </div>
         <div class="desc-desc-cont moreInfo">
                    <p class="yekan-font">
                        <Info:Info runat="server" ID="Info4" PublicId="54" />
                    </p>
                    <br>
                  
                   
                </div>
    </div>
<br>
<div id="divRelated" runat="server" class="same-products">
    <div class="container">
        <div>
            <h2 class="ordibehesht-font text-white d-flex" style="align-items: center; margin-bottom: 2rem;">
                <span>
                    <img src="/Themes/Temp226/assets/images/icons/products.png" width="30" alt="">
                </span><span
                    style="margin: 0 1rem;">محصولات مرتبط </span><span>
                        <img
                            src="/Themes/Temp226/assets/product-images/Layer-7.png" height="40px" alt=""></span></h2>
        </div>
       
        <com:ProductsListOfCategories runat="server" ID="ProductsListOfCategories" />

    </div>
</div>
<%--<script src="/Themes/Temp226/assets/javascript/jquery-1.8.0.min.js"></script>--%>
 <script src="/Themes/Temp226/assets/javascript/scripts.js"></script>
<script src="/Themes/Temp226/owl-carousel-assets/owlcarousel/owl.carousel.min.js"></script>
<script>
    $(document).ready(function () {

        $(".owl-1-product").owlCarousel({
            rtl: true,
            loop: true,
            margin: 10,
            nav: false,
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

        var owl = $('.owl-1-product');
        owl.owlCarousel();
        // Go to the next item
        $('.btnprev').click(function () {
            owl.trigger('next.owl.carousel');
        })
        // Go to the previous item
        $('.btnnext').click(function () {
            // With optional speed parameter
            // Parameters has to be in square bracket '[]'
            owl.trigger('prev.owl.carousel', [300]);
        })

        $(".owl-2-product").owlCarousel({
            rtl: true,
            loop: false,
            margin: 50,
            nav: true,
            responsive: {
                0: {
                    items: 1
                },
                600: {
                    items: 1
                },
                1000: {
                    items: 3
                }
            }
        });

        $(".owl-2-product .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
        $(".owl-2-product .owl-next span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z' id='mainIconPathAttribute'></path></svg>");

        $(".owl-3-product").owlCarousel({
            rtl: true,
            loop: false,
            margin: 40,
            nav: true,
            responsive: {
                0: {
                    items: 1
                },
                600: {
                    items: 1
                },
                1000: {
                    items: 4
                }
            }
        });

        $(".owl-3-product .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
        $(".owl-3-product .owl-next span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z' id='mainIconPathAttribute'></path></svg>");

        $(".owl-4-product").owlCarousel({
            rtl: true,
            loop: false,
            margin: 40,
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

        $(".owl-4-product .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
        $(".owl-4-product .owl-next span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z' id='mainIconPathAttribute'></path></svg>");

        $(".product-img-container img").click(() => {
            $(".zoomin-product-imgs").css("display", "block");
            $("body").css("overflow", "hidden");
        })

        $(".close-zoomin").click(() => {
           
            $(".zoomin-product-imgs").css("display", "none");
            $("body").css("overflow", "auto");
        })
    });
</script>
