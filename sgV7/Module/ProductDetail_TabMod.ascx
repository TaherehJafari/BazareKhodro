<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductDetail_TabMod.ascx.cs" Inherits="Module_ProductDetail_TabMod" %>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%--<%@ Register Src="~/Module/ProductDetail.ascx" TagName="ProDetail" TagPrefix="NN" %>--%>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="com" TagName="ProductsListOfCategories" %>
<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>
<%@ Register Src="~/Module/Favorites.ascx" TagPrefix="uc1" TagName="Favorites" %>


<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/css/nivo-slider.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/default/default.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-Tab.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/productDetail.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/als_demo.css")%>' rel="stylesheet" />

<div class="product-detaitp col-md-12 col-sm-12 col-xs-12 noPad">
    <div id="product_page" class="product_page col-md-12 col-sm-12 col-xs-12">

        <div class="sp" runat="server" id="dvSepecial" visible="false">
            <span class="spicial"><%=Resources.Resource.Special %></span>
        </div>
        <asp:HiddenField ID="ImageDetailSelect" runat="server"></asp:HiddenField>

        <div id="Progress" style="opacity: 0.05">
        </div>
        <article id="contentnav">
        </article>
        <div id="ProgressBar" style="display: none;">
            <div class="divWaiting2" id="divWaiting">
                <div class="loadmtn" style="z-index: 9999">
                    <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="../Themes/Public/Paging/images/ajax-loader.gif" />
                </div>
            </div>
        </div>
        <div class="domtab col-md-12 col-sm-12 col-xs-12 noPad">
            <ul class="domtabs domtab-color">
                <li class="tab1 active" runat="server" id="LiDet"><a href="#Detail"><%=Resources.Resource.ViewProduct %></a></li>
                <li class="tab4" runat="server" id="LiUpload" visible="false"><a href="#upload"><%=Resources.Resource.AttachedFile %></a></li>
                <li class="tab3" runat="server"><a href="#command"><%=Resources.Resource.ProductDetail %></a></li>
                <li class="tab5" runat="server" id="Licom" visible="false"><a href="#command2"><%=Resources.Resource.Ratings %></a></li>
                <li class="tab2 lasttab" runat="server" id="orderTab"><a href="#what"><%=Resources.Resource.Order %></a></li>
            </ul>
            <div style="display: block;" class="domtabDesc shopping col-md-12 col-sm-12 col-xs-12 noPad">
                <a id="what" name="what"></a>
                <div class="product_title col-md-12 col-sm-12 col-xs-12">
                    <div id="divPrice" runat="server" class="PanelPrice col-md-12 col-sm-12 col-xs-12 noPad">
                    </div>
                    <div id="divImpactBuy" class="col-md-6 col-sm-12 col-xs-12">
                        <asp:Repeater ID="rpPImpactBuy" runat="server" OnItemDataBound="rpPImpactBuy_ItemDataBound">
                            <ItemTemplate>
                                <div class="title-color-tb col-md-12 col-xs-12 noPad">
                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("Title")%>'></asp:Label>
                                </div>
                                <div class="color-tb col-md-12 col-xs-12 noPad">
                                    <div class="radio-select">
                                        <div class="radio-group">
                                            <asp:RadioButtonList Visible='<%# Eval("Type").ToString()=="3"%>' ID="rpValue" RepeatLayout="Table" RepeatDirection="Horizontal" runat="server" OnSelectedIndexChanged="rpValue_SelectedIndexChanged" AutoPostBack="true"></asp:RadioButtonList>
                                        </div>
                                    </div>
                                    <asp:DropDownList Visible='<%# Eval("Type").ToString()=="5"%>' ID="drp" runat="server" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                            </FooterTemplate>
                        </asp:Repeater>
                        <asp:PlaceHolder ID="PlcPrice" runat="server">
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad" id="LabelPrice">
                                <div class="off-price col-md-12 col-sm-12 col-xs-12 noPad">
                                    <span class="lblprice"><%=Resources.Resource.Price %></span>
                                    <asp:Label ID="lblprice" ClientIDMode="Static" runat="server"></asp:Label>
                                    <asp:Label ID="lblPriceUnit" CssClass="lblPriceUnit" runat="server"></asp:Label>
                                </div>
                                <div id="divoff" style="display: none" runat="server" class="left-off col-md-12 col-sm-12 col-xs-12 noPad">
                                    <span class="offtag"><%=Resources.Resource.Discount %> </span>
                                    <asp:Label ID="lblOff" runat="server" ClientIDMode="Static" Text="" CssClass="lbloff"></asp:Label>
                                    <asp:Label ID="lblPriceUnitOff" runat="server"></asp:Label>
                                </div>
                                <div class="ProducerTag col-md-12 col-sm-12 col-xs-12 noPad">
                                    <span class="lblProducerTag"><%=Resources.Resource.Producer %></span>
                                    <asp:Image ID="imgLogo" runat="server" Width="50px" Height="50px" />
                                    <asp:Label ID="lblProducer" ClientIDMode="Static" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hfProducerId" ClientIDMode="Static" runat="server" />
                                </div>
                                <div id="PanelBuy" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                    <div id="divshop" runat="server">
                                        <div class="col-md-4 col-sm-3 col-xs-12 noPad">
                                            <asp:Button ID="OnlineShop_btnAdd" runat="server" class="content_btn" ClientIDMode="Static" Text="<%$Resources:Resource, AddBasket %>" OnClick="OnlineShop_btnAdd_Click" Visible="true" />
                                            <br />
                                            <%--            <asp:Label runat="server" ID="lblMinOrder" CssClass="lblMinOrder" Style="display: none;"></asp:Label>
                                        <asp:Label runat="server" ID="lblMinOrdermsg" CssClass="lblMinOrdermsg" Style="display: none; color: green"></asp:Label>--%>
                                        </div>
                                        <div class="col-md-6 col-sm-12 col-xs-12 add-min noPad">
                                            <input type="image" runat="server" src="~/Themes/Public/Paging/images/plus-red.png" id="OnlineShop_imbUp" class="plus-red">
                                            <span style="color: Red; display: none;" id="OnlineShop_RequiredFieldValidator1">*</span>
                                            <asp:TextBox runat="server" class="txtQuantity" ID="txtCountPtoduct" ClientIDMode="Static" Text="1" value="1"></asp:TextBox>
                                            <input type="image" style="height: 17px;" runat="server" src="~/Themes/Public/Paging/images/104.png" class="minus-red" id="OnlineShop_imbDown">
                                            <asp:Label ID="lblUnitOfProduct" runat="server" Text=""></asp:Label>
                                        </div>
                                    </div>
                                    <div runat="server" id="DivAlarm" class="DivAlarm col-md-12 col-sm-12 col-xs-12 noPad" style="display: none">
                                        <input type="button" id="btnGetAlarmProduct" class="btnGetAlarmProduct" onclick="Info0101();" />
                                        <span><%=Resources.Resource.AvailableProduct %></span>
                                    </div>
                                </div>
                            </div>
                        </asp:PlaceHolder>
                        <div class="dvOrder col-md-12 col-sm-12 col-xs-12 noPad" runat="server" id="dvOrder">
                            <div class="alert alert-success" role="alert">
                                <asp:Label runat="server" ID="lblMinOrder" class="lblAlarm" Text="<%$Resources:Resource, OrderProduct %>"></asp:Label>
                            </div>
                            <asp:Label runat="server" ID="lblPriceOrder" CssClass="lblPriceOrder"></asp:Label>
                            <asp:HiddenField runat="server" ID="hfOrderType" ClientIDMode="Static" Value="1" />
                        </div>
                        <asp:PlaceHolder ID="PlcError" runat="server" Visible="false">
                            <div class="error col-md-12 col-sm-12 col-xs-12 noPad">
                                <div class="alert alert-danger" role="alert">
                                    <asp:Label ID="lblError" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                        </asp:PlaceHolder>
                    </div>
                    <div class="col-md-6 col-sm-12 col-xs-12">
                        <div class="dc-impactdiv col-md-12 col-xs-12 col-sm-12">
                            <div id="LeftSideProduct" class="col-md-12 col-xs-12 col-sm-12 noPad">
                                <ul class="colorss">
                                    <asp:PlaceHolder ID="plcShowDetail" runat="server"></asp:PlaceHolder>
                                </ul>
                                <ul class="colorss">
                                    <asp:Repeater ID="rpShowTopPage" runat="server">
                                        <ItemTemplate>
                                            <li>
                                                <span class="prodt-tit"><%#Eval("Title") %> </span>
                                                <span class="prodt-dc"><%#Eval("Value") %> </span>
                                            </li>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </ul>
                            </div>
                        </div>
                    </div>
                    <div runat="server" id="dvCommingSoon" visible="false">
                        <span class="infu"><%=Resources.Resource.ComingSoon %></span>
                    </div>
                    <div id="divProducers" class="col-md-12 col-sm-12 col-xs-12 table-responsive table-Producers" style="margin-top: 10px;">
                        <table class="table table-bordered" id="grdProducers" style="background: #fff;"></table>
                    </div>
                    <div id="divSenfProducers" runat="server" class="col-md-12 col-sm-12 col-xs-12">
                        <div id="panel-listproducers" data-popup="popup-1">
                            <div class="panel panel-primary panel-listproduct">
                                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                                <div>
                                    <h4 class="head" style="color: black">فروشندگان</h4>
                                </div>
                                <div class="panel-body pdR-10 ">
                                    <div class="col-lg-12">
                                        <asp:Repeater ID="rptSelller" runat="server">

                                            <ItemTemplate>
                                                <div>
                                                    <div style="text-align: center" class="col-lg-2">
                                                        <img style="display: block; margin: auto;"
                                                            alt="" width="35" height="35" src='<%# Eval("Logo").ToString() == string.Empty ? (ResolveUrl("~/Themes/Public/img/no-image-icon-13.png")) : (ResolveUrl("~/Upload/Image/") + Eval("Logo")) %>' />
                                                        <div style="text-align: center">
                                                            &nbsp; <%# Eval("ProducerTitle") %>
                                                        </div>
                                                        <div style="text-align: center">
                                                        </div>
                                                    </div>
                                                    <%--<div style="line-height:1.5" class="col-md-2 col-sm-2 col-xs-2"><%# Eval("Manager") %></div>--%>
                                                    <div class="col-lg-4">
                                                        <div style="line-height: 1.5"><strong style="font-size: 16px;"><%# Eval("MainDesc").ToString() == string.Empty ? Eval("ProductTitle") : Eval("MainDesc") %></strong></div>
                                                        <div style="line-height: 1.5"><%# Eval("Address") %></div>
                                                    </div>
                                                    <div class="col-lg-3" style="line-height: 1.5"><strong style="font-size: 18px;"><%# Eval("Price") %></strong></div>

                                                    <div class="col-lg-3" style="line-height: 1.5; text-align: center; font-size: 19px">
                                                        <a style='<%# "visibility:"+ShowButton(Eval("ContactBy").ToString(), 6) %>' href='https://t.me/<%# Eval("Telegram") %>/'><i class="fa fa-telegram" aria-hidden="true"></i></a>
                                                        <a style='<%# "visibility:"+ShowButton(Eval("ContactBy").ToString(), 3) %>' href='https://www.instagram.com/<%# Eval("Instagram") %>/'><i class="fa fa-instagram" aria-hidden="true"></i></a>
                                                        <a style='<%# "visibility:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' href='https://www.whatsapp.com/<%# Eval("WhatsApp") %>/'><i class="fa fa-whatsapp" aria-hidden="true"></i></a>
                                                        <a style='<%# "visibility:"+ShowButton(Eval("ContactBy").ToString(), 1) %>' href='tel:<%# Eval("Mobile") %>'><i class="fa fa-mobile" aria-hidden="true"></i></a>
                                                        <a style='<%# "visibility:"+ShowButton(Eval("ContactBy").ToString(), 4) %>' href='tel:<%# Eval("PhoneNumber") %>'><i class="fa fa-phone" aria-hidden="true"></i></a>
                                                        <a style='<%# "visibility:"+ShowButton(Eval("ContactBy").ToString(), 7) %>' href='<%# Eval("Website") %>'><i class="fas fa-shopping-cart" aria-hidden="true"></i></a>
                                                        <br />
                                                        <asp:HyperLink ID="hlBuy" Target="_blank" rel="nofollow noopener noreferer noreferrer" CssClass="btn"
                                                            Style='<%# "border-color: purple; margin-right: 15px; width: 91%;opacity:"+(Eval("Price").ToString() == "ناموجود" ? "50% ;": "100%;") %>'
                                                            Visible='<%# Eval("ProductLink").ToString() == string.Empty ? false : true %>' NavigateUrl='<%# Eval("ProductLink") %>' runat="server">خرید اینترنتی</asp:HyperLink><br />
                                                        <a style='<%# "border-color: purple; margin-right: 15px; width: 91%;display:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' target="_blank"
                                                            href='https://wa.me/98<%# Eval("WhatsApp").ToString().StartsWith("0") ? Eval("WhatsApp").ToString().Remove(0, 1) : Eval("WhatsApp") %>?text=سلام،من از سایت الو سنگ با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %>  \n\r آدرس محصول : <%# Request.Url %>'>
                                                            <i class="fa fa-whatsapp" aria-hidden="true"></i>ارتباط آنلاین با فروشنده در واتساپ</a>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="defaultItem" runat="server"
                                                    Visible='<%# rptSelller.Items.Count == 0 %>' Text="موردی یافت نشد" />
                                            </FooterTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="domtabDesc" id="TabDet">
                <a id="Detail" name="Detail"></a>
                <asp:HyperLink ID="hfProduct" runat="server"></asp:HyperLink>
                <div class="product_content col-md-12 col-xs-12 col-sm-12 noPad">
                    <div class="product-left col-md-12 col-xs-12 col-sm-12">
                        <div class="mtb">
                            <div class="paginationn dark1">
                                <div class="Sitemap">
                                    <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                                    <asp:Repeater ID="rpSiteMap" runat="server">
                                        <ItemTemplate>
                                            <h2>
                                                <asp:HyperLink ID="hf" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"?GetRouteUrl("Category", new {CategoryId = Eval("Id")}):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id")}) %>' runat="server"><%#Eval("Title") %></asp:HyperLink>
                                            </h2>
                                        </ItemTemplate>
                                        <SeparatorTemplate>
                                            <span class="Sp">»
                                            </span>
                                        </SeparatorTemplate>
                                        <FooterTemplate>
                                            <span class="Sp">»
                                            </span>
                                            <h1>
                                                <asp:HyperLink ID="hfProduct" runat="server"></asp:HyperLink>
                                            </h1>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-7 col-xs-12 col-sm-12">
                        <span style="" class="moreinfo">
                            <asp:Label ID="OnlineShop_LabelProductName" runat="server"></asp:Label>
                        </span>
                    </div>
                    <div class="mainproduct col-md-5 col-xs-12 col-sm-12">
                        <%--عکس محصول--%>
                        <div class="product-right col-md-12 col-xs-12 col-sm-12 noPad" id="divImage" runat="server">
                            <div id="RightSideProduct">
                                <div class="zoom-wrapper">
                                    <div>
                                        <asp:PlaceHolder ID="plcFavorite" runat="server"></asp:PlaceHolder>
                                        <div id="divShowCompare" runat="server" style="display: inline-block;">
                                            <a id="ProductComapreLink" runat="server">
                                                <i class="fas fa-exchange-alt compare-icon" title="<%=Resources.Resource.Compare %>"></i>
                                            </a>
                                        </div>
                                    </div>
                                    <div class="zoom-left">
                                        <div class="zoominner">
                                            <img id="zoom_03f" src="ddd" data-zoom-image="" runat="server" />
                                        </div>
                                        <div id="lista1" class="als-container">
                                            <span class="als-prev"></span>
                                            <div class="als-viewport">
                                                <div id="gallery_01f">
                                                    <div class="gallery_01f">
                                                        <asp:Repeater ID="repGallery" runat="server">
                                                            <HeaderTemplate>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <a href="#" class="elevatezoom-gallery" data-update="" id="HyperLink1" data-image='<%#"../../Upload/Image/Small/"+Eval("Image") %>' data-zoom-image='<%#"../../Upload/Image/Large/"+Eval("Image") %>' runat="server">
                                                                    <%-- <a  class="elevatezoom-gallery"  data-update="" title='<%#Eval("Title")%>'  data-image='<%#"~/Upload/Image/Small/"+Eval("Image") %>' data-zoom-image='<%#"/../Upload/Image/large/"+Eval("Image") %>' >--%>
                                                                    <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/small/"+Eval("Image") %>' AlternateText='<%#Eval("Title") %>' Width="55" Height="55px" />
                                                                </a>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                            </div>
                                            <span class="als-next"></span>
                                        </div>
                                        <a href="#" class="jTscrollerPrevButton"></a>
                                        <a href="#" class="jTscrollerNextButton"></a>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--عکس محصول--%>
                        <%-- <div id="SimilarProductsTitle1" class="mainpic">
                            <div class="SimilarProductsTtitle" id="lblTitle" runat="server">
                            </div>
                        </div>--%>
                    </div>
                    <div class="col-md-5 col-sm-12 col-xs-12 noPad" visible="false" runat="server" id="divSetProducer">
                        <asp:HyperLink CssClass="btn" Style="border-color: purple; margin-right: 15px; width: 94%" runat="server" ID="hlSetProducer">درخواست تامین کالا</asp:HyperLink>
                    </div>

                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <div class="summeryy col-md-12 col-sm-12 col-xs-12 mt-20" style="display: none;">
                            <div class="summary" runat="server" id="divsummery">
                                <%-- <asp:Label ID="lblsumery" runat="server" Text='<%#Eval("Summery")%>'></asp:Label>--%>
                            </div>
                        </div>
                    </div>
                    <asp:PlaceHolder ID="Plc_Product" runat="server">
                        <div id="categories" class="col-md-12 col-sm-12 col-xs-12 mb-5 mt-20">
                            <div id="divRelated" class="SimilarProducts" runat="server">
                                <div class="SimilarProductsLableDiv">
                                    <asp:Label ID="Label1" CssClass="SimilarProductsLable" runat="server" Text="<%$Resources:Resource, RelatedProducts %>"></asp:Label>
                                </div>
                                <div class="relatidpr">
                                    <com:ProductsListOfCategories runat="server" ID="ProductsListOfCategories" />
                                </div>
                            </div>
                        </div>

                    </asp:PlaceHolder>
                </div>
            </div>
            <div class="domtabDesc zahra" style="display: none;" runat="server" id="alldt">
                <a id="command" name="command"></a>
                <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                    <ItemTemplate>
                        <div class="Clear col-md-12 col-sm-12 col-xs-12 noPad" id="Parent">
                            <div class="divRight">
                                <div class="Label" runat="server" visible="false" id="lblParent"><%#Eval("Title")%></div>
                            </div>
                        </div>
                        <div class="Clear" id="Chield">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <asp:Repeater ID="rpPChield" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                                        <ItemTemplate>
                                            <div class="Clear information" runat="server" id="dvMain">
                                                <div class="divRight divright1 col-md-3 col-sm-12 col-xs-12">
                                                    <div class="DivFieldSection">
                                                        <asp:HiddenField ID="hfId" Value='<%#Eval("Id")%>' runat="server" />
                                                        <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />

                                                        <asp:Label ID="Label1" runat="server" class="detailt" Text='<%# Eval("Title")%>'></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="Clear value1 col-md-9 col-sm-12 col-xs-12" id="Value">
                                                    <asp:Image ID="imgValue" Visible="false" ImageUrl='<%#Eval("ChbValue").ToString()==""?"~/Themes/Admin/Image/uncheck.png":(Convert.ToBoolean(Eval("ChbValue"))==true? "~/Themes/Admin/Image/checked.png":"~/Themes/Admin/Image/uncheck.png")%>' runat="server" />
                                                    <asp:Label ID="lblValue" Visible="false" runat="server" Text='<%#Eval("TextValue")%>'></asp:Label>
                                                    <asp:Label ID="lblValueDetail" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="domtabDesc" style="display: none;" runat="server" id="Tabcom" visible="false">
                <a id="command2" name="command2"></a>
                <div class="product_content">
                    <asp:HiddenField ID="CommentType" runat="server"></asp:HiddenField>
                    <asp:Label ID="LblTitleModule" runat="server" Text="" ClientIDMode="Static" CssClass="LblTitleContactUs" ClientID="LblTitle">
                        <Info:Info runat="server" ID="Info3" PublicId="11" />
                    </asp:Label>
                    <asp:PlaceHolder ID="plcComment" runat="server"></asp:PlaceHolder>

                </div>
            </div>
            <div class="domtabDesc" style="display: none;" runat="server" id="TabUpload" visible="false">
                <a id="upload" name="upload"></a>
                <div class="product_content col-md-12 col-sm-12 col-xs-12">
                    <asp:HiddenField ID="hfImagename" runat="server" />
                    <asp:HiddenField ID="hfuploadId" runat="server" />
                    <div class="Clear">
                        <div id="divRight">
                            <asp:Repeater ID="repFileUpload" runat="server">
                                <HeaderTemplate>
                                    <div></div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div class="divRight file-block col-md-12 col-sm-12 col-xs-12 noPad">
                                        <div runat="server" id="dvOtherFiles" visible='<%# !IsFilm(Eval("FileName").ToString()) %>'>
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Themes/Public/Paging/images/DownloadIcon.png" Width="30" Height="30" />
                                            <span class="divRightTitle">
                                                <%#Eval("Title")%>
                                            </span>
                                        </div>

                                        <span class="divRightFile pull-left">
                                            <asp:Button runat="server" CssClass="btn btn-success" ID="btndownload" OnClick="linkfileName_Click" CommandArgument='<%#Eval("FileName") %>' CommandName='<%#Eval("Title") %>' Text="<%$Resources:Resource, Download %>" />
                                        </span>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-12 col-xs-12 col-sm-12">
            <asp:PlaceHolder ID="plcKeyword" runat="server">

                <div class="keyword col-md-12 noPad">
                    <%=Resources.Resource.keywords %>:

                    <asp:Repeater ID="rpKeyword" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
                        <ItemTemplate>
                            <asp:HyperLink ID="Url" runat="server">
                                    <h4>
                                        <%#Eval("Title")%>
                                    </h4>
                            </asp:HyperLink>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:PlaceHolder>
        </div>
        <script src='<%=ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>
        <script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.elevatezoom.js")%>' type="text/javascript"></script>
        <script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.pack.js")%>' type="text/javascript"></script>
        <script src='<%=  ResolveUrl("~/Themes/Public/shop/js/domtab.js")%>' type="text/javascript"></script>
        <script src='<%= ResolveUrl("~/Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>

        <script type="text/javascript">
            $(window).load(function () {
                if ($('#slider img').length > 0) {
                    $('#slider').nivoSlider();
                }

                if ($(".tab2").hasClass("active")) {
                    $(this).siblings().removeClass("active");
                    $('#TabDet').css("display", "none");
                    $(".shopping").css("display", "block");
                }
            });
            $(document).ready(function () {

                $(".tab1 > a").click(function () {
                    $(".shopping").removeClass("shoppingy").addClass("shoppingno");
                });
                $(".tab3 > a").click(function () {
                    $(".shopping").removeClass("shoppingy").addClass("shoppingno");
                });
                $(".tab4 > a").click(function () {

                    $(".shopping").removeClass("shoppingy").addClass("shoppingno");
                });
                $(".tab2 > a").click(function () {
                    $(".shopping").removeClass("shoppingno").addClass("shoppingy");

                });

            });
        </script>
        <script type="text/javascript">
            $(function () {
                $('#contactFrame').css('width', '100%');
            });
            function SuccessSubmit(Msg) {
                alert(Msg);
            }

            function NoAccessAlert(Msg, ProductId) {
                if (Msg == 'ACCESS')
                    window.location.href = "../../LevelUpgrade/" + ProductId;
                else if (Msg == 'LOGIN') {
                    if (window.confirm('این صفحه فقط برای اعضای سایت قابل مشاهده است. آیا مایل هستید به صفحه ورود در سایت ارسال شوید؟  ')) {
                        window.location.href = '<%: this.ResolveClientUrl("~/Login.aspx") %>';
                    }
                    else
                        window.location.href = '<%: this.ResolveClientUrl("~/Login.aspx") %>';
                }
            }

            function SetAlarmProduct() {
                $(".btnGetAlarmProduct").prop('disabled', true);
                $(".btnGetAlarmProduct").prop('class', 'AlarmProduct');
            }
            $(document).ready(function () {

                $("#txtCountPtoduct").keyup(function (e) {

                    var t = $("#txtCountPtoduct").val(),
                        a = e.which ? e.which : e.keyCode;
                    if (a >= 1776 && a <= 1785) {
                        i = a - 1728;
                        t = String.fromCharCode(i)
                    } else if (a >= 1632 && a <= 1641) {
                        var i = a - 1584;
                        t = String.fromCharCode(i)
                    }
                    this.value = t.replace(/[^0-9\.]/g, "")
                    return upto('txtCountPtoduct', 0, -1);



                });

                $('#<%=zoom_03f.ClientID%>').elevateZoom({
                    constrainType: "height", constrainSize: 274,
                    zoomType: "lens", containLensZoom: true,
                    gallery: 'gallery_01f',
                    cursor: 'pointer', galleryActiveClass: "active"
                });

                $('#<%=zoom_03f.ClientID%>').bind("click", function (e) {
                    var ez = $('#<%=zoom_03f.ClientID%>').data('elevateZoom');
                    ez.closeAll(); //NEW: This function force hides the lens, tint and window	
                    $.fancybox(ez.getGalleryList());
                    return false;
                });
            });
        </script>
    </div>
</div>
