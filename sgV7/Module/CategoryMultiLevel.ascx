<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CategoryMultiLevel.ascx.cs" Inherits="Module_CategoryMultiLevel" %>
<link href='<%=ResolveUrl("../Themes/ModuleCss/CategoryMultiLevel.css")%>' rel="stylesheet" />

<asp:Repeater ID="repListCategory" runat="server">
    <ItemTemplate>
        <div class="col-md-3 col-sm-4 col-xs-12 pd-15">
            <asp:HiddenField ID="hfid" Value=' <%#Eval("Id")%> ' runat="server" />
            <h4 class="submenu_category_title">
                <asp:HyperLink ID="Url" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"? GetRouteUrl("Category", new {CategoryId = Eval("Id") }):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id") }) %>' runat="server">
    <%#Eval("Title")%> 
                </asp:HyperLink>
            </h4>
            <div class="col-md-4 col-sm-4 col-xs-4 noPad">
                <asp:Image ID="Image1" CssClass="img-responsive-cat" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Category/Small/"+Eval("Image")) %>' />
            </div>
            <div class="col-md-8 col-sm-8 col-xs-8">
                <ul class="submenu_category">
                    <asp:Repeater ID="repListCategoryChild" runat="server">
                        <ItemTemplate>
                            <li>
                                <asp:HyperLink ID="UrlChild" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"? GetRouteUrl("Category", new {CategoryId = Eval("Id") }):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id") }) %>' runat="server">
    <%#Eval("Title")%> 
                                </asp:HyperLink>
                            </li>

                        </ItemTemplate>
                    </asp:Repeater>

                </ul>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>

