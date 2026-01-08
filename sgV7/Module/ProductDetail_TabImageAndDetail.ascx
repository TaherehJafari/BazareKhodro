<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductDetail_TabImageAndDetail.ascx.cs" Inherits="Module_ProductDetail_TabImageAndDetail" %>

<%--ماژول نمایش جزییات محصول به صورت تبهای مختلف برای نمایش تصاویر مختلف از سایت است--%>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="com" TagName="ProductsListOfCategories" %>
<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>
<%@ Register Src="~/Module/Favorites.ascx" TagPrefix="uc1" TagName="Favorites" %>


<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/css/nivo-slider.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/default/default.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/productDetail.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-TabImage.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/Gallery/118/pgwslider.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/als_demo.css")%>' rel="stylesheet" />
<script src="../Themes/Admin/Js/jquery.js"></script>
<style>
    .dot {
        height: 7px;
        width: 7px;
        margin: 0 2px;
        background-color: #bbb;
        border-radius: 50%;
        display: inline-block;
        transition: background-color 0.6s ease;
    }

    .radio-select label {
        border: none !important
    }

    .heart {
        font-size: 20px;
        color: #b4acac !important;
        background-color: unset !important;
        border: none !important;
    }

    .slideshow-container {
        position: relative;
    }

    .SimilarProducts {
        background-color: #f2f2f2 !important;
    }
    /* Slides */
    .mySlides {
        display: none;
        margin-top: 6px;
        text-align: center;
    }

    /* Next & previous buttons */
    .prev, .next {
        cursor: pointer;
        position: absolute;
        top: 50%;
        width: auto;
        margin-top: -30px;
        padding: 16px;
        color: #888;
        font-weight: bold;
        font-size: 20px;
        border-radius: 0 3px 3px 0;
        user-select: none;
        right: 83%;
    }

    /* Position the &quot;next button&quot; to the right */
    .next {
        background: url(Themes/slider/nivo-slider/default/leftbefore.png) no-repeat !important;
        position: absolute;
        right: 35px;
        border-radius: 3px 0 0 3px;
        z-index: 1000;
    }

    ul.domtabs {
        margin-top: 9px;
        line-height: 54px !important;
    }
    /* On hover, add a black background color with a little bit see-through */
    .prev:hover, .next:hover {
        background-color: rgba(0,0,0,0.8);
        color: white;
    }

    .paginationn.dark1 {
        color: white !important;
        position: relative;
        top: 24px;
    }

    div.domtab {
        background: #4f4a4a none repeat scroll 0 0;
        border: 1px solid #4f4a4a !important;
        border-radius: 4px;
        box-shadow: unset !important;
        margin: 10px auto 20px !important;
    }

    .SimilarProductsLable {
        display: inline-block;
        font-size: 22px !important;
        padding: 9px 4px;
        border-bottom: none !important;
    }

    .SimilarProductsLableDiv {
        text-align: center;
        font-size: 20px;
    }

    .nav-tabs > li.active > a, .nav-tabs > li.active > a:hover, .nav-tabs > li.active > a:focus {
        background-color: #4f4a4a !important;
        color: #000;
        color: white !important;
    }

    .nav-tabs {
        background: #4f4a4a !important;
        padding: 0px;
    }

    .product-detail-page {
        margin-top: 0px !important;
        margin-bottom: 0px !important;
        background: none !important;
        padding: 6px 9px;
        border: none !important;
        border-radius: 8px;
    }

    ul.domtabs a:link, ul.domtabs a:visited, ul.domtabs a:active, ul.domtabs a:hover {
        width: auto;
        padding: 0 15px;
        display: block;
        background-color: #4f4a4a !important;
        color: #707580;
        height: 3em;
        font-weight: bold;
        text-decoration: none;
        color: white !important;
    }

    .colorss > li {
        background-color: unset !important;
    }

    .prodt-dc {
        padding-top: 0 !important;
        color: black !important;
    }

    .prodt-tit {
        background: unset !important;
        color: black;
    }

    .product-right {
        background: unset !important
    }

    .nav-tabs > li.active > a, .nav-tabs > li.active > a:focus, .nav-tabs > li.active > a:hover {
        border: none !important;
    }

    .Sitemap h2 a, .Sitemap h1 a {
        color: white !important
    }

    div.domtab {
        background: unset !important
    }

    ul.domtabs li.active a:link, ul.domtabs li.active a:visited, ul.domtabs li.active a:active, ul.domtabs li.active a:hover {
        background-color: #4f4a4a !important;
        color: #2196f3;
        color: white !important;
        border-left: solid 1px white;
    }

    .prodt-dc {
        margin-right: -6px !important;
    }

    .next img {
        position: relative;
        right: -64px;
    }

    .prev img {
        position: relative;
        right: 32px;
        top: 1px;
    }

    .fa-heart:hover {
        color: #22bbda !important;
    }

    .fa-share-alt:hover {
        color: #22bbda !important;
    }

    .fa-balance-scale:hover {
        color: #22bbda !important;
    }

    ul.domtabs {
        line-height: 53px;
    }

    .img-res {
        display: block;
        margin: auto;
    }

    .SimilarProducts {
        border: none !important
    }

    .SimilarProductsLableDiv {
        color: #000 !important;
        background-color: unset !important;
        border-bottom: none !important;
    }

    ul.domtabs {
        line-height: 30px;
    }
