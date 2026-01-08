<%@ Page Title="" Language="C#" MasterPageFile="~/Temp167Master.master" AutoEventWireup="true" CodeFile="Temp167Index.aspx.cs" Inherits="Temp167Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="ImageWithTimer" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/ConcertEventShareItem.ascx" TagPrefix="Image" TagName="ConcertEventShareItem" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Image" TagName="Info" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <div class="row slider-home">
        <ImageWithTimer:ImageWithTimer runat="server" ID="ImageWithTimer1" PublicId="1" />
    </div>


     <div class="row content main-list-concert bg-black">
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad">
                <span class="list-program">برنامه های جاری</span>
            </div>
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad ">
                <Image:ConcertEventShareItem runat="server" ShowMainPage="true" ID="ConcertEventShareItem" />
            </div>        
    </div>
    <div class="row bg-black main-info">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad">
            <Image:Info runat="server" ID="Info" PublicId="3" />
        </div>
    </div>



    <div class="row">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script>
        loader = function () { $(".load").show(), $(".content").hide(), $(window).load(function () { $(".load").hide(), $(".content").show() }) }, loader();
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>





</asp:Content>

