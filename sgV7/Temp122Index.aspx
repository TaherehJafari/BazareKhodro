<%@ Page Title="" Language="C#" MasterPageFile="~/Temp122Master.master" AutoEventWireup="true" CodeFile="Temp122Index.aspx.cs" Inherits="Temp122Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/imageWithHover.ascx" TagPrefix="imageWithHover" TagName="imageWithHover" %>
<%@ Register Src="~/Module/Newsletter.ascx" TagPrefix="Newsletter" TagName="Newsletter" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/ModuleJs/carousellBrands/jquery.jcarousellite.js")%>' type="text/javascript"></script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad main-body">
        <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
         <div class="col-md-12 col-sm-12 col-xs-12" style="padding:0">
              <Info:Info runat="server" ID="Info1" PublicId="8" />
        </div>
        <div class="col-md-8 col-md-offset-2 col-sm-12 col-sm-offset-0 col-xs-8 col-xs-offset-2 br-block">
            <h2 class="salman">سی کات</h2>
            <%--<asp:Repeater ID="rpImageSmall" runat="server">
                <ItemTemplate>
                    <div class="product-item col-md-3">
                        <div class="content-img-box">
                            <div class="show_image">
                                <asp:HyperLink ID="HyperLink2" CssClass="link-block" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                    <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive"></asp:Image>
                                </asp:HyperLink>
                            </div>
                            <div class="img-box-title">
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                        <%#Eval("Title")%>
                                </asp:HyperLink>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>--%>
            <ul id="portfolio-list">
                <imageWithHover:imageWithHover runat="server" ID="imageWithHover" PublicId="3" />
            </ul>
        </div>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12 two-block">
                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
        </div>
       <div class="col-md-8 col-md-offset-2 col-sm-12 col-sm-offset-0 col-xs-8 col-xs-offset-2 br-block">
            <h2 class="salman">قابلیت های دستگاه</h2>           
            <ul id="portfolio-list">
                <imageWithHover:imageWithHover runat="server" ID="imageWithHover1" PublicId="17" />
            </ul>
        </div>
        <div class="col-md-10 col-md-offset-1 noPad">
       
     <div class="col-md-4 col-sm-12 col-xs-12 main-newsletter">
                <h3>عضویت در خبرنامه
                </h3>
                 <Newsletter:Newsletter runat="server" ID="Newsletter" />
            </div>

            <div class="col-md-8 col-sm-12 col-xs-12 noPad">
                <Box:Box runat="server" ID="Box" PlaceId="3" />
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
        (new WOW).init();
    </script>

</asp:Content>

