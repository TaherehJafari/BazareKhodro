<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BoxTemp222.ascx.cs" Inherits="Module_BoxTemp222" %>

<%@ Reference Control="~/Module/Poll.ascx" %>

<%@ Reference Control="~/Module/News.ascx" %>
<%@ Reference Control="~/Module/NewsTemp222.ascx" %>
<%@ Reference Control="~/Module/NewsSlider.ascx" %>
<%@ Reference Control="~/Module/NewsSlide_LeftImage.ascx" %>
<%@ Reference Control="~/Module/News_TitleAndImage.ascx" %>
<%@ Reference Control="~/Module/NewsTitle.ascx" %>
<%@ Reference Control="~/Module/NewsTitleAndDate.ascx" %>
<%@ Reference Control="~/Module/NewsHover.ascx" %>
<%@ Reference Control="~/Module/News_WithoutDate.ascx" %>
<%@ Reference Control="~/Module/NewsSlide.ascx" %>
<%@ Reference Control="~/Module/News-TopImage.ascx" %>
<%@ Reference Control="~/Module/NewsTitleAndDateVertical.ascx" %>
<%@ Reference Control="~/Module/NewsSummeryAndDate.ascx" %>
<%@ Reference Control="~/Module/NewsTwoSide.ascx" %>


<%@ Reference Control="~/Module/Link.ascx" %>
<%@ Reference Control="~/Module/InfoBox.ascx" %>
<%@ Reference Control="~/Module/ImageSmallTitl.ascx" %>
<%@ Reference Control="~/Module/Rss.ascx" %>
<%@ Reference Control="~/Module/BlogPostMultiResponsive.ascx" %>
<%@ Reference Control="~/Module/BlogPosts.ascx" %>
<%@ Reference Control="~/Module/BlogPosts-TopImage.ascx" %>
<%@ Reference Control="~/Module/BlogPostHexagon.ascx" %>
<%@ Reference Control="~/Module/BlogPosts_WithoutDate.ascx" %>
<%@ Reference Control="~/Module/BlogPostsTitle.ascx" %>
<%@ Reference Control="~/Module/BlogPosts_TitleAndImage.ascx" %>
<%@ Reference Control="~/Module/BlogPostsSlide.ascx" %>
<%@ Reference Control="~/Module/BlogPostSlider.ascx" %>
<%@ Reference Control="~/Module/BlogPost_LeftImage.ascx" %>
<%@ Reference Control="~/Module/BlogPostsTitleAndDate.ascx" %>
<%@ Reference Control="~/Module/BlogPostsHover.ascx" %>
<%@ Reference Control="~/Module/BlogPosts-TopTitleAndImage.ascx" %>
<%@ Reference Control="~/Module/BlogPostsTitleAndPic.ascx" %>



<%@ Reference Control="~/Module/Films.ascx" %>
<%@ Reference Control="~/Module/FilmsOnlinePlay.ascx" %>

<%@ Reference Control="~/Module/Statistics.ascx" %>
<%@ Reference Control="~/Module/ContactUs.ascx" %>
<%@ Reference Control="~/Module/Category.ascx" %>
<%@ Reference Control="~/Module/Product.ascx" %>
<%@ Reference Control="~/Module/Newsletter.ascx" %>
<%@ Reference Control="~/Module/FBRender.ascx" %>
<%--///////////////////////////change/////////////////////////////////////--%>
<%@ Reference Control="~/Module/Cinema_Event_TopImage.ascx" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="uc1" TagName="Concert_Event" %>
<%@ Register Src="~/Module/ConcertEventWithEventDay.ascx" TagPrefix="uc1" TagName="ConcertEventWithEventDay" %>
<%@ Register Src="~/Module/Concert_Event_ByCat.ascx" TagPrefix="uc1" TagName="Concert_Event_ByCat" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<%@ Register Src="~/Module/Concert_Event_EventDay.ascx" TagPrefix="Paging2" TagName="Concert_Event_EventDay" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate.ascx" TagPrefix="TicketRate" TagName="Concert_Event_TicketRate" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate_TopImage.ascx" TagPrefix="TicketRateTopImage" TagName="Concert_Event_TicketRate_TopImage" %>
<%@ Register Src="~/Module/ConcertEventRow.ascx" TagPrefix="ConcertEventRow" TagName="ConcertEventRow" %>
<%@ Register Src="~/Module/ConcertEventShareItem.ascx" TagPrefix="ConcertEventShareItem" TagName="ConcertEventShareItem" %>
<%@ Register Src="~/Module/Advertise.ascx" TagPrefix="ConcertEventRow" TagName="Advertise" %>
<%@ Register Src="~/Module/Advertise_Horizonal.ascx" TagPrefix="ConcertEventRow" TagName="Advertise_Horizonal" %>
<%@ Register Src="~/Module/ConcertEventWithEventDayWithCat.ascx" TagPrefix="ConcertEventRow" TagName="ConcertEventWithEventDayWithCat" %>
<%@ Register Src="~/Module/Concert_ListHall.ascx" TagPrefix="HallList" TagName="Concert_ListHal" %>

<link href='<%= ResolveUrl("~/Themes/Temp222/css/c-newsArticles.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Temp222/css/c-newsArticles-arak.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Temp222/css/style.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Temp222/css/aiu-news-large-img.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Temp222/css/aiu-news-small-img.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("~/Themes/Temp222/js/jquery.ellipsis.min.js")%>' type="text/javascript"></script>
<link href='<%= ResolveUrl("~/Themes/Temp222/css/c-slideshow.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Temp222/css/jquery.mCustomScrollbar.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Temp222/css/yazdedu-rsp.css")%>' rel="stylesheet" />

<link href='<%= ResolveUrl("~/Themes/Temp222/css/vertical.news.slider.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("~/Themes/Temp222/js/jquery.mCustomScrollbar.concat.min.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/Temp222/js/newsslider.js")%>' type="text/javascript"></script>
          
                                                                  


<%--///////////////////////////change/////////////////////////////////////--%>



<%--<script src='<%= ResolveUrl("~/Themes/Public/Paging/js/jquery.cycle.lite.js")%>' type="text/javascript"></script>--%>

<asp:PlaceHolder ID="plcInfo" runat="server"></asp:PlaceHolder>




<asp:Literal ID="ltScript" runat="server" Visible="false"></asp:Literal>



