<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductImpactBuy.aspx.cs" Inherits="ProductImpactBuy" %>
<script src="Themes/Public/shop/js/Custom.js"></script>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Themes/Admintheme/Styles/bootstrap.min.css" rel="stylesheet" />

    <style>
        @font-face {
    font-family: iransans;
    src: url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.woff) format('woff'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf) format('truetype')
}
              #GridViewBasket {
font-family: iransans;
  border-collapse: collapse;
  width: 100%;
}

#GridViewBasket td, #grdProductOrder th {
  border: 1px solid #0d0c0c;
  padding: 4px;
  text-align: center;
}

#GridViewBasket tr:nth-child(even){background-color: #f2f2f2;}

#GridViewBasket tr:hover {background-color: #ddd;}

#GridViewBasket th {
  padding-top: 12px;
  padding-bottom: 12px;
  text-align: center;
background-color: #D1D1D1;
color: black;
font-size: 12px;
border: solid 1px;
}
                #GridViewBasket td {
                    font-size: 12px;
                }
.ui-dialog-titlebar.ui-widget-header.ui-corner-all.ui-helper-clearfix.ui-draggable-handle {
  background-color: green !important;
  color: white !important;
  width: 105%!important;
  border-radius: 3px !important;
}
        .txtQuantity {
        background-color: white;
width: 8%;
text-align: center;}
        .ui-dialog-titlebar{
        background-color: green !important;
color: white !important;
padding-left: 55px !important;
width: 102.5% !important;}
        #divImpactBuy {font-family: iransans;
        padding: 13px;}
        #OnlineShop_btnAdd {font-family: iransans;
        }
        .color-tb {
        padding: 6px;}
        .title-color-tb {
            background-color: #ebe8e5;
            padding: 10px;
            font-family: inherit;
        }
        label {
            display: inline !important;
            margin-bottom: 5px;
            padding-right: 3px;
        }
        .off-price {
            padding: 6px;
            background-color: green;
            color: white;
            margin-top: 13px;
        }
        .btn-success {
            border-radius: 5px;
            padding: 4px;
        }
        .txtQuantity {
            position: relative;
top: 7px;
        }
        #OnlineShop_imbDown {
  margin-right: 10px;
}
        .minus-red {
            height: 23px;
            position: relative;
            top: 10px;
            border-radius: 50%;
            border: solid 1px #d6dcdc;
            padding: 3px;
        }
        .txtQuantity {
       border: none !important;
position: relative;
top: 14px; }
         .plus-red {
            height: 23px;
            position: relative;
            top: 10px;
            border-radius: 50%;
            border: solid 1px #d6dcdc;
            padding: 3px;
        }
    </style>
     
          <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
