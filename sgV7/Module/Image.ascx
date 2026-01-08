<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Image.ascx.cs" Inherits="Module_Image" %>

<%--ماژول نمایش تصویر است--%>
<asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
    <ItemTemplate>
       <%-- <div id="divManage" runat="server">--%>
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
            <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>'></asp:Image>
            <div visible="false" id="divunderLine" class="red-border workingwithBorders" runat="server">
                <!-- Red Border -->
            </div>
            <div id="divTitle" runat="server" visible="false">
                <h4 class="lalezar-font managments"><%#Eval("Title")%></h4>
            </div>
            <div id="divDescription" class="divDescriptionClass" runat="server" visible="false">
                  
                <h4 class="lalezar-font managments"><%#Eval("Description")%></h4>
            </div>
        </asp:HyperLink>
              <%-- </div>--%>
    </ItemTemplate>
</asp:Repeater>


