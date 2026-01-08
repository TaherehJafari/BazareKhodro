<%@ Page Title="" Language="C#" MasterPageFile="~/Temp119Master.master" AutoEventWireup="true" CodeFile="Temp119Index.aspx.cs" Inherits="Temp119Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-1 col-xs-2 col-sm-1 navbar-left">
        <ul class="breadcrumbtt">
            <li><a href="#">
                <img src="/Themes/Temp119/images/icon.png" class="icon-left wow tada" data-wow-iteration="infinite" data-wow-duration="2s" />
                <span class="txt-hide">ثبت سفارش شیرینی</span>
            </a>
            </li>
        </ul>
    </div>
    <div class="col-md-12 noPad slider-home">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 relative">
        <h2 class="text-center mt-0">
            <Info:Info runat="server" ID="Info" PublicId="3" />
        </h2>
    </div>
    <div class="col-md-12 img-div">
        <div class="col-md-8 col-md-offset-2">
            <asp:Repeater ID="rpImageSmall" runat="server">
                <ItemTemplate>
                    <div class="product-item col-md-4">
                        <div class="content-img-box">
                            <div class="show_image">
                                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                    <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive"></asp:Image>
                                </asp:HyperLink>
                            </div>
                            <div class="img-box-title">
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                        <%#Eval("Title")%>
                                </asp:HyperLink>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1">
        <Box:Box runat="server" ID="Box" PlaceId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>


</asp:Content>

