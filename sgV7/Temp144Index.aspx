<%@ Page Title="" Language="C#" MasterPageFile="~/Temp144Master.master" AutoEventWireup="true" CodeFile="Temp144Index.aspx.cs" Inherits="Temp144Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src="Themes/Temp144/scripts/jssor.slider-21.1.6.mini.js"></script>
    <script type="text/javascript">
        jQuery(document).ready(function ($) {

            var jssor_1_options = {
                $AutoPlay: false,
                $SlideWidth: 1000,
                $Cols: 2,
                $Align: 200,
                $ArrowNavigatorOptions: {
                    $Class: $JssorArrowNavigator$
                },
                $BulletNavigatorOptions: {
                    $Class: $JssorBulletNavigator$
                }
            };

            var jssor_1_slider = new $JssorSlider$("jssor_1", jssor_1_options);

            //responsive code begin
            //you can remove responsive code if you don't want the slider scales while window resizing
            function ScaleSlider() {
                var refSize = jssor_1_slider.$Elmt.parentNode.clientWidth;
                if (refSize) {
                    refSize = Math.min(refSize, 1600);
                    jssor_1_slider.$ScaleWidth(refSize);
                }
                else {
                    window.setTimeout(ScaleSlider, 30);
                }
            }
            ScaleSlider();
            $(window).bind("load", ScaleSlider);
            $(window).bind("resize", ScaleSlider);
            $(window).bind("orientationchange", ScaleSlider);
            //responsive code end
        });

    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad mt-20">
        <ImageSmallTitl:ImageSmallTitl runat="server" ID="ImageSmallTitl" PublicId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div id="jssor_1" style="position: relative; margin: 0 auto; top: 0px; left: 0px; width: 1400px; height: 400px; overflow: hidden; visibility: hidden;">
            <div data-u="slides" style="cursor: default; position: relative; top: 0px; left: 0px; width: 1400px; height: 400px; overflow: hidden;">
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div data-p="112.50" style="display: none;" class="baner-jsor">
                            <asp:Image ID="Image1" data-u="image" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                            <span class="text-baner"><%#Eval("Title")%></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <span data-u="arrowleft" class="jssora13l" style="top: 0px; left: 30px; width: 40px; height: 50px;" data-autocenter="2"></span>
            <span data-u="arrowright" class="jssora13r" style="top: 0px; right: 30px; width: 40px; height: 50px;" data-autocenter="2"></span>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 mtb-20">
        <Info:Info runat="server" ID="Info" PublicId="3" />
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

