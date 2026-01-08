<%@ Page Title="" Language="C#" MasterPageFile="~/Temp168Master.master" AutoEventWireup="true" CodeFile="Temp168Index.aspx.cs" Inherits="Temp168Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="ImageWithTimer" TagName="ImageWithTimer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
   <%-- <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>--%>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row slider-home">
        <ImageWithTimer:ImageWithTimer runat="server" ID="ImageWithTimer1" PublicId="1" />
    </div>
    <div class="row noPad">
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-4 col-sm-4 col-xs-4 main-block">
                    <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                        <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                    </asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="row noPad">
        <Info:Info runat="server" ID="Info2" PublicId="3" />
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

