<%@ Page Title="" Language="C#" MasterPageFile="~/Temp116Master.master" AutoEventWireup="true" CodeFile="Temp116Index.aspx.cs" Inherits="Temp116Index" %>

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
    <%-- <link href="Themes/Temp116/css/normalize.css" rel="stylesheet" />
    <link href="Themes/Temp116/css/demo.css" rel="stylesheet" />--%>
    <link href="Themes/Temp116/css/set2.css" rel="stylesheet" />
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 noPad slider-home">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 noPad box-sh">
        <Image:Image runat="server" ID="Image1" PublicId="3" />
    </div>
    <div class="col-md-12 noPad box-sh">
        <div class="col-md-10 col-md-offset-1 text-center img-block">
            <Info:Info runat="server" ID="Info" PublicId="3" />
        </div>
        <div class="col-md-10 col-md-offset-1  img-block">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 grid">
                        <figure class="effect-apollo">
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive Image-block"></asp:Image>
                                <figcaption></figcaption>
                            </asp:HyperLink>
                        </figure>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
        <div class="col-md-10 col-md-offset-1">
            <Info:Info runat="server" ID="Info1" PublicId="8" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
        <div class="col-md-10 col-md-offset-1">
            <Info:Info runat="server" ID="Info2" PublicId="23" />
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

