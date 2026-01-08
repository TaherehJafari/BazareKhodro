<%@ Page Title="" Language="C#" MasterPageFile="~/Temp140Master.master" AutoEventWireup="true" CodeFile="Temp140Index.aspx.cs" Inherits="Temp140Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Image" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
     <script src='<%= ResolveUrl("Themes/Temp140/scripts/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function (n) { n(".main-news .content").responsiveEqualHeightGrid() });
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad main-body">
        <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad top">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad sec2">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-2 col-sm-4 col-xs-6 hover">
                        <div class="show_image">
                            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <asp:Image ID="Image1" runat="server" CssClass="block-img" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                            </asp:HyperLink>
                        </div>
                        <div class="title">
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <%#Eval("Title")%>
                            </asp:HyperLink>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info" PublicId="3" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 callout">
            <Info:Info runat="server" ID="Info1" PublicId="8" />
        </div>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <Image:Box runat="server" ID="Box" PlaceId="3" />
        </div>

        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    </div>

    <script type="text/javascript">
        $(window).load(function () { $("#slider img").length > 0 && $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

