<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Product_Design2.ascx.cs" Inherits="Module_Product_Design2" %>






<%--ماژول نمایش محصول است--%>
<asp:PlaceHolder ID="Plc_Product_All" runat="server">
    <div class="productswiper">
        <div class="swiper-wrapper rowsame">

            <asp:Repeater ID="repListProduct" OnItemDataBound="repListProduct_ItemDataBound" OnItemCommand="repListProduct_ItemCommand"
                runat="server">
                <ItemTemplate>
                    <div class="swiper-slide colsame">
                        <asp:HyperLink runat="server"  ID="hfImg">
                        <div class="product-container">
                            <div>
                               <asp:Image ID="imgProduct" runat="server" CssClass="img-responsive img-product" alt='<%# Eval("Title") %>' />
                            </div>

                            <div class="product-info">
                                <p class="product-name">
                                  <%# Eval("Title") %>
                                </p>

                                <div class="new-price">
                                   <%-- <small class="discount">10%
                                    </small>--%>

                                    <small>  <%# (Convert.ToInt64(Eval("Price")) > Convert.ToInt64(Eval("OffPrice"))) ? SplitMoney((Convert.ToInt64(Eval("Price")) - Convert.ToInt64(Eval("OffPrice"))).ToString()) : "0"  %> <%# Eval("PriceType") %> 
                                    </small>
                                </div>

                                <div>
                                    <%--<small class="last-price">4,800,000
                                    </small>--%>
                                </div>
                            </div>
                        </div>
                        </asp:HyperLink>
                    </div>

                    <%--<div class="swiper-slide">
                <div class="product-container">
                    <div>
                        <div class="product-img">
                            <a href="#">
                                <asp:Image ID="imgProduct" runat="server" class="primary-img" alt='<%# Eval("Title") %>' />
                                <asp:Image ID="imgProductover" runat="server" class="secondary-img" alt='<%# Eval("Title") %>' />

                            </a>
                        </div>
                        <img src="assets/images/main_page/product.jpg" alt="">
                    </div>

                    <div class="product-info">
                        <p class="product-name">
                            کالای شماره 1
                        </p>

                        <div class="new-price">
                            <small class="discount">10%
                            </small>

                            <small>1,400,000 تومان
                            </small>
                        </div>

                        <div>
                            <small class="last-price">4,800,000
                            </small>
                        </div>
                    </div>
                </div>
            </div>--%>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>


</asp:PlaceHolder>
