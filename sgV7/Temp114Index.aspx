<%@ Page Title="" Language="C#" MasterPageFile="~/Temp114Master.master" AutoEventWireup="true" CodeFile="Temp114Index.aspx.cs" Inherits="Temp114Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/BlogPostSlider.ascx" TagPrefix="BlogPostSlider" TagName="BlogPostSlider" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container-fluid top-img ">
        <div class="col-md-7 col-md-offset-1 pd-55">
            <Info:Info runat="server" ID="Info1" PublicId="3" />
        </div>
        <div class="col-md-3 noPad slider-home">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="col-md-10 col-md-offset-1 main-block">
            <div class="col-md-9">
                <Info:Info runat="server" ID="Info" PublicId="23" />
            </div>
            <div class="col-md-3">
                <Image:Image runat="server" ID="Image1" PublicId="3" />
            </div>
        </div>
    </div>
    <div class="container-fluid noPad">
        <div class=" Middle-img">
            <Info:Info runat="server" ID="Info2" PublicId="24" />
        </div>
    </div>
    <div class="container-fluid pd-30">
        <div class="col-md-10 col-md-offset-1">
            <BlogPostSlider:BlogPostSlider runat="server" ID="BlogPostSlider" />
        </div>
    </div>
    <div class="col-md-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $(window).load(function () {
            $('#slider').nivoSlider();
        });
    </script>

</asp:Content>

