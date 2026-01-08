$(document).ready(function () {
    $("#btnSubmit").click(function () {
        if (window.hideDark) clearInterval(window.hideDark);
        $.ajax({
            type: "POST",
            url: "/WebService/WebService.asmx/Add",
            data: '{"Id":"' + $("#hfId").val() + '","Value":"' + $("#quentity").val() + '"}',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            cache: true,
            success: function (response) {
                $("#panTab1").css({ "display": "none" });
                $("#panTab2").css({ "display": "block" });
                var CountAll = parseInt($("#lblCountAll").text());
                if (CountAll != NaN)
                    $("#lblCountAll").text((parseInt($("#quentity").val()) + CountAll));
                $("#quentity").val("1");
                window.hideDark = setTimeout("add2c()", 7000);
            },
            error: function () {
                alert("خطا در دریافت داده");
            }
        });
    });
});

var Idquery = window.location.href.split('/')[window.location.href.split('/').length - 2];

function Info0101() {
    $.ajax({
        type: "Post",
        url: "/WebService/WebService.asmx/AddAvailableInfo",
        data: '{"ProductId":"' + Idquery + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        cache: false,
        success: function (response) {
            if (response.d == "1") {
                //$("#OnlineShop_btnAdd").prop('disabled', false);
                $(".btnGetAlarmProduct").prop('disabled', true);
                $(".btnGetAlarmProduct").prop('class', 'AlarmProduct');
            }
            else
                window.location = location.protocol + "//" + location.host + "/Login.aspx";
        },
        error: function (result) {
        }
    });
}

function price(p) {
    var re = new RegExp("[^\\d]", "g");
    p = p.replace(re, "");
    if (p == '')
        p2 = ''
    else {
        p = parseInt(p);
        p = '' + p
        var p2 = ''
        p = p.substr(0, 14)
        var j = 0
        for (var i = p.length - 1; i >= 0; i--) {
            j++
            p2 = p.charAt(i) + p2
            if (j == 3 && i != 0) {
                p2 = ',' + p2
                j = 0
            }
        }
    }
    return p2
}

function upto(o, c, MV) {
    //alert(o);
    //alert(c);
    //alert(MV);
    var v = parseInt(document.getElementById(o).value);
    if (isNaN(v))
        return false;
    var val = v + (c == 1 ? 1 : (v > 1 ? -1 : 0));
    if (MV > 0 && val < MV)
        val = MV;
    if ((c == 0) && (MV == -1))
        val = v;

    document.getElementById(o).value = val;

    //if (o != "quentity" && o.slice(0, 2) != "qp")
    //  updateCard($(o));
    rb0101();
    return false;
}

function upto2(o, c, MV) {
    var v = o.value;
    //alert(v);
    if (isNaN(v))
        return false;
    var val = v + (c == 1 ? 1 : (v > 1 ? -1 : 0));
    if (MV > 0 && val < MV)
        val = MV;
    if ((c == 0) && (MV == -1))
        val = v;

    //document.getElementById(o).value = val;
    o.value = val;
    //if (o != "quentity" && o.slice(0, 2) != "qp")
    //  updateCard($(o));

    rb0101();
    return false;
}

