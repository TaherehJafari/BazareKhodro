<%@ Page Title="" Language="C#" MasterPageFile="~/Temp173Master.master" AutoEventWireup="true" CodeFile="Temp173Index.aspx.cs" Inherits="Temp173Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
 
  <%--  <script src='<%= ResolveUrl("Themes/Temp173/scripts/fancybox/jquery-1.10.2.min.js")%>' type="text/javascript"></script>--%>
    <script src='<%= ResolveUrl("Themes/Temp173/scripts/fancybox/jquery.mousewheel.pack.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp173/scripts/fancybox/jquery.fancybox.pack.js")%>' type="text/javascript"></script>
    <link href="Themes/Temp173/scripts/fancybox/jquery.fancybox.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-4 col-sm-4 col-xs-4 text-center block1">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block1-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                        <div class="title">
                            <%#Eval("Title")%>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="row bg-black">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 ">
            <Info:Info runat="server" ID="Info" PublicId="3" />
        </div>
    </div>
    <div class="row">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
            <asp:Repeater ID="rpImage1" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-3 col-xs-6 text-center block1">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block1-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                        <div class="title">
                            <%#Eval("Title")%>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="row bg-black">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 ">
            <div class="col-md-8 col-sm-8 col-xs-12">
                <Box:Box runat="server" ID="Box" PlaceId="2" />
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12">
                <Box:Box runat="server" ID="Box2" PlaceId="1" />
            </div>
        </div>
    </div>
    <div class="row bg-white">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 ">
            <div class="col-md-4 col-sm-4 col-xs-12">
                <div class="col-md-12 col-xs-12 title-box">
                    <img src="Themes/Temp173/images/icon-min.png" />
                    <span>تقدیرنامه ها</span>
                </div>
                <asp:Repeater ID="rpImage2" runat="server">
                    <ItemTemplate>
                        <div class="col-md-6 col-sm-6 col-xs-6 block3">
                            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' CssClass="fancybox thumbnail" data-fancybox-group="gallery">
                                <asp:Image ID="Image1" runat="server" CssClass="img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                            </asp:HyperLink>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="col-md-8 col-sm-8 col-xs-12">
                <Box:Box runat="server" ID="Box1" PlaceId="3" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

     <script type="text/javascript">
         $(document).ready(function () {
             $('.fancybox').fancybox();
         });
        </script>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
</asp:Content>

