<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductDetail_AllDetail.ascx.cs" Inherits="Module_ProductDetail_AllDetail" %>

<%--ماژول نمایش جزییات محصول به صورت کامل است--%>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%--<%@ Register Src="~/Module/ProductComment.ascx" TagName="com" TagPrefix="com" %>--%>
<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="com" TagName="ProductsListOfCategories" %>
<%@ Register Src="~/Module/Favorites.ascx" TagPrefix="uc1" TagName="Favorites" %>
<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/css/nivo-slider.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/default/default.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/productDetail.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/als_demo.css")%>' rel="stylesheet" />
<style>
    .fa {
        font-size: 20px;
    }

    #favorite {
        border: none;
    }

    .fas.fa-exchange-alt.compare-icon {
        border: none;
    }

    .fas.fa-exchange-alt.compare-icon {
        border: none;
    }

    @media(max-width:1199px) {
        .kharid {
            width: 23% !important;
        }
    }

    @media(max-width:647px) {
        .kharid {
            width: 48% !important;
        }
    }

    @media(max-width:481px) {
        .kharid {
            width: 78% !important;
        }
    }

    @media(max-width:394px) {
        .kharid {
            margin-right: 0% !important;
        }

        .ertebat {
            margin-right: -5%;
        }
    }

    @media(max-width:357px) {
        .kharid {
            margin-right: 0% !important;
        }

        .ertebat {
            margin-right: -15%;
        }
    }

    @media(max-width:368px) {
        .kharid {
            margin-right: 0% !important;
        }

        .ertebat {
            margin-right: -12%;
        }
    }

    @media(max-width:343px) {
        .kharid {
            margin-right: 0% !important;
        }

        .ertebat {
            margin-right: -20%;
        }
    }
</style>

<script>

    function getQueryStringByName(name) {
        name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
        var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
            results = regex.exec(location.search);
        return results === null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
    }

</script>
<script>


    function getLocation() {

        if (window.localStorage) {

            if (!localStorage.getItem('firstLoadfunc')) {
                localStorage['firstLoadfunc'] = true;

                if (navigator.geolocation) {

                    navigator.geolocation.getCurrentPosition(showPosition);
                } else {
                    //alert("Geolocation is not supported by this browser.");
                }
            }
            else
                localStorage.removeItem('firstLoadfunc');
        }

    }
    //function showPosition2(position) {
    //  alert( position.coords.latitude +"  " + position.coords.longitude);
    //}
    function showPosition(position) {
        // alert(position.coords.latitude)

        //navigator.geolocation.watchPosition(showPosition2);

        var i = {
            lat: position.coords.latitude,
            lng: position.coords.longitude
        };
        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/CheckType",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            success: function (response) {

                if (window.localStorage) {
                    if (!localStorage.getItem('firstLoad')) {
                        localStorage['firstLoad'] = true;
                        window.location.reload();

                    }
                    else
                        localStorage.removeItem('firstLoad');
                }
            }
            , error: function (e) {
                alert(JSON.parse(e.responseText).Message)
            }
        });




    }


</script>

<script src='<%= ResolveUrl("../Themes/ModuleJs/SocialReportInsert.js")%>' type="text/javascript"></script>

