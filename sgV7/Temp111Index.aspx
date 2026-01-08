<%@ Page Title="" Language="C#" MasterPageFile="~/Temp111Master.master" AutoEventWireup="true" CodeFile="Temp111Index.aspx.cs" Inherits="Temp111Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="CategoryWithSubCategory" TagName="CategoryWithSubCategory" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/MenuMultiResponsive.ascx" TagPrefix="MenuMultiResponsive" TagName="MenuMultiResponsive" %>
<%@ Register Src="~/Module/Link.ascx" TagPrefix="Link" TagName="Link" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-2 H-menu">
        <div class="col-md-12 noPad H-menu">
            <CategoryWithSubCategory:CategoryWithSubCategory runat="server" ID="CategoryWithSubCategory" Type="4" />
        </div>
        <div class="col-md-12 noPad H-menu">
            <div class="panel panel-danger">
                <div class="panel-heading">
                    لینکستان
                </div>
                <div class="panel-body">
                    <Link:Link runat="server" ID="Link" />
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-10 noPad">
        <div class="col-md-12">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
        <div class="col-md-12 pd-25">
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>

        <div class="col-md-12 menu-bottom">
            <MenuMultiResponsive:MenuMultiResponsive runat="server" ID="MenuMultiResponsive" PublicId="3" />
        </div>
    </div>


    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $(window).load(function () {
            $('#slider').nivoSlider();
        });
    </script>

</asp:Content>

