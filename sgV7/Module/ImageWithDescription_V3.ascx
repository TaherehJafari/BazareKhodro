<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithDescription_V3.ascx.cs" Inherits="Module_ImageWithDescription_V3" %>

  
<asp:Repeater ID="rpImage" runat="server">
    <ItemTemplate>
         <div class="services-item">
                      <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                        <div>
                            <div class="services-item-background">
                                <div>
                                       <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>'></asp:Image>
                                </div>
                            </div>
                            <div class="services-item-header">
                                <h2><%#Eval("Title")%>
                                </h2>

                                <span class="white-border"></span>

                                <p>
                                     <%#Eval("Description")%>
                                </p>
                            </div>
                        </div>
                 </asp:HyperLink>
                </div>


        
    </ItemTemplate>
</asp:Repeater>

