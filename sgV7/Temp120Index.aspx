<%@ Page Title="" Language="C#" MasterPageFile="~/Temp120Master.master" AutoEventWireup="true" CodeFile="Temp120Index.aspx.cs" Inherits="Temp120Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/MenuMultiColum.ascx" TagPrefix="Image" TagName="MenuMultiColum" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="col-md-12 noPad part1">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </section>
   
    <section class="col-md-12 noPad part2">
        <Image:MenuMultiColum runat="server" ID="MenuMultiColum" PublicId="5" HaveParent="false" RepeatCount="4" />
    </section>
    <section class="col-md-12 noPad img-part">
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </section>
    <section class="col-md-12 noPad part3">
        <div class="col-md-5 col-md-offset-1">
            <div class="col-md-12 panel panel-default noPad">
                <div class="panel-heading">
                    <h3>VIDEO TUTORIAL LIVESTOCK</h3>
                </div>
                <div class="panel-body film-h">
                    <Info:Info runat="server" ID="Info" PublicId="3" />
                </div>
            </div>
        </div>
        <div class="col-md-5">
            <div class="col-md-12 panel panel-default noPad">
                <div class="panel-heading">
                    <h3>ANIMAL ARTICLES</h3>
                </div>
                <div class="panel-body film-h">
                    <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                        <ItemTemplate>
                            <div class="post-main col-md-12 col-sm-12 col-xs-12 noPad">
                                <asp:HyperLink runat="server" ID="Url" CssClass="link-post">
                                    <div class="news-img col-md-2 col-xs-2 col-sm-2 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                                        <asp:Image ID="Image1" CssClass="img-responsive img-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%#"~/Upload/BlogPosts/Small/"+ Eval("Image") %>' AlternateText="تصویر پست "></asp:Image>
                                    </div>
                                    <div class="news-content col-md-10 col-xs-10 col-sm-9">
                                        <div class="post-title">
                                            <h4>
                                                <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                            </h4>
                                        </div>
                                        <div class="post-text">
                                            <p class="descnews">
                                                <asp:Label runat="server" ClientIDMode="Static" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                                            </p>
                                        </div>
                                    </div>
                                </asp:HyperLink>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>
    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(window).load(function () {
            $('#slider').nivoSlider();
        });
    </script>
</asp:Content>

