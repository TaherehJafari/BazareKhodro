<%@ Page Title="" Language="C#" MasterPageFile="~/Temp128Master.master" AutoEventWireup="true" CodeFile="Temp128Index.aspx.cs" Inherits="Temp128Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/BlogPosts-TopImage.ascx" TagPrefix="BlogPostsTopImage" TagName="BlogPostsTopImage" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 main-blog noPad">
        <BlogPostsTopImage:BlogPostsTopImage runat="server" ID="BlogPostsTopImage" PublicId="2" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 our-services noPad">
        <div class="col-md-8 col-md-offset-2">
            <h4>خدمات ما</h4>
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-2 col-sm-2">
                        <div class="col-md-12 col-sm-12 noPad block1">
                            <div class="show_image">
                                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                    <asp:Image ID="Image1" runat="server" CssClass="block-img" ImageUrl='<%#"~/Upload/Image/small/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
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
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 our-news noPad">
        <div class="col-md-10 col-md-offset-1">
            <h4>خبرها</h4>
            <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 pdtb-10">
                        <asp:HyperLink runat="server" ID="Url" CssClass="main-news">
                            <div class="news-content col-md-12 col-xs-12 col-sm-12 noPad">
                                <asp:Label runat="server" ClientIDMode="Static" CssClass="news-Title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                            </div>
                            <div class="col-md-12 col-xs-12 col-sm-12 noPad">
                                <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="news-Date" Text='<%#Eval("CreatDate")%> '></asp:Label>
                            </div>

                            <div class="news-content col-md-12 col-xs-12 col-sm-12 noPad">
                                <asp:Label runat="server" ClientIDMode="Static" CssClass="news-Summary" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                            </div>
                        </asp:HyperLink>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