function rb0101() {
    $("#ProgressBar").css('display', 'block');
    $("#Progress").css({ 'height': $("#divImpactBuy").height() + 'px', 'width': $("#divImpactBuy").width() + 'px' });
    //, 'top': $("#divImpactBuy").offset().top(), 'left': $("#left").offset().left() 

    // $("#Progress").css({ top: $("#divImpactBuy").offset().top, left: $("#divImpactBuy").offset().left, position: 'absolute' });
    $("#Progress").css({ top: 0, left: 0, position: 'absolute' });
    $("#Progress").show();

    var st = "";
    $("#divImpactBuy").find("table").each(function () {
        st = st + "<i><Id>" + $(this).find('input:checked').val() + "</Id></i>";
    });
    $("#divImpactBuy").find("select").each(function () {
        st = st + "<i><Id>" + $(this).find('option:selected').val() + "</Id></i>";
    });

    $.ajax({
        type: "POST",
        url: "/WebService/WebService.asmx/GetP",
        data: '{"Id":"' + "<r>" + st + "</r>" + '","Count":"' + $("#txtCountPtoduct").val() + '","ProductId":"' + Idquery + '","ProducerId":"' +
        $("#hfProducerId").val() + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        cache: false,
        success: function (data) {
            $("#lblprice").html(price(String(data.d[0].Price)));
            $("#OnlineShop_btnAdd").prop('value', data.d[0].ButtonAdd);
            if (data.d[0].PriceOff != "" && data.d[0].Price != "") {
                if (data.d[0].Price > data.d[0].PriceOff)
                    $("#lblOff").html(data.d[0].Price - data.d[0].PriceOff);
                else
                    $("#lblOff").html("0");

                $("#divoff").show();

                $("#OnlineShop_btnAdd").prop('disabled', false);
            }
            var myBool = Boolean(data.d[0].Check);
            if (data.d[0].IsUserChanged)
            {
                $("#hfProducerId").val(data.d[0].UserId);
                $("#lblProducer").html(data.d[0].CompanyName);
                $("#imgLogo").attr("src", "../../Upload/Concert/Manager/" + data.d[0].CompanyLogo);

                if (data.d[0].UserId == null) {
                    $("#imgLogo").css('display', 'none');
                    $("#OnlineShop_btnAdd").prop('disabled', true);
                    if (myBool == true)
                        $("#lblProducer").html('در حال حاضر فروشنده ای مشخصات انتخاب شده توسط شما را موجود ندارد، سایر مشخصات را بررسی کنید');
                }
            }

            if (myBool == false) {
                if (Boolean(data.d[0].OrderIsActive) == false) {
                    $("#OnlineShop_btnAdd").prop('disabled', true);

                    $(".dvOrder").css('display', 'none');

                    // if (Boolean(data.d[0].ComingSoon) == false)
                    // $(".DivAlarm").css('display', 'none');
                    $("#hfOrderType").attr('value', '1');
                }
                else {
                    $(".dvOrder").css('display', 'block');
                    // $(".DivAlarm").css('display', 'block');

                    $(".lblPriceOrder").html(data.d[0].lblPriceOrder);

                    //$(".lblPriceOrder").prop('value', 'حداقل مبلغ قابل پرداخت جهت سفارش ' + data.d[0].PriceOrder + 'است و سفارش شما تا ' + data.d[0].prepareTime + ' روز دیگر آماده تحویل است.');

                    $("#hfOrderType").attr('value', '2');

                    if (Boolean(data.d[0].IsMinOrder) == false) {
                        $(".lblMinOrdermsg").css('display', 'block');
                        $(".lblMinOrdermsg").css('color', 'green');
                        $(".lblMinOrdermsg").html(data.d[0].lblMinOrdermsg);
                    }
                    else { $(".lblMinOrdermsg").css('display', 'none'); }
                    
                    // __doPostBack('OnlineShop_btnAdd', '');
                }
            }
            else {
                $(".dvOrder").css('display', 'none');
                // $(".DivAlarm").css('display', 'none');
                $("#hfOrderType").attr('value', '1');
            }
            ShowProducers();

            $("#Progress").hide();
        }
    });

    //$.ajax({
    //    type: "POST",
    //    url: "/WebService/WebService.asmx/GetP",
    //    data: '{"Id":"' + "<r>" + st + "</r>" + '","Count":"' + $("#txtQuantity").val() + '","ProductId":"' + Idquery + '"}',
    //    contentType: "application/json; charset=utf-8",
    //    dataType: "json",
    //    async: true,
    //    cache: false,
    //    success: function (data) {
    //        $("#lblprice").html(price(String(data.d[0].Price)));
    //       // alert(data.d[0].ButtonAdd);
    //        $("#OnlineShop_btnAdd").prop('value', data.d[0].ButtonAdd);
    //        if (data.d[0].PriceOff != "" && data.d[0].Price != "") {
    //           // alert(price(String(data.d[0].Price - data.d[0].PriceOff)));
    //            $("#lblOff").html(data.d[0].Price - data.d[0].PriceOff);

    //            $("#divoff").show();

    //            $("#OnlineShop_btnAdd").prop('disabled', false);

    //        }
    //        var myBool = Boolean(data.d[0].Check);
    //        //alert(Boolean(data.d[0].OrderIsActive));
    //        //alert(myBool);
    //        if (myBool == false) {
    //            if (Boolean(data.d[0].OrderIsActive) == false) {
    //                $("#OnlineShop_btnAdd").prop('disabled', true);

    //                $(".dvOrder").css('display', 'none');

    //               // if (Boolean(data.d[0].ComingSoon) == false)
    //                   // $(".DivAlarm").css('display', 'none');
    //                $("#hfOrderType").attr('value','1');
    //            }


    //            else {
    //                $(".dvOrder").css('display', 'block');
    //               // $(".DivAlarm").css('display', 'block');

    //                $(".lblPriceOrder").html(data.d[0].lblPriceOrder);

    //                //$(".lblPriceOrder").prop('value', 'حداقل مبلغ قابل پرداخت جهت سفارش ' + data.d[0].PriceOrder + 'است و سفارش شما تا ' + data.d[0].prepareTime + ' روز دیگر آماده تحویل است.');

    //                $("#hfOrderType").attr('value', '2');

    //                if (Boolean(data.d[0].IsMinOrder) == false) {
    //                    $(".lblMinOrdermsg").css('display', 'block');
    //                    $(".lblMinOrdermsg").css('color', 'green');
    //                    $(".lblMinOrdermsg").html(data.d[0].lblMinOrdermsg);
    //                }
    //                else { $(".lblMinOrdermsg").css('display', 'none'); }

    //                // alert($("#OnlineShop_btnAdd").prop('disabled'));
    //                // __doPostBack('OnlineShop_btnAdd', '');
    //            }
    //        }
    //        else {
    //            $(".dvOrder").css('display', 'none');
    //           // $(".DivAlarm").css('display', 'none');
    //            $("#hfOrderType").attr('value','1');
    //        }

    //        $("#Progress").hide();
    //    }
    //});

    $("#ProgressBar").css('display', 'none');

    //alert($('#' + Id).find('input:checked').val());

}

