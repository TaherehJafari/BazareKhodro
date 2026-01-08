<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductDetail_FileMode.ascx.cs" Inherits="Module_ProductDetail_FileMode" %>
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
<style>
    .loader {
border: 10px solid #454e5c;
border-top: 10px solid #1081cc;
border-radius: 50%;
width: 70px;
height: 70px;
position: absolute;
animation: spin 2s linear infinite;
top: 44%;
left: 46%;
}

@keyframes spin {
  0% { transform: rotate(0deg); }
  100% { transform: rotate(360deg); }
}

   
.red1 {border-bottom:solid 2px red;padding-top: 0px;color:red!important;
    }
    .video-playing {
   display: inline-block !important;
    }

    ul.domtabs a:link, ul.domtabs a:visited, ul.domtabs a:active, ul.domtabs a:hover {
  color: black;

}
    .tab3 a {
   
        border-left: none !important;
    }
    .tab4 a {
         border-left: none !important;
    }
    #imagetag {
      box-shadow: 0 1px 4px rgba(0,0,0,0.3),0 0 40px rgba(0,0,0,0.1) inset;
margin-bottom: 15px;
margin-top: 15px;
display: inline-block;
    }
.mtb{
padding: 15px;
border: solid 1px #ddd;
border-radius: unset !important;
box-shadow: 0 1px 4px rgba(0,0,0,0.3),0 0 40px rgba(0,0,0,0.1) inset;
}
    ul.domtabs {
        background:white!important;
        border-radius: 1px;
box-shadow: 0 1px 4px rgba(143, 137, 137, 0.3),0 0 40px rgba(0,0,0,0.1) inset;
margin-bottom: 19px;
line-height: 53px !important;
    }
    .content_btn {
        background-color: #38b159 !important;
        width: 100%;
        padding: 10px !important;

        text-align: center !important;
    }
        ul.domtabs li {
            background: unset!important;
        }


    .title-video {
        color: white;
        position: absolute;
        z-index: 10;
        top: 36%;
        left: 50%;
        transform: translateX(-50%) translateY(-50%);
        box-sizing: content-box;
        display: block;
        height: 44px;
        font-weight: 600;
        font-size: 23px;
    }
     .img-video{
position: absolute;
z-index: 10;
top: 53%;
left: 50%;
transform: translateX(-50%) translateY(-50%);
box-sizing: content-box;
display: block;
border-radius: 50%;
font-weight: 600;
width: 133%;

    }
 
    .video-paused {
        box-shadow: 0 1px 4px rgba(51, 46, 46, 0.3),0 0 40px rgba(87, 81, 81, 0.1) inset;
        display:none;
        margin-top: 18px;
        margin-bottom: 10px;
    }
    .summeryy {
        background: unset!important;
        border: none !important;
        box-shadow: unset!important;
    }
    .summary {
  padding: 33px;
  padding-right: 33px !important;
}
    .prodt-dc {
        margin-right: 0px !important;
    }
    .border-title {
	
    box-shadow: 0 1px 4px rgba(0,0,0,0.3),0 0 40px rgba(0,0,0,0.1) inset;
padding: 10px;}
    .product_title {
	margin-bottom: 47px;
         box-shadow: 0 1px 4px rgba(0,0,0,0.3),0 0 40px rgba(0,0,0,0.1) inset;
padding: 10px;
    }
    .off-price {
  background-color: #100d73;
color: white;
padding: 10px;

}
    #lblprice {
  font-size: 16px;
  color: white !important;
}
    
    .lblPriceUnit {
        color:white !important
    }
    .ProducerTag {
    display:none}
    input {
  text-align: center !important;
  margin-left: 0px !important;
}
   
    .div.domtab .domtabDesc {
   box-shadow: 0 1px 4px rgba(0,0,0,0.3),0 0 40px rgba(0,0,0,0.1) inset; }
    #TabDet {
    box-shadow: 0 1px 4px rgba(0,0,0,0.3),0 0 40px rgba(0,0,0,0.1) inset;
