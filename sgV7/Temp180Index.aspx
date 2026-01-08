<%@ Page Title="" Language="C#" MasterPageFile="~/Temp180Master.master" AutoEventWireup="true" CodeFile="Temp180Index.aspx.cs" Inherits="Temp180Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Concert_ListHall.ascx" TagPrefix="Box" TagName="Concert_ListHall" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
     <link href="Themes/Temp180/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp180/scripts/lightslider.js")%>' type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad">
            <h3 class="text-center pdb-15"><span class="brb-blue">خدمات ویژه</span></h3>
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-2 col-sm-4 col-xs-6 block1 text-center">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                        <span><%#Eval("Title")%></span>                        
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout noPad">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
     <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>
   <%-- <div class="col-md-12 col-sm-12 col-xs-12 pd-15 bg-gray">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">          
             <div class="col-md-6 col-sm-6 col-xs-12 right-box main-height">
                 <Box:Box runat="server" ID="Box2" PlaceId="2"  />
             </div>
             <div class="col-md-6 col-sm-6 col-xs-12 left-box main-height">
                 <Box:Box runat="server" ID="Box1" PlaceId="1" />
             </div>
        </div>
    </div>--%>
     <div class="col-md-12 col-sm-12 col-xs-12 pd-15 brand">
        <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12">
              <h3 class="text-center pdb-15"><span class="brb-blue">تیم پزشکی ما</span></h3>
            <ul id="lightSlider">
                <asp:Repeater ID="rpBrand" runat="server">
                    <ItemTemplate>
                        <li>
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive-slider"></asp:Image>
                                <span class="text-img">
                                    <%#Eval("Title")%>
                                </span>
                            </asp:HyperLink>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout1 noPad">
        <Info:Info runat="server" ID="Info2" PublicId="23" />

    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $(document).ready(function () { $(".main-height .main-box").responsiveEqualHeightGrid() });
    </script>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
     <script type="text/javascript">
         $(document).ready(function () {
             $("#lightSlider").lightSlider({
                 item: 4,
                 rtl: true,
                 controls: false,

             });
         });
    </script>
</asp:Content>