function add2c(o, pr, tp, a, qr, i, pk, po) {
    if (window.hideDark) clearInterval(window.hideDark);
    var p = $("#darkPan");
    if (!o) { p.css({ "visibility": "hidden" });; return false; }
    if (a == 0) { alert('محصول مورد نظر در حال حاضر موجود نیست'); }
    else {
        if (po) {

        }
        var t = parentNode("div", o).parentNode;

        var f = findOffset(t);

        //        m.product.value = i; m.quentity.value = qr; m.qrate.value = qr; m.package.value = pk ? pk : 0;

        p.css({ "top": (f[1] + 1), "left": (f[0] + 2), "heigh": (t.offsetHeight - 1), "width": (t.offsetWidth - 3), "visibility": "visible" });

        //        p.style.left = (f[0] + 2) + "px";
        //        p.style.top = (f[1] + 1) + "px";
        //        p.style.width = (t.offsetWidth - 3) + "px";
        //        p.style.height = (t.offsetHeight - 1) + "px";
        if (pr != null) {
            if (pr != "0") {
                $("#add2cPrice").text(pr);
                $("#TypePrice").text(tp == 1 ? 'ریال' : 'تومان');
            }
        }

        $("#hfId").val(qr);
        $("#panTab1").css({ "display": "block" });
        $("#panTab2").css({ "display": "none" });


        if (!(/iPad|iPhone|iPod|Android/i).test(navigator.platform))
            $("#quentity").focus();
    }

    return false;
}

function add2cd(f) {
    if (!isNaN(parseInt(f.product.value)) && !isNaN(parseInt(f.quentity.value)) && !isNaN(parseInt(f.qrate.value))) {
        if (parseInt(f.quentity.value) % parseInt(f.qrate.value) != 0)
            alert("محصول مورد نظر شما تنها در واحدهایی با ضریب " + f.qrate.value + " قابل سفارش است و عدد وارد شده قابل قبول نیست");
        else {
            var c = connections.newConnection("ProductOrder.aspx");
            c.callback = ciupdate;
            c.sendPost({ c: 'i', i: f.product.value, q: parseInt(f.quentity.value), pk: f.package.value });
            $('panTab1').style.display = 'none';
            $('panTab2').style.display = 'block';
            window.hideDark = setTimeout("add2c()", 7000);
        }
    }
    else
        add2c();
    return false;
}

