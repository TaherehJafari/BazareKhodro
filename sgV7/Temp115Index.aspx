<%@ Page Title="" Language="C#" MasterPageFile="~/Temp115Master.master" AutoEventWireup="true" CodeFile="Temp115Index.aspx.cs" Inherits="Temp115Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 noPad slider-home">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 img-block col-sm-12 col-xs-12">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 wow fadeInUp ">
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                            <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive Image"></asp:Image>
                        </asp:HyperLink>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 pdt-20 img-block">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <div class="col-md-8 mb-20 col-sm-12 col-xs-12">
                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
            <div class="col-md-4 col-sm-12 col-xs-12 main-newsletter">
                <h3>عضویت در خبرنامه
                </h3>
                <Newsletter:Newsletter runat="server" ID="Newsletter" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <Box:Box runat="server" ID="Box" PlaceId="5" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
           <%-- <div class="col-md-3">
                <img src="Themes/Temp115/images/لیبل.png" class="img-responsive" />
                <p class="titr">پرفروش ترین محصولات</p>
            </div>--%>
            <Box:Box runat="server" ID="Box1" PlaceId="4" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

