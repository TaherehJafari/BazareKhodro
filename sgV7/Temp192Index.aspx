<%@ Page Title="" Language="C#" MasterPageFile="~/Temp192Master.master" AutoEventWireup="true" CodeFile="Temp192Index.aspx.cs" Inherits="Temp192Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%--<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>--%>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="ImageWithTimer" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Image" TagName="Box" %>
<%@ Register Src="~/Module/ConcertlistWeekly.ascx" TagPrefix="ConcertlistWeekly" TagName="ConcertlistWeekly" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>
<%@ Register Src="~/Module/Concert_SearchPanelMode1.ascx" TagPrefix="SearchPanelModel1" TagName="Concert_SearchPanelMode1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function ($) {
            $('.news-h').responsiveEqualHeightGrid();
        });
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div class="row slider-home">
        <ImageWithTimer:ImageWithTimer runat="server" ID="ImageWithTimer1" PublicId="1" />
    </div>
    <div class="row home-box">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12" style="position: static;">
            <span class="icon icon-shape-3 wow fadeIn animated"></span>
            <span class="icon icon-line-1 wow fadeIn animated"></span>
            <Image:Box runat="server" ID="Box" PlaceId="3" />
        </div>
    </div>
    <div class="row search-home">
        <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 noPad text-center">
            <%--  <SearchNested:SearchNested runat="server" ID="SearchNested" IsForEvent="true" />--%>
            <SearchPanelModel1:Concert_SearchPanelMode1 runat="server" ID="Concert_SearchPanelMode1" />
        </div>
    </div>
    <div class="row concertList-home">
        <ConcertlistWeekly:ConcertlistWeekly runat="server" ID="ConcertlistWeekly" />
    </div>
    <div class="row sponsor">
        <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="4" />
    </div>
    <div class="row news-home">
        <h3>جدیدترین اخبار</h3>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                <ItemTemplate>
                    <div runat="server" class="col-md-4 col-sm-4 col-xs-12  grid">
                        <figure class="effect-apollo">
                            <div class="news col-md-12 col-xs-12 col-sm-12 noPad news-h">
                                <asp:HyperLink runat="server" ID="Url" CssClass="link-news col-md-12 col-xs-12 col-sm-12 noPad">
                                    <div class="news-imgcol-md-12 col-xs-12 col-sm-12 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                                        <asp:Image ID="Image1" CssClass="img-responsive img-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                                        <figcaption></figcaption>
                                    </div>
                                    <div class="news-content col-md-12 col-xs-12 col-sm-12">
                                        <div class="news-title">
                                            <h4>
                                                <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                            </h4>
                                        </div>
                                        <%--  <div class="news-text">
                                            <p class="descnews">
                                                <div class="txt-over"><%#Eval("Summary")%> </div>
                                            </p>
                                        </div>--%>
                                        <span class="news-link1"><%=Resources.Resource.ReadMore %></span>
                                    </div>
                                </asp:HyperLink>
                            </div>
                        </figure>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="row info-main">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info" PublicId="3" />
        </div>
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script>(new WOW).init();</script>

</asp:Content>

