<%@ Page Title="" Language="C#" MasterPageFile="~/Temp133Master.master" AutoEventWireup="true" CodeFile="Temp133Index.aspx.cs" Inherits="Temp133Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/ModuleJs/carousellBrands/jquery.jcarousellite.js")%>' type="text/javascript"></script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

  <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
   <div class="col-md-12 col-sm-12 col-xs-12 pd-30">
        <Box:Box runat="server" ID="Box" PlaceId="5" ColumCount="5" ColumCss="2" />            
    </div>    
    <div class="col-md-12 col-sm-12 col-xs-12  pd-30">
        <Box:Box runat="server" ID="Box1" PlaceId="4" ColumCount="5" ColumCss="2" />
        <a href="ListProduct" class="col-md-12 col-sm-12 col-xs-12 text-center">
            <span class="more-prod">مشاهده محصولات بیشتر</span>
        </a>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 img-hohme">
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-4 col-sm-4 col-xs-6">
                    <div class="col-md-12 col-sm-12 noPad block1">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                            <div class="title">
                                <%#Eval("Title")%>
                            </div>
                        </asp:HyperLink>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

   <div class=" col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

