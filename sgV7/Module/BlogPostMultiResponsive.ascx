<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPostMultiResponsive.ascx.cs" Inherits="Module_BlogPostMultiResponsive" %>

<script src='<%= ResolveUrl("~/Themes/ModuleJs/BlogPostMenuMultiResponsive.js")%>' type="text/javascript"></script>
<link href='<%=ResolveUrl("../Themes/ModuleCss/BlogPostMenuMultiResponsive.css")%>' rel="stylesheet" />

<div class="rmm-blog style">
<asp:PlaceHolder ID="VMenu" runat="server"></asp:PlaceHolder>
    </div>


