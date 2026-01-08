<%@ Page Title="" Language="C#" MasterPageFile="~/Temp183Master.master" AutoEventWireup="true" CodeFile="Temp183Index.aspx.cs" Inherits="Temp183Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/Temp183/css/main.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <h3 class="title-h3">
            <span>دوره های آموزشی در حال شروع</span>
        </h3>
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-4 col-sm-4 col-xs-4 block1 text-center">
                    <div class="ih-item square colored effect6 from_top_and_bottom">
                        <div class="over">
                            <div class="img">
                                <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                            </div>
                            <div class="info">
                                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <h3><%#Eval("Title")%></h3>
                                </asp:HyperLink>

                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad bg-violet">
        <div class="col-md-12 col-sm-12 col-xs-12">
            <h3 class="title-h3">
                <span>نمونه جزوات و سی دی های آموزشی</span>
            </h3>
            <asp:Repeater ID="rpBrand" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-3 col-xs-6 block2 text-center">
                        <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive-block2"></asp:Image>
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <span class="text-img">
                                    <%#Eval("Title")%>
                                </span>
                        </asp:HyperLink>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
     <div class="col-md-12 col-sm-12 col-xs-12 home-box">
         <Box:Box runat="server" ID="Box" PlaceId="3" />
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