</style>
<div class="product-detaitp col-md-12 col-sm-12 col-xs-12 noPad">
    <div id="product_page" class="product_page col-md-12 col-sm-12 col-xs-12">
        <div class="sp" runat="server" id="dvSepecial" visible="false">
            <span class="spicial"><%=Resources.Resource.Special %></span>
        </div>
        <div class="col-md-12 mb-15">
            <div></div>
            <ul class="nav nav-tabs" role="tablist">
                <asp:HiddenField ID="ImageDetailSelect" runat="server"></asp:HiddenField>
                <asp:Repeater runat="server" ID="rptTabs" Visible="false">
                    <ItemTemplate>
                        <li role="presentation" class='<%# Container.ItemIndex==0?"active":"" %>'><a href='<%# Eval("Value", "#{0}") %>' role="tab" id='<%# Eval("Value", "{0}-tab") %>' data-toggle="tab" aria-controls='<%# Eval("Value", "{0}") %>' aria-expanded="true">
                            <%# Eval("Name") %></a>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
                <div class="mtb1 col-md-12 col-xs-12">
                    <div class="paginationn dark1 col-md-8 col-xs-12">
                        <div class="Sitemap" style="color: white !important">
                            <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                            <h2>مشخصات محصول/</h2>
                            <asp:Repeater ID="rpSiteMap" runat="server">
                                <ItemTemplate>
                                    <h2>
                                        <asp:HyperLink ID="hf" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"?GetRouteUrl("Category", new {CategoryId = Eval("Id")}):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id")}) %>' runat="server"><%#Eval("Title") %></asp:HyperLink>
                                    </h2>
                                </ItemTemplate>
                                <SeparatorTemplate>
                                    <span class="Sp">،
                                    </span>
                                </SeparatorTemplate>
                                <FooterTemplate>
                                    <span class="Sp">،
                                    </span>
                                    <h1>
                                        <asp:HyperLink ID="hfProduct" runat="server"></asp:HyperLink>
                                    </h1>

                                </FooterTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                    <div class="col-md-4 col-sm-12 col-xs-12 div-min">
                        <div class="domtab col-md-12 col-sm-12 col-xs-12 noPad">
                            <ul class="domtabs">

                                <li class="tab2 active"><a href="#what" style="padding-right: 0px;"><%=Resources.Resource.Text %><span style="padding-right: 12px;">|</span></a></li>
                                <li class="tab1 " id="LiDet"><a href="#Detail" style="padding-right: 0px;"><%=Resources.Resource.ViewProduct %><span style="padding-right: 12px;">|</span></a></li>
                                <li class="tab3" runat="server" id="Licom" visible="false"><a style="padding-right: 0px;" href="#command"><%=Resources.Resource.Ratings %><span style="padding-right: 12px;">|</span></a></li>

                                <li id="divShowCompare" runat="server" style="display: inline-block;">
                                    <a id="ProductComapreLink" runat="server">مقایسه کنید
                                    </a>
                                </li>
                            </ul>



                        </div>
                    </div>
            </ul>
            <!-- Tab panes -->
            <div class="col-md-6 col-sm-12 col-xs-12">
                <div class="tab-content col-md-12">
                    <div style="display: inline-grid; position: relative; top: 68px; z-index: 10;">
                        <asp:PlaceHolder ID="plcFavorite" runat="server"></asp:PlaceHolder>
                        <i class="fa fa-share-alt" style="text-align: center; color: #b4acac; font-size: 20px; position: relative; top: 12px;"></i>
                        <i class="fa fa-balance-scale" style="text-align: center; color: #b4acac; font-size: 20px; position: relative; top: 25px;"></i>
                        <%--  <div id="divShowCompare" runat="server" style="display: inline-block;">
                                        <a id="ProductComapreLink" runat="server">--%>
                        <%--<i class="fas fa-exchange-alt compare-icon" title="<%=Resources.Resource.Compare %>"></i>--%>
                        <%--    </a>
                                    </div>--%>
                    </div>
                    <asp:Repeater runat="server" ID="rptTabsSub" OnItemDataBound="rptTabsSub_ItemDataBound">
                        <ItemTemplate>
                            <div class='<%# Container.ItemIndex==0?"tab-pane animated fadeInDown active in":"tab-pane animated fadeInDown" %>' role="tabpanel" id='<%# Eval("Value", "{0}") %>' aria-labelledby='<%# Eval("Value", "{0}-tab") %>'>

                                <div class="product-right col-md-12 col-xs-12">
                                    <div class="slideshow-container">

                                        <asp:Repeater ID="repGallery" runat="server">
                                            <ItemTemplate>
                                                <div class="mySlides">

                                                    <a href='<%#Eval("adress") %>' runat="server">
                                                        <asp:Image CssClass="img-res" ID="Image2" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/large/"+Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' />
                                                    </a>
                                                </div>

           </ItemTemplate>     
  </asp:Repeater>
     
