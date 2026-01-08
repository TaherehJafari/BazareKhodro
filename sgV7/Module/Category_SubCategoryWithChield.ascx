<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Category_SubCategoryWithChield.ascx.cs" Inherits="Module_Category_SubCategoryWithChield" %>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="uc1" TagName="Product" %>
<link href='<%= ResolveUrl("~/Themes/ModuleCss/Category_SubCategoryChieldProduct.css")%>' rel="stylesheet" />
<asp:Repeater ID="RpSubCategoryWithChield" OnItemDataBound="repListCategory_ItemDataBound" runat="server">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
        <div runat="server" id="SlidCategory" class="colcategory col-md-6">
            <div class="panel panel-info">
                <div class="panel-heading">
                    <asp:HyperLink ID="HyperLink1" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"? GetRouteUrl("Category", new {CategoryId = Eval("Id") }):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id") }) %>' runat="server">
                     <%#Eval("Title")%>
                    </asp:HyperLink>
                </div>
                <div class="panel-body">
                    <uc1:Product runat="server" ID="Product" />
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
