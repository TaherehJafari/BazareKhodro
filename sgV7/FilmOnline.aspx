<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FilmOnline.aspx.cs" Inherits="RssNews" %>

<%@ Register Src="~/Module/Poll.ascx" TagName="Poll" TagPrefix="Poll" %>
<%@ Register Src="~/Module/FilmsList_Play.ascx" TagPrefix="FilmsList_Play" TagName="FilmsList_Play" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/Info.css")%>' rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="rss-news container fullPage">
         <FilmsList_Play:FilmsList_Play runat="server" id="FilmsList_Play" Start="0" Top="4" />
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

