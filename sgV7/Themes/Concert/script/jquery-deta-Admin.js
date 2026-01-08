function GetRecords(e, t, a) {
    $("#TypeChair").html(""), $("#LoadingChair").show(), null != e ? (Block = e, Ev = t, es = a) : (e = Block, t = Ev, a = es);
    var i = {
        Id: e,
        ed: t,
        IdSelect: Seat,
        Admin: document.getElementById("hfAdmin").value,
    };
    $("#LbLBlock").html($(a).attr("title").split("\n")[0]), $.ajax({
        type: "POST",
        url: "/BuyTicket.asmx/TS0001",
       data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: OnSuccess,
        failure: function(e) {
            alert(e.d), $("#LoadingChair").hide()
        },
        error: function(e) {
            alert(JSON.parse(e.responseText).Message), $("#LoadingChair").hide()
        }
    })
}
function OnSuccess(e) {

    var t = "";
    $("#divshowChair").empty(), $("#table-products > tbody").html("");
    for (var a = 0; a < e.d.length; a++) {
        t = (t = "<div class='row' t='caption' >") + "<div  class='seatRowHeaderR'>" + e.d[a].Name + "</div>";
        for (var i = 0; i < e.d[a].Chair.length; i++) Boolean(e.d[a].Chair[i].NoExist) ? (0 === $("#TypeChair").find("div." + e.d[a].Chair[i].ClassName).length && null != e.d[a].Chair[i].Price && $("#TypeChair").append("<div class='col-md-12 col-sm-12 col-xs-12' > <div class='" + e.d[a].Chair[i].ClassName + "'></div> " + e.d[a].Chair[i].Price + "  </div>"), null != e.d[a].Chair[i].ChairID && DeleteChair(e.d[a].Chair[i].ChairID), t = t + "<div   class='" + e.d[a].Chair[i].ClassName + "' " + (null == e.d[a].Chair[i].Price ? "" : "title=' " + e.d[a].Chair[i].Price + " '") + ">" + (null == e.d[a].Chair[i].ChairInRadif ? "" : e.d[a].Chair[i].ChairInRadif) + " </div>") : (0 === $("#TypeChair").find("div." + e.d[a].Chair[i].ClassName).length && $("#TypeChair").append("<div class='col-md-12 col-sm-12 col-xs-12' > " + e.d[a].Chair[i].ChairTypeName + "(" + e.d[a].Chair[i].Price + " " + document.getElementById("HfPrice").value + ")<div class='" + e.d[a].Chair[i].ClassName + "'> </div>  </div>"), t = t + "<div  t='" + e.d[a].Chair[i].ChairID + "'  dir='rtl' classname='" + e.d[a].Chair[i].ClassName + "'" + (-1 == $.inArray(e.d[a].Chair[i].ChairID.toString(), Seat) ? "' class='ChairActive " + e.d[a].Chair[i].ClassName + "'" : "class='chairSelect'") + " title='قیمت بلیت :" + e.d[a].Chair[i].Price + " " + document.getElementById("HfPrice").value + "\r\nشماره صندلی :" + e.d[a].Chair[i].ChairInRadif + "\r\nردیف :" + e.d[a].Chair[i].Radif + "\r\nصندلی :" + e.d[a].Chair[i].ChairTypeName + "'>" + e.d[a].Chair[i].ChairInRadif + " </div>");
        t = t + "<div class='seatRowHeaderL'>" + e.d[a].Name + "</div></div>", $("#divshowChair").append(t), t = ""
    }
    $("#LoadingChair").hide()
}

function GetRecordsLessChair(e, t, a) {
    $("#LoadingChair").show(),
    (Block = e, Ev = t, es = a);

    var i = {
        Id: e,
        HallIsLessChair: document.getElementById("hfHallIsLessChair").value,
       
    };


    $.ajax({
        type: "POST",
        url: "/BuyTicket.asmx/GetPrice",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {

            var Dropdown = $("#drpPriceTicket");
            Dropdown.find('option').remove();

            $.each(response.d, function (index, item) {
                Dropdown.append(
                                    $('<option></option>').val(item.Id).html(item.Name)
                                   );

            });
    
            $("#LoadingChair").hide()
            $("#SubmitForm").show();
        },
        error: function () {
            alert("Failed to load data");
            $("#LoadingChair").hide()
        }
    });



}



$(function () {


    var radios = $("[id*=rdPeymentType] input[type=radio]");
    radios.change(function () {
    
        if ($(this).val() == "1")
            $("#divBank").show();
        else
            $("#divBank").hide();

    });
});



function addComma(e) {
    for (var t = new RegExp("(-?[0-9]+)([0-9]{3})"); t.test(e);) e = e.replace(t, "$1,$2");
    return e
}