<div class="product-detaitp col-md-12 col-sm-12 col-xs-12 noPad">
    <div id="product_page" class="product_page col-md-12 col-sm-12 col-xs-12">
        <div class="sp" runat="server" id="dvSepecial" visible="false">
            <span class="spicial"><%=Resources.Resource.Special %></span>
        </div>
        <asp:HiddenField ID="ImageDetailSelect" Visible="true" runat="server"></asp:HiddenField>

        <div class="product-right col-md-5 col-xs-12" id="divImage" runat="server">

            <div id="RightSideProduct">
                <div class="zoom-wrapper">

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
                                                <a href="#" class="elevatezoom-gallery" data-update="" id="HyperLink1" data-image='<%#"../../Upload/Image/large/"+Eval("Image") %>' data-zoom-image='<%#"../../Upload/Image/large/"+Eval("Image") %>' runat="server">
                                                    <%-- <a  class="elevatezoom-gallery"  data-update="" title='<%#Eval("Title")%>'  data-image='<%#"~/Upload/Image/Small/"+Eval("Image") %>' data-zoom-image='<%#"/../Upload/Image/large/"+Eval("Image") %>' >--%>
                                                    <asp:Image ID="Image1" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/small/"+Eval("Image")) %>' Visible='<%#Eval("Image")!=string.Empty %>' AlternateText='<%#Eval("Title") %>' Width="55" Height="55px" />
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
        <div id="Progress" style="opacity: 0.05">
        </div>
        <div class="product-left col-md-7 col-xs-12">
            <div class="mtb col-md-12 col-xs-12">
                <div class="paginationn dark1">
                    <div class="Sitemap">
                        <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                        <asp:Repeater ID="rpSiteMap" runat="server">
                            <ItemTemplate>
                                <h2>
                                    <asp:HyperLink ID="hf" NavigateUrl='<%# Eval("RedirectLink").ToString()=="1"?(GetRouteUrl("Category", new {CategoryId = Eval("Id")}).Substring(GetRouteUrl("Category", new {CategoryId = Eval("Id")}).Length-1,1)=="/")?GetRouteUrl("Category", new {CategoryId = Eval("Id")}).Substring(0,GetRouteUrl("Category", new {CategoryId = Eval("Id")}).Length-1): GetRouteUrl("Category", new {CategoryId = Eval("Id")}):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id")}).Substring(GetRouteUrl("ListProduct", new {ListProductId = Eval("Id")}).Length-1,1)=="/"? GetRouteUrl("ListProduct", new {ListProductId = Eval("Id")}).Substring(0,GetRouteUrl("ListProduct", new {ListProductId = Eval("Id")}).Length-1):GetRouteUrl("ListProduct", new {ListProductId = Eval("Id")}) %>' runat="server"><%#Eval("Title") %></asp:HyperLink>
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
            <div class="product-lefttop col-md-12 col-sm-12 col-xs-12">
                <div id="divPrice" runat="server" class="PanelPrice">

                    <div id="divImpactBuy" class="col-md-7 col-xs-12 col-sm-12 divImpactBuy">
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
                    </div>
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
                                <asp:Label ID="lblPriceUnitOff" runat="server" Style="color: #419b45"></asp:Label>
                            </div>
                            <div class="ProducerTag col-md-12 col-sm-12 col-xs-12 noPad">
                                <span class="lblprice"><%=Resources.Resource.Producer %></span>&nbsp;
                                    <asp:Image ID="imgLogo" runat="server" Width="50px" ClientIDMode="Static" Height="50px" />
                                <asp:Label ID="lblProducer" ClientIDMode="Static" runat="server"></asp:Label>
                                <asp:HiddenField ID="hfProducerId" runat="server" ClientIDMode="Static" />
                            </div>
                            <div id="PanelBuy" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                <div id="divshop" runat="server">
                                    <div class="col-md-6 col-sm-12 col-xs-12 noPad">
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
                                    <span><%=Resources.Resource.AvailableProduct %>  </span>
                                </div>
                            </div>
                        </div>
                    </asp:PlaceHolder>
                </div>
                <div class="dc-impactdiv col-md-6 col-xs-12 col-sm-12">
                    <div id="LeftSideProduct" class="col-md-12 col-xs-12 col-sm-12 noPad">
                        <ul class="colorss">
                            <asp:PlaceHolder ID="plcShowDetail" runat="server"></asp:PlaceHolder>
                        </ul>
                        <div id="divdynamic" runat="server" visible="false">
                        <ul class="colorss">
                            <li style="background-color:#eee;padding: 10px;">
                                <asp:Repeater ID="rpDynamicValue" runat="server">
                                    <ItemTemplate>
                                       
                                       <span class="prodt-dc" style=" color: black !important;font-size: 14px;"><%#Eval("Value").ToString().Trim() %> </span>

                                    </ItemTemplate>
                                </asp:Repeater>
                            </li>
                        </ul>
                            </div>
                        <ul class="colorss">
                            <asp:Repeater ID="rpShowTopPage" runat="server">
                                <ItemTemplate>
                                    <li>
                                        <span class="prodt-tit"><%#Eval("Title") %> : </span>
                                        <span class="prodt-dc"><%#Eval("Value") %> </span>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                        <div class="" visible="true" runat="server" id="divSetProducer">
                            <div style="margin-bottom: 4%; margin-top: 9%;">
                                <asp:HyperLink CssClass="btn sell" Style="padding-top: 13px; padding-bottom: 13px;"
                                    runat="server" ID="HyperLink2" href="#priceTable">مشاهده فروشندگان</asp:HyperLink>
                            </div>
                            <div style="margin-bottom: 9%;">
                                <asp:HyperLink CssClass="btn sell" Style=""
                                    runat="server" ID="hlSetProducer">من فروشنده کالا هستم<br>(قرار گرفتن درلیست فروشندگان)</asp:HyperLink>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-md-6 col-xs-12 col-sm-12 noPad">
                    <div class="btn share" style="">
                        کالای مورد علاقه<asp:PlaceHolder ID="plcFavorite" runat="server"></asp:PlaceHolder>
                    </div>
                    <div id="divShowCompare" class="btn share" style=""
                        runat="server">
                        <a id="ProductComapreLink" runat="server">مقایسه کالا
                                <i class="fas fa-exchange-alt compare-icon" title="<%=Resources.Resource.Compare %>"></i>
                        </a>
                    </div>
                    <div>
                        <asp:HyperLink CssClass="btn share" Style=""
                            runat="server" ID="hlTelegram"> اشتراک در تلگرام
                        <i class="fa fa-telegram"></i></asp:HyperLink>
                    </div>
                    <div>
                        <asp:HyperLink CssClass="btn share" Style=""
                            runat="server" ID="hlWhatsApp">  اشتراک در واتساپ
                        <i class="fa fa-whatsapp" ></i></asp:HyperLink>
                    </div>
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
                <div runat="server" id="dvCommingSoon" visible="false">
                    <span class="infu"><%=Resources.Resource.ComingSoon %></span>
                </div>
            </div>
        </div>
    </div>
    <article id="contentnav">
    </article>
    <div class="col-md-12 col-sm-12 col-xs-12 divsummery">
        <div class="summeryy" runat="server" id="divsummery">
        </div>
    </div>
    <div id="divProducers" class="col-md-12 col-sm-12 col-xs-12 table-responsive table-Producers">
        <table class="table table-bordered" id="grdProducers" style="background: #fff;"></table>
    </div>
    <div id="divSenfProducers" runat="server" class="col-md-12 col-sm-12 col-xs-12">
        <div id="panel-listproducers" data-popup="popup-1">
            <div class="panel panel-primary panel-listproduct">
                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                <div>
                    <h4 class="head" id="priceTable" style="color: black">لیست قیمت</h4>
                </div>
                <div class="panel-body pdR-10 ">
                    <asp:Repeater ID="rptSelller" runat="server">
                        <ItemTemplate>
                            <div class="col-lg-12 c1" style="width: 100%; padding: inherit;">
                                <div style="text-align: center" class="col-lg-2">
                                    <div style="text-align: center">
                                        <%# Eval("ProducerTitle") %>
                                        <br />
                                    </div>
                                    <img alt="" width="35" height="35" style="display: block; margin: auto;"
                                        src='<%# Eval("Logo").ToString() == string.Empty ? (ResolveUrl("~/Themes/Public/img/no-image-icon-13.png")) : (ResolveUrl("~/Upload/Image/") + Eval("Logo")) %>' />
                                    <div style="text-align: center">
                                        <%# Eval("ProvienceName") %> - <%# Eval("CityName") %>
                                    </div>
                                </div>
                                <%--<div style="min-height: 55px" class="col-md-2 col-sm-2 col-xs-2"><%# Eval("Manager") %></div>--%>
                                <div class="col-lg-4" style="line-height: 1.5">
                                    <strong style="font-size: 16px;"><%# Eval("MainDesc").ToString() == string.Empty ? Eval("ProductTitle") : Eval("MainDesc") %></strong>
                                    <br />
                                    <%# Eval("SecondDesc") %>
                                </div>
                                <div class="col-lg-3" style="line-height: 1.5">
                                    <%# Function.SetInsertTime(Eval("UpdateDate").ToString()) %><br />
                                    <strong style="font-size: 19px"><%# Eval("Price") %></strong>
                                </div>
                                <div class="col-lg-3" style="text-align: center; font-size: 19px;">
                                    <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 6) %>' onclick="SaveSocialReport('Telegram',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_price');" target="_blank" href='https://t.me/<%# Eval("Telegram") %>/'><i class="fa fa-telegram" aria-hidden="true"></i></a>
                                    <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 3) %>' onclick="SaveSocialReport('Instagram',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_price');" target="_blank" href='https://www.instagram.com/<%# Eval("Instagram") %>/'><i class="fa fa-instagram" aria-hidden="true"></i></a>
                                    <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' onclick="SaveSocialReport('WhatsApp',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_price');" target="_blank" href='https://wa.me/98<%# Eval("WhatsApp").ToString().StartsWith("0") ? Eval("WhatsApp").ToString().Remove(0, 1) : Eval("WhatsApp") %>?text=سلام،من از سایت <%# Eval("SiteName") %> با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %>  \n\r آدرس محصول : <%# Request.Url %>'><i class="fa fa-whatsapp" aria-hidden="true"></i></a>
                                    <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 1) %>' onclick="SaveSocialReport('Mobile',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_price');" target="_blank" href='tel:<%# Eval("Mobile") %>'><i class="fa fa-mobile" aria-hidden="true"></i></a>
                                    <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 4) %>' onclick="SaveSocialReport('PhoneNumber',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_price');" target="_blank" href='tel:<%# Eval("PhoneNumber") %>'><i class="fa fa-phone" aria-hidden="true"></i></a>
                                    <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 2) %>' onclick="SaveSocialReport('Email',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_price');" target="_blank" href='mailto:<%# Eval("Email") %>?subject=خرید<%# Eval("MainDesc") %>&body=سلام،من از سایت <%# Eval("SiteName") %> با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %> \n\r آدرس محصول : <%# Request.Url %>'><i class="fa fa-envelope" aria-hidden="true"></i></a>
                                    <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 7) %>' onclick="SaveSocialReport('Website',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_price');" target="_blank" href='<%# Eval("Website") %>'><i class="fas fa-shopping-cart" aria-hidden="true"></i></a>
                                    <br />
                                    <a class="btn" style='<%#Eval("ProductLink").ToString() == string.Empty ? "display:none;border-color: purple; width: 75%;  margin-bottom: 5%;opacity:"+(Eval("Price").ToString() == "ناموجود" ? "50% ;": "100%;") : "display:block;border-color: purple; width: 75%;  margin-bottom: 5%;opacity:"+(Eval("Price").ToString() == "ناموجود" ? "50% ;" : "100%;") %>' rel="nofollow" onclick="SaveSocialReport('Buy',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');" target="_blank" href='<%# Eval("ProductLink") %>'>خرید اینترنتی</a><br />
                                    <br />
                                    <a class="btn btn-success" rel="nofollow" onclick="SaveSocialReport('WhatsApp',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"
                                        style='<%# "color:white!important;width: 91%;display:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' target="_blank"
                                        href='https://wa.me/98<%# Eval("WhatsApp").ToString().StartsWith("0") ? Eval("WhatsApp").ToString().Remove(0, 1) : Eval("WhatsApp") %>?text=سلام،من از سایت <%# Eval("SiteName") %> با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %>  \n\r آدرس محصول : <%# Request.Url %>'>
                                        <i class="fa fa-whatsapp" aria-hidden="true" style="color: white!important"></i>ارتباط آنلاین با فروشنده در واتساپ</a>

                                </div>
                                <div>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="defaultItem" runat="server"
                                Visible='<%# rptSelller.Items.Count == 0 %>' Text="برای این کالا قیمتی ثبت نشده است. برای ثبت قیمت و قرا گرفتن در لیست فروشندگان کالا " />
                            <asp:HyperLink ID="hlRedirect" runat="server" Visible='<%# rptSelller.Items.Count == 0 %>'
                                NavigateUrl='<%# ResolveUrl("~/SenfProducer.aspx?ProId=" + HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]) %>'>اینجا</asp:HyperLink>
                            <asp:Label ID="defaultItem2" runat="server"
                                Visible='<%# rptSelller.Items.Count == 0 %>' Text="را کلیک کنید " />
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>
    <div id="divSenfProducersByCity" visible="false" runat="server" class="col-md-12 col-sm-12 col-xs-12">
        <div id="panel-listproducersbyCity" data-popup="popup-1">
            <div class="panel panel-primary panel-listproduct">
                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                <div>
                    <h4 class="head" id="priceTableByCity" style="color: black">
                        <asp:Label ID="lblSellerByCityName" runat="server" Text="" />
                    </h4>
                </div>
                <div class="panel-body pdR-10 ">
                    <asp:Repeater ID="rptSelllerbyCity" runat="server">
                        <ItemTemplate>
                            <div class="col-lg-12 c1" style="padding-top: 10px; border-bottom: solid 1px; position: relative; padding-bottom: 11px;">
                                <div class="col-lg-4" style="text-align: center; margin: auto; display: block">
                                    <img alt="" width="45" height="45" src='<%# (Eval("Logo") != DBNull.Value && Eval("Logo").ToString() != string.Empty) ? (ResolveUrl("~/Upload/Image/") + Eval("Logo")) : ("/Themes/Public/img/no-image-icon-13.png")  %>' />
                                </div>
                                <div style="line-height: 1.5" class="col-lg-4">
                                    <strong style="font-size: 16px;"><%# Eval("Title") %> به مدیریت <%# Eval("Manager") %></strong><br />
                                    آدرس : <%# Eval("ProvienceName") %>، <%# Eval("CityName") %>، <%# Eval("Address") %>
                                </div>
                                <div style="line-height: 1.5" class="col-lg-4">
                                    <i class="fa fa-mobile" aria-hidden="true"></i><strong style="font-size: 14px;">موبایل:</strong> <%# Eval("Mobile") %><br />
                                    <a class="btn btn-success ertebat" onclick="SaveSocialReport('whatsapp',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'Product_ProducerCity');"
                                        style='<%# "color:white!important; width: 91%;" %>' target="_blank"
                                        href='https://wa.me/98<%# Eval("Mobile").ToString().StartsWith("0") ? Eval("Mobile").ToString().Remove(0, 1) : Eval("Mobile") %>?text=سلام،من از سایت <%# Eval("SiteName") %> با شما آشنا شدم.'>
                                        <i class="fa fa-whatsapp" aria-hidden="true" style="color: white!important"></i>ارتباط آنلاین با فروشنده در واتساپ</a>
                                </div>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="defaultItem" runat="server"
                                Visible='<%# rptSelllerbyCity.Items.Count == 0 %>' Text="موردی یافت نشد" />
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>
</div>
<div class="col-md-12 col-sm-12 col-xs-12 div-min">
    <div class="domtab col-md-12 col-sm-12 col-xs-12 noPad">
        <ul class="domtabs">
            <li class="tab1 active" id="LiDet"><a href="#Detail"><%=Resources.Resource.ViewProduct %></a></li>
            <li class="tab2"><a href="#what"><%=Resources.Resource.Text %></a></li>
            <li class="tab3" runat="server" id="Licom" visible="false"><a href="#command"><%=Resources.Resource.Ratings %></a></li>
            <li class="tab4" runat="server" id="LiUpload" visible="false"><a href="#upload"><%=Resources.Resource.AttachedFile %></a></li>
        </ul>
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
        <div style="display: block;" class="domtabDesc tab2">
            <a id="what" name="what"></a>
            <div class="product_title">
                <span style="">
                    <asp:Label ID="OnlineShop_LabelProductName" runat="server"></asp:Label>
                </span>
            </div>
        </div>
        <div class="domtabDesc tab3" style="display: none;" runat="server" id="Tabcom" visible="false">
            <%--  <div class="domtabDesc tab3"  runat="server" id="Tabcom" visible="false">--%>
            <a id="command" name="command"></a>
            <div class="product_content">
                <asp:HiddenField ID="CommentType" runat="server"></asp:HiddenField>
                <asp:Label ID="LblTitleModule" runat="server" Text="" ClientIDMode="Static" CssClass="LblTitleContactUs" ClientID="LblTitle">
                    <Info:Info runat="server" ID="Info3" PublicId="11" />
                </asp:Label>
                <%-- <div class="comment">
                            <div class="comment_tiltle"><span></span></div>
                            <div class="allcomments">
                                <asp:Repeater ID="repProductCommand" runat="server">
                                    <ItemTemplate>
                                        <div class="comment2_txt evencomments">
                                            <div class="comment2_txt_top">
                                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Themes/Public/Paging/images/comment.png" Width="25" Height="25" CssClass="commentimage" />
                                                <span class="userN">
                                                    <asp:Label ID="LblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                </span>
                                            </div>
                                            <p>
                                                <asp:Label ID="lbltext" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                                            </p>
                                        </div>
                                    </ItemTemplate>
                                    <AlternatingItemTemplate>
                                        <div class="comment2_txt oddcomments">
                                            <div class="comment2_txt_top">
                                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Themes/Public/Paging/images/comment.png" Width="25" Height="25" />
                                                <span class="userN">
                                                    <asp:Label ID="LblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                </span>
                                            </div>
                                            <p>
                                                <asp:Label ID="lbltext" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                                            </p>
                                        </div>
                                    </AlternatingItemTemplate>
                                    <FooterTemplate></table></FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <div class="comment_tiltle"><%=Resources.Resource.OpinionProduct %></div>
                        <div class="menu_cont_Module">
                            <div id="contactModule">
                                <div id="contactFrame">
                                    <div class="txtContactModule">
                                        <div style="float: inherit;">
                                            <asp:TextBox ID="txtNameModule" runat="server" placeholder="<%$Resources:Resource, LastName %>"></asp:TextBox>
                                        </div>
                                        <div style="width: 10px; position: relative; float: inherit">
                                            <asp:RequiredFieldValidator ID="vldRqLink0M" runat="server" ClientIDMode="Static" ControlToValidate="txtNameModule"
                                                Display="Dynamic" ErrorMessage="*" ValidationGroup="SaveModule" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="txtContactModule">
                                        <div style="float: inherit;">
                                            <asp:TextBox ID="txtEmailModule" runat="server" placeholder="<%$Resources:Resource, Email %>"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="txtContactModule">
                                        <div style="float: inherit;">
                                            <asp:TextBox ID="txtTitleModule" runat="server" placeholder="<%$Resources:Resource, Subject %>"></asp:TextBox>
                                        </div>
                                        <div style="width: 10px; position: relative; float: inherit">
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2M" runat="server" ClientIDMode="Static" ValidationGroup="SaveModule"
                                                ControlToValidate="txtTitleModule" Display="Dynamic" ErrorMessage="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="txtContactModule" style="width: 219px; height: 127px">
                                        <div style="float: inherit; width: 95%;">
                                            <asp:TextBox ID="txtContactModule" ClientIDMode="Static" runat="server" Rows="3" TextMode="MultiLine" class="txtContact" placeholder="<%$Resources:Resource, Text %>"></asp:TextBox>
                                        </div>
                                        <div style="width: 10px; position: relative; float: inherit">
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3M" runat="server" ClientIDMode="Static" ValidationGroup="SaveModule"
                                                ControlToValidate="txtContactModule" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="txtContactModule">
                                        <asp:Button ID="btnSendModule" ClientIDMode="Static" runat="server" Text="<%$Resources:Resource, Save %>" class="btnSendModule" OnClick="btnSend_Click" ValidationGroup="SaveModule" />
                                    </div>
                                </div>
                            </div>
                        </div>--%>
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
    </div>
