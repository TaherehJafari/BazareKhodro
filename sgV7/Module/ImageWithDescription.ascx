<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithDescription.ascx.cs" Inherits="Module_ImageWithDescription" %>

<%--ماژول نمایش تصویر است--%>

<asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
    <ItemTemplate>
        <div class='<%#div1class %>'>
            <div class='<%#div2class %>'>
                <div class='<%#div3class %>'>
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                        <figure
                            class='<%#figureclass %>' >
                            <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>' ></asp:Image>
                            
                            <div id="divTitle" runat="server" visible="false">
                                <h4 class="lalezar-font managments"><%#Eval("Title")%></h4>
                            </div>
                            <figcaption>
                                <div class='<%#figcaption1class %>'>
                                    <div class='<%#figcaption2class %>'>
                                        <h2><span> <%#Eval("Title")%></span></h2>
                                    </div>

                                    <div class='<%#divDescriptionClass %>'>
                                        <p class='<%#pDescriptionClass %>'>
                                           <%#Eval("Description")%>
                                        </p>
                                    </div>

                                </div>
                            </figcaption>
                        </figure>
                    </asp:HyperLink>
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>


