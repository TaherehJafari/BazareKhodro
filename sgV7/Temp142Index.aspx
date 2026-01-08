<%@ Page Title="" Language="C#" MasterPageFile="~/Temp142Master.master" AutoEventWireup="true" CodeFile="Temp142Index.aspx.cs" Inherits="Temp142Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate.ascx" TagPrefix="Concert" TagName="Concert_Event_TicketRate" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Concert" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp142/scripts/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp142/css/lightslider.min.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Temp142/scripts/lightslider.js")%>' type="text/javascript"></script>

    <script type="text/javascript">
        jQuery(function ($) {
            $('.main-news .content').responsiveEqualHeightGrid();
        });
    </script>
    <style>
 
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load" style="padding:15px;display:none">
        <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad content" >
        <div class="col-md-12 col-sm-12 col-xs-12 bg-black" style="display: none">
            <div class="col-md-5 col-md-offset-1 col-sm-6 col-xs-7 pdtb-15">
                <h1 class="h1-belit">سامانه جامع رزرو بلیت
                </h1>
                <h3 class="h3-belit">سمینارها و همایش های کشور
                </h3>
            </div>
            <div class="col-md-5 col-sm-6 col-xs-5">
                <a style="display:none" href="ListConcert" class="Archives">آرشیو برنامه ها
                </a>
            </div>

            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad main-list-concert content">
                <Concert:Concert_Event_TicketRate runat="server" ID="Concert_Event_TicketRate" ShowMainPage="true" IsCoomingSong="false" />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 bg-black" style="display:none">
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad main-list-concert">
                <h3>برنامه های آینده</h3>
                <Concert:Concert_Event_TicketRate runat="server" ID="Concert_Event_TicketRate1" ShowMainPage="true" IsCoomingSong="true" />
            </div>
        </div>
    </div>
	  <div class="col-md-12 col-sm-12 col-xs-12 bg-image">
	    <Info:Info runat="server" ID="Info5" PublicId="3" /></div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 mb-1" style="display:none">
        <ul id="lightSlider">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <li>
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                            <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive"></asp:Image>
                            <span class="text-img">
                                <%#Eval("Title")%>
                            </span>
                        </asp:HyperLink>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
    </div>
   




    <div class="col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div> 
   
    <script>
        //$(document).ready(function () {

        //    $('.load').show(); // Show loading animation
        //    $('.content').hide(); // Hide content until loaded

        //    $(window).load(function () {

        //        $.ajax({
        //            post: "GET",
        //            url: "default.aspx" // File that you're loading

        //        }).done(function () {
        //            $('.load').hide(); // Hide loading animation
        //            $('.content').show(); // Show content

        //        });
        //    });
        //});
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
    <script type="text/javascript">
        (new WOW).init();
    </script>





</asp:Content>

