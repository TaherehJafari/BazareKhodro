<%@ Page Title="" Language="C#" MasterPageFile="~/Temp134Master.master" AutoEventWireup="true" CodeFile="Temp134Index.aspx.cs" Inherits="Temp134Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' async type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' async type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />


</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
         <h1 class="h-title">
			<Info:Info runat="server" ID="Info1" PublicId="23" />
		</h1>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad img-home">
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-2 col-sm-3 col-xs-6">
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
    <div class="col-md-12 col-sm-12 col-xs-12 callout">
        <Info:Info runat="server" ID="Info" PublicId="3" /> 
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
<%--        <Box:Box runat="server" ID="Box" PlaceId="3" ColumCount="6" ColumCss="2" />--%>
    </div>
   <%-- <div class="col-md-12 two-slide">
        <div class="col-md-5 col-md-offset-1 col-sm-6 col-xs-12">
            <div class="slider-wrapper theme-default slides">
                <div id="slider" class="nivoSlider sld">
                    <Image:Image runat="server" ID="Image2" PublicId="29" />
                </div>
            </div>
        </div>
        <div class="col-md-5 col-sm-6 col-xs-12">
            <div class="slider-wrapper theme-default slides">
                <div id="slider" class="nivoSlider sld">
                    <Image:Image runat="server" ID="Image3" PublicId="30" />
                </div>
            </div>
        </div>
    </div>--%>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
         <Info:Info runat="server" ID="Info2" PublicId="8" /> 
    </div>
    <div class=" col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(window).load(function () { $(".sld").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