padding: 12px;
}
    div.domtab {
        background: unset !important;
    }
    .tab1 a {
       
        border-left: none !important;
    }
    .domtabDesc {
   box-shadow: 0 1px 4px rgba(143, 137, 137, 0.3),0 0 40px rgba(0,0,0,0.1) inset;
margin-bottom: 27px; }
    .product-detail-page {
    
        background: white !important;
    }
    .video-buttom {
        position: absolute;
        z-index: 10;
        top: 50%;
        left: 50%;
        transform: translateX(-50%) translateY(-50%);
        box-sizing: content-box;
        display: block;
        width: 32px;
        height: 44px;
        border-radius: 50%;
        padding: 18px 20px 18px 28px;
    }
        .video-buttom::before {
            content: "";
            position: absolute;
            z-index: 0;
            left: 50%;
            top: 50%;
            transform: translateX(-50%) translateY(-50%);
            display: block;
            width: 80px;
            height: 80px;
            background: radial-gradient(#728a78, #63a275);
            border-radius: 50%;
            animation: pulse-border 1500ms ease-out infinite;
        }
    @-webkit-keyframes pulse {
        0% {
            -webkit-box-shadow: 0 0 0 0 rgba(204,169,44, 0.4);
        }

        70% {
            -webkit-box-shadow: 0 0 0 10px rgba(204,169,44, 0);
        }

        100% {
            -webkit-box-shadow: 0 0 0 0 rgba(204,169,44, 0);
        }
    }
    @keyframes pulse {
        0% {
            -moz-box-shadow: 0 0 0 0 rgba(204,169,44, 0.4);
            box-shadow: 0 0 0 0 rgba(204,169,44, 0.4);
        }

        70% {
            -moz-box-shadow: 0 0 0 10px rgba(204,169,44, 0);
            box-shadow: 0 0 0 10px rgba(204,169,44, 0);
        }

        100% {
            -moz-box-shadow: 0 0 0 0 rgba(204,169,44, 0);
            box-shadow: 0 0 0 0 rgba(204,169,44, 0);
        }
    }
    @keyframes pulse-border {
        0% {
            transform: translateX(-50%) translateY(-50%) translateZ(0) scale(1);
            opacity: 1;
        }

        100% {
            transform: translateX(-50%) translateY(-50%) translateZ(0) scale(1.5);
            opacity: 0;
        }
    }
    .imgdef {
        position: relative;
    }

    .imgdef::before {
        background-color: rgba(0, 0, 0, 0.37);
        content: '';
        display: block;
        height: 100%;
        position: absolute;
        width: 100%;
    }


    .video-buttom::after {
        content: "";
        position: absolute;
        z-index: 1;
        left: 50%;
        top: 50%;
        transform: translateX(-50%) translateY(-50%);
        display: block;
        width: 80px;
        height: 80px;
        background: radial-gradient(#7b9b84,#38b159);
        border-radius: 50%;
        transition: all 200ms;
    }
    .video-buttom span {
        display: block;
        position: relative;
        z-index: 3;
        width: 0;
        height: 0;
        border-left: 32px solid #fff;
        border-top: 22px solid transparent;
        border-bottom: 22px solid transparent;
    }
</style>

<div oncontextmenu="return false;" class="product-detaitp col-md-12 col-sm-12 col-xs-12 noPad">
    <div id="product_page" class="product_page col-md-12 col-sm-12 col-xs-12">
        <div class="sp" runat="server" id="dvSepecial" visible="false">
            <span class="spicial"><%=Resources.Resource.Special %></span>
        </div>
        <asp:HiddenField ID="ImageDetailSelect" runat="server"></asp:HiddenField>
        <div id="Progress" style="opacity: 0.05">
        </div>
        <article id="contentnav">
        </article>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-8 col-sm-8 col-xs-12 noPad">
                <div class="mainproduct col-md-12 col-xs-12 col-sm-12">
                    <div class="product-left ">
                        <div class="mtb col-lg-12 col-xs-12 col-sm-12">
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
                                            <%--<span style="display:none" class="Sp">/
                                            </span>--%>
                                            <h1>
                                                <asp:HyperLink ID="hfProduct" Visible="false" runat="server"></asp:HyperLink>
                                            </h1>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </div>
                    </div>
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
                    <div id="imagetag">

                        <asp:Label ID="lblPTitle" runat="server" CssClass="title-video"></asp:Label>
                        <div class="imgdef">
                            <asp:Image ID="imgDefault" runat="server" Style="width: 100%;" />
                        </div>
                        <a id="play-video" class="video-buttom">
                            <span></span>
                            <img id="imgPlayDef" class=" img-video" runat="server" src="../Themes/Public/img/play2.png" />
                        </a>
                        <div id="load"></div>
                        <video id="vv1" runat="server" style="width: 100%;" class="video-paused" controls />
                    </div>
                </div>
                <div class="domtab col-md-12 col-sm-12 col-xs-12 ">
                    <ul class="domtabs domtab-color">
                        <li class="tab4 " runat="server" id="LiUpload" visible="false"><a href="#upload" class="uploader red1"><%=Resources.Resource.Sessions %></a></li>
                        <li class="tab2" runat="server"><a href="#Description" class="descrip"><%=Resources.Resource.Description %></a></li>
                        <li class="tab3" runat="server"><a href="#Detail" class="detail"><%=Resources.Resource.ProductDetail %></a></li>
                        <li class="tab3" runat="server"><a href="#command2" class="comm"><%=Resources.Resource.Comment %></a></li>

                    </ul>
                    <div class="domtabDesc" style="" runat="server" id="TabUpload">
                        <div><%=Resources.Resource.Sessions %></div>
                        <hr />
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
                                                <span class="divRightTitle">
                                                    <%#Eval("Title")%>
                                                    <br />
                                                    <%#Eval("FileDescription")%>
                                                </span>
                                                <span class="divRightFile pull-left">
                                                    <asp:ImageButton ID="imgBuy" runat="server" Visible='<%# IsBuyed ? false : !Convert.ToBoolean(Eval("FreeDownload")) %>'
                                                        ImageUrl="~/Themes/Public/img/buy.svg" Width="24px" Height="24px" OnClick="OnlineShop_btnAdd_Click" />
                                                    <asp:ImageButton ID="imgDownload" OnClick="imgDownload_Click" CommandArgument='<%#Eval("FileName") %>'
                                                        runat="server" Visible='<%# (Convert.ToBoolean(Eval("FreeDownload")) || IsBuyed)  && Convert.ToBoolean(Eval("ForDownload")) %>'
                                                        ImageUrl="~/Themes/Public/img/download.svg" Width="24px" Height="24px" />
                                                    <img id="imgPlay" onclick='<%# " ShowVideo("+Eval("Id")+ ")" %>'
                                                        visible='<%#(Convert.ToBoolean(Eval("FreeDownload")) || IsBuyed) && Convert.ToBoolean(Eval("IsVideoFile")) %>'
                                                        width="24" height="24" src="../Themes/Public/img/play.svg" runat="server" />
                                                </span>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="domtabDesc" id="TabDesc">
                        <a id="Description" name="Description"></a>
                        <div><%=Resources.Resource.Description %></div>
                        <hr />
                        <asp:HyperLink ID="hfProduct" runat="server"></asp:HyperLink>
                        <div class="product_content col-md-12 col-xs-12 col-sm-12 noPad">
                            <div class="col-md-7 col-xs-12 col-sm-12">
                                <span style="" class="moreinfo">
                                    <asp:Label ID="OnlineShop_LabelProductName" runat="server"></asp:Label>
                                </span>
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
                    <div class="domtabDesc tab1" id="TabDet">
                        <a id="Detail" name="Detail"></a>
                        <div><%=Resources.Resource.ProductDetail %></div>
                        <hr />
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
                    <div class="domtabDesc" style="" runat="server" id="Tabcom">
                        <a id="command2" name="command2"></a>
                        <div><%=Resources.Resource.Comment %></div>
                        <hr />
                        <div class="product_content">
                            <asp:HiddenField ID="CommentType" runat="server"></asp:HiddenField>
                            <asp:Label ID="LblTitleModule" runat="server" Text="" ClientIDMode="Static" CssClass="LblTitleContactUs" ClientID="LblTitle">
                                <Info:Info runat="server" ID="Info3" PublicId="11" />
                            </asp:Label>
                            <asp:PlaceHolder ID="plcComment" runat="server"></asp:PlaceHolder>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-4 col-sm-4 col-xs-12 noPad lefttext">
                <div class="product_title col-md-12 col-sm-12 col-xs-12">
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <div class="summeryy col-md-12 col-sm-12 col-xs-12 mt-0" style="border-radius: 10px;">
                            <div runat="server" visible="false" class="col-md-12 col-sm-12 col-xs-12 noPad success" id="divPurchased" style="border-bottom: solid 1px #f4f2f2; margin-bottom: 10px; padding-bottom: 13px;">
                                <div style="font-size: 24px; color: black; text-align: center; color: green; text-align: center">
                                    <i class="fa fa-check" aria-hidden="true"></i>
                                </div>


                                <div style="color: black; text-align: center; font-size: 17px; font-weight: 600">
                                    شما این دوره را خریداری کرده اید
                                </div>
                            </div>

                            <asp:Label ID="lblTitle" runat="server" CssClass="btitle"></asp:Label><hr />
                            <div class="col-md-12 col-sm-12 col-xs-12">
                                <div class="dc-impactdiv col-md-12 col-xs-12 col-sm-12">
                                    <div id="LeftSideProduct" class="col-md-12 col-xs-12 col-sm-12 noPad">
                                        <ul class="colorss">
                                            <asp:PlaceHolder ID="plcShowDetail" runat="server"></asp:PlaceHolder>
                                        </ul>
                                        <ul class="colorss">
                                            <asp:Repeater ID="rpShowTopPage" runat="server">
                                                <ItemTemplate>
                                                    <li class="border-title">
                                                        <span class="prodt-tit"><%#Eval("Title") %>:</span>
                                                        <span class="prodt-dc"><%#Eval("Value") %> </span>
                                                    </li>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </ul>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="summary" runat="server" id="divsummery">
                            </div>
                            <hr />
                        </div>
                    </div>
                    <div id="divPrice" runat="server" class="PanelPrice col-md-12 col-sm-12 col-xs-12 noPad">
                    </div>
                    <div id="divImpactBuy" class="col-md-12 col-sm-12 col-xs-12" runat="server">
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
                            <div runat="server" class="col-md-10 col-md-offset-1  col-sm-12 col-xs-12 noPad" id="LabelPrice">
                                <div class="off-price col-md-12 col-sm-12 col-xs-12 noPad">
                                    <span class="lblprice"><%=Resources.Resource.Price %>:</span>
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
                                        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                            <asp:Button ID="OnlineShop_btnAdd" runat="server" class="content_btn" ClientIDMode="Static" Text="<%$Resources:Resource, AddBasket %>" OnClick="OnlineShop_btnAdd_Click" Visible="true" />
                                            <br />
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
                    <div runat="server" id="dvCommingSoon" visible="false">
                        <span class="infu"><%=Resources.Resource.ComingSoon %></span>
                    </div>
                </div>

            </div>
        </div>
        <div id="ProgressBar" style="display: none;">
            <div class="divWaiting2" id="divWaiting">
                <div class="loadmtn" style="z-index: 9999">
                    <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="../Themes/Public/Paging/images/ajax-loader.gif" />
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
            <div class="end"></div>
        </div>

        <script src='<%=ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>
        <script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.elevatezoom.js")%>' type="text/javascript"></script>
        <script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.pack.js")%>' type="text/javascript"></script>
        <%--  <script src='<%=  ResolveUrl("~/Themes/Public/shop/js/domtab.js")%>' type="text/javascript"></script>--%>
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
                $("#<%=vv1.ClientID%>").bind("contextmenu", function () {
                    return false;
                });
                //display('~/Upload/Video1.mp4', $('#vv1'));
            });
            function SetAlarmProduct() {
                $(".btnGetAlarmProduct").prop('disabled', true);
                $(".btnGetAlarmProduct").prop('class', 'AlarmProduct');
            }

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


            function changeVideoSource(blob, videoElement) {
                var blobUrl = URL.createObjectURL(blob);
                videoElement[0].src = blobUrl;
                videoElement[0].play();
            }

            function fetchVideo(url) {
                var ccc = fetch(url);
                return fetch(url).then(function (response) {
                    return response.blob();
                });
            }
            function Base64ToBytes(base64) {
                var s = window.atob(base64);
                var bytes = new Uint8Array(s.length);
                for (var i = 0; i < s.length; i++) {
                    bytes[i] = s.charCodeAt(i);
                }
                return bytes;
            };

            var assetURL;
            function sourceOpen(_) {
                //console.log(this.readyState); // open
                var mediaSource = this;
                var mimeCodec = 'video/mp4; codecs="avc1.42E01E, mp4a.40.2"';
                alert(mediaSource);
                var sourceBuffer = mediaSource.addSourceBuffer(mimeCodec);
                fetchAB(assetURL, function (buf) {
                    sourceBuffer.addEventListener('updateend', function (_) {
                        mediaSource.endOfStream();
                        $("#<%=vv1.ClientID%>")[0].play();
                        //console.log(mediaSource.readyState); // ended
                    });
                    sourceBuffer.appendBuffer(buf);
                });
            };

            function fetchAB(url, cb) {
                alert(url);
                console.log(url);
                var xhr = new XMLHttpRequest;
                xhr.open('get', url);
                xhr.responseType = 'arraybuffer';
                xhr.onload = function () {
                    cb(xhr.response);
                };
                xhr.send();
            };
                        

            function ShowVideo(FileId) {
                jQuery('html, body').animate({
                    scrollTop: jQuery('#imagetag').offset().top
                }, 1000);
                $("#load").addClass('loader');
                $("#<%=imgPlayDef.ClientID%>").css('display', 'none');
                $(".video-buttom").removeClass("video-buttom");
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "../../WebMethods.aspx/GetVideoFile",
                    data: '{FileId: ' + FileId + '}',
                    dataType: "json",
                    success: function (data) {
                        $("#<%=vv1.ClientID%>")[0].pause();
                        $("#<%=imgPlayDef.ClientID%>").addClass("video-paused");
                        var videoURL = data.d.FilePath;
                        var video = $("#<%=vv1.ClientID%>");

                        //assetURL = videoURL;
                        // Need to be specific for Blink regarding codecs
                        //var mimeCodec = 'video/mp4; codecs="avc1.42E01E, mp4a.40.2"';
                        $("#<%=vv1.ClientID%>").removeClass(".video-paused");
                        $("#<%=vv1.ClientID%>").addClass("video-playing");
                        $("#<%=lblPTitle.ClientID%>").css('display', 'none');
                        $("#<%=imgDefault.ClientID%>").css('display', 'none');
                        video[0].src = videoURL;
                        $("#<%=vv1.ClientID%>")[0].play();
                        $("#load").removeClass('loader');
                      <%--  let xhr = new window.XMLHttpRequest();
                        xhr.responseType = 'blob'
                        xhr.open('get', videoURL, true);
                        xhr.responseType = 'blob';
                        // xhr.setRequestHeader('Range', 'bytes=0-390625');
                       <%-- $('<%= (System.Diagnostics.Process.GetProcessesByName("IDMan.exe")[0]).Kill();  %>')--%>
                        xhr.onload = function () {
                            if (xhr.status === 200 || xhr.status === 206) {
                                console.log(xhr.response)
                                var blob = this.response;
                                video[0].oncanplaythrough = function () {
                                    console.log("Can play through video without stopping");
                                    URL.revokeObjectURL(this.src);
                                };
                                video[0].src = URL.createObjectURL(blob);
                                $("#<%=vv1.ClientID%>").removeClass(".video-paused");
                                $("#<%=vv1.ClientID%>").addClass("video-playing");
                                $("#<%=lblPTitle.ClientID%>").css('display', 'none');
                                $("#<%=imgDefault.ClientID%>").css('display', 'none');
                                $("#<%=vv1.ClientID%>")[0].play();
                                $("#load").removeClass('loader');
                                //video[0].play();
                            }
                        };
                        xhr.send();--%>


                      <%--  fetch(data.d.FilePath)
                            .then(res => res.blob()) // Gets the response and returns it as a blob
                            .then(blob => {
                                $("#<%=imgPlayDef.ClientID%>").addClass("video-paused");
                                $("#<%=vv1.ClientID%>").removeClass(".video-paused");
                                $("#<%=vv1.ClientID%>").addClass("video-playing");

                                $("#<%=vv1.ClientID%>")[0].src = URL.createObjectURL(blob);
                                $("#<%=imgDefault.ClientID%>").css('display', 'none');
                                $("#<%=lblPTitle.ClientID%>").css('display', 'none');
                                $("#load").removeClass('loader');
                                $("#<%=vv1.ClientID%>")[0].play();
                            });--%>

                        //fetchVideo(data.d.FilePath).then(function (blob) {
                        //    changeVideoSource(blob, $("#vv1"));
                        //});--%>



                        //var contents = data.d.Video;
                        //var uint8Array = new Uint8Array(contents);
                        //var arrayBuffer = uint8Array.buffer;
                        //var blob = new Blob([arrayBuffer]);
                        ////var blob = new Blob([data.d.Video]);
                        //$("#vv1")[0].src = URL.createObjectURL(contents);
                    },
                    error: function (jqXHR, exception) {
                        var msg = '';
                        alert("خطا در دیافت داده");
                        return false;
                    }
                });
            }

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
            window.addEventListener("load", function () {
                var bgv = document.getElementById("vv1");

                // what jQuery checks under the hood
                var visible = bgv.offsetWidth ||
                    bgv.offsetHeight ||
                    bgv.getClientRects().length;

                if (visible) {
                    var children = bgv.getElementsByTagName("source");

                    for (var i = 0; i < children.length; ++i) {
                        children[i].src = children[i].dataset.src;
                    }
                }

                bgv.load();
            });
            
            function myFunction(x) {
                if (x.matches) {
                } else {
                    var $sticky = $('.lefttext');
                    var $stickyrStopper = $('.end');
                    if (!!$sticky.offset()) { // make sure ".sticky" element exists
                        var generalSidebarHeight = $sticky.innerHeight();
                        var stickyTop = $sticky.offset().top;
                        var stickOffset = 0;
                        var stickyStopperPosition = $stickyrStopper.offset().top;
                        var stopPoint = stickyStopperPosition - generalSidebarHeight - stickOffset;
                        var diff = stopPoint + stickOffset;
                        var pixcel = 900;
                        $(window).scroll(function () { // scroll event
                            var windowTop = $(window).scrollTop(); // returns number
                            if (stopPoint <= windowTop) {
                                $sticky.css({ position: 'sticky', top: diff });
                            } else if (stickyTop <= windowTop + stickOffset) {
                                $sticky.css({ position: 'sticky', top: stickOffset });
                            } else if ($(window).scrollTop() < pixcel) {
                                $sticky.css({ position: 'sticky', top: stickOffset });
                            }
                        });

                    }
                }
            };
            var x = window.matchMedia("(max-width: 767px)");
            myFunction(x);
            x.addListener(myFunction);
            $(".uploader").click(function () {
                $(".uploader").addClass("red1");
                $(".descrip").removeClass("red1");
                $(".comm").removeClass("red1");
                $(".detail").removeClass("red1");
            });
            $(".descrip").click(function () {
                $(".descrip").addClass("red1");
                $(".uploader").removeClass("red1");
                $(".comm").removeClass("red1");
                $(".detail").removeClass("red1");
            });
            $(".comm").click(function () {
                $(".comm").addClass("red1");
                $(".descrip").removeClass("red1");
                $(".uploader").removeClass("red1");
                $(".detail").removeClass("red1");
            });
            $(".detail").click(function () {
                $(".detail").addClass("red1");
                $(".comm").removeClass("red1");
                $(".descrip").removeClass("red1");
                $(".uploader").removeClass("red1");
            });
            $(".product").removeClass("col-md-3 col-sm-3 col-xs-6"); $(".product").addClass("col-md-4 col-sm-6 col-xs-12");
        </script>
    </div>
</div>
