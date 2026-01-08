<%@ Page Title="" Language="C#" MasterPageFile="~/Temp158Master.master" AutoEventWireup="true" CodeFile="Temp158Index.aspx.cs" Inherits="Temp158Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-1 col-xs-2 col-sm-1 navbar-left">
        <ul class="breadcrumbtt">
            <li><a href="ListConcert">
                <img src="/Themes/Temp158/images/ball-min.png" class="icon-left" />
                <span class="txt-hide">خرید بلیت آنلاین</span>
            </a>
            </li>
        </ul>
    </div>
    <div class="row slider-home">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="row bg-Dark" style="padding-top: 145px;margin-top: -115px;">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 noPad img-home">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-2 col-sm-3 col-xs-6">
                        <div class="col-md-12 col-sm-12 noPad block1">
                            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                                <div class="title">
                                    <%#Eval("Title")%>
                                </div>
                            </asp:HyperLink>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
      <div class="row">
         <Info:Info runat="server" ID="Info3" PublicId="3" />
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
</asp:Content>

