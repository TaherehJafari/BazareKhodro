<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Imageonly.ascx.cs" Inherits="Module_Imageonly" %>

<%--ماژول نمایش تصویر است--%>
<asp:Repeater ID="rpImage" runat="server">
    <ItemTemplate>

        <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>' style="width:200px !important"></asp:Image>
         

    </ItemTemplate>
</asp:Repeater>


