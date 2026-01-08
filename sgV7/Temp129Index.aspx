<%@ Page Title="" Language="C#" MasterPageFile="~/Temp129Master.master" AutoEventWireup="true" CodeFile="Temp129Index.aspx.cs" Inherits="Temp129Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/ModuleCss/infoRepeat.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/ModuleJs/infoRepeat.js")%>' type="text/javascript"></script>

    <script type="text/javascript">
        $(document).ready(function () { $(".ul-fade").list_ticker({ speed: 4000, effect: "fade" }); });
    </script>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <div class="col-md-12 noPad topnews">
            <div class="col-md-2 latest">
                <span>آخرین اخبار :</span>
            </div>

            <ul id="fade" class="ul-fade">
                <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" ID="Url" CssClass="title-news">
                            <li class="col-md-10 pdtb-15 ">
                                <h4 class="col-md-10 noPad">
                                    <asp:Label runat="server" ClientIDMode="Static" CssClass="lblNewsSummaryTitle" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                </h4>
                                <div class="date-news col-md-2 text-left noPad">
                                    <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="post_day" Text='<%#Eval("CreatDate")%> '></asp:Label>
                                </div>
                            </li>
                        </asp:HyperLink>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
        <div class="row">
            <%-- <div class="col-md-4 col-sm-4" style="padding: 0 15px 0 5px">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-4 pd-5">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-4 pd-5">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4" style="padding: 0 5px 0 15px">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>       
            <div class="col-md-2 col-sm-4" style="padding: 0 15px 0 5px">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-4 pd-5">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4 pd-5">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4" style="padding: 0 5px 0 15px">
                <div class="col-md-12 col-sm-12 noPad block1">
                    <div class="show_image">
                        <a href="#">
                            <img src="Themes/Temp129/images/slide02.jpg" class="block-img" />
                        </a>
                    </div>
                    <div class="title">
                        دیجیتال - کف                             
                    </div>
                </div>
            </div>--%>
            <Info:Info runat="server" ID="Info" PublicId="3" />

        </div>

        <div class="row pdtb-40">
            <Info:Info runat="server" ID="Info1" PublicId="8" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="4" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>

    </div>
    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>


    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

