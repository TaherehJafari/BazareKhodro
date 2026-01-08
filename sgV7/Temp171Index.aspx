<%@ Page Title="" Language="C#" MasterPageFile="~/Temp171Master.master" AutoEventWireup="true" CodeFile="Temp171Index.aspx.cs" Inherits="Temp171Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>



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
    <div class="col-md-12 col-sm-12 col-xs-12 bg-main">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 br-radus">
            <h3>انواع سنگ قبر
            </h3>
            <img src="Themes/Temp171/images/hed-min.png" class="img-responsive" style="margin: 0 auto" />
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-3 col-xs-6 block1">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                        <div class="title">
                            <%#Eval("Title")%>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 home-box">
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>
         <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 br-radus">
            <h3>سنگ ها
            </h3>
            <img src="Themes/Temp171/images/hed-min.png" class="img-responsive" style="margin: 0 auto" />
            <asp:Repeater ID="rpImage1" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-3 col-xs-6 block2">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                        <div class="title">
                            <%#Eval("Title")%>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
         <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 br-Noradus">
            <h3>انتخاب اشعار
            </h3>
            <img src="Themes/Temp171/images/hed-min.png" class="img-responsive" style="margin: 0 auto" />
            <asp:Repeater ID="rpImage2" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-3 col-xs-6 block3">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                        <div class="title">
                            <%#Eval("Title")%>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-black noPad">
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