</head>
<body dir="rtl">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="sc1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel runat="server" ID="upImp" ChildrenAsTriggers="true" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="OnlineShop_btnAdd" EventName="Click" />
            </Triggers>
            <ContentTemplate>
                <div>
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
                                <asp:PlaceHolder ID="PlcPrice" runat="server">
                                    <div class="col-md-12 col-sm-12 col-xs-12 noPad" id="LabelPrice">
                                          <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                        <div class="off-price col-md-4 col-sm-4 col-xs-12 noPad" style="text-align:center">
                                            <span class="lblprice"><%=Resources.Resource.Price %></span>
                                            <asp:Label ID="lblprice" ClientIDMode="Static" runat="server"></asp:Label>
                                            <asp:Label ID="lblPriceUnit" CssClass="lblPriceUnit" runat="server"></asp:Label>
                                        </div>
                                        <div id="divoff" style="display: none;text-align: center!important" runat="server" class="left-off col-md-4 col-sm-4 col-xs-12 noPad" >
                                            <span class="offtag"><%=Resources.Resource.Discount %> </span>
                                            <asp:Label ID="lblOff" runat="server" ClientIDMode="Static" Text="" CssClass="lbloff"></asp:Label>
                                            <asp:Label ID="lblPriceUnitOff" runat="server" Style="color: #419b45"></asp:Label>
                                        </div>
                                        <div class="ProducerTag col-md-4 col-sm-4 col-xs-12 noPad" style="padding:5px!important;text-align: center!important">
                                            <span class="lblprice"><%=Resources.Resource.Producer %></span>&nbsp;
                                            <asp:Image ID="imgLogo" runat="server" Width="50px" ClientIDMode="Static" Height="50px" />
                                            <asp:Label ID="lblProducer" ClientIDMode="Static" runat="server"></asp:Label>
                                            <asp:HiddenField ID="hfProducerId" runat="server" ClientIDMode="Static" />
                                        </div>
                                                <div class="col-md-4 col-sm-4 col-xs-12 add-min noPad" style="margin-top: 3px;">
                                                    <input type="image" runat="server" src="~/Themes/Public/Paging/images/plus-red.png" id="OnlineShop_imbUp" class="plus-red" />
                                                    <span style="color: Red; display: none;" id="OnlineShop_RequiredFieldValidator1">*</span>
                                                    <asp:TextBox runat="server" class="txtQuantity" ID="txtCountPtoduct" ClientIDMode="Static" Text="1" value="1"></asp:TextBox>
                                                    <input type="image" style="height: 17px;" runat="server" src="~/Themes/Public/Paging/images/104.png" class="minus-red" id="OnlineShop_imbDown" />
                                                    <asp:Label ID="lblUnitOfProduct" runat="server" Text=""></asp:Label>
                                                </div>
                                              </div>
                                        <div id="PanelBuy" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                            <div id="divshop" class="col-lg-12 col-xs-12 col-sm-12" runat="server">
                                              
                                                <div class="col-md-6 col-sm-6 col-xs-12 noPad">
                                                    <asp:Button ID="OnlineShop_btnAdd" runat="server" class="content_btn btn-success" ClientIDMode="Static" 
                                                        Text="<%$Resources:Resource, AddBasket %>" OnClick="OnlineShop_btnAdd_Click" Visible="true" />
                                                    <br />
                                                </div>
                                                <div runat="server" id="DivAlarm" class="DivAlarm col-md-12 col-sm-12 col-xs-12 noPad" style="display: none">
                                                    <input type="button" id="btnGetAlarmProduct" class="btnGetAlarmProduct" onclick="Info0101();" />
                                                    <span><%=Resources.Resource.AvailableProduct %>  </span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </asp:PlaceHolder>
                            </div>
                            <asp:PlaceHolder ID="PlcError" runat="server" Visible="false">
                                <div class="error col-md-12 col-sm-12 col-xs-12 noPad">
                                    <div class="alert alert-danger" role="alert">
                                        <asp:Label ID="lblError" runat="server" Text=""></asp:Label>
                                    </div>
                                </div>
                            </asp:PlaceHolder>
                        </div>
                    </div>
                </div>
                <asp:GridView ID="GridViewBasket" runat="server" AutoGenerateColumns="False" BorderColor="#f0f1f2" BorderStyle="solid"
                    BorderWidth="1px" CssClass="alldata" DataKeyNames="Id" GridLines="None" OnRowCommand="GridViewBasket_RowCommand"
                    OnRowDataBound="GridViewBasket_RowDataBound" ShowFooter="True" Style="margin: auto" Width="100%">
                    <Columns>
                        <asp:TemplateField HeaderText="عنوان" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <%#Eval("Title") %><br />
                                <a href='/ListProduct/ProId/<%#Eval("UserId") %>' style="font-size: small"><span>فروشنده : <%#Eval("CompanyName") %></span></a>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="فی محصول" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblPrice" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney(Eval("Price").ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="تعداد" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfCount" Value='<%#Eval("Count") %>' runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hfOrderType" Value='<%#Eval("OrderType") %>' runat="server"></asp:HiddenField>
                                <asp:TextBox runat="server" Text="1" class="txtQuantity" maxValue='<%#Eval("MaxVal") %>' minValue='<%#Eval("MinVal") %>' orderPrice='<%#Eval("OrderPrice") %>'
                                    onkeyup="KeyDown00(this.value,this);" onblur="KeyDown00(this.value,this);" ID="txtCountProduct" OrderIsActive='<%#Eval("OrderIsActive") %>'
                                    OrderType='<%#Eval("OrderType") %>' OPrice='<%#Eval("OPrice") %>' Price='<%#Eval("Price") %>'></asp:TextBox>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="قیمت">
                            <ItemTemplate>
                                <asp:Label ID="LabelPriceRed" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney((Convert.ToInt64(Eval("Price"))*Convert.ToInt32(Eval("Count"))).ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <FooterTemplate>
                                قیمت کل خرید:
                                                        <asp:Label ID="LblAllPriceRed" CssClass="asdfasdf" runat="server" Text=""></asp:Label>
                                <%#Eval("priceType")%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="مبلغ قابل پرداخت">
                            <ItemTemplate>
                                <asp:Label ID="LabelPricePay" runat="server" EnableViewState="true" ForeColor="red" Text='<%# SplitMoney((Convert.ToInt64(Eval("OrderPrice"))*Convert.ToInt32(Eval("Count"))).ToString()) %>' ViewStateMode="Enabled"></asp:Label>
                                <%#Eval("OrderPrice").ToString()!="" ? Eval("priceType"):"-" %>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            <FooterTemplate>
                                قابل پرداخت:
                                                <asp:Label ID="LblAllPrice" runat="server" CssClass="footerprice sdfsdf" Text=""></asp:Label>
                                <%#Eval("priceType")%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OrderTypeDesc" HeaderText="نوع">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="حذف">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgDelete" runat="server" CommandName="DeleteOrder" ImageUrl="~/Themes/Public/Paging/images/delete.png" OnClientClick="javascript:return selectedRowInGridView(this)" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="OrderLineId" HeaderText="OrderLineId" Visible="False" />
                    </Columns>
                    <HeaderStyle Font-Size="14px" />
                    <RowStyle BorderColor="#f0f1f2" BorderStyle="solid" BorderWidth="1px" />
                    <EmptyDataTemplate>
                    </EmptyDataTemplate>
                </asp:GridView>
                <asp:HiddenField ID="HfService" runat="server" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
    <script type="text/javascript">
        function KeyDown00(p, e) {
            SetPrice(e);
            var t = p,
                a = p;
            if (a >= 1776 && a <= 1785) {
                i = a - 1728;
                t = String.fromCharCode(i)
            } else if (a >= 1632 && a <= 1641) {
                var i = a - 1584;
                t = String.fromCharCode(i);
            }

            return t.replace(/[^0-9\.]/g, "")
        }
        $(".ui-button-text").html("<i class='fa fa-close'></i>")
    </script>
</body>
</html>