function DeleteChair(e) {
    Seat = jQuery.grep(Seat, function (t) {
        return t != e
    }), Price -= parseInt($("#RowBasket" + e).find(".Price").html().replace(/,/g, "").split(" ")[0]), $("#totalPriceCaption").html("مبلغ کل(" + document.getElementById("HfPrice").value + ")"),        $("#totalPrice").html( addComma(Price.toString())), $("#RowBasket" + e).remove()
}

function postRefId(e) {
    var t = document.createElement("form");
    t.setAttribute("method", "POST"), t.setAttribute("action", "https://bpm.shaparak.ir/pgwchannel/startpay.mellat"), t.setAttribute("target", "_self");
    var a = document.createElement("input");
    a.setAttribute("name", "RefId"), a.setAttribute("value", e), t.appendChild(a), document.body.appendChild(t), t.submit(), document.body.removeChild(t)
}

function postTejId(e, t, a, i) {
    var r = document.createElement("form");
    r.setAttribute("method", "POST"), r.setAttribute("action", "https://pg.tejaratbank.net/paymentGateway/page"), r.setAttribute("target", "_self");
    var n = document.createElement("input");
    n.setAttribute("name", "amount"), n.setAttribute("value", e);
    var d = document.createElement("input");
    d.setAttribute("name", "paymentId"), d.setAttribute("value", t), (d = document.createElement("input")).setAttribute("name", "merchantId"), d.setAttribute("value", a), (d = document.createElement("input")).setAttribute("name", "revertURL"), d.setAttribute("value", i), r.appendChild(n), r.appendChild(d), document.body.appendChild(r), r.submit(), document.body.removeChild(r)
}
var Block = 0,
    Ev = 0,
    es = "",
    Seat = new Array;
$("#BasketTicket").hide();
$("#SubmitForm").hide();


