<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Category.ascx.cs" Inherits="Module_Category" %>
<link href='<%=ResolveUrl("../Themes/ModuleCss/Category.css")%>' rel="stylesheet" /> 

<div id="categories" class="row mt-20">
    <asp:Repeater ID="repListCategory" runat="server">
        <ItemTemplate>
            <div class="product col-md-2">
                <asp:HyperLink ID="Url" NavigateUrl='<%# GetRouteUrl("Category", new {CategoryId = Eval("Id")}) %>' runat="server" CssClass="block-cat">
                    <asp:Image ID="Image1" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Category/Large/"+Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive img-cat" />
                    <div class="product_title">
                        <span>
                            <%#Eval("Title")%>
                        </span>
                    </div>
                </asp:HyperLink>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>



