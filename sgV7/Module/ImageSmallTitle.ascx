<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageSmallTitle.ascx.cs" Inherits="Module_ImageSmallTitle" %>
<link href='<%= ResolveUrl("~/Themes/ModuleCss/ImageSmallTitle.css")%>' rel="stylesheet" />

<div class="flexslider">
    <asp:Repeater ID="rpImageSmall" runat="server">
        <ItemTemplate>
            <div class="vdcr-item product-item col-md-4 col-sm-4 col-xs-4">
                <div class="content">
                    <div class="show_image">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        </asp:HyperLink>
                    </div>
                    <div class="title">
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <%#Eval("Title")%>
                        </asp:HyperLink>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
