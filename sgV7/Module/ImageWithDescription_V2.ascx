<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithDescription_V2.ascx.cs" Inherits="Module_ImageWithDescription_V2" %>

  
<asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
    <ItemTemplate>
        <div class="top-services-card">
              <asp:HyperLink ID="HyperLink1" class="aclass" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
            <div class="top-inner-services-card">
                <span class="dark-background"></span>

                <span class="dark-background-circles-1"></span>
                <span class="dark-background-circles-2"></span>

                <div class="top-services-body">
                    <span>
                      <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>'></asp:Image>
                    </span>

                    <h4><%#Eval("Title")%></h4>

                    <p>
                       <%#Eval("Description")%>
                    </p>
                </div>
            </div>
                  </asp:HyperLink>
        </div>
    </ItemTemplate>
</asp:Repeater>

