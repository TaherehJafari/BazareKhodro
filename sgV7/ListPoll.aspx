<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListPoll.aspx.cs" Inherits="RssNews" %>

<%@ Register Src="~/Module/Poll.ascx" TagName="Poll" TagPrefix="Poll" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/ListPoll.css")%>' rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="ListPoll-pg container fullPage">
        <div id="ListPro" class="col-md-12 noPad ListPro">
            <div class="col-md-12 noPad">
                <h3 class="title-ListPoll titr-pg"><%=Resources.Resource.Survey %></h3>
            </div>
            <Poll:Poll runat="server" ID="LisALLtRss" />
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

