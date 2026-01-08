<%@ Page Title="" Language="C#" MasterPageFile="~/Temp139Master.master" AutoEventWireup="true" CodeFile="Temp139Index.aspx.cs" Inherits="Temp139Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="Box" TagName="Concert_Event" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="Box" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="ImageWithTimer" TagName="ImageWithTimer" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
   <%-- <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />--%>


</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container mg-h2">
        <div class="col-md-3 col-sm-4 col-xs-12 bg-black noPad mb-5">
            <h4 class="text-center">اشتراک در خبرنامه</h4>
            <Newsletter:Newsletter runat="server" ID="Newsletter" />
        </div>
        <div class="col-md-9 col-sm-8 col-xs-12 slider-home">
           <%-- <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider sld">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>--%>
            <ImageWithTimer:ImageWithTimer runat="server" ID="ImageWithTimer1" PublicId="1" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load" style="padding: 15px">
            <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
        </div>
        <div class=" col-md-12 col-sm-12 col-xs-12 mainConcert noPad content">
            <h2 class="text-center dark-gray">لیست برنامه ها</h2>
            <Box:Concert_Event runat="server" ID="Concert_Event" ShowMainPage="true" />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad main-info">
            <h2 class="text-center dark-gray">رویدادها</h2>
            <Info:Info runat="server" ID="Info" PublicId="3" />
        </div>
        <div class=" col-md-12 col-sm-12 col-xs-12 mainConcert noPad">
            <h2 class="text-center dark-gray">اسپانسر ها</h2>
            <Box:BrandsSlider runat="server" ID="BrandsSlider" PublicId="4" />
        </div>
        <div class=" col-md-12 col-sm-12 col-xs-12 noPad ">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad yebg noPad">
        <div class="container">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-3 col-xs-3 hover08">
                        <figure>
                            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <asp:Image ID="Image1" runat="server" CssClass="block-img" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                                <p class="img-txt">
                                    <%#Eval("Title")%>
                                </p>
                            </asp:HyperLink>
                        </figure>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <script>
        loader = function () { $(".load").show(), $(".content").hide(), $(window).load(function () { $(".load").hide(), $(".content").show() }) }, loader();
    </script>
    <script>
        $(window).load(function () { $(".sld img").length > 0 && $(".sld").nivoSlider() });
    </script>
    <script>
        (new WOW).init();
    </script>

</asp:Content>

