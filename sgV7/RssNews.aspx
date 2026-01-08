<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="RssNews.aspx.cs" Inherits="RssNews" %>

<%@ Register Src="~/Module/Rss.ascx" TagName="Rss" TagPrefix="Rss" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/RssNews.css")%>' rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="RssNews-pg container fullPage">
        <div id="Rss1News" class="col-md-12">
            <div class="listNews2 col-md-12 noPad">
                <div class="col-md-12 noPad">
                    <h3 class="title-RssNews titr-pg"><%=Resources.Resource.Rss %></h3>
                </div>
                <Rss:Rss runat="server" ID="LisALLtRss" />
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

