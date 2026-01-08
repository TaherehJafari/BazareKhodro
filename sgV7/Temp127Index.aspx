<%@ Page Title="" Language="C#" MasterPageFile="~/Temp127Master.master" AutoEventWireup="true" CodeFile="Temp127Index.aspx.cs" Inherits="Temp127Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <img src="Themes/Temp127/images/home.jpg" style="position:fixed;right: 5px;z-index: 10;width: 8.5%;bottom: 70px;border-radius: 8px;"/>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdtb-40">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdtb-40">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdtb-40">
        <div class="col-md-3 col-sm-12 col-xs-12 slider-home1">
            <div class="slider-wrapper theme-default">
                <div id="slider1" class="nivoSlider">
                    <Image:Image runat="server" ID="Image2" PublicId="36" />
                </div>
            </div>
        </div>
        <div class="col-md-3 col-sm-12 col-xs-12 slider-home1">
            <div class="slider-wrapper theme-default">
                <div id="slider2" class="nivoSlider">
                    <Image:Image runat="server" ID="Image1" PublicId="29" />
                </div>
            </div>
        </div>
        <div class="col-md-3 col-sm-12 col-xs-12 slider-home1">
            <div class="slider-wrapper theme-default">
                <div id="slider3" class="nivoSlider">
                    <Image:Image runat="server" ID="Image3" PublicId="30" />
                </div>
            </div>
        </div>
        <div class="col-md-3 col-sm-12 col-xs-12 slider-home1">
            <div class="slider-wrapper theme-default">
                <div id="slider4" class="nivoSlider">
                    <Image:Image runat="server" ID="Image4" PublicId="37" />
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pdtb-40">
        <div class="text-center">
            <span style="font-size: 18pt;"><strong>آخرین اخبار</strong>
            </span>
            <br />
           
            <hr />
            <br />
        </div>
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                <div class="col-md-3 pdb-7">
                    <asp:HyperLink runat="server" ID="Url" CssClass="main-news">
                        <div class="news-img col-md-8 col-xs-12 col-sm-8 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="img-responsive main-img-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%#"~/Upload/News/Small/"+ Eval("Image") %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                        </div>                      
                        <div class="col-md-12 col-xs-12 col-sm-12 noPad">
                            <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="news-Date" Text='<%#Eval("CreatDate")%> '></asp:Label>
                        </div>
                         <div class="news-content col-md-12 col-xs-12 col-sm-12 noPad" style="color:#000;font-size: 16px;">
                            <asp:Label runat="server" ClientIDMode="Static" CssClass="news-Title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                        </div>
                        <div class="news-content col-md-12 col-xs-12 col-sm-12 noPad">
                            <asp:Label runat="server" ClientIDMode="Static" CssClass="news-Summary" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                        </div>
                    </asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>


    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        $(window).load(function () {
            $("#slider1,#slider2,#slider3,#slider4").nivoSlider({
                effect: 'fade',
                pauseTime: 3500,
            })
        });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

