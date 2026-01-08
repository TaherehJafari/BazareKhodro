<%@ Page Title="" Language="C#" MasterPageFile="~/Temp124Master.master" AutoEventWireup="true" CodeFile="Temp124Index.aspx.cs" Inherits="Temp124Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageSmallTitle.ascx" TagPrefix="ImageSmallTitle" TagName="ImageSmallTitle" %>
<%@ Register Src="~/Module/Login.ascx" TagPrefix="Login" TagName="Login" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad main-body">
        <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad top">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdt-15 sec2">
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div class="col-md-2 col-sm-4 hover">
                            <div class="show_image">
                                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                    <asp:Image ID="Image1" runat="server" CssClass="block-img" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                                </asp:HyperLink>
                            </div>
                            <div class="title">
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <%#Eval("Title")%>
                                </asp:HyperLink>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdt-15">

          <%--      <div class="row">
                    <div class="col-md-6">
                        <a href="#">
                            <img src="Themes/Temp124/images/pic.jpg" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-6">
                        <a href="#">
                            <img src="Themes/Temp124/images/pic.jpg" class="img-responsive pdt-15" />
                        </a>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-3">
                        <a href="#">
                            <img src="Themes/Temp124/images/small-pic.png" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-3">
                        <a href="#">
                            <img src="Themes/Temp124/images/small-pic.png" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-3">
                        <a href="#">
                            <img src="Themes/Temp124/images/small-pic.png" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-3">
                        <a href="#">
                            <img src="Themes/Temp124/images/small-pic.png" class="img-responsive pdt-15" />
                        </a>
                    </div>
                </div>--%>

                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad bottom">
            <div class="slider-wrapper theme-default">
                <div id="slider1" class="nivoSlider">
                    <Image:Image runat="server" ID="Image2" PublicId="29" />
                </div>
            </div>
        </div>
           <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    </div>

    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
     <script type="text/javascript">
         $(window).load(function () { $("#slider1").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

