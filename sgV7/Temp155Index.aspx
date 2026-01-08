<%@ Page Title="" Language="C#" MasterPageFile="~/Temp155Master.master" AutoEventWireup="true" CodeFile="Temp155Index.aspx.cs" Inherits="Temp155Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad mt-15">
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-2 col-sm-2 col-xs-4 text-center brL">
                    <asp:HyperLink ID="HyperLink2" runat="server" CssClass="img-main" NavigateUrl='<%#Eval("Adress")  %>'>
                        <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive center-block"></asp:Image>
                        <span><%#Eval("Title")%></span>
                    </asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
       <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
</asp:Content>

