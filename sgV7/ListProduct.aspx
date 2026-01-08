<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListProduct.aspx.cs" ValidateRequest="false" Inherits="ListProduct" %>

<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="uc1" TagName="CategoryWithSubCategory" %>
<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>
<%@ Register Src="~/Module/Product.ascx" TagPrefix="ProductInner" TagName="ProductInner" %>
<%@ Register Src="~/Module/CategoryWithSubCategoryHorizontal.ascx" TagPrefix="ProductInner" TagName="CategoryWithSubCategoryHorizontal" %>
<%@ Register Src="~/Module/ProductTemp225.ascx" TagPrefix="ProductInner" TagName="ProductTemp225" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
      <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
   
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ListProduct.css")%>' rel="stylesheet" />
   
<style>
    .product_details {
        margin-top: 5px;
    }

    .marshop {
        height: 37px;
        margin-top: 30px;
    }

    .img-product {
        margin: 0 auto;
        margin-top: 9px !important;
    }

    .sortby1 {
        border: solid 1px #a09c9c;
        border-radius: 16px;
        width: 10%;
        display: inline-block;
        text-align: center;
        background-color: white;
        padding-top: 5px;
        padding-bottom: 5px;
        cursor: pointer;
        width: 12%;
        font-size: 11px;
    }

    .alert-danger {
        height: 37px !important;
    }

    .spnCatHor {
        position: relative;
        padding-left: 122px;
        text-align: end;
    }

    .sortby1:hover {
        background-color: #01b9df !important;
        color: white !important;
        cursor: pointer;
    }

    .fa-sort-amount-down {
        position: relative;
        right: -2px;
    }

    .hide {
        display: none
    }

    .show1 {
        display: block
    }

    .margin {
        position: relative;
        top: 91px;
        font-size: -2px;
        z-index: 10;
        right: 49px;
    }

        .margin a {
            font-size: 24px !important;
            font-weight: 600;
        }



    .txtQuantity {
        background: #eee;
        border: solid 1px #ddd !important;
        height: 28px;
        padding: 0 5px;
        border-radius: 4px;
        width: 55px;
        margin-top: 3px;
        display: block;
        width: 100%;
        padding-top: 6px;
    }

    .content_btn {
        padding-right: 10px !important;
    }

    .sp-file {
        /*color: #757575;
        padding: 0 8px;
        margin-bottom: 27px !important;*/
    }

    .product-link {
        height: auto !important;
    }

    .product-hide {
    }

    .product_details {
    }

    #ctl00_ContentPlaceHolder2_mdProduct_repListProduct_ctl03_btnAddProduct {
        top: 13px;
    }

    .add-min {
    }

    .minus-red {
        position: relative;
        top: 5px;
    }

    .txtQuantity {
        text-align: center;
    }

    /*.hr {
        display: none !important
    }*/

    .plus-red {
        position: relative;
        top: 5px;
    }

    .plus-red {
        position: relative;
        top: 5px;
    }

    .radio-select label {
        display: inline-block;
        font-weight: 700;
        margin-top: 0px !important;
        margin-right: 5px !important;
    }
    .top-area {
  height: 16%;
  position: relative;
  width: 100%;
}
</style>
    
    <script src="/Themes/ModuleJs/SocialReportInsert.js"></script> 
  
   
    
    <%--<script>
        function SaveSocialReport(type, productId, producerId,linkaddress) {
           
            var i = {
                Type: type,
                ProducerId: producerId,
                ProductId: productId,
                LinkAddress: linkaddress
            };
            $.ajax({
                dataType: "json",
                type: "POST",
                url: "/WebService/WebService.asmx/SaveSocialReport",
                data: JSON.stringify(i),
                contentType: "application/json; charset=utf-8",
                success: function (response) {


                }

                , error: function (e) {
                    alert(JSON.parse(e.responseText).Message)
                }
            });
        }
        
    </script>--%>
   
</asp:content>

