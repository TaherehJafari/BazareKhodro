<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductsListOfCategories.ascx.cs" Inherits="Module_ProductsListOfCategories" %>

<ul id="contentslider" class="content-slider" runat="server">
    <asp:Repeater ID="repListProduct" OnItemDataBound="repListProduct_ItemDataBound" runat="server">
        <ItemTemplate>
            <li>
                <div class="product col-md-3 mb-15">
                    <asp:HyperLink runat="server" CssClass="product-link col-md-12 noPad" ID="hfImg">
                        <div class="sp2" style='<%#Convert.ToBoolean(Eval("IsSpecial"))==false?"display:none": "display:block" %>'>
                            <span class="spicial">ویژه</span>
                        </div>
                        <div style='<%#Eval("Image").ToString()==""?"visibility:hidden": "visibility:visible" %>' class="col-md-12 noPad">
                            <asp:Image ID="Image1" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Small/"+ Eval("Image")) %>' CssClass="img-responsive img-product" />
                        </div>
                        <div class="product_titlepr col-md-12">
                            <%# Eval("Title") %>
                        </div>
                        <div style='<%#(!String.IsNullOrEmpty(Eval("ProductCount").ToString())&&Convert.ToInt32(Eval("ProductCount"))<=0)?"display:block": "display:none" %>' class="col-md-12 noPad">
                            <span class="alert-danger" style='<%#Convert.ToInt16(Eval("ComingSoon"))==0?"display:block": "display:none" %>'>موجود نیست </span>
                            <span class="alert-success" style='<%#Convert.ToInt16(Eval("ComingSoon"))==1?"display:block": "display:none" %>'>به زودی... </span>
                        </div>
                        <div class="details col-md-12" style='<%#(String.IsNullOrEmpty(Eval("ProductCount").ToString())||Convert.ToInt32(Eval("ProductCount"))>0||Convert.ToInt16(Eval("ComingSoon"))==1)?"display:block": "display:none" %>'>
                            <del class="off-percent off1" style='<%#Eval ("OffPrice").ToString()=="0"?"display:none": "display:block"  %>'>
                                <span class="product_details"><%# SplitMoney(Eval("Price").ToString()) %> <%# Eval("PriceType") %> </span>
                            </del>
                            <div class="off-percent">
                                <span style='<%#Eval("Price").ToString()=="0"?"display:none": "display:inline-block" %>' class="product_details"><%# SplitMoney( (Convert.ToInt64(Eval("Price"))-Convert.ToInt64(Eval("OffPrice"))).ToString())  %> <%# Eval("PriceType") %> </span>
                                <span style='<%#Eval("Price").ToString()=="0"?"display:none": "display:inline-block" %>' class="addicon"></span>
                            </div>
                        </div>
                    </asp:HyperLink>
                </div>
            </li>
        </ItemTemplate>
    </asp:Repeater>
</ul>
