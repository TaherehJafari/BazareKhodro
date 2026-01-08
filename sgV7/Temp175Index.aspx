<%@ Page Title="" Language="C#" MasterPageFile="~/Temp175Master.master" AutoEventWireup="true" CodeFile="Temp175Index.aspx.cs" Inherits="Temp175Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/ContactUsf.ascx" TagPrefix="ContactUsf" TagName="ContactUsf" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
 <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
         <div class="some-space">            
                <Info:Info runat="server" ID="Info" PublicId="3" />
          </div>
    </div>
   <%--<div class="row bg-green pd-15">
       <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-6 col-sm-6 col-xs-6 text-center block1">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block1-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
   </div>--%>
     <div class="slider-wrapper theme-default">
            <div id="slider1" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="3" />
            </div>
        </div>
    <div class="row pd-15">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
             <div class="col-md-6 col-sm-6 col-xs-12 right-box main-height">
                 <Box:Box runat="server" ID="Box" PlaceId="2" />
             </div>
             <div class="col-md-6 col-sm-6 col-xs-12 left-box main-height">
                 <Box:Box runat="server" ID="Box1" PlaceId="1" />
             </div>
        </div>
    </div>
    <div class="row callout">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>
    <div class="row pd-15">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad">
             <!-- <div class="col-md-9 col-sm-9 col-xs-12">
                <ContactUsf:ContactUsf runat="server" ID="ContactUsf" />
            </div> -->
            <div class="col-md-12 col-sm-12 col-xs-12">
                <Info:Info runat="server" ID="Info2" PublicId="23" />
            </div>
        </div>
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
</asp:Content>

