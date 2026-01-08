<%@ Control Language="C#" AutoEventWireup="true" CodeFile="InfoBox.ascx.cs" Inherits="Module_InfoBox" %>

<asp:Repeater ID="rpInfo" runat="server" OnItemCreated="rpInfo_ItemCreated">
    <ItemTemplate>
        <div id="Main" runat="server">
            <asp:Label ID="Label1" runat="server" Text='<%#Eval("Descroption")%>'></asp:Label>
            <%--<div id="test" runat="server">
                     <%#Eval("Descroption")%>
                </div>--%>
        </div>
    </ItemTemplate>
</asp:Repeater>