var Price = 0;
$(document).delegate("#SubmitBasket", "click", function() {
    var e = !0;
    0 == Seat.length && (e = !1, alert("سبد خرید خالی است. لطفا صندلی را انتخاب کنید."))
    //,Seat.length > parseInt(document.getElementById("hfCount").value) && (e = !1, alert("حداکثر تعداد بلیت انتخابی در هر بار خرید" + document.getElementById("hfCount").value + " عدد است."))
    , 1 == e && (jQuery.each(Seat, function (t, a) {
        var i = $("[t=" + a + "]"),
            t = i.parent().children().index(i);
        if (i.parent().children().eq(t - 1).attr("class").indexOf("ChairActive") >= 0) {
            var r = i.parent().children().eq(t - 2).attr("class");
            if (r.indexOf("ChairActive") < 0 || void 0 === r) return e = !1, !1
        } else if (i.parent().children().eq(t + 1).attr("class").indexOf("ChairActive") >= 0) {
            var n = i.parent().children().eq(t + 2).attr("class");
            if (n.indexOf("ChairActive") < 0 || void 0 === n) return e = !1, !1
        }
    }), 0 == e && alert("صندلی‌های انتخابی شما باعث ایجاد صندلی تکی شده است")), 1 == e && ($("#SubmitForm").show(), $("#BasketTicket").show(), $("#myModal").modal("hide"), $("#block").hide())
}), $(document).delegate("#Cancel", "click", function() {
    $("#basket > tbody > tr").not(":first").not(":last").remove(), $("#totalPrice").html(""), Price = 0, Seat = new Array, $("#myModal").modal("hide")
}), $(document).delegate(".ChairActive", "click", function() {
    var e = $(this).attr("t"),
        t = $(this).attr("title"),
        a = "<td class='gridRow' >" + $("#LblEventName").html() + "</td><td class='gridRow' >" + $("#LblEventDayName").html() + "</td><td class='gridRow' >" + $("#LbLBlock").html() + "</td>";
    Seat.push(e);
    for (var i = t.split("\n"), r = i.length - 1; r >= 0; r--)
        if (0 == r) {
            var n = i[r].substr(i[r].indexOf(":") + 1);
            Price += parseInt(n.replace(/,/g, "").split(" ")[0]), a = a + "<td  class='gridRow Price' >" + n + "</td>"
        } else a = a + "<td class='gridRow' >" + i[r].substr(i[r].indexOf(":") + 1) + "</td>";
    $("#basket > tbody").find("tr:last").before("<tr id=RowBasket" + e + ">" + a + "</tr>"), $(this).removeClass($(this).attr("class")), $(this).addClass("chairSelect"), $("#totalPriceCaption").html("مبلغ کل(" + document.getElementById("HfPrice").value + ")"), $("#totalPrice").html(addComma(Price.toString()))
}), $(document).delegate(".chairSelect", "click", function() {
    DeleteChair($(this).attr("t")), $(this).removeClass("chairSelect"), $(this).addClass("ChairActive " + $(this).attr("classname"))
}), $(document).ready(function() {
    $("#Img_Captcha").on("click", function() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/BuyTicket.asmx/UpdateCaptchaText",
            dataType: "json",
            success: function(e) {}
        });
        var e = Math.floor(1001 * Math.random() + 1);
        $(this).attr("src", "/GenerateCaptcha.ashx?c=" + e.toString())
    })
}), jQuery("#TxtMobile").keyup(function(e) {
    var t = this.value,
        a = e.which ? e.which : e.keyCode;
    if (a >= 1776 && a <= 1785) {
        i = a - 1728;
        t = String.fromCharCode(i)
    } else if (a >= 1632 && a <= 1641) {
        var i = a - 1584;
        t = String.fromCharCode(i)
    }
    this.value = t.replace(/[^0-9\.]/g, "")
}),
jQuery("#txtDiscount").keyup(function (e) {
    var t = this.value,
        a = e.which ? e.which : e.keyCode;
    if (a >= 1776 && a <= 1785) {
        i = a - 1728;
        t = String.fromCharCode(i)
    } else if (a >= 1632 && a <= 1641) {
        var i = a - 1584;
        t = String.fromCharCode(i)
    }
    this.value = t.replace(/[^0-9\.]/g, "")
}), jQuery("#txtTell").keyup(function (e) {
    var t = this.value,
        a = e.which ? e.which : e.keyCode;
    if (a >= 1776 && a <= 1785) {
        i = a - 1728;
        t = String.fromCharCode(i)
    } else if (a >= 1632 && a <= 1641) {
        var i = a - 1584;
        t = String.fromCharCode(i)
    }
    this.value = t.replace(/[^0-9\.]/g, "")
})
, $(document).delegate("#BtnShowDiscount", "click", function() {
    if ("" == $("#txtDiscount").val())
        alert("تخفیف را مشخص کنید")
    else
        if (parseInt($("#txtDiscount").val())>100)
            alert("تخفیف باید زیر صد باشد")

    else
    {
        var price =parseInt($("#totalPrice").html().replace(',', ''));

        $("#divDiscount").html("<div style='background-color: #a4b1b1;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;' >مبلغ با تخفیف:<span style='text-align: left;float: inline-end;padding-left: 10px;'>" + addComma((price - (price * parseInt($("#txtDiscount").val()) / 100)).toString())+ " " + document.getElementById("HfPrice").value + "</span></div>");
        }
})
, $(document).delegate("#BtnSubmit", "click", function () {
    if ( $("#txtDiscount").val()!="")
    if (parseInt($("#txtDiscount").val()) > 100)
        alert("تخفیف باید زیر صد باشد")

    if ("" != $("#txtName").val() && "" != $("#txtLastName").val() && "" != $("#TxtMobile").val() && "" != $("#txtCaptcha").val())
        if (0 != Seat.length) {
            $("#LoadingSave").show();
            var e = {
                Discount: $("#txtDiscount").val() == undefined ? null : $("#txtDiscount").val(),
                PaymentType: $("#rdPeymentType input:checked").val(),
                EventId: document.getElementById("hfEvent").value,
                EventDayId: Ev,
                BlockId: Block,
                Name: $("#txtName").val(),
                LastName: $("#txtLastName").val(),
                Mobile: $("#TxtMobile").val(),
                Tell: $("#txtTell").val(),
                Email: $("#txtEmail").val(),
                PaymentId: $("#rdPayment input:checked").val(),
                Captcha: $("#txtCaptcha").val(),
                Chair: Seat,
                Admin: document.getElementById("hfAdmin").value,
            };
            $.ajax({
                type: "POST",
                url: "/BuyTicket.asmx/TS0003",
                data: JSON.stringify(e),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (e) {
                    if (null != e.d.Message) {
                        alert(e.d.Message)
                    }
                    else {
                        if (e.d.BankType == 2)
                            postRefId(e.d.Param)
                        else
                            window.location = e.d.Url
                                
                            }
                    $("#LoadingSave").hide()
                },
                failure: function (e) {
                    alert(e.d), $("#LoadingSave").hide()
                },
                error: function (e) {
                    alert(e.d), $("#LoadingSave").hide()
                }
            })
        } else {
            $("#LoadingSave").hide()
            alert("سبد خرید خالی است. لطفا صندلی را انتخاب کنید.");
        }
    else {
        $("#LoadingSave").hide()
        alert("پر کردن اطلاعات ستاره دار الزامی می باشد")
    }
});


