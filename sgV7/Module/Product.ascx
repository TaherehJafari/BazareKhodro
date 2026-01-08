<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Product.ascx.cs" Inherits="Module_Product" %>

<%--<link href='<%=ResolveUrl("../Themes/ModuleCss/ProductModule.css")%>' rel="stylesheet" />--%>


<%--<script src='<%= ResolveUrl("../Themes/Public/scripts-main/jquery-3.2.1.min.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("../Themes/Public/scripts-main/jquery-1.11.1.min.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("../Themes/Public/scripts-main/jquery-1.11.1.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("../Themes/Admintheme/Js/jquery1.11.1-ui.min.js")%>' type="text/javascript"></script>--%>

<link href='<%=ResolveUrl("../Themes/ModuleCss/ProductModule.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>

<script src='<%= ResolveUrl("../Themes/Admintheme/Js/jquery1.11.1-ui.min.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("../Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js")%>' type="text/javascript"></script>
  
<script type="text/javascript">
    if (!$("link[href='/Themes/ModuleCss/product.css']").length)
        $('<link href="/Themes/ModuleCss/product.css" rel="stylesheet">').appendTo("head");

    
   


   
    function OpenImpactBuy(Id, CatId) {
        $("#Add").empty();
        $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=ProductImpactBuy.aspx?Id=' + Id + '&CatId=' + CatId + '></iframe>');
        $("#Add").dialog('open');
    }
    function RefreshPage(catId) {
        $("#Add").dialog('close');
    }
   

</script>
  <style>
.flex-container{
    width: 80%;
    min-height: 300px;
    margin: 0 auto;
    display: -webkit-flex; /* Safari */     
    display: flex; /* Standard syntax */
}
.flex-container .column{
    padding: 10px;
    background: #dbdfe5;
    -webkit-flex: 1; /* Safari */
    -ms-flex: 1; /* IE 10 */
    flex: 1; /* Standard syntax */
}
.flex-container .column.bg-alt{
    background: #b4bac0;
}
</style>
<style>
    .content_btn {
    position: relative;
padding: 2px 0 !important;
border: solid 1px;
border-radius: 6px;
width: 96%;
text-align: center;
background-color: #173299;
color: white;

  
position: relative;
right: 5px !important;
    }
    #ctl00_ContentPlaceHolder2_mdProduct_repListProduct_ctl02_txtCountPtoduct {
    border:none!important}
    .plus-red {height: 23px;
position: relative;
top: 10px;

border-radius: 50%;
border: solid 1px #d6dcdc;
padding: 3px;
    }
    .minus-red{height: 21px;
position: relative;
top: 10px;

border-radius: 50%;
border: solid 1px #d6dcdc;
padding: 3px;
    }
    .addlist {
        top: 2px !important;
    position: relative;
padding: 2px 0 !important;
border: solid 1px;
border-radius: 6px;
width: 96%;
text-align: center;
background-color: #173299;
color: white;
position: relative;
right: 5px;
    }
	.innerlistitemss .aspNetDisabled{
	text-align: center;
border: none !important;
width:35%;
display: block;
margin: auto;}
     .productback1 .aspNetDisabled{
    text-align: center;
border: none !important;
width:35%;
display: block;
margin: auto;}
 .productback2 .aspNetDisabled{
    text-align: center;
border: none !important;
width:35%;
display: block;
margin: auto;}
.productback3 .aspNetDisabled{
    text-align: center;
border: none !important;
width:35%;
display: block;
margin: auto;}
.productasli .aspNetDisabled{
    text-align: center;
border: none !important;
width:35%;
display: block;
margin: auto;}
    .productback1 {
     background-image: url(Themes/public/img/dogpishnahad.png);
background-repeat: no-repeat;
background-color: #ef394e;
background-position: right;
padding: 10px !important;
height: 335px!important;;
border-radius: 5px;
    }
    .productback1 .body-box {
  margin-right: 10%;
  margin-top: 1%;
}
 .productback1 .carousel-inner{
width: 75%;
margin-right: 21%;}
.productback2 .carousel-inner{
width: 75%;
margin-right: 21%;}
.productback3 .carousel-inner{
width: 75%;
margin-right: 21%;}
           .productback1 .body-box {
  display: block !important;
}
    .productback1 .img-product {
    margin: 0 auto;
        margin-top: 0px;
    margin-top: 3%;}
       .productback2 .product-link {
  height: 311px !important;
}
        .productback1 .product-link {
  height: 311px !important;
} 
       .productback3 .product-link {
  height: 311px !important;
} 
.productasli .marshop {
    height: 32px;

position: relative;
top: 46px;}
.productback1 .marshop {
    height:36px;

position: relative;
top:5px;}
.productback2 .marshop {
    height:36px;

position: relative;
top:5px;}
.productback3 .marshop {
   height:36px;

position: relative;
top:5px;}
/*.productasli .product_titlepr {  add /////////////////////////////////////////
    height: auto!important;
    color: #4a5f73;
    font-weight: 400;
    text-align: center;
    background: #fff !important;
    padding: 0 !important;
}*/
.product_titlepr {  /*add /////////////////////////////////////////*/
  background: #dcdcdc;
  padding: 5px 10px;
  font-size: 13px;
}
 .productback1 .product_titlepr{  height: 43px!important;  color: #4a5f73;
    font-weight: 400;
    text-align: center;
    background: #fff !important;
    padding: 0 !important;}
 .productback2 .product_titlepr{  height: 43px!important;  color: #4a5f73;
    font-weight: 400;
    text-align: center;
    background: #fff !important;
    padding: 0 !important;}
  .productback3 .product_titlepr{  height: 43px!important;  color: #4a5f73;
    font-weight: 400;
    text-align: center;
    background: #fff !important;
    padding: 0 !important;}