</div>
<asp:PlaceHolder ID="plcComment" runat="server"></asp:PlaceHolder>
<asp:PlaceHolder ID="Plc_Product" runat="server">
    <div id="SlidCategory" runat="server" class="col-md-12 col-sm-12 col-xs-12 mb-5">
        <div id="categories" class="SimilarProducts">
            <div class="SimilarProductsLableDiv">
                <asp:Label ID="Label1" CssClass="SimilarProductsLable" runat="server" Text="<%$Resources:Resource, RelatedProducts %>"></asp:Label>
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


<script src='<%=ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.elevatezoom.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.pack.js")%>' type="text/javascript"></script>
<%--<script src='<%=  ResolveUrl("~/Themes/Public/scripts-main/lightslider.js")%>' type="text/javascript"></script>--%>
<script src='<%=  ResolveUrl("~/Themes/Public/shop/js/domtab.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>

<script type="text/javascript">
    $(window).load(function () {
        if ($('#slider img').length > 0) {
            $('#slider').nivoSlider();
        }
        //alert("load : " + $("#hfProducerId").val());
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
    function SetAlarmProduct() {
        $(".btnGetAlarmProduct").prop('disabled', true);
        $(".btnGetAlarmProduct").prop('class', 'AlarmProduct');
    }
    $(document).ready(function () {
        //alert("Ready : " + $("#hfProducerId").val());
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
        function getOS() {
            var userAgent = window.navigator.userAgent,
                platform = window.navigator.platform,
                macosPlatforms = ['Macintosh', 'MacIntel', 'MacPPC', 'Mac68K'],
                windowsPlatforms = ['Win32', 'Win64', 'Windows', 'WinCE'],
                iosPlatforms = ['iPhone', 'iPad', 'iPod'],
                os = null;

            if (iosPlatforms.indexOf(platform) !== -1) {
                $('a.whatsapp1').each(function () {
                    var lnk = this.href;
                    this.href = lnk.replace('https://api.whatsapp.com/send?text=', 'whatsapp://send?text=');

                });
            } else if (windowsPlatforms.indexOf(platform) !== -1) {
                $('a.whatsapp1').each(function () {
                    var lnk = this.href;
                    this.href = lnk.replace('https://api.whatsapp.com/send?text=', 'https://web.whatsapp.com/send?text=');

                });
            } else if (/Android/.test(userAgent)) {
                $('a.whatsapp1').each(function () {
                    var lnk = this.href;
                    this.href = lnk.replace('https://api.whatsapp.com/send?text=', 'https://wa.me/send?text=');
                });
            }

            return os;
        }

        getOS();
    });

</script>
