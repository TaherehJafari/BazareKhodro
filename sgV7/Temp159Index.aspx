<%@ Page Title="" Language="C#" MasterPageFile="~/Temp159Master.master" AutoEventWireup="true" CodeFile="Temp159Index.aspx.cs" Inherits="Temp159Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/FilmsList_Play.ascx" TagPrefix="Info" TagName="FilmsList_Play" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
 <%--   <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>--%>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  
      <div class="row">
         <Info:Info runat="server" ID="Info3" PublicId="3" />
          <Info:FilmsList_Play runat="server" ID="FilmsList_Play" Start="0" Top="4" />
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script>(new WOW).init();</script>
  <%--  <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>--%>
</asp:Content>

