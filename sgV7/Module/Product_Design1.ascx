<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Product_Design1.ascx.cs" Inherits="Module_Product_Design1" %>

<style>
.rowsame {
  display: grid;
  grid-auto-flow: column;
  gap: 5%;
}

.col {
  border: solid;
}

    </style>

<%--ماژول نمایش محصول است--%>
<asp:PlaceHolder ID="Plc_Product_All" runat="server">
    <%--<div id="Add" style="overflow: none; display: none"></div>
    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
        <Triggers>
           
            <asp:AsyncPostBackTrigger EventName="ItemDataBound" ControlID="repListProduct" />
        </Triggers>
        <ContentTemplate>
             <asp:HiddenField ID="hdndt" runat="server" />--%>


    <asp:Repeater ID="repListProduct" OnItemDataBound="repListProduct_ItemDataBound" OnItemCommand="repListProduct_ItemCommand"
        runat="server">
        <ItemTemplate>
            <%-- <asp:HiddenField ID="hfIsActiveBuy" Value="True" runat="server" />
            <asp:HiddenField ID="hfProductCount" Value='<%# Eval("ProductCount") %>' runat="server" />
            <asp:HiddenField ID="hfOrderIsActive" Value='<%# Eval("OrderIsActive") %>' runat="server" />
            <asp:HiddenField ID="hfProductId" Value='<%# Eval("ProductId") %>' runat="server" />--%>
            <%-- <div class="col-md-3">
                            <div class="single-product wow fadeIn">
                                <div class="product-img">
                                    <a href="#">
                                        <img class="primary-img" src="Themes/Temp225/img/product/Layer-5.png" alt="">
                                        <img class="secondary-img" src="Themes/Temp225/img/product/Layer-6.png" alt="">
                                    </a>
                                </div>
                                <div class="product-name-and-specification">
                                    <h3>دستگاه ذخیره شماره کانتکت</h3>
                                    <div class="price">
                                        <p>۲۲/۰۰۰/۰۰۰ ریال</p>
                                    </div>
                                    <a href="" class="add-to-cut" data-id="1" data-title="دستگاه ذخیره شماره کانتکت"
                                        data-image="Themes/Temp225/img/product/Layer-5.png" data-price="22000000">ورود به فروشگاه</a>
                                </div>
                            </div>
                        </div>--%>
            <div class="col-md-3">
                <div class="single-product wow fadeIn">
                    <div class="product-img">
                        <a href='<%# Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Eval("Title").ToString().Replace("\t", "").Replace("\n", "")), ProductId = Eval("ProductId").ToString() }) %>'>
                            <asp:Image ID="imgProduct" runat="server" class="primary-img" alt='<%# Eval("Title") %>' />
                            <asp:Image ID="imgProductover" runat="server" class="secondary-img" alt='<%# Eval("Title") %>' />

                        </a>
                    </div>
                    <div class="product-name-and-specification">
                        <h3><%# Eval("Title") %></h3>
                        <div class="price">
                            <%--<p><%# Int64.Parse(Eval("Price").ToString()).ToString("N0")  %> <%# Eval("PriceType") %></p>--%>
                            <del class="off-percent off1  off-color col-md-12 col-sm-12 col-xs-12 noPad" style='<%# Convert.ToBoolean( Eval("OffPrice"))==false?"display:none": "display:block"  %>'>
                                <span class="off-color"><%#  SplitMoney(Eval("Price").ToString()) %>  <%# Eval("PriceType") %> </span>
                            </del>
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad h-20">
                                <span style='<%#Eval("Price").ToString()=="0"?"display:none;margin-top:20px": "display:inline-block" %>' class="product_details">
                                    <%# (Convert.ToInt64(Eval("Price")) > Convert.ToInt64(Eval("OffPrice"))) ? SplitMoney((Convert.ToInt64(Eval("Price")) - Convert.ToInt64(Eval("OffPrice"))).ToString()) : "0"  %> <%#Eval("PriceType").ToString() %>
                                </span>
                            </div>
                        </div>

                        <asp:HyperLink runat="server" CssClass="add-to-cut" ID="hfImg" data-prId='<%# Eval("CreatBy") %>' data-id='<%# Eval("ProductId") %>' data-title='<%# Eval("Title") %>' data-price=' <%# (Convert.ToInt64(Eval("Price")) > Convert.ToInt64(Eval("OffPrice"))) ? ((Convert.ToInt64(Eval("Price")) - Convert.ToInt64(Eval("OffPrice"))).ToString()) :  Convert.ToInt64(Eval("Price").ToString()).ToString() %>'>
                        
                           افزودن به سبد خرید
                        </asp:HyperLink>
                        <%--<div class="col-md-12 col-sm-12 col-xs-12 marshop" runat="server" id="marshop" style="position: relative; display: block;">

                            <div class="col-md-3 col-sm-12 col-xs-12 add-min noPad" runat="server" id="divShopCnt" style="margin-top: -12px; margin-bottom: 3px; display: none">
                                <input type="image" runat="server" src="~/Themes/Public/Paging/images/plus-red.png" id="OnlineShop_imbUp" class="plus-red">
                                <span style="color: Red; display: none;" id="OnlineShop_RequiredFieldValidator1">*</span>
                                <asp:TextBox runat="server" class="txtQuantity" Enabled="false" EnableViewState="true" ID="txtCountPtoduct" Text="1"></asp:TextBox>
                                <input type="image" style="height: 23px; position: relative; top: 10px; border-radius: 50%; border: solid 1px #d6dcdc; padding: 3px;"
                                    runat="server" src="~/Themes/Public/Paging/images/104.png" class="minus-red" id="OnlineShop_imbDown">
                            </div>


                            <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" id="divBtns">
                                <input id="OnlineShop_btnAdd" runat="server" type="button" value="افزودن به سبد" class="content_btn " />

                                <br />
                            </div>
                            <br />

                            <br />
                            <br />
                        </div>--%>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    <%--   <asp:HiddenField ID="hfCheck" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>--%>



</asp:PlaceHolder>
<%--<script type="text/javascript"> 
    function addto(o, d, p, c, b) {
       
        rb0101(1, d, p, o);
        document.getElementById(b).style.display = 'none';
        //$(c).css.Remove("display");
        document.getElementById(c).style.display = "block ruby";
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
        alert(cnt+' '+d+' '+p+' '+o)
        $("#ProgressBar").css('display', 'block');
        $("#Progress").css({ top: 0, left: 0, position: 'absolute' });
        $("#Progress").show();
        $.ajax({
            type: "POST",
            url: "/WebMethods.aspx/AddToBasket",
            data: '{"Count":"' + cnt + '","ProductId":"' + d + '","ProducerId":"' + 0 + '","cntValue":"' + 0 + '"}',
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

    jQuery(function ($) {
        $('.product-hide').responsiveEqualHeightGrid();
        $('.product-link').responsiveEqualHeightGrid();
    });


    $(document).ready(function () {
        //$(".amazing .carousel").carousel({ interval: 5000, cycle: "false", pause: "false" });
    });
</script>--%>
