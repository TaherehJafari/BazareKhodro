<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PagingControl.ascx.cs" Inherits="PagingControl" %>
<link href='<%= ResolveUrl("~/Themes/ModuleCss/PagingControl.css")%>' rel="stylesheet" />
<div class="paginationn dark1">
    <asp:LinkButton runat="server" CssClass="page dark1" CommandName="MoveFirst" CommandArgument='<%= CurrentPage %>' ID="btnFirst"><%=Resources.Resource.Start %></asp:LinkButton>&nbsp;
        <asp:LinkButton runat="server" CssClass="page dark1" CommandName="MovePrev" CommandArgument='<%= CurrentPage %>' ID="btnPrev"><%=Resources.Resource.Previous %></asp:LinkButton>&nbsp;
        <div class="page dark1">
            <asp:PlaceHolder runat="server" ID="PagesPlaceHolder"></asp:PlaceHolder>
        </div>
    <asp:LinkButton runat="server" CssClass="page dark1" CommandName="MoveNext" CommandArgument='<%= CurrentPage %>' ID="btnNext"><%=Resources.Resource.next %></asp:LinkButton>&nbsp;
        <asp:LinkButton runat="server" CssClass="page dark1" CommandName="MoveLast" CommandArgument='<%= CurrentPage %>' ID="btnLast"><%=Resources.Resource.End %></asp:LinkButton>&nbsp;
</div>
