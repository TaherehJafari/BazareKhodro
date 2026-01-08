<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ContentVisit.ascx.cs" Inherits="Module_ContentVisit" %>
<link href='<%=ResolveUrl("../Themes/ModuleCss/ContentVisit.css")%>' rel="stylesheet" />

<span class="custom-bg">
    <asp:Label ID="lblCount" runat="server" CssClass="count"></asp:Label>
    <i title="<%=Resources.Resource.VisitCount %>" class="far fa-eye"></i>
</span>