<a class="prev" onclick="plusSlides(-1)"><img src="/Themes/slider/nivo-slider/default/leftafter.png" /></a>
<a class="next" onclick="plusSlides(1)"><img src="/Themes/slider/nivo-slider/default/rightafter.png" /></a>
     
<div  class="div" style="text-align:center;border: solid 1px #3bc2de;
border-radius: 10px;
padding: 0px;width:10%;display:block;margin:auto">

                                            <span class="dot" onclick="currentSlide(1)"></span>

                                            <span class="dot" onclick="currentSlide(2)"></span>


                                        </div>
                                    </div>
                                </div>
                                <%--  <div id="RightSideProduct">
                                        <div id="lista1" class="als-container">
                                            <span class="als-prev"></span>
                                            <div class="als-viewport">
                                                <ul class="pgwSlider" id='<%# Eval("Value", "Gall_{0}") %>'>
                                                    <asp:Repeater ID="repGallery" runat="server">
                                                        <HeaderTemplate>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <li>
                                                                <a href='<%#Eval("adress") %>' runat="server">
                                                                    <asp:Image ID="Image2" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/large/"+Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' Width="60" />
                                                                </a>
                                                            </li>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </ul>
                                            </div>
                                            <span class="als-next"></span>
                                        </div>
                                    </div>--%>
                            </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div class="product-left col-md-5 col-xs-12 pd-15" style="margin-top: 68px;">

                    <div class="product-lefttop1 col-md-12 col-sm-12 col-xs-12">

                        <div id="divPrice" runat="server" class="PanelPrice">
                            <div class="dc-impactdiv col-md-12 col-xs-12 col-sm-12 noPad">
                                <div id="LeftSideProduct" class="col-md-12 col-xs-12 col-sm-12 noPad">
                                    <asp:Label runat="server" ID="lblTitle"></asp:Label>
                                    <ul class="colorss" style="list-style: circle">
                                        <asp:PlaceHolder ID="plcShowDetail" runat="server"></asp:PlaceHolder>
                                    </ul>
                                    <ul class="colorss" style="list-style: circle">
                                        <asp:Repeater ID="rpShowTopPage" runat="server">
                                            <ItemTemplate>
                                                <li>
                                                    <span class="prodt-tit"><%#Eval("Title") %>:</span>
                                                    <span class="prodt-dc"><%#Eval("Value") %></span>
                                                </li>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        <li class="tab4" runat="server" id="LiUpload" visible="false"><a href="#upload" style="padding-right: 0px;"><i class="fa fa-download"></i>دانلود دفترچه راهنما </a></li>
                                    </ul>
                                </div>
                            </div>
                            <div id="divImpactBuy" class="col-md-12 col-xs-12 col-sm-12 divImpactBuy noPad">
                                <asp:Repeater ID="rpPImpactBuy" runat="server" OnItemDataBound="rpPImpactBuy_ItemDataBound">
                                    <ItemTemplate>
                                        <div class="title-color-tb col-md-12 col-xs-12 noPad">
                                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("Title")%>'></asp:Label>
                                        </div>
                                        <div class="color-tb col-md-12 col-xs-12 noPad">
                                            <div class="radio-select">
                                                <div class="radio-group">
                                                    <asp:RadioButtonList Visible='<%# Eval("Type").ToString()=="3" ||  Eval("Type").ToString()=="5"%>' ID="rpValue" RepeatLayout="Table" RepeatDirection="Horizontal" runat="server" OnSelectedIndexChanged="rpValue_SelectedIndexChanged" AutoPostBack="true"></asp:RadioButtonList>:
                                                </div>
                                            </div>

                                            <asp:DropDownList Visible="false" ID="drp" runat="server" CssClass="form-control" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                    </FooterTemplate>
                                </asp:Repeater>
                                <asp:PlaceHolder ID="PlcPrice" runat="server">
                                    <div class="col-md-12 col-sm-12 col-xs-12 noPad" id="LabelPrice">
                                        <div id="PanelBuy" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                            <div id="divshop" runat="server">
                                                <div class="col-md-8 col-sm-12 col-xs-12 noPad">
                                                    <%-- <span class="lblprice"><%=Resources.Resource.Price %></span>--%>
                                                    <div class="content_btn col-md-12">
                                                        <asp:Label ID="lblprice" ClientIDMode="Static" runat="server"></asp:Label>
                                                        <asp:Label ID="lblPriceUnit" CssClass="lblPriceUnit1" runat="server"></asp:Label>

                                                        <asp:Button ID="OnlineShop_btnAdd" runat="server" class="content_btn" ClientIDMode="Static" Text="<%$Resources:Resource, AddBasket %>" OnClick="OnlineShop_btnAdd_Click" />

                                                    </div>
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
                                                <span><%=Resources.Resource.AvailableProduct %>  </span>
                                            </div>
                                        </div>
                                        <div id="divoff" style="display: none" runat="server" class="left-off col-md-12 col-sm-12 col-xs-12 noPad">
                                            <span class="offtag"><%=Resources.Resource.Discount %> </span>
                                            <asp:Label ID="lblOff" runat="server" ClientIDMode="Static" Text="" CssClass="lbloff"></asp:Label>
                                            <asp:Label ID="lblPriceUnitOff" runat="server" Style="color: #419b45"></asp:Label>
                                        </div>
                                        <div class="ProducerTag col-md-12 col-sm-12 col-xs-12 noPad">
                                            <span class="lblProducerTag"><%=Resources.Resource.Producer %></span>
                                            <asp:Image ID="imgLogo" runat="server" Width="50px" Height="50px" />
                                            <asp:Label ID="lblProducer" ClientIDMode="Static" runat="server"></asp:Label>
                                            <asp:HiddenField ID="hfProducerId" ClientIDMode="Static" runat="server" />
                                        </div>
                                    </div>
                                </asp:PlaceHolder>

                            </div>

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
                            <div visible="false" runat="server" id="divSetProducer">
                                <asp:HyperLink CssClass="btn" Style="border-color: purple; margin-right: 15px; width: 100%" runat="server" ID="hlSetProducer">درخواست تامین کالا</asp:HyperLink>
                            </div>

                            <div runat="server" id="dvCommingSoon" visible="false">
                                <span class="infu"><%=Resources.Resource.ComingSoon %></span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-lg-12 col-sm-12" style="display: block;" class="domtabDesc tab2">
                    <a id="what" name="what"></a>
                    <div class="product_title">
                        <span style="">
                            <asp:Label ID="OnlineShop_LabelProductName" runat="server"></asp:Label>
                        </span>
                    </div>
                </div>
                <div class="domtabDesc tab3" style="display: none;" runat="server" id="Tabcom" visible="false">
                    <a id="command" name="command"></a>
                    <div class="product_content">
                        <asp:HiddenField ID="CommentType" runat="server"></asp:HiddenField>
                        <asp:Label ID="LblTitleModule" runat="server" Text="" ClientIDMode="Static" CssClass="LblTitleContactUs" ClientID="LblTitle">
                            <Info:Info runat="server" ID="Info3" PublicId="11" />
                        </asp:Label>
                        <asp:PlaceHolder ID="plcComment" runat="server"></asp:PlaceHolder>
                    </div>
                </div>
                <div class="domtabDesc tab4" style="display: none;" runat="server" id="TabUpload" visible="false">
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
                                            <asp:Image ID="Image1" CssClass="imgDownload" runat="server" ImageUrl="~/Themes/Public/Paging/images/DownloadIcon.png" Width="30" Height="30" />
                                            <span class="divRightTitle">
                                                <%#Eval("Title")%>
                                            </span>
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
                <div class="domtabDesc tab1" id="TabDet">
                    <a id="Detail" name="Detail"></a>
                    <div class="product_content">
                        <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                            <ItemTemplate>
                                <div class="Clear" id="Parent">
                                    <div class="divRight">
                                        <div class="DivFieldSection">
                                            <div class="Label" runat="server" visible="false" id="lblParent"><%#Eval("Title")%></div>
                                        </div>
                                    </div>
                                </div>
                                <div class="Clear" id="Chield">
                                    <div class="divRight" style="width: 100%">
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


                                                            <%--                                                            <asp:Repeater ID="rpValue" runat="server">
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("Id")%>' runat="server" />
                                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("ValueName")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <SeparatorTemplate>
                                                                    ,
                                                                </SeparatorTemplate>
                                                            </asp:Repeater>--%>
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
                </div>
            </div>
        </div>
    </div>
    <div id="Progress" style="opacity: 0.05">
    </div>

    <article id="contentnav">
    </article>
    <div id="divProducers" class="col-md-12 col-sm-12 col-xs-12 table-responsive table-Producers">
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
                    <table class="col-lg-12">
                        <asp:Repeater ID="rptSelller" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td style="text-align: center">
                                        <%# Eval("ProducerTitle") %>
                                        <br />
                                        <img alt="" width="35" height="35" src='<%# Eval("Logo").ToString() == string.Empty ? (ResolveUrl("~/Themes/Public/img/no-image-icon-13.png")) : (ResolveUrl("~/Upload/Image/") + Eval("Logo")) %>' />
                                        <br />
                                        <%# Eval("ProvienceName") %> - <%# Eval("CityName") %>
                                    </td>
                                    <%--<div style="min-height: 55px" class="col-md-2 col-sm-2 col-xs-2"><%# Eval("Manager") %></div>--%>
                                    <td style="min-height: 55px"><strong style="font-size: 16px;"><%# Eval("MainDesc").ToString() == string.Empty ? Eval("ProductTitle") : Eval("MainDesc") %></strong>
                                        <br />
                                        <%# Eval("SecondDesc") %>
                                    </td>
                                    <td style="min-height: 55px"><%# Function.SetInsertTime(Eval("UpdateDate").ToString()) %><br />
                                        <strong style="font-size: 28px;"><%# Eval("Price") %></strong></td>
                                    <td style="text-align: center; font-size: 19px">
                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 6) %>' target="_blank" href='https://t.me/<%# Eval("Telegram") %>/'><i class="fa fa-telegram" aria-hidden="true"></i></a>
                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 3) %>' target="_blank" href='https://www.instagram.com/<%# Eval("Instagram") %>/'><i class="fa fa-instagram" aria-hidden="true"></i></a>
                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' target="_blank" href='https://wa.me/98<%# Eval("WhatsApp").ToString().StartsWith("0") ? Eval("WhatsApp").ToString().Remove(0, 1) : Eval("WhatsApp") %>?text=سلام،من از سایت الو سنگ با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %>  \n\r آدرس محصول : <%# Request.Url %>'><i class="fa fa-whatsapp" aria-hidden="true"></i></a>
                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 1) %>' target="_blank" href='tel:<%# Eval("Mobile") %>'><i class="fa fa-mobile" aria-hidden="true"></i></a>
                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 4) %>' target="_blank" href='tel:<%# Eval("PhoneNumber") %>'><i class="fa fa-phone" aria-hidden="true"></i></a>
                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 2) %>' target="_blank" href='mailto:<%# Eval("Email") %>?subject=خرید<%# Eval("MainDesc") %>&body=سلام،من از سایت الو سنگ با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %> \n\r آدرس محصول : <%# Request.Url %>'><i class="fa fa-envelope" aria-hidden="true"></i></a>
                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 7) %>' target="_blank" href='<%# Eval("Website") %>'><i class="fas fa-shopping-cart" aria-hidden="true"></i></a>
                                        <br />
                                        <asp:HyperLink ID="hlBuy" Target="_blank" rel="nofollow noopener noreferer noreferrer" CssClass="btn"
                                            Style='<%# "border-color: purple; margin-right: 15px; width: 91%;opacity:"+(Eval("Price").ToString() == "ناموجود" ? "50% ;": "100%;") %>'
                                            Visible='<%# Eval("ProductLink").ToString() == string.Empty ? false : true %>' NavigateUrl='<%# Eval("ProductLink") %>' runat="server">خرید اینترنتی</asp:HyperLink><br />
                                        <a style='<%# "border-color: purple; margin-right: 15px; width: 91%;display:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' target="_blank"
                                            href='https://wa.me/98<%# Eval("WhatsApp").ToString().StartsWith("0") ? Eval("WhatsApp").ToString().Remove(0, 1) : Eval("WhatsApp") %>?text=سلام،من از سایت الو سنگ با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %>  \n\r آدرس محصول : <%# Request.Url %>'>
                                            <i class="fa fa-whatsapp" aria-hidden="true"></i>ارتباط آنلاین با فروشنده در واتساپ</a>
                                    </td>
                                    <tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="defaultItem" runat="server"
                                    Visible='<%# rptSelller.Items.Count == 0 %>' Text="برای این کالا قیمتی ثبت نشده است. برای ثبت قیمت و قرار گرفتن در لیست فروشندگان کالا " />
                                <asp:HyperLink ID="hlRedirect" runat="server" Visible='<%# rptSelller.Items.Count == 0 %>'
                                    NavigateUrl='<%# ResolveUrl("~/SenfProducer.aspx?ProId=" + HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]) %>'>اینجا</asp:HyperLink>
                                <asp:Label ID="defaultItem2" runat="server"
                                    Visible='<%# rptSelller.Items.Count == 0 %>' Text="را کلیک کنید " />
                            </FooterTemplate>
                        </asp:Repeater>
                    </table>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 divsummery">
        <div class="summeryy" runat="server" id="divsummery">
            <%--<asp:Label ID="lblsumery" runat="server" Text='<%#Eval("Summery")%>'></asp:Label>--%>
        </div>
    </div>


    <asp:PlaceHolder ID="Plc_Product" runat="server">
        <div id="SlidCategory" runat="server" class="col-md-12 col-sm-12 col-xs-12 mb-5">
            <div id="categories" class="SimilarProducts">
                <div class="SimilarProductsLableDiv" style="margin-bottom: 6%">
                    <asp:Label ID="Label1" CssClass="SimilarProductsLable" runat="server" Text=" "></asp:Label>
                    <div style="text-align: center; font-size: 26px; font-weight: 600; font-family: XYekan;">
                        مدل ها رامقایسه کنید
                    </div>
                    <div style="text-align: center">مقایسه با موارد مشابه</div>

                </div>
                <div class="relatidpr">
                    <com:ProductsListOfCategories runat="server" ID="ProductsListOfCategories" />
                </div>
            </div>
        </div>

    </asp:PlaceHolder>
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
</div>
</div>
						<div style="font-size: 12px !important; margin-top: 76px; padding-right: 16px; font-family: XYekan; margin-bottom: 22px;">
                            *ویژگی اصلی ممکن است با آنچه در مشخصات اصلی ذکره شده است متفاوت باشد.
