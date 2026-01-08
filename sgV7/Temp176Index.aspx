<%@ Page Title="" Language="C#" MasterPageFile="~/Temp176Master.master" AutoEventWireup="true" CodeFile="Temp176Index.aspx.cs" Inherits="Temp176Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/BlogPostsSlide.ascx" TagPrefix="Image" TagName="BlogPostsSlide" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
   <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
     <script type="text/javascript">
         jQuery(function ($) {
             $('.col-md-3 .product-home').responsiveEqualHeightGrid();
         });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 pdtb-20">
        <Box:Box runat="server" ID="Box" PlaceId="5" />
    </div>
    <div class="callout">
    <div class="row news-slider  white ">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 ">
           <%-- <h2 class="h2-titr">
                محصولات 
            </h2>
            <div class="col-md-6 col-sm-6 col-xs-12">
                <div class="product-home">
                    <img src="Themes/Temp176/images/ax1-min.jpg" class="img-responsive-home" />
                    <div class="title-product-home">نرم افزار سنگبری</div>
                    <div class="content-product-home">این یک متن تست است</div>
                    <a href="#" class="link-product-home">دمو</a>
                </div>
            </div>--%>

            <Info:Info runat="server" ID="Info" PublicId="3" />

        </div>
    </div>

    <div class="row  noPad">
        <Info:Info runat="server" ID="Info2" PublicId="8" />
  

    <div class="row text-center pd-15">
         <Info:Info runat="server" ID="Info3" PublicId="23" />
       <%-- <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnaill">
                <img src="Themes/Temp176/images/ax1-min.jpg" alt="" class="img-responsive" />
                <div class="caption">
                    <a href="#" class="h3">
                        <b>کلاس های پایه 2
                        </b>
                    </a>
                </div>
            </div>
        </div>
        <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnaill">
                <img src="Themes/Temp176/images/ax1-min.jpg" alt="" class="img-responsive" />
                <div class="caption">
                    <a href="#" class="h3">
                        <b>آزمون
                        </b>
                    </a>
                </div>
            </div>
        </div>
        <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnaill">
                <img src="Themes/Temp176/images/ax1-min.jpg" alt="" class="img-responsive" />
                <div class="caption">
                    <a href="#" class="h3">
                        <b>کلاس های پایه 1
                        </b>
                    </a>
                </div>
            </div>
        </div>--%>
    </div>
  
      </div>
   <div class="row  white  brand">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 border-brandslider">
            <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="3" />
        </div>
    </div>
    <div class="row news-slider  white ">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 ">
            <Info:Info runat="server" ID="Info1" PublicId="24" />
        </div>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    </div>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
     <script type="text/javascript">
         $(document).ready(function () {
             $("#lightSlider").lightSlider({
                 item: 4,
                 rtl: true,
                 controls: false,

             });
         });
    </script>
</asp:Content>

