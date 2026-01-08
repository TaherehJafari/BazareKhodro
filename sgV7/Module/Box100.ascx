<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Box100.ascx.cs" Inherits="Module_Box100" %>
<%@ Reference Control="~/Module/Poll.ascx" %>
<%@ Reference Control="~/Module/SpecialNews100.ascx" %> <%--این فقط برای سایت سپاهان گستر است--%>
<%--<%@ Reference Control="~/Module/News.ascx" %>--%>
<%@ Reference Control="~/Module/Link.ascx" %>
<%@ Reference Control="~/Module/InfoBox.ascx" %>
<%@ Reference Control="~/Module/ImageSmallTitl.ascx" %>
<%@ Reference Control="~/Module/Rss.ascx" %>
<%--<%@ Reference Control="~/Module/BlogPosts.ascx" %>--%>
<%@ Reference Control="~/Module/BlogPosts100.ascx" %><%--این فقط برای سایت سپاهان گستر است--%>
<%@ Reference Control="~/Module/Statistics.ascx" %>
<%@ Reference Control="~/Module/ContactUs.ascx" %>
<%@ Reference Control="~/Module/Category.ascx" %>
<%@ Reference Control="~/Module/Product.ascx" %>
<%@ Reference Control="~/Module/Newsletter.ascx" %>


<%--<script src='<%= ResolveUrl("~/Themes/Public/Paging/js/jquery.cycle.lite.js")%>' type="text/javascript"></script>--%>
<asp:PlaceHolder ID="plcInfo" runat="server">


</asp:PlaceHolder>

<asp:Literal ID="ltScript" runat="server" Visible="false" ></asp:Literal>