function add2sp(id, title, price, pic, qrt) {
    if ($("quen_" + id))
        return false;
    var c = connections.newConnection("ProductOrder.aspx");
    c.sendPost({ c: 'i', i: id, q: 1 });
    var ic = $("inCard");
    var nr = ic.insertRow(ic.rows.length - 1);
    nr.className = "grid";
    var nc;
    var pid = ic.rows[1].cells[2].childNodes[0].href;
    pid = pid.slice(pid.indexOf("?i=") + 3);
    for (var i = 0; i < ic.rows[1].cells.length; i++) {
        nc = nr.insertCell(i);
        nc.innerHTML = ic.rows[1].cells[i].innerHTML.replace(new RegExp(pid, "g"), id);
        nc.className = ic.rows[1].cells[i].className;
    }
    nr.cells[1].childNodes[0].src = pic;
    nr.cells[2].childNodes[0].innerHTML = title;
    nr.cells[3].innerHTML = n2f(price) + " تومان";
    nr.cells[4].innerHTML = nr.cells[4].innerHTML.replace(/qrt=\"[^\"]+\"/ig, "qrt=\"" + qrt + "\"").replace(/rqt=\"[^\"]+\"/ig, "rqt=\"1\"").replace(/pri=\"[^\"]+\"/ig, "pri=\"" + price + "\"");
    nr.cells[5].childNodes[0].innerHTML = n2f(price);
    nr.cells[5].childNodes[0].setAttribute("rp", price)
    return false;
}

function parentNode(tag, o) {
    tag = tag.toLowerCase();
    while (o && o.tagName.toLowerCase() != tag)
        o = o.parentNode;
    return o;
}

function findOffset(o) {
    var ret = [0, 0];
    do {
        ret[0] += o.offsetLeft; ret[1] += o.offsetTop;
        o = o.offsetParent;
    } while (o);
    return ret;
}

function ShowProducers() {
    var st = "";
    $("#divImpactBuy").find("table").each(function () {
        st = st + "<i><Id>" + $(this).find('input:checked').val() + "</Id></i>";
    });
    $("#divImpactBuy").find("select").each(function () {
        st = st + "<i><Id>" + $(this).find('option:selected').val() + "</Id></i>";
    });

    $.ajax({
        type: "POST",
        url: "/WebMethods.aspx/GetProducerInfo",
        data: '{"DetailIds":"' + "<r>" + st + "</r>" + '","Count":"' + $("#txtCountPtoduct").val() + '","ProductId":' + Idquery + ',"ShowedProducer":' + $("#hfProducerId").val() + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        cache: false,
        success: function (data) {
            //if (data.d.length > 0) {
            //    $("#divProducers").removeAttr("display");
            //}
            $("#grdProducers").empty();
            if (data.d.length > 0) {
                $("#grdProducers").append("<tr><td> فروشنده </td><td> قیمت </td><td></td></tr>");
                for (var i = 0; i < data.d.length; i++) {
                    $("#grdProducers").append("<tr><td> <img src='../../Upload/Concert/Manager/" + data.d[i].CompanyLogo + "' /> " + data.d[i].CompanyName + "  </td><td> " + data.d[i].Price +
                        " </td><td><a class='btn btn-sm btn-success' onclick='fnBuy(" + data.d[i].UserId + ");' >افزودن به سبد خرید</a></td></tr>");
                }
            }
            $("#Progress").hide();
        }
    });
}

function fnBuy(ProId) {
    var dData = "";
    $("#divImpactBuy").find("table").each(function () {
        dData = dData + "<i><Id>" + $(this).find('input:checked').val() + "</Id></i>";
    });
    $("#divImpactBuy").find("select").each(function () {
        dData = dData + "<i><Id>" + $(this).find('option:selected').val() + "</Id></i>";
    });

    $.ajax({
        type: "POST",
        url: "/WebMethods.aspx/SaveAndBuy",
        data: '{"ProducerId":"' + ProId + '","DetailData":"' + dData + '","ProductId":' + Idquery +
        ',"ProductCount":"' + $("#txtCountPtoduct").val() + '","OrderType":"' + $("#hfOrderType").val() + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        cache: false,
        success: function (data) {
            $("#Progress").hide();
            if (data.d.VisibleError) {

            }
            else
                window.location.href = "../../ProductOrder.aspx" + (data.d.showMsg ? "?sh=1" : "");
        }
    });
}