<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    
<%--<span id="array_disp"></span>
<br />
<asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClientClick="UpdateArray()" />
<input type="hidden" id="array_store" name="ArrayStore" value='<%=this.ArrayStore %>' />--%>

    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnsearch" EventName="click" />
            <asp:AsyncPostBackTrigger ControlID="drpSortType" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="drpSort" EventName="SelectedIndexChanged" />
            <%--<asp:PostBackTrigger ControlID="mdProduct" />
              <asp:AsyncPostBackTrigger ControlID="ddlDynamic" EventName="SelectedIndexChanged" />--%>
        </Triggers>
        <ContentTemplate>
            <asp:UpdateProgress ID="updateProgress" runat="server">
                <ProgressTemplate>
                    <div class="divWaiting2" id="divWaiting">
                        <div class="loadmtn">
                            <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server"
                                ImageAlign="Middle" ImageUrl="~/Themes/Public/shop/Images/ajax-loader.gif" />
                        </div>
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>

             
            <div class="ListProduct-pg  fullPage"  id="lisprod"  runat="server">
                <div class="col-md-12 cl-sm-12 col-xs-12 hidden-lg hidden-md hidden-sm btn-bottom noPad">
                    <div class="col-xs-6 noPad">
                        <a class="btn btn-filter" data-popup-open="popup-1" href="#"><i class="glyphicon glyphicon-th-list" style="padding-left: 5px;"></i>دسته بندی</a>
                    </div>
                    <div class="col-xs-6 noPad test">
                        <a class="btn btn-filter" data-popup-open="popup-2" href="#"><i class="glyphicon glyphicon-search" style="padding-left: 5px;"></i>جستجو</a>
                    </div>
                </div>
                <div class="list-product-page col-md-12 col-sm-12 col-xs-12 noPad">

                    <div class="Sitemap col-md-9 col-sm-9 col-xs-9 noPad header side-bar" id="Sitemap"  runat="server">
                        <h1>
                            <asp:HyperLink ID="hlLink" runat="server"></asp:HyperLink>
                            <asp:HiddenField id="hfTitle" runat="server"></asp:HiddenField>
                        </h1>
                    </div>
                    <div class="col-md-3 col-sm-3 col-xs-12 noPad search1 content" >
                        <div class="side-bar">
                            <asp:DropDownList runat="server" ID="ddlProvience" AutoPostBack="true" OnSelectedIndexChanged="ddlProvience_SelectedIndexChanged" class="form-control">
                        </asp:DropDownList>
                        
                        </div>
                        <div id="divdynamic" runat="server" class="content">
                              <asp:Repeater ID="rpDynamicParam"  OnItemDataBound="rpDynamicParam_ItemDataBound"  runat="server">
                                <ItemTemplate>
                                   <asp:HiddenField id="hfDynamicId" value=<%# Eval("DynamicId").ToString() %> runat="server"></asp:HiddenField>
                                     <asp:HiddenField id="hfDynamicTitle" value=<%# Eval("Title").ToString() %> runat="server"></asp:HiddenField>
                                   <asp:DropDownList runat="server" ID="DropDownListdynamic" AutoPostBack="true" OnSelectedIndexChanged="ddlDynamic_SelectedIndexChanged"  class="form-control">
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>                        
                    </div>
                    <div class="clear"></div>
                    <div class="col-md-12 col-sm-12 col-xs-12 matn">
                        <asp:Label runat="server" ID="lblHTML1" Text=""></asp:Label>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 ">
                        <div class="LiteralDivBotoom col-md-12 col-sm-12 col-xs-12">
                            <span id="r" class="Sitemap1 col-lg-5 col-md-5 col-sm-12 col-xs-12 noPad" style="display:flex"  runat="server" >
                                <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                            </span>                           
                            <div runat="server" id="spnCatHor" visible="false" class="spnCatHor">
                                   <asp:PlaceHolder id="plcCatHor" runat="server"></asp:PlaceHolder>
                            <%-- <ProductInner:CategoryWithSubCategoryHorizontal runat="server" ID="CategoryWithSubCategoryHorizontal" Type="1" />--%>
                            </div>
                            <div class="dcouter col-lg-3 col-md-4 col-sm-12 col-xs-12 noPad" style="display: none">
                                <asp:Label ID="lblDescript" runat="server" Text=""></asp:Label>
                            </div>                           
                            <div id="paged2" class="paged2 col-lg-4 col-md-4 col-sm-12 col-xs-12 noPad" style="margin-top: 33px;padding-right: 0px;" runat="server">
                                <span><img src="../Themes/Public/img/sort.png" style="width: 3%;"><%=Resources.Resource.OrderBy %>:</span>                                
                                <asp:DropDownList runat="server" ID="drpSortType" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>
                                    <asp:Repeater ID="repeaterSort"   runat="server" onitemcommand="repeaterSort_ItemCommand">
                                      <ItemTemplate>
                                          <asp:HiddenField runat="server" ID="hfsortType" Value='<%#Eval("Value")%>'  />
                                            <asp:Button ID="btn" CommandName="Click" Text='<%#Eval("Name")%>'  runat="server"  CommandArgument='<%# Eval("Value") %>'  cssClass="sortby1"/>                                           
                                          </ItemTemplate>
                                    </asp:Repeater>
                                <asp:DropDownList runat="server" ID="drpSort" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                    <asp:ListItem Text="<%$Resources:Resource, Descending %>" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="<%$Resources:Resource, Ascending %>" Value="1"></asp:ListItem>
                                </asp:DropDownList>
                            </div>




                             <div id="paged1" class="paged1 col-lg-3 col-md-3 col-sm-12 col-xs-12 noPad" style="margin-top: 43px;" runat="server">
                                <span class="pull-right"><%=Resources.Resource.ShowAvailableProduct %></span>
                                <asp:Button runat="server" ID="btnShowProduct" Class="UnChecked" CommandArgument="UnChecked" OnClick="btnShowProduct_Click" />
                            </div>
                            <div>                               
                            </div>
                        </div>
                    </div>
                    <div id="ListPro" class="col-md-12 col-sm-12 col-xs-12 noPad" >
                        <div id="rightside" class="rightside col-md-3 col-sm-4 col-xs-12 listCategory" runat="server" >
                            <div id="panelListproduct" data-popup="popup-1"   class="panelPro">
                                <div class="panel panel-primary panel-listproduct divproducers">
                                    <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                                    <div class="panel-heading"><%=Resources.Resource.ProductsCategorization %></div>
                                    <div class="panel-body pdR-10" >
                                        <uc1:CategoryWithSubCategory runat="server" ID="MenuCategories1" Type="1" />
                                    </div>
                                </div>
                            </div>
                            <div id="searchattr" class="searchattr" data-popup="popup-2">
                                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-2" href="#">x</a>
                                <asp:PlaceHolder ID="plcSearch" Visible="false" runat="server">
                                    <div class="panel panel-primary">
                                        <div class="panel-heading"><%=Resources.Resource.Search %></div>
                                        <div class="panel-body">
                                            <asp:UpdatePanel ID="updatePanelList" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:UpdateProgress ID="updateProgress1" runat="server">
                                                        <ProgressTemplate>
                                                            <div class="divWaiting2" id="divWaiting">
                                                                <div class="loadmtn">
                                                                    <asp:Image ID="Image1" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="~/Themes/Admintheme/Image/ajax-loader.gif" />
                                                                </div>
                                                            </div>
                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>
                                                    <asp:Repeater ID="repProductDetail" runat="server" EnableViewState="false" OnItemDataBound="repProductDetail_ItemDataBound">
                                                        <HeaderTemplate>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="CategoryTypeLiteralDiv">
                                                                <div class="product_titlesearch">
                                                                    <asp:CheckBox EnableViewState="false" runat="server" ID="chb" Visible="false" />
                                                                    <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
                                                                </div>
                                                                <div class="scroll" style="max-height: 210px; overflow-y: auto;">
                                                                    <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                                                    <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                                                    <asp:HiddenField runat="server" ID="hfDependenceId" />
                                                                    <asp:CheckBoxList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chbl" Visible="false"></asp:CheckBoxList>
                                                                    <asp:DropDownList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch selectpicker form-control" runat="server" ID="drp" data-live-search="true" title="Nothing selected" Visible="false"></asp:DropDownList>
                                                                </div>
                                                                <div class="details">
                                                                </div>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <asp:Button runat="server" CssClass="btn btn-success pull-left" ID="btnsearch" Text="<%$Resources:Resource, Search %>" OnClick="btnsearch_Click" CommandName="Search" Style="margin-top: 10px" />
                                        </div>
                                    </div>
                                </asp:PlaceHolder>
                            </div>
                        </div>
                        <div id="listitem" class="listitems col-md-9 col-sm-8 col-xs-12 noPad" runat="server">
                            <div class="innerlistitemss">
                                <div class="error-product">
                                    <asp:Label runat="server" ID="lblmsg"></asp:Label>
                                </div>
                                <ProductInner:ProductInner runat="server" id="mdProduct"  />
                              
                               <%-- <asp:PlaceHolder ID="Plc_Product" runat="server"></asp:PlaceHolder>--%>
                            </div>
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad mt-10 text-center">
                                <uc1:PagingControl ID="PagingControl1"  runat="server" PageSize="40" />
                            </div>
                        </div>
                    </div>
                    <div id="divproducers" runat="server" class="col-md-12 col-sm-12 col-xs-12">
                        <div id="panel-listproducers" data-popup="popup-1">
                            <div class="panel panel-primary panel-listproduct">
                                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                                <div>
                                    <h2 class="head" id="sellers">
                                        <asp:HyperLink runat="server" ID="hlSeller"></asp:HyperLink></h2>
                                </div>
                                <div class="panel-body pdR-10 ">
                                    <div class="col-lg-12">
                                        <asp:Repeater ID="rptSelller" runat="server">
                                            <ItemTemplate>
                                                <div class="col-lg-12 c1" style="padding-top: 10px;border-bottom: solid 1px;position: relative;padding-bottom: 11px;">
                                                    <div class="col-lg-4" style="text-align:center;margin:auto;display:block" >
                                                        <img   alt="" width="45" height="45" src='<%# (Eval("Logo") != DBNull.Value && Eval("Logo").ToString() != string.Empty) ? (ResolveUrl("~/Upload/Image/") + Eval("Logo")) : ("/Themes/Public/img/no-image-icon-13.png")  %>' />
                                                    </div>
                                                    <div style="line-height: 1.5" class="col-lg-4">
                                                       <strong style="font-size: 16px;"> <%# Eval("Title") %> به مدیریت <%# Eval("Manager") %></strong><br />
                                                        آدرس : <%# Eval("ProvienceName") %>، <%# Eval("CityName") %>، <%# Eval("Address") %>
                                                    </div>
                                                    <div style="line-height: 1.5" class="col-lg-4"><i class="fa fa-phone" aria-hidden="true"></i> <strong style="font-size: 14px;">تلفن ثابت: </strong><%# Eval("PhoneNumber") %><br />
                                                        <i class="fa fa-mobile" aria-hidden="true"></i> <strong style="font-size: 14px;">موبایل:</strong> <%# Eval("Mobile") %><br />
                                                        <i class="fas fa-globe"></i> <strong style="font-size: 14px;">آدرس سایت :</strong> <%# Eval("Website") %>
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
                    <div id="divPrice" runat="server" class="col-md-12 col-sm-12 col-xs-12">
                        <div id="panelListprices" data-popup="popup-1">
                            <div class="panel panel-primary panel-listproduct">
                                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                                <div>
                                    <h3 class="head" id="price">
                                        <asp:HyperLink runat="server" ID="hlPrice"></asp:HyperLink></h3>
                                </div>
                                <div class="panel-body" >                                 
                                        <asp:Repeater ID="rptSenfPrice" runat="server">
                                            <ItemTemplate>
                                                  <div class="col-lg-12 c1" style="padding: 13px;">                                                
                                                    <div class="col-lg-3" style="text-align:center">
                                                         <%# Eval("Title") %><br />                                                     
                                                        <img alt=""  width ="35" height="35"
														 style="display:block;margin:auto" src='<%# Eval("Logo").ToString() == string.Empty ? (ResolveUrl("~/Themes/Public/img/no-image-icon-13.png")) : (ResolveUrl("~/Upload/Image/") + Eval("Logo")) %>' />
                                                        <%# Eval("ProvienceName") %> - <%# Eval("CityName") %>
                                                    </div>
                                                    <%--<div style="min-height: 55px" class="col-md-2 col-sm-2 col-xs-2"><%# Eval("Manager") %></div>--%>
                                                    <div  class="col-lg-4" style="min-height: 55px;"> <strong style="font-size: 16px;"><asp:HyperLink ID="hlTitle" Target="_blank" runat="server" NavigateUrl='<%# "Product/"+Eval("ProductId") +"/"+ Eval("ProductName").ToString().Replace(" ","-") %>' ><%# Eval("MainDesc").ToString() == string.Empty ? Eval("ProductTitle") : Eval("MainDesc") %> </asp:HyperLink></strong> <br />
                                                        <%# Eval("SecondDesc") %>
                                                    </div>
                                                    <div class="col-lg-2" style="line-height: 1.5;"><%# Function.SetInsertTime(Eval("UpdateDate").ToString()) %><br />
                                                       <strong style="font-size:19px"><%# Eval("Price") %></strong> </div>
                                                    <div class="col-lg-3" style="text-align: center;font-size:19px;">
                                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 6) %>' rel="nofollow"  onclick="SaveSocialReport('Telegram',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');" target="_blank" href='https://t.me/<%# Eval("Telegram") %>/'><i class="fa fa-telegram" aria-hidden="true"></i></a>
                                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 3) %>' rel="nofollow"  onclick="SaveSocialReport('instagram',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"  target="_blank" href='https://www.instagram.com/<%# Eval("Instagram") %>/'><i class="fa fa-instagram" aria-hidden="true"></i></a>
                                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' rel="nofollow"  onclick="SaveSocialReport('WhatsApp',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"  target="_blank" href='https://wa.me/98<%# Eval("WhatsApp").ToString().StartsWith("0") ? Eval("WhatsApp").ToString().Remove(0, 1) : Eval("WhatsApp") %>?text=سلام،من از سایت الو سنگ با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %>  \n\r آدرس محصول : <%# Request.Url.Scheme %>://<%# Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') %>/Product/<%# Eval("ProductId")%>/<%# Eval("ProductName").ToString().Replace(" ","-") %>'><i class="fa fa-whatsapp" aria-hidden="true"></i></a>
                                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 1) %>' rel="nofollow"  onclick="SaveSocialReport('Mobile',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"  target="_blank" href='tel:<%# Eval("Mobile") %>'><i class="fa fa-mobile" aria-hidden="true"></i></a>
                                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 4) %>' rel="nofollow"  onclick="SaveSocialReport('PhoneNumber',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"  target="_blank" href='tel:<%# Eval("PhoneNumber") %>'><i class="fa fa-phone" aria-hidden="true"></i></a>
                                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 2) %>' rel="nofollow"  onclick="SaveSocialReport('Email',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"  target="_blank" href='mailto:<%# Eval("Email") %>?subject=خرید<%# Eval("MainDesc") %>&body=سلام،من از سایت الو سنگ با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %> \n\r آدرس محصول : <%# Request.Url.Scheme %>://<%# Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') %>/Product/<%# Eval("ProductId")%>/<%# Eval("ProductName").ToString().Replace(" ","-")%>'><i class="fa fa-envelope" aria-hidden="true"></i></a>
                                                        <a style='<%# "display:"+ShowButton(Eval("ContactBy").ToString(), 7) %>' rel="nofollow"  onclick="SaveSocialReport('Website',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"  target="_blank" href='<%# Eval("Website") %>'><i class="fas fa-shopping-cart" aria-hidden="true"></i></a><br />
                                                         <a class="btn" style='<%#Eval("ProductLink").ToString() == string.Empty ? "display:none;border-color: purple; width: 75%;  margin-bottom: 5%;opacity:"+(Eval("Price").ToString() == "ناموجود" ? "50% ;" : "100%;") : "display:block;border-color: purple; width: 75%;  margin-bottom: 5%;opacity:"+(Eval("Price").ToString() == "ناموجود" ? "50% ;" : "100%;") %>' rel="nofollow" onclick="SaveSocialReport('Buy',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"  target="_blank" href='<%# Eval("ProductLink") %>'>خرید اینترنتی</a><br />
                                                       <%-- <asp:HyperLink ID="hlBuy" Target="_blank" rel="nofollow noopener noreferer noreferrer" CssClass="btn" ClientIDMode="Static"
                                                          
                                                              OnClientClick=<%# "fun();"  %>
                                                             Style='<%# "border-color: purple; width: 75%;  margin-bottom: 5%;opacity:"+(Eval("Price").ToString() == "ناموجود" ? "50% ;" : "100%;") %>' 
                                                            Visible='<%# Eval("ProductLink").ToString() == string.Empty ? false : true %>' NavigateUrl='<%# Eval("ProductLink") %>' runat="server">خرید اینترنتی</asp:HyperLink><br />--%>
                                                        <a class="btn btn-success"  rel="nofollow" onclick="SaveSocialReport('WhatsApp',<%# Eval("ProductId") %>,<%# Eval("ProducerId") %>,'ListProduct');"
														style='<%# "color:white!important;width: 91%;display:"+ShowButton(Eval("ContactBy").ToString(), 5) %>' target="_blank" 
                                                            href='https://wa.me/98<%# Eval("WhatsApp").ToString().StartsWith("0") ? Eval("WhatsApp").ToString().Remove(0, 1) : Eval("WhatsApp") %>?text=سلام،من از سایت الو سنگ با شما آشنا شدم. جهت خرید محصول <%# Eval("MainDesc") %>  \n\r آدرس محصول : <%# Request.Url.Scheme %>://<%# Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') %>/Product/<%# Eval("ProductId")%>/<%# Eval("ProductName").ToString().Replace(" ","-") %>'>
                                                            <i class="fa fa-whatsapp" aria-hidden="true" style="color:white!important">
															</i> ارتباط آنلاین با فروشنده در واتساپ</a>
															
															 
                                                    </div>                                             
                                                </div>                                                     
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="Label1" runat="server"
                                                    Visible='<%# rptSenfPrice.Items.Count == 0 %>' Text="موردی یافت نشد" />
                                            </FooterTemplate>
                                        </asp:Repeater>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 matn2">
                        <asp:Label runat="server" ID="lblHTML2" Text=""></asp:Label>
                    </div>
                    <div id="divproducers2" runat="server" class="col-md-12 col-sm-12 col-xs-12">
                        <div id="panelListproducers" data-popup="popup-1">
                            <div class="panel panel-primary panel-listproduct">
                                <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                                <div>
                                    <h4 class="head" id="activeGuild">
                                        <asp:HyperLink runat="server" ID="hlSeller2"></asp:HyperLink></h4>
                                </div>
                                <div class="panel-body pdR-10 table3">
                                    <asp:GridView ID="grdProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="data-table" PageSize="10"
                                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                        DataKeyNames="Id" OnRowDataBound="grdProduct_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="نوع فعالیت">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="HpCompany" runat="server">
                                                        <asp:Label ID="lblheaderCheild" runat="server" Text=' <%# Eval("Title") %>'></asp:Label>
                                                    </asp:HyperLink>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CatGroup" HeaderText="گروه-زیرگروه" />
                                            <asp:BoundField DataField="Manager" HeaderText="مدیریت" />
                                            <asp:BoundField DataField="Address" HeaderText="آدرس" />
                                            <asp:BoundField DataField="VisitProduct" HeaderText="بازدید" />
                                        </Columns>
                                        <EmptyDataTemplate>
                                            تاکنون هیچ اطلاعاتی ثبت نشده است
                                        </EmptyDataTemplate>
                                        <HeaderStyle CssClass="HeadGrid" />
                                        <PagerSettings Position="TopAndBottom" />
                                    </asp:GridView>
                                    <div class="PagingControlLink" runat="server" id="Paging">
                                        <div class="paginationn dark">
                                            <asp:Repeater ID="rptPager" runat="server">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkPage" runat="server" CssClass="page dark" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>'
                                                        Enabled='<%# Eval("Enabled") %>'
                                                        Style='<%#  Convert.ToBoolean(Eval("Enabled"))==false?"background-color:#c82a2a": "background-color:#3e4347" %>' OnClick="lnkPage_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:PlaceHolder ID="plcKeyword" runat="server">
                        <div class="keyword col-md-12 col-sm-12 col-xs-12 noPad">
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
                    <div  class="col-lg-12" style="display: inline-block;">
                    <div class="col-md-12 col-sm-12" id="divLabel" runat="server">
                        برچسب ها : 
                         <div id="divKeywords">
                             <asp:Repeater ID="rptLbels" runat="server">
                                 <ItemTemplate>
                                     <h4>
                                         <asp:HyperLink ID="hlLabels" 
                                             NavigateUrl='<%# (ProvId == null) ? Page.GetRouteUrl("ListProduct", new { ListProductId = Id, ProvienceId = Eval("Id"), search = Request["Search"], cn = Request["cn"] })
                                                               :Page.GetRouteUrl("ListProduct", new { ListProductId = Id, ProvienceId = ProvId, CId = Eval("Id"), search = Request["Search"], cn = Request["cn"] })  %>' runat="server">
                                            <%#Eval("Title")%>
                                         </asp:HyperLink>
                                       
                                     </h4>
                                 </ItemTemplate>
                             </asp:Repeater>
                              <asp:Repeater ID="rptLbelsDynamic" runat="server">
                                 <ItemTemplate>
                                     <h4>
                                         <asp:HyperLink ID="HyperLink1"  runat="server"
                                             NavigateUrl='<%#  Page.GetRouteUrl("ListProducts", new { ListProductId = Id, DyanamicId = Eval("ProductDetailId_Fk"),
    SearchDyanamicName =Regex.Replace(Eval("PageTitle").ToString()==string.Empty ? Eval("Title").ToString().Trim(): Eval("Title").ToString().Trim().Replace(Eval("PageTitle").ToString().Trim().Replace("cccc",""),"").Trim(), @"\s+", " ").Replace(" ", "-") , cnDyanamic = "1" }) %>'>
                                                               
                                            <%#Eval("Title")%>
                                         </asp:HyperLink>
                                       
                                     </h4>
                                 </ItemTemplate>
                             </asp:Repeater>
                         </div>
                    </div>
                        </div>
                    </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        $(function () {
            $('#darkPan').css('margin-top', '-4px');
            $('#darkPan').css('height', '230px');
            $('#darkPan').css('line-height', '25px');
            $('#darkPan').css('background', 'url("../images/shad.png") repeat scroll 0 0 #f6f6f6');
            $('#darkPan .plus').css('padding', '0');
            $('#darkPan .bigPrice').css('margin-bottom', '0');
            $('#darkPan .bascket').css('margin-top', '5px');
        });

        //Create tabs on Page Load
        var windowWidth = $(window).width();
        if (windowWidth < 425) {
            $("<%# rightside.ClientID %>").addClass("popup");
            $("#searchattr").addClass("popup");
        };

        $(function () {
            //----- OPEN
            $('[data-popup-open]').on('click', function (e) {
                var targeted_popup_class = jQuery(this).attr('data-popup-open');
                $('[data-popup="' + targeted_popup_class + '"]').fadeIn(350);
                e.preventDefault();
            });
            //----- CLOSE
            $('[data-popup-close]').on('click', function (e) {
                var targeted_popup_class = jQuery(this).attr('data-popup-close');
                $('[data-popup="' + targeted_popup_class + '"]').fadeOut(350);
                e.preventDefault();
            });
        });

        //Re-Create for on page postbacks
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            var windowWidth = $(window).width();
            if (windowWidth < 425) {
                $("<%# rightside.ClientID %>").addClass("popup");
                $("#searchattr").addClass("popup");
            }

            $(function () {
                //----- OPEN
                $('[data-popup-open]').on('click', function (e) {
                    var targeted_popup_class = jQuery(this).attr('data-popup-open');
                    $('[data-popup="' + targeted_popup_class + '"]').fadeIn(350);
                    e.preventDefault();
                });
                //----- CLOSE
                $('[data-popup-close]').on('click', function (e) {
                    var targeted_popup_class = jQuery(this).attr('data-popup-close');
                    $('[data-popup="' + targeted_popup_class + '"]').fadeOut(350);
                    e.preventDefault();
                });
            });
        });

        function myFunction(x) {
            if (x.matches) {


            } else {
                var $sticky = $('.rightside');
                var $stickyrStopper = $('.paginationn');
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
        x.addListener(myFunction);</script>
		<script>
            if ($(".Sitemap h1 a").html() == "") {
                $(".header").css("margin-top", "12px");
            } else {
                $(".header").css("margin-top", "-20px");
            }
            //if ($("#rightside").html() == "") { $(".listitems").removeClass("col-md-9"); $(".listitems").addClass("col-md-12");$("#rightside").css("display", "none"); } else { $(".listitems").removeClass("col-md-12"); $(".listitems").addClass("col-md-9");$("#rightside").css("display", "block"); }
           <%-- if ($("<%# rightside.ClientID %>").html() == "") { $(".listitems").removeClass("col-md-9"); $(".listitems").addClass("col-md-12"); $("#rightside").css("display", "none"); } else { $(".listitems").removeClass("col-md-12"); $(".listitems").addClass("col-md-9"); $("#rightside").css("display", "block"); }--%>
</script>
</asp:content>