.productasli .div-price{margin-top: 41px;}
.off-percent.off1 {
    background: #fd636b;
    margin-bottom: 2px;margin-top: -23px;
}
.productasli .product_details {
  top: 0px!important;
}    
.add-min{
}
        .productback2 {
     background-image:  url(Themes/public/img/gorbepishnahad.png);
background-repeat: no-repeat;
background-color: #458bc9;
background-position: right;
padding: 10px !important;
height: 335px !important;
border-radius: 5px;
        }
        .productback2 .body-box {
  display: block !important;
}
    .productback2 .body-box {
  margin-right: 10%;
  margin-top: 1%;
}
    .productback2 .img-product {
    margin: 0 auto;
        margin-top: 0px;
    margin-top: 3%;}
           .productback3 .body-box {
  display: block !important;
}
.body-box{
 padding-right: 0px;
padding-left: 0px;}


        .productback3 {
     background-image: url(Themes/public/img/shegeft.png);
background-repeat: no-repeat;
background-color: green;
background-position: right;
padding: 10px !important;
height: 335px!important;;
border-radius: 5px;
        }
    .productback3 .body-box {
  margin-right: 10%;
  margin-top: 1%;
}
    .productback3 .img-product {
    margin: 0 auto;
        margin-top: 0px;
    margin-top: 3%;

    }
	.productasli .aspNetDisabled{width: 35%!important;display: inline-flex !important;}
	.productback3 .aspNetDisabled{width: 35%!important;display: inline-flex !important;}
	.productback2 .aspNetDisabled{width: 35%!important;display: inline-flex !important;}
	.productback1 .aspNetDisabled{width: 35%!important;display: inline-flex !important;}
	@media(max-width:992px){
	.productasli .product-link{height:auto!important}
	.productasli .aspNetDisabled{width: 15%!important;display: inline-flex !important;}
	.productback3 .aspNetDisabled{width: 15%!important;display: inline-flex !important;}
	.productback2 .aspNetDisabled{width: 15%!important;display: inline-flex !important;}
	.productback1 .aspNetDisabled{width: 15%!important;display: inline-flex !important;}
	
	.pr-mod .carousel{height:auto!important;}
	  .productback3 {height:auto!important;}
	  .productback2 {height:auto!important;}
	  .productback1 {height:auto!important;}
	  .productback2 .carousel-inner {
  width: 100%!important;
  margin-right: 0% !important;
}
.productback1{ background-image:unset!important}
.productback2{ background-image:unset!important}
.productback3{ background-image:unset!important}
  .productback1 .carousel-inner {
  width: 100%!important;
  margin-right: 0% !important;
}
 .productback3 .carousel-inner {
  width: 100%!important;
  margin-right: 0% !important;
}
	  }
	  .productasli .product-link {
  padding-bottom: 51px !important;
}
	  @media(max-width:992px){
	  .productasli .marshop {
  height: 32px;
  position: relative;
  top: 1px !important;}
  .productasli .product-link{padding-bottom:10px!important}
  .productback1 .marshop{top: -2px!important;}
  .productback2 .marshop{top: -2px!important;}
  .productback3 .marshop{top: -2px!important;}}
	  @media(max-width:811px){
	.content_btn {

  width: 96.2% !important;}}
	@media(max-width:768px){
	.content_btn {

  width: 98% !important;}}
    @media (max-width: 416px){
.content_btn {
  width: 95.8% !important;
}}
    @media (max-width: 429px){
.content_btn {
  width: 96.9% !important;
}}
    @media (max-width:386px){
.content_btn {
width: 95.1% !important;
}}
    @media (max-width:362px){
.content_btn {
 width: 94.6% !important;
}}
.productasli .content_btn {
width: 96% !important;}
.add-min {z-index: 10;}
.alert-danger {
  height: 28px !important;
}
@media(max-width:811px){
.productasli .content_btn{width: 96.4% !important;}
.productback1 .content_btn{width: 96.7% !important;}
.productback2 .content_btn{width: 96.7% !important;}
.productback3 .content_btn{width: 96.7% !important;}
}
@media(max-width:413px){
.productasli .content_btn{width: 96.1% !important;}
.productback1 .content_btn{width: 96.1% !important;}
.productback2 .content_btn{width: 96.4% !important;}
.productback3 .content_btn{width: 96.4% !important;}
}
@media(max-width:391px){
.productasli .content_btn{width: 95.1% !important;}
.productback2 .content_btn{width: 95.9% !important;}
.productback3 .content_btn{width: 95.9% !important;}
}
@media(max-width:376px){
.productasli .content_btn{width: 95.2% !important;}
.productback1 .content_btn{width: 95.4% !important;}
.productback2 .content_btn{width: 95.4% !important;}
.productback3 .content_btn{width: 95.4% !important;}
}
.productCssDefault { /*کلاس پیش فرض hfImg*/
   max-height: 225px !important;
    background-color: gainsboro !important
}
.productCss {
  max-height: 280px !important;
  background-color: white !important;
}
</style>
<%--ماژول نمایش محصول است--%>
<asp:PlaceHolder ID="Plc_Product_All" runat="server"  >
    <div id="Add" style="overflow: none; display: none"></div>
    
    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
        <Triggers>
            <%--<asp:AsyncPostBackTrigger EventName="ItemCommand" ControlID="repListProduct" />--%>
            <asp:AsyncPostBackTrigger EventName="ItemDataBound" ControlID="repListProduct" />
        </Triggers>
        <ContentTemplate>
            <asp:HiddenField ID="hdndt" runat="server" />
            <asp:HiddenField ID="HfCompareId" ClientIDMode="Static" runat="server" />
            <div class="pr-mod main-box2">
                <%=  Mode==2 ? "<div Id=\"MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" class=\"carousel slide\"><div class=\"carousel-inner\">"  : string.Empty %> <%--carousel slide productasli--%>
                <%=  Mode==4 ? "<div Id=\"MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" class=\"carousel slide productback1\"><div class=\"carousel-inner\">"  : string.Empty %>
                <%=  Mode==5 ? "<div Id=\"MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" class=\"carousel slide productback2\"><div class=\"carousel-inner\">"  : string.Empty %>
                <%=  Mode==6 ? "<div Id=\"MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" class=\"carousel slide productback3\"><div class=\"carousel-inner\">"  : string.Empty %>
                <asp:Repeater ID="repListProduct" OnItemDataBound="repListProduct_ItemDataBound" OnItemCommand="repListProduct_ItemCommand"
                    runat="server">
                    <ItemTemplate>
                        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 && (Mode==2||Mode==4||Mode==5||Mode==6) ? "<div class=\"item"+(Container.ItemIndex==0?" active":"")+"\">" : string.Empty %>
                        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0  ? "<div class=\"row\">" : string.Empty %>
                        <div runat="server" class='<%# "product col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15 column" %>'>
                            <asp:HiddenField ID="hfIsActiveBuy" Value="True" runat="server" /> <%--Value='<%# Eval("IsActiveBuy") %>'--%>
                            <asp:HiddenField ID="hfProductCount" Value='<%# Eval("ProductCount") %>' runat="server" />
                            <asp:HiddenField ID="hfOrderIsActive" Value='<%# Eval("OrderIsActive") %>' runat="server" />
                            <%--<asp:HiddenField ID="hfCreatBy" Value='<%# Eval("CreatBy") %>' runat="server" new comment />--%>
                            <asp:HiddenField ID="hfProductId" Value='<%# Eval("ProductId") %>' runat="server" />
                            <div class="product-link col-md-12 col-sm-12 col-xs-12 noPad">  <%--   NOW--%>
                                <div class="alert alert-warning alert-dismissible" id='<%# Eval("ProductId") %>' data-url='<%# Eval("ProductId") %>' style="margin: 5px; padding: 5px 10px; display: none;">
                                    <strong><%=Resources.Resource.MaxToCompare %></strong>
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12 noPad"> <%--  NOW--%>
                                    <%--//////////////////add product-link , style  aall of--%>
                                    <asp:HyperLink runat="server"  ID="hfImg" CssClass="product-link col-md-12 col-sm-12 col-xs-12 noPad productCss"> <%-- now--%>
                                        <div class="sp2" style='<%#Convert.ToBoolean(Eval("IsSpecial"))==false?"display:none": "display:block" %>'>
                                            <span class="spicial"><%=Resources.Resource.Special %> </span>
                                        </div>
                                        <div class="col-md-12 col-sm-12 col-xs-12 block-img-product noPad">
                                            <asp:Image ID="imgProduct" runat="server" CssClass="img-responsive img-product" alt='<%# Eval("Title") %>' />
                                        </div>
                                        <div class="col-md-12 col-sm-12 col-xs-12 noPad product-hide">
                                            <div class="product_titlepr col-sm-12 col-xs-12">
                                                <span class="spn-title"><%# Eval("Title") %></span>
                                            </div>
                                            <div style='<%#(!String.IsNullOrEmpty(Eval("ProductCount").ToString())&&Convert.ToInt32(Eval("ProductCount"))<=0)?"display:block": "display:none" %>' class="col-md-12 col-sm-12 col-xs-12 noPad">
                                                <span class="alert-danger" style='<%#Convert.ToInt16(Eval("ComingSoon"))==0?"display:block": "display:none" %>'><%=Resources.Resource.NoProduct %></span>
                                                <span class="alert-success" style='<%#Convert.ToInt16(Eval("ComingSoon"))==1?"display:block": "display:none" %>'><%=Resources.Resource.Soon %>... </span>
                                            </div>
                                            <div class="col-md-12 col-sm-12 col-xs-12 sp-file ">
                                                <asp:Repeater ID="rpPImpactBuy" runat="server" OnItemDataBound="rpPImpactBuy_ItemDataBound">
                                                    <ItemTemplate>
                                                        <div class="color-tb  noPad">
                                                            <div class="radio-select">
                                                                <div class="radio-group">
                                                                    <asp:Label ID="lblTitle" runat="server" CssClass="title-st"></asp:Label>
                                                                    <asp:RadioButtonList ID="rpValue" RepeatLayout="Flow" RepeatDirection="Horizontal" runat="server" CssClass="radio-st"></asp:RadioButtonList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <hr class="hr" style="border-bottom: solid 3px #cac8c8;" />
                                                    </FooterTemplate>
                                                </asp:Repeater>
                                                <asp:Repeater ID="rpPNotImpactBuy" runat="server" OnItemDataBound="rpPNotImpactBuy_ItemDataBound">
                                                    <ItemTemplate>
                                                        <div class="color-tb  noPad">
                                                            <div class="radio-select">
                                                                <div class="radio-group">
                                                                    <asp:Label ID="lblTitle" runat="server" CssClass="title-st"></asp:Label>
                                                                    <asp:RadioButtonList ID="rpValue" RepeatLayout="Flow" RepeatDirection="Horizontal" runat="server" CssClass="radio-st"></asp:RadioButtonList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                        <br />
                                        <br />
                                        <div class="details col-md-12 col-xs-12 col-sm-12" style='<%#(String.IsNullOrEmpty(Eval("ProductCount").ToString())||Convert.ToInt32(Eval("ProductCount"))>0||Convert.ToInt16(Eval("ComingSoon"))==1)?"display:block": "display:none" %>'>
                                            <div class="col-md-9 col-sm-9 col-xs-9 noPad div-price">
                                                <del class="off-percent off1  off-color col-md-12 col-sm-12 col-xs-12 noPad" style='<%# Convert.ToBoolean( Eval("OffPrice"))==false?"display:none": "display:block"  %>'>
                                                    <span class="off-color"><%#  SplitMoney(Eval("Price").ToString()) %>  <%# Eval("PriceType") %> </span>
                                                </del>
                                                <div class="col-md-12 col-sm-12 col-xs-12 noPad h-20">
                                                    <span style='<%#Eval("Price").ToString()=="0"?"display:none;margin-top:20px": "display:inline-block" %>' class="product_details">
                                                        <%# (Convert.ToInt64(Eval("Price")) > Convert.ToInt64(Eval("OffPrice"))) ? SplitMoney((Convert.ToInt64(Eval("Price")) - Convert.ToInt64(Eval("OffPrice"))).ToString()) : "0"  %> <%#Eval("PriceType").ToString() %>
                                                    </span>
                                                </div>
                                            </div>
                                            <div class="off-percent col-md-3 col-sm-3 col-xs-3 pull-left noPad icon-credit">
                                                <span style='<%#Eval("Price").ToString()=="0"?"display:none": "display:inline-block" %>' class="addicon pull-left"></span>
                                            </div>
                                        </div>
                                        
                                    </asp:HyperLink>
                                </div>
                                <br />
                                <div class="col-md-12 col-sm-12 col-xs-12 marshop" runat="server" id="marshop" style=" position: relative;display:none;">
                                    <%-- <asp:UpdatePanel ID="upInner" runat="server" EnableViewState="true">
                                        <ContentTemplate>--%>
                                    <div class="col-md-3 col-sm-12 col-xs-12 add-min noPad" runat="server" id="divShopCnt" style="margin-top: -12px; margin-bottom: 3px; display: none">
                                        <input type="image" runat="server" src="~/Themes/Public/Paging/images/plus-red.png" id="OnlineShop_imbUp" class="plus-red">
                                        <span style="color: Red; display: none;" id="OnlineShop_RequiredFieldValidator1">*</span>
                                        <asp:TextBox runat="server" class="txtQuantity" Enabled="false" EnableViewState="true" ID="txtCountPtoduct" Text="1" ></asp:TextBox>
                                        <input type="image" style="height: 23px;
