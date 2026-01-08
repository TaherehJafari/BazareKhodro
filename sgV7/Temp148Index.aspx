<%@ Page Title="" Language="C#" MasterPageFile="~/Temp148Master.master" AutoEventWireup="true" CodeFile="Temp148Index.aspx.cs" Inherits="Temp148Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageSmallTitle.ascx" TagPrefix="ImageSmallTitle" TagName="ImageSmallTitle" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Concert_Event_EventDay.ascx" TagPrefix="Concert" TagName="Concert_Event_EventDay" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="Concert" TagName="Concert_Event" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp148/scripts/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad main-body">
        <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad top">
            <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
            <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 pdt-15 sec2">
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div class="col-md-3 col-sm-3 col-xs-6 hover">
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
        <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load">
            <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 bg-black content">
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad">
               <%-- <Concert:Concert_Event_EventDay runat="server" ID="Concert_Event_EventDay" ShowMainPage="true" />--%>
                <Concert:Concert_Event runat="server" ID="Concert_Event" ShowMainPage="true" />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdt-15">

                <%--      <div class="row ">
                    <div class="col-md-6 col-sm-6 col-xs-6">
                        <a href="#">
                            <img src="Themes/Temp148/images/pic.jpg" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-6 col-sm-6 col-xs-6">
                        <a href="#">
                            <img src="Themes/Temp148/images/pic.jpg" class="img-responsive pdt-15" />
                        </a>
                    </div>
                </div>
                <div class="row height-300">
                    <div class="col-md-3 col-sm-3 col-xs-6">
                        <a href="#">
                            <img src="Themes/Temp148/images/small-pic.png" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-3 col-sm-3 col-xs-6">
                        <a href="#">
                            <img src="Themes/Temp148/images/small-pic.png" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-3 col-sm-3 col-xs-6">
                        <a href="#">
                            <img src="Themes/Temp148/images/small-pic.png" class="img-responsive pdt-15" />
                        </a>
                    </div>
                    <div class="col-md-3 col-sm-3 col-xs-6">
                        <a href="#">
                            <img src="Themes/Temp148/images/small-pic.png" class="img-responsive pdt-15" />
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

    <script>
        loader = function () {
            $('.load').show();
            $('.content').hide();
            $(window).load(function () {
                $('.load').hide();
                $('.content').show();
            });
        }
        loader();
    </script>
    <script type="text/javascript">
        $(window).load(function () { $("#slider1").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

