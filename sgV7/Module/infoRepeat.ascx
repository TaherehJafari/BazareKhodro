<%@ Control Language="C#" AutoEventWireup="true" CodeFile="infoRepeat.ascx.cs" Inherits="Module_infoRepeat" %>


<ul id="fade" class="ul-fade">
    <asp:Repeater ID="rpInfo" runat="server">
    <ItemTemplate>
    <li><%#Eval("Descroption")%></li>
      </ItemTemplate>
</asp:Repeater>
</ul>
