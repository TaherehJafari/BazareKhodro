<%@ Page Title="" Language="C#" MasterPageFile="~/Temp137Master.master" AutoEventWireup="true" CodeFile="Temp137Index.aspx.cs" Inherits="Temp137Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="Box" TagName="Concert_Event" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />


</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
     <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load" style="padding:15px">
        <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
    </div>
  <div class=" col-md-10 col-md-offset-1 col-sm-12 col-xs-12 mainConcert content">
      <Box:Concert_Event runat="server" ID="Concert_Event"  IsSumeryDate="true" ShowMainPage="true"  />
  </div>

    <div class=" col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
     <script>
         loader = function () { $(".load").show(), $(".content").hide(), $(window).load(function () { $(".load").hide(), $(".content").show() }) }, loader();
    </script>
     <script>
         $(window).load(function () { $(".sld img").length > 0 && $(".sld").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

