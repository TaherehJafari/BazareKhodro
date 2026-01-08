<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Category_SubCategoryChieldProduct.ascx.cs" Inherits="Module_Category_SubCategoryChieldProduct" %>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="ProductInner" TagName="ProductInner" %>
<link href='<%= ResolveUrl("~/Themes/ModuleCss/Category_SubCategoryChieldProduct.css")%>' rel="stylesheet" />
<asp:Repeater ID="RpCategory" OnItemDataBound="RpCategory_ItemDataBound" runat="server">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
        <div class="colcategory col-md-6">
            <div class="panel panel-info">
                <div class="panel-heading">
                    <asp:HyperLink ID="HyperLink1" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"? GetRouteUrl("Category", new {CategoryId = Eval("Id") }):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id") }) %>' runat="server">
                     <%#Eval("Title")%>
                    </asp:HyperLink>
                </div>
                <div class="panel-body">
                    <p>
                        <asp:Label runat="server" ID="lblDesc" Text='<%#Eval("Description")%>'>                    
                        </asp:Label>
                    </p>
                    <asp:Repeater ID="RpSubCategoryWithChield" OnItemDataBound="repListCategory_ItemDataBound" runat="server">
                        <HeaderTemplate>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="col-md-12 noPad">
                                <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                            </div>
                            <div class="product_title2 col-md-12 noPad">
                                <ProductInner:ProductInner runat="server" ID="Product" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
