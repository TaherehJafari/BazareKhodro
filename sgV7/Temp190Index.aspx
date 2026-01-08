<%@ Page Title="" Language="C#" MasterPageFile="~/Temp190Master.master" AutoEventWireup="true" CodeFile="Temp190Index.aspx.cs" Inherits="Temp190Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/Temp190/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp190/scripts/lightslider.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 block">
         <Info:Info runat="server" ID="Info3" PublicId="8" />        
   <%--     <div class="col-md-4 col-sm-4 col-xs-4 block1">
            <figure>
                <a href="#">
                    <img src="Themes/Temp190/images/ax3.jpg" class="img-responsive-190" />
                </a>
            </figure>
            <figure>
                <a href="#">
                    <img src="Themes/Temp190/images/ax3.jpg" class="img-responsive-190" />
                </a>
            </figure>
        </div>
        <div class="col-md-4 col-sm-4 col-xs-4 block2">
            <figure>
                <a href="#">
                    <img src="Themes/Temp135/images/ax1.jpg" class="img-responsive-190" />
                </a>
            </figure>
        </div>
         <div class="col-md-4 col-sm-4 col-xs-4 block1">
            <figure>
                <a href="#">
                    <img src="Themes/Temp190/images/ax3.jpg" class="img-responsive-190" />
                </a>
            </figure>
            <figure>
                <a href="#">
                    <img src="Themes/Temp190/images/ax3.jpg" class="img-responsive-190" />
                </a>
            </figure>
        </div>--%>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Box:Box runat="server" ID="Box" PlaceId="5" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 block">
         <Info:Info runat="server" ID="Info4" PublicId="23" />
      <%--  <div class="col-md-8 col-sm-8 col-xs-8 block2">
            <figure>
                <a href="#">
                    <img src="Themes/Temp135/images/ax1.jpg" class="img-responsive-190" />
                </a>
            </figure>
        </div>
        <div class="col-md-4 col-sm-4 col-xs-4 block1">
            <figure>
                <a href="#">
                    <img src="Themes/Temp190/images/ax3.jpg" class="img-responsive-190" />
                </a>
            </figure>
            <figure>
                <a href="#">
                    <img src="Themes/Temp190/images/ax3.jpg" class="img-responsive-190" />
                </a>
            </figure>
        </div> --%>      
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Box:Box runat="server" ID="Box1" PlaceId="6" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Box:Box runat="server" ID="Box2" PlaceId="4" />
    </div>



    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

  
   <%--  <script type="text/javascript">
         $(document).ready(function () { $(".block2 .same-height").responsiveEqualHeightGrid() });
    </script>--%>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>

</asp:Content>