position: relative;
top: 10px;
border-radius: 50%;
border: solid 1px #d6dcdc;
padding: 3px;" runat="server" src="~/Themes/Public/Paging/images/104.png" class="minus-red" id="OnlineShop_imbDown">
                                        <%--<asp:Label ID="lblUnitOfProduct" runat="server" Text='<%# Eval("UnitTitle") %>'></asp:Label>--%>
                                    </div>

                                    <%--</ContentTemplate>
                                    </asp:UpdatePanel>--%>
                                     


                                    <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" id="divBtns">
                                        <input id="OnlineShop_btnAdd" runat="server" type="button" value="افزودن به سبد" class="content_btn " />
                                       <%-- --<asp:Button ID="OnlineShop_btnAdd" CommandName="Shop" UseSubmitBehavior="false" runat="server" class="content_btn " Text="افزودن به سبد" />--%>
                                       <%-- //new commnent--%>
                                      <%--  <asp:ImageButton ID="btnAddProduct" Text="افزودن به سبد" CssClass="addlist" CommandName="ImpactBuy" Visible="false" CommandArgument='<%# Eval("Id") + "-" + Eval("CategoryId")  %>'
                                           runat="server" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزودن به سبد" ToolTip="محصول جدید" />--%>
                                       
                                        <%----<button type="button" runat="server" id="btnAddProduct" class="btn btn-info" visible="false" style="background-color: #428bca!important" data-toggle="modal"
                                        data-backdrop="static" data-keyboard="false" data-target="#ImpactBuyModal">
                                        +
                                    </button>--%>
                                        <br />
                                    </div>
                                    <br />
                                  <%--divCompare--%>
                                    <br />
                                    <br />
                                </div>
                                  <div id="divCompare" class="col-md-12 col-sm-12 col-xs-12 checkbox compate-check" clientidmode="Static" runat="server">
                                        <label>
                                            <input type="checkbox" name="IdProduct" value='<%# Eval("ProductId") %>' title="<%=Resources.Resource.Compare %>"><%=Resources.Resource.Compare %></label>
                                    </div>
                            </div>
                        </div>
                        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" :string.Empty %>
                        <%# ((Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1|| count==Container.ItemIndex+1) && (Mode==2 || Mode==4 ||Mode==5 || Mode==6) ? "</div>" : string.Empty %>
                    </ItemTemplate>
                </asp:Repeater>
                <%=  (Mode==2 || Mode==4 ||Mode==5 || Mode==6) ? "</div>"+" <a class=\"right carousel-control\" href=\"#MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+
                "\" data-slide=\"prev\">‹</a><a class=\"left carousel-control\" href=\"#MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" data-slide=\"next\">›</a></div>"  : string.Empty %>
            </div>
            <div class="compare-footer" style="display: none;">
                <a class="start-compare-btn" href="#">
                    <span class="btncompare" onclick=""><%=Resources.Resource.Compare %> </span>
                    <span class="compare-button-count">
                        <span class="compare-count">0</span>
                        <span><%=Resources.Resource.Object %></span>
                    </span>
                </a>
                <div class="compare-footer-content">
                    <div id="DivProductList" class="compare-footer-items">
                    </div>
                    <div class="compare-footer-actions">
                        <div class="compare-footer-cancel"><%=Resources.Resource.Cancel %></div>
                    </div>
                </div>
            </div>
            <asp:HiddenField ID="hfCheck" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
        
    <!-- /.modal -->
    <div class="modal fade" tabindex="-1" role="dialog" aria-labelledby="ImpactBuyModalLabel" id="ImpactBuyModal">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button id="btnImpactBuyModal" type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="ImpactBuyModalLabel">
                        <asp:Label runat="server" ID="lblImpactBuyTitle"></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="upImpactBuy" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="modal-footer">
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <!-- /.modal -->
</asp:PlaceHolder>
<script type="text/javascript"> 
    function addto(o, d, p, c, b) {
                //document.getElementById(o).value = 1;
        //rb0101(1, d, p, o);
        //document.getElementById(b).style.display = 'none';
        ////$(c).css.Remove("display");
        //document.getElementById(c).style.display = "block ruby";
        return false;
    }

    function upto(o, c, MV, d, p) {
        var v = parseInt(document.getElementById(o).value);
        if (isNaN(v))
            return false;
        var val = v + (c == 1 ? 1 : -1);//v + (c == 1 ? 1 : (v > 1 ? -1 : 0));
        if (val > 0) {
            if (MV > 0 && val < MV)
                val = MV;
            if ((c == 0) && (MV == -1))
                val = v;
            document.getElementById(o).value = val;
            rb0101((c == 1 ? 1 : -1), d, p, o);
        }
        else {
            document.getElementById(o).parentElement.style.display = 'none';
            document.getElementById(o).parentElement.nextElementSibling.childNodes[1].style.display = 'inline';
            $("#<%=hfCheck.ClientID %>").val("1");
            $.ajax({
                type: "POST",
                url: "/WebMethods.aspx/DeleteFromBasket",
                data: '{"ProductId":' + d + '}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                cache: false,
                success: function (data) {
                    var elm = document.querySelector('[id$="lblCountAll"]');
                    document.querySelector('[id$="lblCountAll"]').innerHTML = (elm.innerHTML - 1);
                }
            });
        }
        return false;
    }

    function rb0101(cnt, d, p, o) {
        $("#ProgressBar").css('display', 'block');
        $("#Progress").css({ top: 0, left: 0, position: 'absolute' });
        $("#Progress").show();
        $.ajax({
            type: "POST",
            url: "/WebMethods.aspx/AddToBasket",
            data: '{"Count":"' + cnt + '","ProductId":"' + d + '","ProducerId":"' + p + '","cntValue":"' + document.getElementById(o).value + '"}',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            cache: false,
            success: function (data) {
                if (data.d.split('-')[0] != '') {
                    alert(data.d.split('-')[0]);
                    document.getElementById(o).value = data.d.split('-')[1];
                }
                else {
                    var elm = document.querySelector('[id$="lblCountAll"]');
                    document.querySelector('[id$="lblCountAll"]').innerHTML = (parseInt(elm.innerHTML) + cnt);
                    //var s = new XMLSerializer();
                    //var newXmlStr = s.serializeToString((data.d.split('-')[2]));
                    //const doc = parser.parseFromString((data.d.split('-')[2]), "application/xml");
                    //var obj, decoded = decodeURIComponent((document.cookie.match('(^|;) *' + "Basket" + '=([^;]*)') || [])[2]);
                    //if (window.JSON && JSON.parse) {
                    //    decoded = decoded.replace('Basket=Value=', '');
                    //    obj = JSON.parse(decoded);
                    //} else {
                    //    eval('obj = ' + decoded);
                    //}
                    //var xmlText = new XMLSerializer().serializeToString(data.d.split('-')[2]);
                    //document.querySelector('[id$="lblCookie"]').innerHTML = (data.d.split('-')[2]).toString();//(document.cookie.match('(^|;) *' + "Basket" + '=([^;]*)') || [])[2];
                }
            }
        });
        $("#ProgressBar").css('display', 'none');
    }

    $(document).ready(function () {
        $("#Add").dialog({
            autoOpen: false,
            width: 800,
            modal: true
        });
    });

    function pageLoad(sender, args) {
        if (args.get_isPartialLoad()) {
            $("#Add").dialog({
                autoOpen: false,
                width: 800,
                modal: true
            });
        }
    }

    function CloseRegistration() {
        btnImpactBuyModal.click();
    }

    var Datalist = []

    var checkboxes = $('input[name="IdProduct"]:checked');
    var len = checkboxes.length;
    for (var i = 0; i < len; i++) {
        var checkboxes0 = $("input[name='IdProduct']:checked[value=" + checkboxes[i].value + "]");
        checkboxes0.prop('checked', false);
    }


    $('input[type="checkbox"]').change(function () {
        $(".compare-footer").css("display", "block");
        loadCheck();
    });

    $(".start-compare-btn").hover(function () {
        $(".compare-footer-content").css("display", "block");
    });

    $(".compare-footer-content").mouseleave(function () {
        $(".compare-footer-content").css("display", "none");
    });

    $(".compare-footer-cancel").click(function () {
        var checkboxes = $('input[name="IdProduct"]:checked');
        var len = checkboxes.length;
        for (var i = 0; i < len; i++) {
            var checkboxes0 = $("input[name='IdProduct']:checked[value=" + checkboxes[i].value + "]");
            checkboxes0.prop('checked', false);
        }
        $('#HfCompareId').val('');
        //$('#showValue').val('');
        Datalist.length = 0;
        $('.compare-count').html('0')
        $(".compare-footer").css("display", "none");
    });

    $(".btncompare").click(function () {
        window.location.replace("/Compare/" + $('#HfCompareId').val());
    });


    function loadCheck() {
        $('#HfCompareId').val('');

        //$('#showValue').val('');
        var checkboxes = $('input[name="IdProduct"]:checked');
        var data = [];
        var len = checkboxes.length;

        var count = len;

        if (count < Datalist.length) {
            var d = [];

            for (var i = 0; i < count; i++)//ذخیره آیتم های انتخابی
            {
                d[i] = checkboxes[i].value;
            }

            for (var i = 0; i < Datalist.length; i++) // حذف آیتمی که انتخابش را برداشته ایم
            {
                var a = d.indexOf(Datalist[i])
                var RemoveItemIndex = Datalist.indexOf(Datalist[i])
                if (a == -1) {

                    if (RemoveItemIndex !== -1) Datalist.splice(RemoveItemIndex, 1);
                }
            }
        }

        if (len > 4) { //نمایش انتخاب حداکثر 4 کالا
            count = 4;
            var checkboxesEndSelect = '';
            for (var i = 0; i < len; i++) {
                var a = Datalist.indexOf(checkboxes[i].value)
                if (a == -1) {
                    checkboxesEndSelect = $("input[name='IdProduct']:checked[value=" + checkboxes[i].value + "]");
                    break;
                }
            }
            checkboxesEndSelect.prop('checked', false);
            $("#" + checkboxes[i].value).css('display', 'block');
            $("#" + checkboxes[i].value).fadeTo(2000, 500).slideUp(500, function () {
                $("#" + checkboxes[i].value).slideUp(500);
            });
        }

        for (var i = 0; i < count; i++) //برای نگه داری آیتم های انتخابی به ترتیب انتخاب
        {
            //checkboxes[i].value لیست آیتم های انتخابی البته نه بر اساس انتخاب کاربر به ترتیب چک باکس ها
            var k = Datalist.length;
            var a = Datalist.indexOf(checkboxes[i].value)
            if ((a == -1) && (Datalist.length < 4)) {
                Datalist[k] = checkboxes[i].value;
                k++;
            }
        }
        data = Datalist;
        $('#HfCompareId').val(data);
        //$('#showValue').val(data);
        $('.compare-count').html(count)
        AddTocomare(data);
    }

    function DelCompare(Id) {
        //var checkboxes = $('input[name="IdProduct"]:checked');
        var len = Datalist.length;
        var Count = len;
        var j = 0;
        for (var i = 0; i < len; i++) {
            if (Datalist[i] == Id) {
                var RemoveItemIndex = Datalist.indexOf(Datalist[i])
                if (RemoveItemIndex !== -1) Datalist.splice(RemoveItemIndex, 1);
                Count -= 1;
            }
        }
        var checkboxes0 = $("input[name='IdProduct']:checked[value=" + Id + "]");
        checkboxes0.prop('checked', false);

        $('#HfCompareId').val(Datalist);

        //$('#showValue').val(data);
        $('.compare-count').html(Count)
        AddTocomare(Datalist);
    }

    function AddTocomare(data) {
        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/AddToCompare",
            data: '{"ProductId":"' + data + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d.length > 0)
                    $('#DivProductList').html(response.d);
                else
                    $(".compare-footer").css("display", "none");

            }
            , error: function (e) {
                alert(JSON.parse(e.responseText).Message)
            }
        });
    }

    function changeImageOver(image, el) {

        el.src = '<%:this.ResolveClientUrl("~/Upload/Image/Small/") %>' + image;
    };

    function CheckAccess(ProductId, NavigateUrl) {
        $.ajax({
            type: "POST",
            url: '<%: this.ResolveClientUrl("~/ProductDetail.aspx/CheckUserAccess") %>',

            data: '{"ProductId":"' + ProductId + '"}',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {

                var strSplit = data.d.split('-');
                if (strSplit[0] == '1')
                    window.location.href = NavigateUrl;
                else {
                    if (strSplit[1] == 'ACCESS')
                        window.location.href = '<%: this.ResolveClientUrl("~/LevelUpgrade/") %>' + ProductId;
                    else if (strSplit[1] == 'LOGIN') {
                        if (window.confirm('این صفحه فقط برای اعضای سایت قابل مشاهده است. آیا مایل هستید به صفحه ورود در سایت ارسال شوید؟  ')) {
                            window.location.href = '<%: this.ResolveClientUrl("~/Login.aspx") %>';
                        };
                    }
                }
            },
            error: function (error) {

                alert(error.responseText);
            }
        });
    }

    //jQuery(function ($) {
    //    $('.product-hide').responsiveEqualHeightGrid();
    //    $('.product-link').responsiveEqualHeightGrid();
    //});

    //var grids_event_uid = 0;
    //$.fn.responsiveEqualHeightGrid = function () {
    //    var _this = this;
    //    var event_namespace = '.grids_' + grids_event_uid;
    //    _this.data('grids-event-namespace', event_namespace);
    //    function syncHeights() {
    //        var cols = _this.detectGridColumns();
    //        _this.equalHeightGrid(cols);
    //    }
    //    $(window).bind('resize' + event_namespace + ' load' + event_namespace, syncHeights);
    //    syncHeights();
    //    grids_event_uid++;
    //    return this;
    //};
    $(document).ready(function () {
        //$(".amazing .carousel").carousel({ interval: 5000, cycle: "false", pause: "false" });
    });
</script>
