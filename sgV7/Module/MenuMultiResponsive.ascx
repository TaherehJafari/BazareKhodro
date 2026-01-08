<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MenuMultiResponsive.ascx.cs" Inherits="Module_MenuMultiResponsive" %>

<%--<script src='<%= ResolveUrl("~/Themes/ModuleJs/MenuMultiResponsive.js")%>' type="text/javascript"></script>--%>
<link href='<%=ResolveUrl("../Themes/ModuleCss/MenuMultiResponsive.css")%>' rel="stylesheet" />

<% if(UseDiv==null || (UseDiv!=null &&(bool)UseDiv)) { %>
   <div class="rmm style">
<% } %>

    <asp:PlaceHolder ID="VMenu" runat="server"></asp:PlaceHolder>
<% if(UseDiv==null || (UseDiv!=null &&(bool)UseDiv)) { %>
   </div>

<% } %>



