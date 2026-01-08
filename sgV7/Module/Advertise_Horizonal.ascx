<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Advertise_Horizonal.ascx.cs" Inherits="Module_Advertise_Horizonal" %>


<link href='<%=ResolveUrl("../Themes/ModuleCss/ProductModule.css")%>' rel="stylesheet" />
<style>
    .img-advertise {
        width: 100%;
    }
</style>
<script src='<%= ResolveUrl("/Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    if (!$("link[href='/Themes/ModuleCss/product.css']").length)
        $('<link href="/Themes/ModuleCss/product.css" rel="stylesheet">').appendTo("head");
</script>
<%--ماژول نمایش محصول است--%>
<asp:PlaceHolder ID="Plc_Product_All" runat="server">
    <asp:HiddenField ID="hdndt" runat="server" />
    <asp:HiddenField ID="HfCompareId" ClientIDMode="Static" runat="server" />
    <div class="pr-mod horizontal">
        <%=  Mode==2 ? "<div Id=\"MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" class=\"carousel slide\"><div class=\"carousel-inner\">"  : string.Empty %>
        <asp:Repeater ID="repListAdvertise" OnItemDataBound="repListAdvertise_ItemDataBound" runat="server">
            <ItemTemplate>
                <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 && Mode==2 ? "<div class=\"item"+(Container.ItemIndex==0?" active":"")+"\">" : string.Empty %>
                <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
                <div runat="server" class='<%# "product col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-6 mb-15" %>'>
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad same-product-link">
                        <div>
                            <asp:CheckBox ID="chkSelect" Visible="false" runat="server" OnCheckedChanged="chkSelect_CheckedChanged" AutoPostBack="true" data-Id='<%# Eval("Id") %>'
                                Checked='<%# (Eval("IsSuggested") == null || Eval("IsSuggested").ToString() == "0" || Eval("IsSuggested").ToString() == string.Empty) ? false : true %>' />
                        </div>
                        <asp:HyperLink runat="server" CssClass="col-md-12 col-sm-12 col-xs-12 noPad" data_Spec='<%# Eval("IsSpecial") %>' ID="hfImg">
                            <div class="sp2" style='<%#Convert.ToBoolean(Eval("IsSpecial"))==false?"display:none": "display:block" %>'>
                                <span class="spicial"><%=Resources.Resource.Special %> </span>
                            </div>                           
                            <div class="col-md-8 col-sm-8 col-xs-8 noPad product-txt">
                                <div class="col-md-12 col-sm-12 col-xs-12 noPad product-hide same-product-hide">
                                    <div class="product_titlepr col-md-12 col-sm-12 col-xs-12">
                                        <span class="spn-title"><%# Eval("Title") %></span>
                                    </div>
                                </div>
                                <div class="details col-md-12 col-xs-12 col-sm-12" style='display: block'>
                                    <div class="col-md-9 col-sm-9 col-xs-9 noPad div-price">
                                        <span class="off-color"><%# Eval("PriceTypeDesc").ToString().Replace("\n\r", "<br />").Replace("\n", "<br />") %></span>
                                    </div>
                                </div>
                                <div class="details col-md-12 col-xs-12 col-sm-12" style='display: block'>
                                    <div class="col-md-9 col-sm-9 col-xs-9 noPad div-price">
                                        <asp:Label ID="lblInsertTime" runat="server" Text='<%# Eval("CreatDate") %>'></asp:Label>
                                        در <%# Eval("ProviencName") %>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 block-img-product noPad">
                                <asp:Image ID="imgType" runat="server" Visible='<%# Eval("TypeImage") == DBNull.Value ? false : true %>' ImageUrl='<%# "~/Upload/Image/Large/"+Eval("TypeImage").ToString() %>' CssClass="img-star-adv" />
                                <asp:Image ID="imgAdvertise" runat="server" ImageUrl="../Themes/Public/img/melk-default.jpg" CssClass="img-responsive img-advertise" />
                            </div>
                        </asp:HyperLink>
                    </div>
                </div>
                <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" :string.Empty %>
                <%# ((Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1|| count==Container.ItemIndex+1) && Mode==2 ? "</div>" : string.Empty %>
            </ItemTemplate>
        </asp:Repeater>
        <%=  Mode==2 ? "</div>"+" <a class=\"right carousel-control\" href=\"#MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" data-slide=\"prev\">‹</a><a class=\"left carousel-control\" href=\"#MultiSlide"+(BoxId==null?Type.ToString():BoxId.ToString())+"\" data-slide=\"next\">›</a></div>"  : string.Empty %>
    </div>

</asp:PlaceHolder>
<script type="text/javascript">
    function changeImageOver(image, el) {
        el.src = '<%:this.ResolveClientUrl("~/Upload/Image/Small/") %>' + image;
    }

    function CheckMaxVisit(e, t, advId) {
        e.preventDefault();
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "WebMethods.aspx/CheckMaxVisit",
            data: '{AdvId: ' + advId + '}',
            dataType: "json",
            success: function (data) {
                if (data.d == "false" || data.d == "0") {
                    alert("سقف مشاهده آگهی های ویژه شما پر شده است. در صورت تمایل به مشاهده آگهی های ویژه بیشتر با مدیریت تماس بگیرید");
                    return false;
                }
                else {
                    window.location.href = t.href;
                    return true;
                }
            },
            error: function (jqXHR, exception) {
                var msg = '';
                alert("خطا در دیافت داده");
                return false;
                //if (jqXHR.status === 0) {
                //    msg = 'Not connect.\n Verify Network.';
                //} else if (jqXHR.status == 404) {
                //    msg = 'Requested page not found. [404]';
                //} else if (jqXHR.status == 500) {
                //    msg = 'Internal Server Error [500].';
                //} else if (exception === 'parsererror') {
                //    msg = 'Requested JSON parse failed.';
                //} else if (exception === 'timeout') {
                //    msg = 'Time out error.';
                //} else if (exception === 'abort') {
                //    msg = 'Ajax request aborted.';
                //} else {
                //    msg = 'Uncaught Error.\n' + jqXHR.responseText;
                //}
            }
        });
    }

    function AccessDeny() {
        alert("مشاهده آگهی های ویژه فقط برای کاربران سایت امکان پذیر است");
    }

    jQuery(function ($) {
        //$('.same-product-hide').responsiveEqualHeightGrid();
        //$('.same-product-link').responsiveEqualHeightGrid();
        $('.row .product .same-product-link').equalHeight();
    });

    $(document).ready(function () {
        $(".amazing .carousel").carousel({ interval: 5000, cycle: "false", pause: "false" });
    });
</script>
