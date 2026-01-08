<%@ Page Title="" Language="C#" MasterPageFile="~/Temp146Master.master" AutoEventWireup="true" CodeFile="Temp146Index.aspx.cs" Inherits="Temp146Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Template/Js/jssorSliderNew.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp146/css/set.css" rel="stylesheet" />
    <link href="Themes/Template/css/jssorSlider.css" rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
    </div>
    <%-- <div class="col-md-12 col-sm-12 col-xs-12 slider-home1 noPad visible-xs visible-sm">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="29" />
            </div>
        </div>
    </div>--%>
    <div class="col-md-12 col-sm-12 col-xs-12 callout noPad">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 text-center noPad">
        <div id="rootwizard">
            <ul>
                <li>
                    <a href="https://rooyaketab.com/ListProduct/95">
                        <p class="label">مرحله 1</p>
                        <p>انتخاب کتاب</p>
                    </a>
                </li>
                <li>
                    <a href="#">
                         <p class="label">مرحله 2</p>
                        <p>افزودن به سبد خرید</p>

                    </a>

                </li>
                <li>
                    <a href="https://rooyaketab.com/ProductOrder.aspx">
                         <p class="label">مرحله 3</p>
                        <p>تکمیل اطلاعات وپرداخت</p>

                    </a>

                </li>
                <li>
                    <a href="#">
                         <p class="label">مرحله 4</p>
                        <p>دریافت کدهدیه</p>

                    </a>

                </li>
                <li>
                    <a href="https://rooyaketab.com/ListConcert">
                          <p class="label">مرحله 5</p>
                        <p>انتخاب سانس برنامه</p>

                    </a>

                </li>
                <li>
                    <a href="#">
                          <p class="label">مرحله 6</p>
                        <p>انتخاب جایگاه وصندلی</p>
                    </a>

                </li>
                <li>
                    <a href="#">
                          <p class="label">مرحله 7</p>
                        <p>دریافت فایل بلیت</p>
                    </a>

                </li>
            </ul>
        </div>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Box:Box runat="server" ID="Box" PlaceId="3" ColumCount="6" ColumCss="2" />
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-6 col-sm-6 col-xs-6 noPad img-book">
            <div class="grid">
                <figure class="effect-oscar">
                    <Image:Image runat="server" ID="Image" PublicId="3" />

                    <figcaption>
                        <Image:Image runat="server" ID="Image2" PublicId="3" />
                    </figcaption>
                </figure>
            </div>
        </div>
        <div class="col-md-6 col-sm-6 col-xs-6 noPad img-book">
            <div class="grid">
                <figure class="effect-oscar">
                    <Image:Image runat="server" ID="Image3" PublicId="17" />

                    <figcaption>
                        <Image:Image runat="server" ID="Image4" PublicId="17" />
                    </figcaption>
                </figure>
            </div>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 mtb-25">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>






    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    
  




    <script type="text/javascript">
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

