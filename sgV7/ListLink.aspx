<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListLink.aspx.cs" Inherits="ListLink" %>

<%@ Register Src="~/Module/Link.ascx" TagName="Link" TagPrefix="Link" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/ModuleCss/Link.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div id="Rss1News" class="ListLink-pg container fullPage">
        <div class=" RSS-NEWS col-md-12 noPad">
            <div class="col-md-12 noPad">
                <h3 class="title-ListLink titr-pg"><%=Resources.Resource.Links %></h3>
            </div>
            <Link:Link runat="server" ID="LisALLLink" />
            <Paging:Paging runat="server" ID="PageId" />
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

