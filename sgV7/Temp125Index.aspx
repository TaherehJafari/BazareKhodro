<%@ Page Title="" Language="C#" MasterPageFile="~/Temp125Master.master" AutoEventWireup="true" CodeFile="Temp125Index.aspx.cs" Inherits="Temp125Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Login.ascx" TagPrefix="Login" TagName="Login" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/SearchShop.ascx" TagPrefix="SearchShop" TagName="SearchShop" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <%--  <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad main-body">
        <div class="col-md-3 col-sm-12 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12 top-info">
                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh login-home">
                <Login:Login runat="server" ID="Login" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
                <div class="search-home">جستجو در سایت</div>
                <SearchShop:SearchShop runat="server" ID="SearchShop" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh main-newsletter">
                <h3>عضویت در خبرنامه
                </h3>
                <Newsletter:Newsletter runat="server" ID="Newsletter" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad box-sh">
                <Box:Box runat="server" ID="Box" PlaceId="2" />
            </div>
        </div>--%>
      <%--  <div class="col-md-9 col-sm-12 col-xs-12">--%>
            <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
                <div class="slider-wrapper theme-default">
                    <div id="slider" class="nivoSlider">
                        <Image:Image runat="server" ID="Image" PublicId="1" />
                    </div>
                </div>
            </div>
            <div class="col-md-6 col-sm-6 col-xs-7 pull-left info-baner">
                <div style="padding-right: 0" class="col-md-4 col-sm-4 col-xs-4  wow shake" data-wow-iteration="infinite" data-wow-duration="10s" data-wow-delay="0">
                    <a href="#">
                        <img src="Themes/Temp125/images/banner-pic1.png" class="img-responsive" />
                    </a>
                </div>
                <div style="padding-right: 0" class="col-md-4 col-sm-4 col-xs-4  wow shake" data-wow-iteration="infinite" data-wow-duration="10s" data-wow-delay="0.3s">
                    <a href="#">
                        <img src="Themes/Temp125/images/banner-pic2.png" class="img-responsive" />
                    </a>
                </div>
                <div style="padding-right: 0" class="col-md-4 col-sm-4 col-xs-4  wow shake" data-wow-iteration="infinite" data-wow-duration="10s" data-wow-delay="0.6s">
                    <a href="#">
                        <img src="Themes/Temp125/images/banner-pic3.png" class="img-responsive" />
                    </a>
                </div>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 pdt-15">
                <Image:Image runat="server" ID="Image1" PublicId="3" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 main-info">
                <Info:Info runat="server" ID="Info1" PublicId="8" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 main-info box-sh1">
                <h2>بخشی از خدمات آسیا تایپیست</h2>
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <div class="col-md-4 col-sm-4">
                            <div class="col-md-12 col-sm-12 noPad block1">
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
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 pdb-15">
                <Image:Image runat="server" ID="Image2" PublicId="17" />
            </div>
        <%--</div>--%>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    <%--</div>--%>

    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>

    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

