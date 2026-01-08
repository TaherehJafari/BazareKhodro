<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Category_SubCategory.ascx.cs" Inherits="Module_Category_SubCategory" %>
<%--نمایش دسته بندی محصولات است به صورتی که تصویری از دسته مورد نظر و عنوان آن،بدون نمایش زیر دسته ها نمایش داده میشود --%>

<asp:Repeater ID="RpSubCategory" runat="server">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
        <div class="col-md-4 col-sm-6 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12 cat-product noPad">
                <asp:HyperLink ID="Url" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"? GetRouteUrl("Category", new {CategoryId = Eval("Id") }):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id") }) %>' runat="server">
                    <div class="<%--hoverpro --%> col-md-12 block-img-category noPad">
                    <asp:Image ID="Image1" CssClass="img-responsive-cat" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Category/Large/"+Eval("Image")) %>' />
                        </div>
                    <div class="product_title"><%#Eval("Title")%>  </div>
                </asp:HyperLink>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
