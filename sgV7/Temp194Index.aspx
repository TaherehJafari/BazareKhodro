<%@ Page Title="" Language="C#" MasterPageFile="~/Temp194Master.master" AutoEventWireup="true" CodeFile="Temp194Index.aspx.cs" Inherits="Temp194Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Concert_SearchPanelMode1.ascx" TagPrefix="Concert_SearchPanelMode1" TagName="Concert_SearchPanelMode1" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <%--<script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="1" />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad searchTop search-home">
            <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 noPad categery-img">                
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div class="col-md-2">
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class="img-responsive Image"></asp:Image>
                                 <span class="text-img">
                                    <%#Eval("Title")%>
                                </span>
                            </asp:HyperLink>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 noPad text-center mt-5">
                <Concert_SearchPanelMode1:Concert_SearchPanelMode1 runat="server" ID="Concert_SearchPanelMode1" />
            </div>
        </div>
    </div>
  
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 main-box1">
            <Box:Box runat="server" ID="Box" PlaceId="3" />
        </div>
        <%--  <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad main-box1">
            <Box:Box runat="server" ID="Box1" PlaceId="6" />
        </div>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad main-box1">
            <Box:Box runat="server" ID="Box2" PlaceId="4" />
        </div>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad main-box1">
            <Box:Box runat="server" ID="Box3" PlaceId="8" />
        </div>--%>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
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

