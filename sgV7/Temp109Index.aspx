<%@ Page Title="" Language="C#" MasterPageFile="~/Temp109Master.master" AutoEventWireup="true" CodeFile="Temp109Index.aspx.cs" Inherits="Temp109Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/MenuMultiResponsive.ascx" TagPrefix="Menu" TagName="MenuMultiResponsive" %>
<%@ Register Src="~/Module/BlogPostHexagon.ascx" TagPrefix="BlogPostHexagon" TagName="BlogPostHexagon" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/BlogPosts-TopImage.ascx" TagPrefix="BlogPostsTopImage" TagName="BlogPostsTopImage" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Temp109/scripts/slider/superslides.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp109/scripts/slider/jquery.easing.1.3.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp109/scripts/slider/jquery.animate-enhanced.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp109/scripts/slider/jquery.superslides.js")%>' type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolderBaner" runat="Server">
    <div class="parallax-slider col-md-12 noPad">
        <div id="slides">
            <div class="slides-container">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
            <nav class="slides-navigation">
                <div class="controlBtn parallaxNextBtn">
                    <a href="#" class="innerBtn fas fa-angle-right next"></a>
                </div>
                <div class="controlBtn parallaxPrevBtn">
                    <a href="#" class="innerBtn fas fa-angle-left prev"></a>
                </div>
            </nav>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 noPad bg_linkColor">
        <div class="container">
            <div class="col-md-12">
                <h2 style="text-align: center;">
                    <Info:Info runat="server" ID="Info" PublicId="8" />
                </h2>
            </div>
            <BlogPostHexagon:BlogPostHexagon runat="server" ID="BlogPostHexagon" PublicId="1" RepeatCount="3" />
            <div class="col-md-12">
                <section class="wow fadeInUp animated" data-wow-duration="1.2s" data-wow-delay="0.2s" style="visibility: visible; animation-duration: 1.2s; animation-delay: 0.2s; animation-name: fadeInUp;">
                    <div class="service-box svbox_no_title margin_top-100">
                        <div class="service-box_body">
                            <div class="service-box_txt">
                                <Info:Info runat="server" ID="Info1" PublicId="23" />
                            </div>
                        </div>
                    </div>
                </section>
            </div>
        </div>
    </div>
    <div class="col-md-12">
        <div class="container">
            <div class="col-md-12 h_linkColor">
                <section class="wow bounceIn" data-wow-duration="1.2s" data-wow-delay="0.5s">
                    <h2 style="text-align: center;">
                        <Info:Info runat="server" ID="Info2" PublicId="24" />
                    </h2>
                </section>
            </div>
            <div class="row ">
                <BlogPostsTopImage:BlogPostsTopImage runat="server" ID="BlogPostsTopImage" PublicId="2" />

            </div>
        </div>
    </div>
    <div class="col-md-12 noPad">
        <div class="callout">
            <div class="parallax-content">
                <div class="col-md-8 col-md-offset-2">
                    <section class="wow slideInUp" data-wow-duration="1.2s" data-wow-delay="0.1s">
                        <div class="service-box sv_box_all_title1">
                            <div class="service-box_body">
                                <h1 class="title">
                                    <Info:Info runat="server" ID="Info3" PublicId="25" />
                                </h1>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>
    </div>
    <div class="content_box bg_DarckGrayColor baner_type01 col-md-12 noPad">
        <asp:Repeater ID="RpBlogpost" OnItemCreated="RpBlogpost_ItemCreated" runat="server">
            <ItemTemplate>
                <div class="container">
                    <section class="wow fadeInRight" data-wow-duration="1.2s" data-wow-delay="0.2s">
                        <asp:HyperLink runat="server" ID="Url" CssClass="link-post">
                            <div class="col-md-8 noPad">
                                <h3>
                                    <asp:Label runat="server" ClientIDMode="Static" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                </h3>
                                <p>
                                    <asp:Image ID="Image1" CssClass="img-responsive-wrapper" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%#"~/Upload/BlogPosts/Large/"+ Eval("Image") %>' AlternateText="تصویر پست "></asp:Image>
                                </p>
                            </div>
                            <div class="col-md-4 noPad">
                                <div class="service-box sv_box_blue">
                                    <div class="service-box_body">
                                        <div class="service-box_txt">
                                            <asp:Label runat="server" ClientIDMode="Static" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:HyperLink>
                    </section>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <div class="clear"></div>
    </div>
    <div class="col-md-12 noPad">
        <div class="container">
            <div class="col-md-12">
                <section class="wow fadeInDown" data-wow-duration="1.2s" data-wow-delay="0.5s">
                    <ul class="recent-posts post_meta_tetr unstyled">
                        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" ID="Url" CssClass="link-news">
                                <li class="col-md-4 recent-posts_li post-71 post type-post status-publish format-standard has-post-thumbnail hentry category-uncategorized cat-1-id  list-item-0 clearfix"><span class="meta">
                                    <div class="post-date">
                                        <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="post_day" Text='<%#Eval("CreatDate")%> '></asp:Label>
                                    </div>
                                    <h3>
                                        <asp:Label runat="server" ClientIDMode="Static" CssClass="lblNewsSummaryTitle" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                    </h3>
                                    <div class="excerpt">
                                        <asp:Label runat="server" ClientIDMode="Static" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                                    </div>
                                   
                                </li>
                                </asp:HyperLink>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </section>
            </div>
        </div>
    </div>
    <div class="col-md-12 noPad">
        <div class="callout2">
            <div class="parallax-content">
                <div class="col-md-8 col-md-offset-2">
                    <section class="wow fadeInUpBig" data-wow-duration="1s" data-wow-delay="0">
                        <div class="service-box svbox_px_btn_transp">
                            <div class="service-box_body text-center">
                                <h1 class="title">
                                    <Info:Info runat="server" ID="Info4" PublicId="26" />
                                </h1>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        $('#slides').superslides({
            animation: 'fade',
           
        });
    </script>
    <script type="text/javascript">
        new WOW().init();
    </script>
</asp:Content>