</div>
<script src='<%=ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>
<script src='<%=  ResolveUrl("~/Themes/Public/shop/js/domtab.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<script src='<%=ResolveUrl("~/Themes/Public/Gallery/118/pgwslider.js")%>' type="text/javascript"></script>
<script type="text/javascript">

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
    });

    $(window).load(function () {
        if ($('#slider img').length > 0) {
            $('#slider').nivoSlider();
        }
        ShowProducers();
    });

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
</script>
<script>
    var slideIndex = 1;
    showSlides(slideIndex);

    function plusSlides(n) {
        showSlides(slideIndex += n);
    }

    function currentSlide(n) {
        showSlides(slideIndex = n);
    }

    function showSlides(n) {
        var i;
        var slides = document.getElementsByClassName("mySlides");
        var dots = document.getElementsByClassName("dot");
        if (n > slides.length) { slideIndex = 1 }
        if (n < 1) { slideIndex = slides.length }
        for (i = 0; i < slides.length; i++) {
            slides[i].style.display = "none";
        }
        for (i = 0; i < dots.length; i++) {
            dots[i].className = dots[i].className.replace(" active", "");
        }
        slides[slideIndex - 1].style.display = "block";
        dots[slideIndex - 1].className += " active";
    }
    $(".fa-heart").removeClass("far");
    $(".fa-heart").addClass("fa");
</script>

