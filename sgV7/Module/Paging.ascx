<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Paging.ascx.cs" Inherits="Module_Paging" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/paging.css")%>' rel="stylesheet" />

<div class="pagination1 col-md-12">
    <asp:HyperLink ID="hfFirst" class="pagenav" Target="_parent" runat="server"><%=Resources.Resource.Start %> »»</asp:HyperLink>
    <asp:HyperLink ID="hfPrev" class="pagenav" Target="_parent" runat="server"> <%=Resources.Resource.Previous %> »</asp:HyperLink>
    
    <asp:PlaceHolder ID="plcPage" runat="server">
    </asp:PlaceHolder>

   
    <asp:HyperLink ID="hfNext" ClientIDMode="Static" class="pagenav" Target="_parent" runat="server"> « <%=Resources.Resource.next %> </asp:HyperLink>
    <asp:HyperLink class="pagenav" ClientIDMode="Static" ID="hfLast" Target="_parent" runat="server"> «« <%=Resources.Resource.End %> </asp:HyperLink>
</div>
