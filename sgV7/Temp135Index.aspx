<%@ Page Title="" Language="C#" MasterPageFile="~/Temp135Master.master" AutoEventWireup="true" CodeFile="Temp135Index.aspx.cs" Inherits="Temp135Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%--<%@ Register Src="~/Module/MenuWithDescription.ascx" TagPrefix="MenuWithDescription" TagName="MenuWithDescription" %>--%>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/ModuleJs/carousellBrands/jquery.jcarousellite.js")%>' type="text/javascript"></script>



    <script src="Themes/Temp135/scripts/jssor.slider-21.1.6.mini.js"></script>
    <script type="text/javascript">
        jQuery(document).ready(function ($) {

            var jssor_1_options = {
                $AutoPlay: true,
                $SlideWidth: 1200,
                $Cols: 2,
                $Align: 100,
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
    <div class="col-md-12 noPad">
        <div id="jssor_1" style="position: relative; margin: 0 auto; top: 0px; left: 0px; width: 1400px; height: 350px; overflow: hidden; visibility: hidden;">
            <div data-u="slides" style="cursor: default; position: relative; top: 0px; left: 0px; width: 1400px; height: 350px; overflow: hidden;">
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div data-p="112.50" style="display: none;">
                            <asp:Image ID="Image1" data-u="image" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <span data-u="arrowleft" class="jssora13l" style="top: 0px; left: 30px; width: 40px; height: 50px;" data-autocenter="2"></span>
            <span data-u="arrowright" class="jssora13r" style="top: 0px; right: 30px; width: 40px; height: 50px;" data-autocenter="2"></span>
        </div>
    </div>
   <%-- <div class="col-md-12 noPad bg-black" data-spy="affix" data-offset-top="500" id="nav1">
        <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 noPad">
            <MenuWithDescription:MenuWithDescription runat="server" ID="MenuWithDescription" PublicId="5" />
        </div>
    </div>--%>
    <div class="col-md-12 noPad">
        <Info:Info runat="server" ID="Info2" PublicId="8" />
       <%-- <div class="col-md-8 col-sm-8 col-xs-8 pdr-0">
            <figure>
                <a href="#">
                    <img src="Themes/Temp135/images/ax1.jpg" class="img-responsive-135" />
                </a>
            </figure>
        </div>
        <div class="col-md-4 col-sm-4 col-xs-4 pdl-0 pdr-0">
            <figure>
                <a href="#">
                    <img src="Themes/Temp135/images/shop%2002.jpg" class="img-responsive-135" />
                </a>
            </figure>
        </div>
        <div class="col-md-4 col-sm-4 col-xs-4 pdr-0">
            <figure>
                <a href="#">
                    <img src="Themes/Temp135/images/ax3.jpg" class="img-responsive-135" />
                </a>
            </figure>
            <figure>
                <a href="#">
                    <img src="Themes/Temp135/images/ax3.jpg" class="img-responsive-135" />
                </a>
            </figure>
        </div>
        <div class="col-md-8 col-sm-8 col-xs-8 pdl-0 pdr-0">
            <figure>
                <a href="#">
                    <img src="Themes/Temp135/images/ax1.jpg" class="img-responsive-135" />
                </a>
            </figure>
        </div>--%>
    </div>

    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
        <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="4" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <Box:Box runat="server" ID="Box" PlaceId="5" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <Box:Box runat="server" ID="Box1" PlaceId="4" />
    </div>
   
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
     <div class="col-md-12 col-sm-12 col-xs-12 gray">
        <Info:Info runat="server" ID="Info1" PublicId="23" />
    </div>
    <script type="text/javascript">
        (new WOW).init();
    </script>



</asp:Content>

