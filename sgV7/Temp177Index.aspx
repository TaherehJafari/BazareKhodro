<%@ Page Title="" Language="C#" MasterPageFile="~/Temp177Master.master" AutoEventWireup="true" CodeFile="Temp177Index.aspx.cs" Inherits="Temp177Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="Box" TagName="CategoryWithSubCategory" %>
<%@ Register Src="~/Module/CategoryMultiLevel.ascx" TagPrefix="CategoryMultiLevel" TagName="CategoryMultiLevel" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 pd-70">
        <div class="row">
            <div class="col-md-3 col-sm-4 col-xs-12 visible-lg visible-md visible-sm hidden-xs pd-15 H-same">
                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <asp:Repeater ID="rpImage" runat="server">
                        <ItemTemplate>
                            <div class="col-md-12 col-sm-12 block1 hover12">
                                <figure>
                                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                    <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                                </asp:HyperLink>
                                    </figure>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
            <div class="col-md-9 col-sm-8 col-xs-12 slider-home pd-15 H-same">
                <div class="slider-wrapper theme-default" style="height: 100% !important">
                    <div id="slider" class="nivoSlider sld">
                        <Image:Image runat="server" ID="Image" PublicId="1" />
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <CategoryMultiLevel:CategoryMultiLevel runat="server" ID="CategoryMultiLevel" />
        </div>
         <div class="row">
             <Box:Box runat="server" ID="Box" PlaceId="3" />
         </div>
        <div class="row brand">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 border-brandslider">
            <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="4" />

        </div>
    </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    </div>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider({ effect: 'fade' });
            }
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () { $(".H-same").responsiveEqualHeightGrid() });
    </script>

</asp:Content>

