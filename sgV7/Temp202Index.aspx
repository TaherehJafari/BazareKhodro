<%@ Page Title="" Language="C#" MasterPageFile="~/Temp202Master.master" AutoEventWireup="true" CodeFile="Temp202Index.aspx.cs" Inherits="Temp202Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Films.ascx" TagPrefix="Box" TagName="Films" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
       <link href="Themes/Temp201/css/effect.css" rel="stylesheet" />

    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<style>  div.cartButton {position: unset!important;
        }</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row">
        <div class="col-md-10  col-md-offset-1 col-sm-12 col-xs-12 noPad">
            <div class="col-md-8 col-sm-8 col-xs-12 slider-home pd-15 H-same" style="height: 279px!important;">
                <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 pd-15 H-same">
                <div class="col-md-12 noPad blocktop">
                 <%--   <Image:Image runat="server" ID="Image1" PublicId="3" />--%>
                   <Info:Info runat="server" ID="Info4" PublicId="8" />
                </div>
              
               
            </div>
        </div>
    </div>
      <div class="row">
            <div class="col-md-12   col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info5" PublicId="3" />
        </div>
          
             <div class="col-md-12 col-sm-12 col-xs-12">
        <div class="row">
            <Info:Info runat="server" ID="Info9" PublicId="23" />
          
      </div>
    </div>
          <div class="col-md-12 col-sm-12 col-xs-12">
        <div class="row">
            <Info:Info runat="server" ID="Info2" PublicId="24" />
          
      </div>
         
    </div>
          <div class="col-md-12 col-sm-12 col-xs-12 ">
            <Info:Info runat="server" ID="Info3" PublicId="26" />

        </div>
            <div class="col-md-12 col-sm-12 col-xs-12 ">
            <Info:Info runat="server" ID="Info1" PublicId="25" />

        </div>
         
            <div class="col-md-12 col-sm-12 col-xs-12 ">
            <Info:Info runat="server" ID="Info6" PublicId="27" />

        </div>
             <div class="col-md-12 col-sm-12 col-xs-12 ">
            <Info:Info runat="server" ID="Info7" PublicId="39" />

        </div>
            <div class="col-md-12 col-sm-12 col-xs-12 ">
            <Info:Info runat="server" ID="Info8" PublicId="40" />

        </div>
          <%-- <div class="col-md-12 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info2" PublicId="3" />
        </div>--%>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider({ effect: 'fade' });
            }
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () { $(".H-same").responsiveEqualHeightGrid() });
    </script>

</asp:Content>

