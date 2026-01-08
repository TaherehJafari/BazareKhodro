<%@ Page Title="" Language="C#" MasterPageFile="~/Temp182Master.master" AutoEventWireup="true" CodeFile="Temp182Index.aspx.cs" Inherits="Temp182Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%--<%@ Register Src="~/Module/Concert_Event_TicketRate.ascx" TagPrefix="Concert" TagName="Concert_Event_TicketRate" %>--%>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Concert" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp182/scripts/grids.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />


</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad hidden-xs hidden-sm">
        <Concert:ImageWithTimer runat="server" PublicId="1" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home1 noPad visible-xs visible-sm">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="29" />
            </div>
        </div>
    </div>
   <%-- <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load" style="padding:15px">
        <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
    </div>--%>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad content">
        <div class="col-md-12 col-sm-12 col-xs-12 pd-5">
            <div class="col-md-5  col-sm-6  col-xs-5 pull-left div-Archives">
                <a href="ListConcert" class="Archives">آرشیو برنامه ها
                </a>
            </div>

            <div class="col-md-10 col-sm-10 col-xs-12 noPad main-list-concert content">
                <%--<Concert:Concert_Event_TicketRate runat="server" ID="Concert_Event_TicketRate" ShowMainPage="true" IsCoomingSong="false" />--%>
                <Box:Box runat="server" ID="Box" PlaceId="3" />
            </div>
			<div class="col-md-2 col-sm-2 col-xs-12 adv-img">
				<h4>تبلیغات</h4>
			   <Image:Image runat="server" ID="Image2" PublicId="4" />
			</div>
        </div>
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
   <%-- <script>
        loader = function () {
            $('.load').show();
            $('.content').hide();
            $(window).load(function () {
                $('.load').hide();
                $('.content').show();
            });
        }
        loader();
    </script>--%>
    <script type="text/javascript">
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>

    <script type="text/javascript">
        (new WOW).init();
    </script>





</asp:Content>

