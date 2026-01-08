<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Info.aspx.cs" Inherits="Rss" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/Info.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    <div class="Info-pg container fullPage">
        <div id="Rss1News" class="col-md-12 col-sm-12 col-xs-12 noPad rss-news">
            <div class="menu_cont col-md-12 col-sm-12 col-xs-12 noPad lblTitleRss">
                <asp:Label ID="lblTitle" ClientIDMode="Static" ClientID="lblTitle" runat="server" Text=""></asp:Label>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:Label ID="lblDescription" ClientIDMode="Static" CssClass="lblDescriptionRss" runat="server" Text=""></asp:Label>
                <asp:HyperLink ID="hfLink" ClientIDMode="Static" Target="_blank" runat="server"> <%=Resources.Resource.ReadMore %></asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>


