<%@ Page Title="" Language="C#" MasterPageFile="~/Temp156Master.master" AutoEventWireup="true" CodeFile="Temp156Index.aspx.cs" Inherits="Temp156Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/BlogPostsSlide.ascx" TagPrefix="Image" TagName="BlogPostsSlide" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <link href="Themes/Temp142/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp142/scripts/lightslider.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row slider-home">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="row news-slider bg-DarkBlue white pd-15">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
            <Info:Info runat="server" ID="Info" PublicId="3" />
            <%--<div class="col-md-3">
                <img src="Themes/Temp156/images/Picture1-min.png" class="img-responsive" />

            </div>
            <div class="col-md-9">
            </div>--%>
        </div>
    </div>
    <div class="row text-center">
         <Info:Info runat="server" ID="Info3" PublicId="8" />
       <%-- <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnaill">
                <img src="Themes/Temp156/images/ax1-min.jpg" alt="" class="img-responsive" />
                <div class="caption">
                    <a href="#" class="h3">
                        <b>کلاس های پایه 2
                        </b>
                    </a>
                </div>
            </div>
        </div>
        <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnaill">
                <img src="Themes/Temp156/images/ax1-min.jpg" alt="" class="img-responsive" />
                <div class="caption">
                    <a href="#" class="h3">
                        <b>آزمون
                        </b>
                    </a>
                </div>
            </div>
        </div>
        <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnaill">
                <img src="Themes/Temp156/images/ax1-min.jpg" alt="" class="img-responsive" />
                <div class="caption">
                    <a href="#" class="h3">
                        <b>کلاس های پایه 1
                        </b>
                    </a>
                </div>
            </div>
        </div>--%>
    </div>
    <div class="row news-slider bg-DarkBlue white pd-15">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info1" PublicId="23" />
           <%-- <div class="col-md-4">
                <img src="Themes/Temp156/images/home.png" />
                <div class="inline">
                    <h3>آدرس</h3>

                </div>
            </div>--%>
            <%--<Image:BlogPostsSlide runat="server" ID="BlogPostsSlide" />--%>

        </div>
    </div>

    <div class="row bg-DarkBlue white pd-15">
        <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 text-center pd-15">
            <ul id="lightSlider">
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <li>
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive-slider"></asp:Image>
                                <span class="text-img">
                                    <%#Eval("Title")%>
                                </span>
                            </asp:HyperLink>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </div>
    </div>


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
     <script type="text/javascript">
         $(document).ready(function () {
             $("#lightSlider").lightSlider({
                 item: 4,
                 rtl: true,
                 controls: false,

             });
         });
    </script>
</asp:Content>

