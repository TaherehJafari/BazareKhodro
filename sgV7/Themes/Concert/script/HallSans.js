var listDay = 0;
var HallSansDateList = new Array;
var HallSansDateSelect = new Array;
var HallSansDateSelectTemp = new Array;
var pStartDate = '';
var pCountSession = 0;
var HallReserveMethod = 0;
var InstallpaymentCount = 0;
var PeriodicList = 0;
var toggleWeek = 0;
var hSansId = 0;
var CountClick = 0;
var Finish = 0;
var Seat = new Array;
let data_array = [];
let Basket_array = [];
var Basket_array_date = new Array;
var Basket_array_dateend = new Array;
var BasketId = 0;
var IsSelectPeriodic = 0;
var ConfirmForm = 1;
var lstdate = new Array;

$(function () {


    var radios = $("[id*=rdPeymentType] input[type=radio]");

    radios.change(function () {


        if ($(this).val() == "1") {
            $("#divBank").show();
            if (document.getElementById("hfAdmin").value == 'True')
                $("#divDecscriptionforCreditpayment").show();
            else
            $("#divDecscriptionforCreditpayment").hide();
        }
        else if ($(this).val() == "2") {
            $("#divBank").hide();
            $("#divDecscriptionforCreditpayment").show();

        }
        else {
            $("#divBank").hide();
            if (document.getElementById("hfAdmin").value == 'True')
                $("#divDecscriptionforCreditpayment").show();
            else
                $("#divDecscriptionforCreditpayment").hide();
        }

    });
});

function isNumber(evt) {

    evt = (evt) ? evt : window.event;
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false;
    }
    return true;
}

function addComma(e) {
    for (var t = new RegExp("(-?[0-9]+)([0-9]{3})"); t.test(e);) e = e.replace(t, "$1,$2");
    return e
}

function postRefId(e) {
    var t = document.createElement("form");
    t.setAttribute("method", "POST"), t.setAttribute("action", "https://bpm.shaparak.ir/pgwchannel/startpay.mellat"), t.setAttribute("target", "_self");
    var a = document.createElement("input");
    a.setAttribute("name", "RefId"), a.setAttribute("value", e), t.appendChild(a), document.body.appendChild(t), t.submit(), document.body.removeChild(t)
}
function postTejId(e, url) {

    var t = document.createElement("form");
    t.setAttribute("method", "POST");
    t.setAttribute("action", url);
    //t.setAttribute("target", "_self");
    var token = document.createElement("input");
    token.setAttribute("name", "token");
    token.setAttribute("value", e.split(',')[0]);
    t.appendChild(token);

    var merchantId = document.createElement("input");
    merchantId.setAttribute("name", "merchantId");
    merchantId.setAttribute("value", e.split(',')[1]);
    t.appendChild(merchantId);

    var PaymentId = document.createElement("input");
    PaymentId.setAttribute("name", "PaymentId");
    PaymentId.setAttribute("value", e.split(',')[2]);
    t.appendChild(PaymentId);

    document.body.appendChild(t),
        t.submit(),
        document.body.removeChild(t)

}


function GetHallSansRecords(hid, s, fornewyear, othermonth) {
    
    othermonth = typeof othermonth !== 'undefined' ? othermonth : '';
    fornewyear = typeof fornewyear !== 'undefined' ? fornewyear : null;
   
    $("#LoadingSave").show();
    var i = {
        Id: hid,
        Step: s,
        Admin: document.getElementById("hfAdmin").value,
        ForNewYear: fornewyear,
        OtherMonth: othermonth
    };

    $.ajax({
        type: "POST",
        url: "/BuyTicketHall.asmx/TS00001",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            OnSuccessHall(data, s, fornewyear);
            $("#LoadingSave").hide()
        },
        failure: function (e) {
            alert(e.d), $("#LoadingSave").hide()
        },
        error: function (e) {
            alert(JSON.parse(e.responseText).Message), $("#LoadingSave").hide()
        }
    })

}
function OnSuccessHall(e, s, newyear) {

   
     listDay = e;
     var t = "";
    
     if (e.d["IsForUserGroup"] == true)
         $("#divShowAfterMonth").show();
    else
         $("#divShowAfterMonth").hide();
       

     if (document.getElementById('lblMinsession') !== null)
         document.getElementById('lblMinsession').innerHTML = e.d.MinSession;
     if (document.getElementById('lblMaxSession') !== null)
        document.getElementById('lblMaxSession').innerHTML = e.d.MaxSession;
    document.getElementById('lblSansTime').innerHTML = e.d.Time + " دقیقه ";
    document.getElementById('lblPrice').innerHTML = addComma(e.d.Price.toString()) + " " + e.d.PriceType;
    if (newyear!==null)
        document.getElementById('lblManager').innerHTML = e.d.ManagerName;
    if (e.d["ShowDateInfo"] == null) {
        $("#divShowAfterWeek").hide();
        $("#divHelper").hide();
        $("#divEmpty").show();
        $("#divshowChair").empty();
        
        $("#divEmpty").append("<p>سانس فعالی برای نمایش وجود ندارد.</p>")
    }
    else {
        $("#divEmpty").hide();
      
        if (e.d["HasPeriodicReserve"])//رزرو دوره ای
        {
            $("#divMainPeriodic").show();
            $("#divperiodic").css("display", "block");
            var list1 = document.getElementById('drpPriodicSession');
            
            //if (list1.length == 0) {
                list1.innerHTML = '';
                var c = e.d["PeriodicMethod"].length;
                for (i = 0; i < e.d["PeriodicMethod"].length; i++) {

                    list1.options[i] = new Option(e.d["PeriodicMethod"][i].Caption, e.d["PeriodicMethod"][i].DateExpirePeriodic + "~" + e.d["PeriodicMethod"][i].Id);

                }
            //}


        }
        else
            $("#divperiodic").css("display", "none");

        $("#dateinfoSpan").html(e.d["DateInfo"]);
        $("#divshowChair").empty()
        t = (t = "<div ><div class='table-responsive'><table id='SansTime' class='table table-bordered table-sport'><thead><tr><th></th>")
        var st = srvTime();
       
        if (newyear !== null && newyear !== 0)
        st = new Date(e.d.StartDate);
        
        var today = new Date(st);
       
        for (j = 0; j < 7; j++)//ساخت هدر جدول
        {

            var tomorrow = new Date(st);
          
            if (s == 0)
                tomorrow.setDate(today.getDate() + j);
            else
                tomorrow.setDate(today.getDate() + s + j);
            var persianDate = ToShamsi(null, tomorrow);
            t = t + '<th>' + persianDate + '</th>';
        }
        t = t + '</tr></thead><tbody></tbody>'

        for (var a = 0; a < e.d["ShowDateInfo"].length; a++)//لیست سانس ها
        {

            if (e.d["ShowDateInfo"][a].Discount.toString() !== "0" && e.d["ShowDateInfo"][a].DiscountLevel.toString() !== "1")
                t = t + "<tr><th style='direction: ltr;text-align: right;' scope='row'><span id=spnDiscountSans  style='Color:white;direction:rtl;float:left;padding: 2px;background-color:red;border-radius: 15px;font-size: 11px;'>" + "تخفیف " + e.d["ShowDateInfo"][a].Discount.toString() + "%" + "</span>" + "  " + (e.d["ShowDateInfo"][a].Caption.length > 0 ? "(" + e.d["ShowDateInfo"][a].Caption + ")" : "") + e.d["ShowDateInfo"][a].Name + "</th>"
            else
                t = t + "<tr><th style='direction: ltr;text-align: right;' scope='row'>" + "  " + (e.d["ShowDateInfo"][a].Caption.length > 0 ? "(" + e.d["ShowDateInfo"][a].Caption + ")" : "") + e.d["ShowDateInfo"][a].Name + "</th>"


            for (var i = 0; i < e.d["ShowDateInfo"][a].HallSansDate.length; i++) {


                //  alert(e.d["ShowDateInfo"][a].HallsansId + "    Discount " + e.d["ShowDateInfo"][a].Discount + "      DiscountLevel  " + e.d["ShowDateInfo"][a].DiscountLevel + "      DayId " +  e.d["ShowDateInfo"][a].HallSansDate[i].DayId)
                if (e.d["ShowDateInfo"][a].HallSansDate[i].Discount !== 0)

                    Boolean(e.d["ShowDateInfo"][a].HallSansDate[i].IsActive) ?
                        t = t + "<td  class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "'"
                        + " onclick='GetHallSansInfo(this, " + e.d["HallSportId"] + "," + e.d["ShowDateInfo"][a].HallsansId + "," + e.d["ShowDateInfo"][a].HallSansDate[i].Discount + "," + e.d["ShowDateInfo"][a].HallSansDate[i].DiscountLevel + "," + e.d["ShowDateInfo"][a].HallSansDate[i].HallSansDateId + "," + e.d["ShowDateInfo"][a].HallSansDate[i].DayId
                        + "," + e.d["HasSessionReserve"] + "," + e.d["HasPeriodicReserve"] + "," + e.d["HallRangeReserve"]
                        + ",\" " + e.d["ShowDateInfo"][a].Name
                        + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].ShamsiDate + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].Price + "\" )' data-toggle='modal' > " + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</td > "
                        : t = t + " <td class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "' > <div>" + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</div></td> "

                else
                    Boolean(e.d["ShowDateInfo"][a].HallSansDate[i].IsActive) ?
                        t = t + "<td  class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "'"
                        + " onclick='GetHallSansInfo(this, " + e.d["HallSportId"] + "," + e.d["ShowDateInfo"][a].HallsansId + "," + e.d["ShowDateInfo"][a].Discount + "," + e.d["ShowDateInfo"][a].DiscountLevel + "," + e.d["ShowDateInfo"][a].HallSansDate[i].HallSansDateId + "," + e.d["ShowDateInfo"][a].HallSansDate[i].DayId
                        + "," + e.d["HasSessionReserve"] + "," + e.d["HasPeriodicReserve"] + "," + e.d["HallRangeReserve"]
                        + ",\" " + e.d["ShowDateInfo"][a].Name
                        + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].ShamsiDate + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].Price + "\" )' data-toggle='modal' > " + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</td > "
                        : t = t + " <td class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "' > <div>" + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</div></td> "


            }


            t = t + '</tr>'


        }
        $("#divshowChair").append(t),
            t = t + '</table></div></div>'

    }
}


function handleClick(myRadio) {

    $('#btnApply').prop('disabled', false);
    if (myRadio.value == 'Manysession') {
        if (IsSelectPeriodic == 0)
            $("#divInstallPayment").hide();
        else
            $("#divInstallPayment").show();

        $("#drpSession").prop('selectedIndex', 0);
        $("#drpPriodicSession").prop('selectedIndex', 0);
        var countSesstion = $('#drpSession').find('option:selected').text();
        var sdate = $("#StartDateManysession").text();

        //alert($('input[name=HallSansPrice]').val() + '  ' + $('input[name=HallSansPriceSession]').val())

        var hallsansId = $('input[name=HallSansId]').val();
        var numb = countSesstion.match(/\d/g);
        numb = numb.join("");
        var NumPrice = $('input[name=HallSansPriceSession]').val().match(/\d/g);
        NumPrice = NumPrice.join("");
        var discountType = document.getElementById("hfDiscountType").value;
        var Sitediscount = document.getElementById("hfSiteDiscount").value;

        if (discountType.length > 0) {
            if (discountType == "1")//اعمال تخفیف روی سالن و بازه زمانی
            {

                // $("#DiscountPriceSpan").html($('input[name=HallSansPrice]').val());
                var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '    ' + addComma(PriceWithdiscount.toString()));
                $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * numb).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * numb).toString()).toString()));
            }
            else if (discountType == "2")//تخفیف روی سانس
            {
                // var DiscountSansId = document.getElementById("hfDiscountHallSans").value;
                // if (DiscountSansId == hallsansId) {

                var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '    ' + addComma(PriceWithdiscount.toString()));
                $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * numb).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * numb).toString()).toString()));

                // }
                //  else {

                //    $("#PriceSpan").html(addComma(NumPrice.toString()));
                //    $("#TotalPriceSpan").html(addComma(((NumPrice * numb).toString()).toString()));
                //    $("#EndTotalPriceSpan").html(addComma(((NumPrice * numb).toString()).toString()));
                //}
            }
            else if (discountType == "3")//تخفیف روی روز خاصی از سانس
            {
                //var DiscountSansId = document.getElementById("hfDiscountHallSans").value;
                //var DiscountDayId = document.getElementById("hfDiscountDay").value;
                //if ((DiscountSansId == $('input[name="HallSansId"]').val()) && (DiscountDayId == $('input[name="HallSansDay"]').val())) {

                var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '    ' + addComma(PriceWithdiscount.toString()));
                $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * numb).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * numb).toString()).toString()));
                //}
                //else {

                //    $("#PriceSpan").html(addComma(NumPrice.toString()));
                //    $("#TotalPriceSpan").html(addComma(((NumPrice * numb).toString()).toString()));
                //    $("#EndTotalPriceSpan").html(addComma(((NumPrice * numb).toString()).toString()));
                //}
            }


        }
        else {

            $("#PriceSpan").html(addComma(NumPrice.toString()));
            $("#TotalPriceSpan").html(addComma(((NumPrice * numb).toString()).toString()));
            $("#EndTotalPriceSpan").html(addComma(((NumPrice * numb).toString()).toString()));
        }
        $("#spnCountSession").html(numb.toString());
        $("#EndDateRangeSession").val('');
        $("#DivDays").find("input:checked").each(function (iii, ob) {
            $(ob).prop('checked', false);
        });
        $("#EndDateManysession").html(sdate);

        $("#divRangeSession").hide();
        $("#divMainPeriodic").hide();
        $("#divBasketByPeriodic").hide();
        $("#divBasketByRange").hide();
        $("#divBasketBySession").show();
        HallSansDateList = new Array;
        $('#divRangbasket').html("<table class='grid table table- bordered' id='Rangbasket' style='background: #f7f7f7;'> \
            <tbody> \
            <tr class='gridHeader'> \
                <td style='text-align:center' >ساعت سانس</td> \
                <td style='text-align:center'>تاریخ سانس</td> \
                <td style='text-align:center'>قیمت سانس</td> \
            </tr> \
             </tbody> \
             </table>");
    }
    if (myRadio.value == 'Rangesession') {

        $("#divInstallPayment").hide();
        $("#drpSession").prop('selectedIndex', 0);
        $("#EndDateManysession").html($("#StartDateManysession").text());
        $("#drpPriodicSession").prop('selectedIndex', 0);
        $("#divRangeSession").show();
        $("#divBasketBySession").hide();
        $("#divBasketByRange").show();
        $("#divMainPeriodic").hide();
        $("#divBasketByPeriodic").hide();
        $("#divRangbasket").show();
        $("#DivDays").find("input:checked").each(function (iii, ob) {
            $(ob).prop('checked', false);
        });
        $('#divRangbasket').html("<table class='grid table table- bordered' id='Rangbasket' style='background: #f7f7f7;margin-bottom: 0px;'> \
            <tbody> \
            <tr class='gridHeader'> \
                <td style='text-align:center' >ساعت سانس</td> \
                <td style='text-align:center'>تاریخ سانس</td> \
                <td style='text-align:center'>قیمت سانس</td> \
            </tr> \
             </tbody> \
             </table>");
        $("#EndDateRangeSession").val('');

        $("#divMainPeriodic").hide();
        HallSansDateList = new Array;


    }
    if (myRadio.value == 'Periodic') {
        IsSelectPeriodic = 1;
        $("#divInstallPayment").show();
        $("#divMainPeriodic").show();
        $("#divBasketByPeriodic").show();
        $("#divRangeSession").hide();
        $("#divBasketByRange").hide();
        $("#divBasketBySession").hide();
        $("#drpSession").prop('selectedIndex', 0);
        $("#EndDatePeriodic").html($('#drpPriodicSession').find('option:selected').val().split('~')[0]);
        $("#EndDateManysession").html($("#StartDateManysession").text());
        //HallSansDateSelect = new Array();
        //HallSansDateSelect = HallSansDateSelectTemp;
         pStartDate = '';
        pCountSession = 0;
        HallSansDateList = new Array;

    }


}
function drpPriodicSessionChange(drp) {


    $('#SubmitBasket').prop('disabled', true);
    var IdSelect = $(drp).find('option:selected').val().split('~')[1];


    $("#EndDatePeriodic").html($(drp).find('option:selected').val().split('~')[0]);
    $('#divPeriodic').html("");
    $('#divPeriodic').append("<table class='grid table table-bordered' id='basketPeriodic' style='background: #f7f7f7;margin-bottom:0'><tbody><tr class='gridHeader'><td style='text-align:center;width: 31%;'> سانس</td><td style='text-align:center;'>عنوان دوره</td><td style='text-align:center'>تعداد روز فعال</td> <td style='text-align:center'>قیمت کل </td> </tr>  ");


    var input = { StartDate: $("#StartDatePeriodic").html(), Id: IdSelect, HallId: $("#hfHallId").val(), HallSansId: $('input[name="HallSansId"]').val() };
    var PriceType = document.getElementById("HfPriceType").value;

    $.ajax({
        dataType: "json",
        type: "POST",
        url: "/BuyTicketHall.asmx/TS00004",
        data: JSON.stringify(input),
        contentType: "application/json; charset=utf-8",

        success: function (response) {
            pStartDate = '';
            pCountSession = 0;
            HallSansDateSelect = new Array();
            HallSansDateSelect = response.d.HallSansDateList;
            if (response.d.DateList != null && response.d.DateList.length > 0) {
                var lst = response.d.DateList.split(',');
                while (lstdate.length > 0) {
                    lstdate.pop();
                }
                for (var i = 0; i < lst.length; i++) {
                    if (lst[i].length > 0)
                        lstdate.push($('input[name="HallSansId"]').val() + "_" + lst[i]);
                }
            }




            var a = "<td class='gridRow' style='Direction:ltr;text-align: center;' >" + $('input[name="HallSansName"]').val() + "</td><td class='gridRow' style='text-align: center;' >" + $(drp).find('option:selected').text() + "</td><td class='gridRow' style='text-align: center;' >" + response.d.Count + "</td><td class='gridRow' style='text-align: center;' >" + response.d.Price + "</td>";
            $("#basketPeriodic > tbody").find("tr:last").after("<tr id=RowpBasket>" + a + "</tr>")
            $("#basketPeriodic > tbody").find("tr:last").after("<tr><td></td><td></td><td class='gridRow' id='ptotalPrice' style= 'text-align: center; ' ></td> <td id='ptotalPriceCaption' style='text-align: center;color: red;' ></td></tr></tbody></table>");
            $("#ptotalPrice").html("مبلغ کل(" + PriceType + ")");
            $("#ptotalPriceCaption").html(response.d.Price);

            $('input[name="CountSesstionPeriodic"]').val(response.d.Count);
            $('input[name="HallSansPrice"]').val(response.d.Price);
            if (response.d.Price.length > 0)
                $('#SubmitBasket').prop('disabled', false);

        },
        error: function (err) {
            alert('دوباره تلاش کنید' + err)

            return;
        }
    });


}
function drpSessionChange(drp) {

    var countSesstion = $(drp).find('option:selected').text();
    var StartDate = $("#StartDateManysession").text();
    var numSession = countSesstion.match(/\d/g);
    numSession = numSession.join("");
    var NumPrice = $('input[name=HallSansPriceSession]').val().match(/\d/g);
    NumPrice = NumPrice.join("");
    var hallSansId = $('input[name="HallSansId"]').val();

    $('#SubmitBasket').prop('disabled', true);
    var info = { CountSesstion: countSesstion, EndDate: StartDate, HallSansId: hallSansId };
    $.ajax({
        dataType: "json",
        type: "POST",
        url: "/WebService/WebService.asmx/GetEndSansReserve",
        data: JSON.stringify(info),
        contentType: "application/json; charset=utf-8",

        success: function (response) {

            if (response.d.length > 0 && response.d.split('~')[0].length > 0) {
                $("#EndDateManysession").html(response.d.split('~')[0]);
                $("#spnCountSession").html(numSession);

                if (response.d.split('~')[1] != null) {
                    var lst = response.d.split('~')[1].split(',');
                    while (lstdate.length > 0) {
                        lstdate.pop();
                    }
                    for (var i = 0; i < lst.length; i++) {
                        if (lst[i].length > 0)
                            lstdate.push(hallSansId + "_" + lst[i]);
                    }
                }

                var Sitediscount = document.getElementById("hfSiteDiscount").value;
                var discountType = document.getElementById("hfDiscountType").value;
               
                
                if (discountType > 0) {

                    if (discountType == "1")//اعمال تخفیف روی سالن و بازه زمانی
                    {

                        var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                        $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '    ' + addComma(PriceWithdiscount.toString()));
                        $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));
                        $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));



                    }
                    else if (discountType == "2")//تخفیف روی سانس
                    {


                        var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                        $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '    ' + addComma(PriceWithdiscount.toString()));
                        $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));
                        $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));


                    }
                    else if (discountType == "3")//تخفیف روی روز خاصی از سانس
                    {
                        
                        var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                        
                        //$("#PriceSpan").html(addComma(PriceWithdiscount.toString()));
                        $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '    ' + addComma(PriceWithdiscount.toString()));
                        $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));
                        $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));

                    }
                    else if (discountType == "4")//تخفیف روی روز تاریخ خاص
                    {


                        var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                        $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '    ' + addComma(PriceWithdiscount.toString()));
                        $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));
                        $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * numSession).toString()).toString()));

                    }




                }
                else {


                    $("#PriceSpan").html(addComma(NumPrice.toString()));
                    $("#TotalPriceSpan").html(addComma(((NumPrice * numSession).toString()).toString()));
                    $("#EndTotalPriceSpan").html(addComma(((NumPrice * numSession).toString()).toString()));
                }
                $("#spnCountSession").html(numSession.toString());

                ConfirmForm = 1;
                $('#SubmitBasket').prop('disabled', false);
            }
            else {
                alert("به تعداد جلسات انتخابی شما ،جلسه فعال وجود ندارد");
                ConfirmForm = 0;
                return;
            }
        },
        error: function (err) {
            alert('دوباره تلاش کنید .' + err)

            return;
        }
    });

}

$(document).ready(function () {

    //var today = new Date();

    //var endday = new Date();
    //endday.setDate(today.getDate() + 7);
    //var specific_date = new Date('2023-03-20');
    //if (endday.getTime() > specific_date.getTime() && today.getTime() < specific_date.getTime()) {
    //    $("#divShowAfterWeek").hide();
    //}
    toggleWeek = parseInt(document.getElementById("hfCountOfWeek").value);//تعداد هفته 
    //alert(toggleWeek);
    if (toggleWeek === 1)
        $("#divShowAfterWeek").hide();
    var lis = document.querySelectorAll('#basket li');
    for (var i = 0; li = lis[i]; i++) {
        li.parentNode.removeChild(li);
    }
    $('.floattotalPrice').html('');
    $('.basketCountItem').html('');

    if (document.getElementById("hfHallType").value == '4')
        document.getElementById('spanDecscriptionforCreditpayment').innerHTML = 'لطفا دلیل خرید اعتباری و یا اطلاعات مربوط به جلسه کنسل شده را در کادر زیر وارد کنید';
    else
        document.getElementById('spanDecscriptionforCreditpayment').innerHTML = 'توضیحات';


    //toggleWeek = (parseInt(document.getElementById("hfCountOfWeek").value));
    $("#divDecscriptionforCreditpayment").hide();
    if (document.getElementById("hfAdmin").value == 'True')
        $("#divDecscriptionforCreditpayment").show();
    else
        $("#divDecscriptionforCreditpayment").hide();


    kamaDatepicker('EndDateRangeSession', {
        nextButtonIcon: "../Themes/Public/img/timeir_next.png"
        , previousButtonIcon: "../Themes/Public/img/timeir_prev.png"
        , forceFarsiDigits: true
        , markToday: true
        , markHolidays: true
        , highlightSelectedDay: true
        , sync: true
        , pastYearsCount: 0
        , futureYearsCount: 8
        , swapNextPrev: true
    });
    kamaDatepicker('txtStartDate', {
        nextButtonIcon: "../Themes/Public/img/timeir_next.png"
        , previousButtonIcon: "../Themes/Public/img/timeir_prev.png"
        , forceFarsiDigits: true
        , markToday: true
        , markHolidays: true
        , highlightSelectedDay: true
        , sync: true
        , pastYearsCount: 0
        , futureYearsCount: 8
        , swapNextPrev: true
    });
  
    $("[id*=rdSelectYear] input").on("click", function () {

        var selectedValue = $(this).val();
        var selectedText = $(this).next().html();
        
        if ($(this).val() == "0") {
            $('#divAfterWeek').show();
            $('#txtStartDate').val('');
            $('#divShowCalender').hide();
            $('#divShowAfterWeek').hide();
            $("#chSelectMonth").prop("checked", false);
            GetHallSansRecords($("#hfHallId").val(), 0);
        }
        else {
           
            
            $('#divAfterWeek').show();
            $('#divShowAfterWeek').show();
            GetHallSansRecords($("#hfHallId").val(), 0, true);
        }
    });

});



function GetHallSansInfo(tdObj, HallSportId, HallSansId, Discount, DiscountLevel, HallSansDateId, DayId, HasSessionReserve, HasPeriodicReserve, HasRangeReserve, SansName, StartDate, Price) {

    /// alert(HallSportId + ' ' + HallSansId + '  Discount' + Discount + '  DiscountLevel' + DiscountLevel + ' ' + HallSansDateId + '  DayId' + DayId + ' ' + HasSessionReserve + ' ' + HasPeriodicReserve + ' ' + HasRangeReserve + ' ' + SansName + ' ' + StartDate + ' ' + Price)

   
    hSansId = HallSansId;

    
    $('input[name="HallSansId"]').val(HallSansId);
    $('input[name="HallSansPriceSession"]').val(Price);
    $('input[name="HallSansPrice"]').val(Price);
    $('input[name="HallSansPriceRange"]').val(Price);
    $('input[name="HallSansName"]').val(SansName);
    $('input[name="HallSportId"]').val(HallSportId);
    $('input[name="HallSansDay"]').val(DayId);
    $('input[name="HallSansDate"]').val(StartDate);
    $('input[name="HallSansDateId"]').val(HallSansDateId);

 

    $("#ModalTitle").html("رزرو آنلاین  " + document.getElementById("hfHallName").value);
    $("#SansTimeSpan").html(SansName);
    var PriceType = document.getElementById("HfPriceType").value;
    $("#PriceType").html(PriceType);
    document.getElementById("hfSiteDiscount").value = Discount;
    document.getElementById("hfDiscountType").value = DiscountLevel;



    if ((($("#hfUserId").val().length == 0) || ($("#hfUserId").val().split('~')[1] == undefined)) || ($("#hfHasInstallmentPayment").val()) == "False" || HasSessionReserve || HasRangeReserve)
        $("#divInstallPayment").hide();
    else
        $("#divInstallPayment").show();





    $("#spnCountSession").html(document.getElementById("hfMinSession").value);
    if (HasSessionReserve)//رزرو جلسه ای

    {

        $("#divMainPeriodic").hide();
        $("#divBasketByPeriodic").hide();
        $("#divRangeSession").hide();
        $("#divBasketByRange").hide();
        $('#divRangbasket').html("");
        $("#DivDays").find("input:checked").each(function (iii, ob) {
            $(ob).prop('checked', false);
        });
        $("#divSession").show();
        $("#divBasketBySession").show();
        $("#StartDateManysession").html(StartDate);
        $("#divBasketBySession").css("display", "block");

        var MinSession = document.getElementById("hfMinSession").value
        var MaxSession = document.getElementById("hfMaxSession").value
        var NumPrice = Price.match(/\d/g);
        NumPrice = NumPrice.join("");
        var Sitediscount = Discount;
        var discountType = DiscountLevel;


        if (discountType > 0) {
            if (discountType == "1")//اعمال تخفیف روی سالن و بازه زمانی
            {



                var PriceWithdiscount = 0;
                PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '  ' + addComma(PriceWithdiscount.toString()));
                $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));

            }
            else if (discountType == "2")//تخفیف روی سانس
            {

                var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '  ' + addComma(PriceWithdiscount.toString()));
                $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));

            }
            else if (discountType == "3")//تخفیف روی روز خاصی از سانس
            {


                var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '  ' + addComma(PriceWithdiscount.toString()));
                $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));

            }
            else if (discountType == "4")//تخفیف روی روز تاریخ خاص
            {


                var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '  ' + addComma(PriceWithdiscount.toString()));
                $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));

            }
        }
        else {

            $("#PriceSpan").html(addComma(NumPrice.toString()));
            $("#TotalPriceSpan").html(addComma(((NumPrice * MinSession).toString()).toString()));
            $("#EndTotalPriceSpan").html(addComma(((NumPrice * MinSession).toString()).toString()));
        }


        var list1 = document.getElementById('drpSession');

        for (i = MinSession, j = 0; i <= MaxSession; i++ , j++)
            list1.options[j] = new Option(parseInt(MinSession) + j + " جلسه ", MinSession);


        var input = { SansDate: StartDate, minSession: MinSession };

        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/GetDate",
            data: JSON.stringify(input),
            contentType: "application/json; charset=utf-8",

            success: function (response) {


                if (response.d) {

                    $("#EndDateManysession").html(response.d.split('~')[0]);
                }
            },
            error: function (err) {
                alert('دوباره تلاش کنید')

                return;
            }
        });
        var $radios = $('input:radio[name=Session]');
        $radios.filter('[value=Manysession]').prop('checked', true);

        HallSansDateSelect = new Array();
        HallSansDateSelect.push(HallSansDateId);

    }
    else {
        $("#divSession").hide();
        $("#divBasketBySession").hide();


    }
    if (HasRangeReserve) {

        $("#divRange").show();
        $("#StartDateRangesession").html(StartDate);
        if ((!HasSessionReserve) && (!HasPeriodicReserve) && (HasRangeReserve)) {
            var $radios = $('input:radio[name=Session]');
            $radios.filter('[value=Rangesession]').prop('checked', true);
        }

    }
    else {
        $("#divRange").hide();
        $("#divBasketByRange").hide();

    }
    if (HasPeriodicReserve)//رزرو دوره ای
    {
        var IdSelect = $('#drpPriodicSession').find('option:selected').val().split('~')[1]
        $("#StartDatePeriodic").html(StartDate);
        $("#EndDatePeriodic").html($('#drpPriodicSession').find('option:selected').val().split('~')[0]);
        $('#divPeriodic').html("");
        $('#divPeriodic').append("<table class='grid table table-bordered' id='basketPeriodic' style='background: #f7f7f7;margin-bottom:0'><tbody><tr class='gridHeader'><td style='text-align:center;width: 31%;'> سانس</td><td style='text-align:center;'>عنوان دوره</td><td style='text-align:center'>تعداد روز فعال</td> <td style='text-align:center'>قیمت </td> </tr>  ");


        var input = { StartDate: $("#StartDatePeriodic").html(), Id: IdSelect, HallId: $("#hfHallId").val(), HallSansId: HallSansId };
        $("#LoadingSave").show();
        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/BuyTicketHall.asmx/TS00004",
            data: JSON.stringify(input),
            contentType: "application/json; charset=utf-8",

            success: function (response) {

               // HallSansDateSelectTemp = new Array();
                //HallSansDateSelectTemp = response.d.HallSansDateList;
                HallSansDateSelect = new Array();
                HallSansDateSelect = response.d.HallSansDateList;;
                if (response.d.DateList != null && response.d.DateList.length > 0) {
                    var lst = response.d.DateList.split(',');
                    while (lstdate.length > 0) {
                        lstdate.pop();
                    }
                    for (var i = 0; i < lst.length; i++) {
                        if (lst[i].length > 0)
                            lstdate.push(HallSansId + "_" + lst[i]);
                    }
                }



                var PriceType = document.getElementById("HfPriceType").value;
                var a = "<td class='gridRow' style='Direction:ltr;text-align: center;' >" + SansName + "</td><td class='gridRow' style='text-align: center;' >" + $('#drpPriodicSession').find('option:selected').text() + "</td><td class='gridRow' style='text-align: center;' >" + response.d.Count + "</td><td class='gridRow' style='text-align: center;' >" + response.d.Price + "</td>";
                $("#basketPeriodic > tbody").find("tr:last").after("<tr id=RowpBasket>" + a + "</tr>")
                $("#basketPeriodic > tbody").find("tr:last").after("<tr><td></td><td></td><td class='gridRow' id='ptotalPrice' style= 'text-align: center; ' ></td> <td id='ptotalPriceCaption' style='text-align: center;color: red;' ></td></tr></tbody></table>");
                $("#ptotalPrice").html("مبلغ کل(" + PriceType + ")");
                $("#ptotalPriceCaption").html(response.d.Price);

                $('input[name="HallSansPrice"]').val(response.d.Price);
                

                $('input[name="CountSesstionPeriodic"]').val(response.d.Count);
                $("#LoadingSave").hide();

            },
            error: function (err) {
                alert('دوباره تلاش کنید' + err)
                $("#LoadingSave").hide();
                return;
            }
        });





        if ((!HasSessionReserve) && (HasPeriodicReserve)) {

            var $radios = $('input:radio[name=Session]');
            $radios.filter('[value=Periodic]').prop('checked', true);
            $("#drpPriodicSession").prop('selectedIndex', 0);
            $("#EndDatePeriodic").html($('#drpPriodicSession').find('option:selected').val().split('~')[0]);
            $("#divMainPeriodic").show();
            $("#divBasketByPeriodic").show();
            $("#divRangeSession").hide();
            $("#divBasketByRange").hide();
            $("#DivDays").find("input:checked").each(function (iii, ob) {
                $(ob).prop('checked', false);
            });
            $('#divRangbasket').html("<table class='grid table table- bordered' id='Rangbasket' style='background: #f7f7f7;margin-bottom: 0px;margin-bottom: 0px;'> \
            <tbody> \
            <tr class='gridHeader'> \
                <td style='text-align:center' >ساعت سانس</td> \
                <td style='text-align:center'>تاریخ سانس</td> \
                <td style='text-align:center'>قیمت سانس</td> \
            </tr> \
             </tbody> \
             </table>");
        }
    }
    if (HasRangeReserve) {
        if ((!HasSessionReserve) && (!HasPeriodicReserve)) {
            $("#divRangeSession").show();
            $("#divBasketByRange").show();
            $("#EndDateRangeSession").val('');
            $("#DivDays").find("input:checked").each(function (iii, ob) {
                $(ob).prop('checked', false);
            });
            $('#divRangbasket').html("<table class='grid table table- bordered' id='Rangbasket' style='background: #f7f7f7;'> \
            <tbody> \
            <tr class='gridHeader'> \
                <td style='text-align:center' >ساعت سانس</td> \
                <td style='text-align:center'>تاریخ سانس</td> \
                <td style='text-align:center'>قیمت سانس</td> \
            </tr> \
             </tbody> \
             </table>");

        }

    }

    LoadInfoForLoginUser();

    $('#myModal').modal("show");

}

$(document).delegate("#BtnSubmit", "click", function () {

   // alert($("#txtCaptcha").val());
    var CheckInfoISNULL = 0;
    var InstallmentPaymentPrice = 0;
    var cbx = $("#ChInstallPayment");
    var InstallPaymentIndfo = "<root>";

    if (cbx != undefined && cbx.is(":checked"))
        for (var i = 0; i < InstallpaymentCount; i++) {

            if ($("#txtcheckNumber" + i.toString()).val() == ""  || $("#txtcheckPrice" + i.toString()).val() == "" || $("#txtcheckBank" + i.toString()).val() == "")
                CheckInfoISNULL = 1

            if (parseFloat($("#txtcheckPrice" + i.toString()).val().replace(",", "")) > 0)
                InstallPaymentIndfo += "<Item>" + "<checkNumber>" + $("#txtcheckNumber" + i.toString()).val() + "</checkNumber><CheckDate></CheckDate><checkPrice>" + $("#txtcheckPrice" + i.toString()).val().replace(",", "") + "</checkPrice><checkBank>" + $("#txtcheckBank" + i.toString()).val() + "</checkBank></Item>";
          

            if (parseFloat($("#txtcheckPrice" + i.toString()).val().replace(/,/g, "")) > 0)
                InstallmentPaymentPrice += parseFloat($("#txtcheckPrice" + i.toString()).val().replace(/,/g, ""));
        }
    InstallPaymentIndfo += "</root>";
   

    if (cbx != undefined && cbx.is(":checked") && (parseFloat(InstallmentPaymentPrice) != parseFloat(document.getElementById("hfInstallpaymentValue").value.replace(/,/g, "")))) {
        alert("مبلغ وارد شده برای چک ها ، با مبلغ مشخص شده برای پرداخت اقساط تطابق ندارد.");
        return;
    }

    var radios = document.getElementsByName('PrintType');
    // var selected = 3;// حالتی که نیاز به لاگین کاربر برای خرید بلیت نیست ولی کاربر لاگین است

    var selected = 1; //کاربر فقط برای خودش خرید میکند ومانند رزرو بلیت کنسرت اجازه رزروبرای شخص دیگری را ندارد
    if (document.getElementById("hfAdmin").value == 'True')
        selected = 3;
    //if ($('input[type=radio][name=rbSelectUserForBuy]').length > 0 && $('input[type=radio][name=rbSelectUserForBuy]:checked').val() != undefined)
    //   selected = $('input[type=radio][name=rbSelectUserForBuy]:checked').val();


    var printTypeWay = 0;

    if (radios != undefined && radios.length != 0) {

        for (var i = 0, length = radios.length; i < length; i++) {
            if (radios[i].checked) {
                // do whatever you want with the checked radio
                printTypeWay = radios[i].value


                // only one radio can be logically checked, don't check the rest
                break;
            }
        }
    }

    if ("" != $("#txtName").val() && "" != $("#txtLastName").val() && "" != $("#TxtMobile").val() && ("" != $("#txtDesCreditpayment").val() || (document.getElementById("hfAdmin").value == 'False'))
        //&& "" != $("#txtCaptcha").val()    "" != $("#txtNationalCode").val() &&
    ) {
        //if (vmsNationalCode($("#txtNationalCode").val()) == false) {
        //    alert("کد ملی وارد شده صحیح نمی باشد.");
        //    return;
        //}                                                      

        if (CheckInfoISNULL == 1 && (cbx.is(":checked") && (parseFloat(InstallmentPaymentPrice) != parseFloat(document.getElementById("hfInstallpaymentValue").value.replace(/,/g, ""))))) {
            alert("کاربر گرامی ،اطلاعات مورد نیاز برای پراخت اقساط را به طور کامل وارد کنید . ");
            return;


        }
        var ReserveMethod = document.querySelector('input[name="Session"]:checked').value;
        var SDate = "";
        var SelectMethd = 0;
        var IdPeriodicSelect = 0;

        if (ReserveMethod == 'Manysession') {
            SelectMethd = 63
            SDate = $("#StartDateManysession").text()
        }
        else if (ReserveMethod == 'Periodic') {
            SelectMethd = 64
            SDate = $("#StartDatePeriodic").text()
            IdPeriodicSelect = $('#drpPriodicSession').find('option:selected').val().split('~')[1];
        }
        else {
            SDate = $("#StartDateRangesession").text()
            SelectMethd = 65
        }

        var countSesstion = $('#drpSession').find('option:selected').text();
        var numcountSesstion = "0";
        if (countSesstion.length > 0) {
            var numcountSesstion = countSesstion.match(/\d/g);
            numcountSesstion = numcountSesstion.join("");
        }
        var InstallpaymentValue = document.getElementById("hfInstallpaymentValue").value;
        if (InstallpaymentValue.toString() !== 0)
            InstallpaymentValue = InstallpaymentValue.replace(",", "")
       
      
        var info = {
            BasketItem: Basket_array,
            Name: $("#txtName").val(),
            LastName: $("#txtLastName").val(),
            Mobile: $("#TxtMobile").val(),
            NationalCode: '', //$("#txtNationalCode").val()
            Email: $("#txtEmail").val(),
            BuyStatusForMe: selected,
            PaymentType: $("#rdPeymentType input:checked").val() == undefined ? null : $("#rdPeymentType input:checked").val(),
            Captcha: $("#txtCaptcha").val(),
            PaymentId: $("#rdPayment input:checked").val() == undefined ? null : $("#rdPayment input:checked").val(),
            PrintType: printTypeWay,
            Admin: document.getElementById("hfAdmin").value,
            DiscountCode: $("#txtDiscount").val() == undefined ? null : $("#txtDiscount").val(),
            InstallPaymentInfo: InstallPaymentIndfo,
            CreditPaymentDescription: $("#txtDesCreditpayment").val(),
            InstallPaymentInfoRowCompelete: (parseFloat(InstallmentPaymentPrice) == parseFloat(InstallpaymentValue )) ? true : false
        };
        $("#LoadingSave").show();
        $.ajax({
            type: "POST",
            url: "/BuyTicketHall.asmx/TS00002",
            data: JSON.stringify(info),//postData, //JSON.stringify(data_array),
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
                        if (e.d.BankType == 3)
                            postTejId(e.d.Param, e.d.Url)
                        else
                            window.location = e.d.Url

                }
                $("#LoadingSave").hide()
            },
            failure: function (e) {
                alert(e.d)
                , $("#LoadingSave").hide()
            },
            error: function (e) {
                alert(e.d)
                , $("#LoadingSave").hide()
            }
        });

    }
    else {
        $("#LoadingSave").hide()
        alert("پر کردن اطلاعات ستاره دار الزامی می باشد")
    }

});

function vmsNationalCode(input) {
    if (!/^\d{10}$/.test(input)
        || input == '0000000000'
        || input == '1111111111'
        || input == '2222222222'
        || input == '3333333333'
        || input == '4444444444'
        || input == '5555555555'
        || input == '6666666666'
        || input == '7777777777'
        || input == '8888888888'
        || input == '9999999999')
        return false;
    var check = parseInt(input[9]);
    var sum = 0;
    var i;
    for (i = 0; i < 9; ++i) {
        sum += parseInt(input[i]) * (10 - i);
    }
    sum %= 11;
    return (sum < 2 && check == sum) || (sum >= 2 && check + sum == 11);
}

$(document).delegate("#btnCancel", "click", function () {

    var radios = $('input:radio[Value=Manysession]');
    $(radios).prop('checked', true);
    $("#EndDateRangeSession").val('');
    $("#DivDays").find("input:checked").each(function (iii, ob) {
        $(ob).prop('checked', false);
    });
    $('#btnApply').prop('disabled', false);
});


$(document).delegate("#BtnShowDiscount", "click", function () {
    

    $("#imgCheck").hide();
    $("#ChInstallPayment").prop('checked', false);
    $("#divInstallPaymentInfo").hide();
    //$("#EndTotalPriceSpan0").html("");
    // $("#ptotalPriceCaption0").html("");
    //$("#totalPrice0Caption").html("");

    if ("" == $("#txtDiscount").val()) {

        alert("کد تخفیف را مشخص کنید")
        return null;
    }
    

    var i = {

        HallId: document.getElementById("hfHallId").value,
        HallSansId: hSansId,
        Code: $("#txtDiscount").val(),
        Admin: document.getElementById("hfAdmin").value,
        StartDate: pStartDate,
        CountSession: pCountSession,
        BasketItem: Basket_array

    };
    // alert(i.HallId + ' ' + i.HallSansId + ' ' + i.Code + ' ' + i.Admin + '   HallSansDates' + i.HallSansDates + '   StartDate' +i.StartDate + '   ' +i.CountSession)
   
    $.ajax({
        type: "POST",
        url: "/BuyTicketHall.asmx/TS00055",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {

            //if (null != response.d.ErrorMessage && '' != response.d.ErrorMessage)
            //    alert(response.d.ErrorMessage)
            //else {
            //    if (HallReserveMethod == 0) {
            //        var price = $("#EndTotalPriceSpan0").text();
            //        $('input[name="PriceWithoutDiscount"]').val(response.d.Price.toString());
            //        $("#EndTotalPriceSpan0").html("<del>" + price + "</del>  " + "  با کد تخفیف" + addComma(response.d.Price.toString()));

            //    }
            //    else if (HallReserveMethod == 1) {
            //        var price = $("#ptotalPriceCaption0").text();

            //        $('input[name="PriceWithoutDiscount"]').val(response.d.Price.toString());
            //        $("#ptotalPriceCaption0").html("  با کد تخفیف" + "<del>" + price + "</del>  " + addComma(response.d.Price.toString()));
            //    }
            //    else if (HallReserveMethod == 2) {
            //        var price = $("#totalPrice0Caption").text();
            //        $('input[name="PriceWithoutDiscount"]').val(response.d.Price.toString());

            //        $("#totalPrice0Caption").html("  با کد تخفیف" + "<del>" + price + "</del>  " + addComma(response.d.Price.toString()));

            //    }

            //    $("#imgCheck").show();
            //}

        },
        error: function (jqXHR, exception) {

            var msg = '';
            if (jqXHR.status === 0) {
                msg = 'Not connect.\n Verify Network.';
            } else if (jqXHR.status == 404) {
                msg = 'Requested page not found. [404]';
            } else if (jqXHR.status == 500) {
                msg = 'Internal Server Error [500].';
            } else if (exception === 'parsererror') {
                msg = 'Requested JSON parse failed.';
            } else if (exception === 'timeout') {
                msg = 'Time out error.';
            } else if (exception === 'abort') {
                msg = 'Ajax request aborted.';
            } else {
                msg = 'Uncaught Error.\n' + jqXHR.responseText;
            }
            alert(msg);
        },
    });


})


$(document).delegate("#btnApply", "click", function () {

    var selecteditems = [];
    $('#SubmitBasket').prop('disabled', true);
    $("#DivDays").find("input:checked").each(function (iii, ob) {
        selecteditems.push($(ob).val());
    });
    var message = "";
    if ("" == $("#EndDateRangeSession").val() && (document.querySelector('input[name="Session"]:checked').value == 'Rangesession')) {


        message = "کاربر گرامی :تاریخ پایان رزرو سانس را مشخص کنید" + "\n\r";
    }
    if (selecteditems.length == 0) {
        message += "کاربر گرامی :روزهای هفته را مشخص کنید";
    }
    if (message.length > 0) {
        alert(message);
        $('#btnApply').prop('disabled', false);
    }
    else {


        var sdate = $("#StartDateRangesession").html();
        var edate = $("#EndDateRangeSession").val();
        var hallId = $("#hfHallId").val();
        var listday = selecteditems.join();
        var hallSansId = $('input[name="HallSansId"]').val();


        var input = { StartDate: sdate, EndDate: edate, DayList: listday, HallId: hallId, HallSansId: hallSansId };

        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/BuyTicketHall.asmx/TS00003",
            data: JSON.stringify(input),
            contentType: "application/json; charset=utf-8",

            success: function (response) {
                if (response.d.Msg.length > 0) {

                    alert(response.d.Msg);

                }
                else {
                    pStartDate = '';
                    pCountSession = 0;
                    HallSansDateSelect = new Array();
                    HallSansDateSelect = response.d.HallSansDateList;
                    if (response.d.DateList != null && response.d.DateList.length > 0) {
                        var lst = response.d.DateList.split(',');
                        while (lstdate.length > 0) {
                            lstdate.pop();
                        }
                        for (var i = 0; i < lst.length; i++) {
                            if (lst[i].length > 0)
                                lstdate.push(hallSansId + "_" + lst[i]);
                        }
                    }

                    $('#divRangbasket').html("");

                    $('#divRangbasket').append("<table class='grid table table-bordered' id='Rangbasket' style='background: #f7f7f7;margin-bottom: 0px;'><tbody><tr class='gridHeader'><td style='text-align:center'>ساعت سانس</td><td style='text-align:center'>تاریخ سانس</td> <td style='text-align:center'>قیمت سانس</td> </tr>  ");

                    HallSansDateList = new Array();
                    var ItemCount = 0;
                    var Ritem = '';
                    if (Basket_array.length == 0) { //اولین آیتم 

                        $.each(response.d.HallSansDate, function (index, item) {

                            let my_object = {};
                            BasketId = BasketId + 1;
                            my_object.BasketId = BasketId;
                            my_object.ReserveMethod = 65;
                            my_object.StartDate = item.ShamsiDate;
                            my_object.CountSession = 1;
                            my_object.Price = item.Price;
                            my_object.HallSansId = $('input[name="HallSansId"]').val();
                            my_object.HallSansName = $('input[name="HallSansName"]').val();
                            my_object.HallId = document.getElementById("hfHallId").value;
                            my_object.HallSportId = $('input[name="HallSportId"]').val();
                            my_object.DayId = $('input[name="HallSansDay"]').val();
                            my_object.EndDate = $("#EndDateRangeSession").val();
                            my_object.Periodic = '0';
                            my_object.HallSansDate = HallSansDateSelect;
                            //my_object.HallSansDate = item.HallSansDateId;

                            Basket_array.push(my_object);

                            var a = "<td class='gridRow' style='Direction:ltr;text-align: center;' >" + item.SansTime + "</td><td class='gridRow' style='text-align: center;' >" + item.ShamsiDate + "</td><td class='gridRow' style='text-align: center;' >" + item.Price + "</td>";

                            HallSansDateList.push(item.HallSansDateId);
                            ItemCount = ItemCount + 1;

                            $("#Rangbasket > tbody").find("tr:last").after("<tr id=RowBasket>" + a + "</tr>")

                            var ul = document.getElementById("basket");
                            var li = document.createElement('li');
                            li.setAttribute("id", "li" + item.HallSansDateId.toString());
                            li.innerHTML = "<button type='button' data_val='" + item.HallSansDateId.toString() + "' id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                            li.innerHTML += "<a>" + item.SansTime + "</a>";
                            li.innerHTML += "<span>" + item.ShamsiDate + "</span>";
                            li.innerHTML += "<p>" + "1 جلسه" + "</p>";
                            li.innerHTML += "<b>" + item.Price + ' ' + response.d.PriceType + "</b>";
                            ul.appendChild(li);
                            Basket_array_date.push(BasketId + "_" + my_object.HallSansId + "_" + item.ShamsiDate);
                        });
                        //for (var i = 0; i < lstdate.length; i++) {
                        //    Basket_array_date.push(BasketId + "_" + lstdate[i]);
                        //}
                        $('input[name="CountSesstionPeriodic"]').val(ItemCount.toString());
                        $("#Rangbasket > tbody").find("tr:last").after("<tr><td></td><td class='gridRow' id='totalPrice' style= 'text-align: center; ' ></td> <td id='totalPriceCaption' style='text-align: center;color: red;' ></td></tr></tbody></table>");
                        $("#totalPrice").html("مبلغ کل(" + response.d.PriceType + ")");
                        $("#totalPriceCaption").html(response.d.Price);

                    }
                    else { //در لیست آیتم هایی وجود دارد
                        var Exists = 0;
                        var InsertItem = 0;
                        $.each(response.d.HallSansDate, function (index, item) {

                            let my_object = {};
                            BasketId = BasketId + 1;
                            my_object.BasketId = BasketId;
                            my_object.ReserveMethod = 65;
                            my_object.StartDate = item.ShamsiDate;
                            my_object.CountSession = 1;
                            my_object.Price = item.Price;
                            my_object.HallSansId = $('input[name="HallSansId"]').val();
                            my_object.HallSansName = $('input[name="HallSansName"]').val();
                            my_object.HallId = document.getElementById("hfHallId").value;
                            my_object.HallSportId = $('input[name="HallSportId"]').val();
                            my_object.DayId = $('input[name="HallSansDay"]').val();
                            my_object.EndDate = $("#EndDateRangeSession").val();
                            my_object.Periodic = '0';
                            my_object.HallSansDate = HallSansDateSelect;
                            Ritem = Basket_array_date.filter(element => element.substring(element.indexOf('_') + 1) == my_object.HallSansId + "_" + item.ShamsiDate);
                            if (Ritem.length == 0) {
                                InsertItem++;
                                Basket_array.push(my_object);
                                Basket_array_date.push(BasketId + "_" + my_object.HallSansId + "_" + item.ShamsiDate);
                                var a = "<td class='gridRow' style='Direction:ltr;text-align: center;' >" + item.SansTime + "</td><td class='gridRow' style='text-align: center;' >" + item.ShamsiDate + "</td><td class='gridRow' style='text-align: center;' >" + item.Price + "</td>";

                                HallSansDateList.push(item.HallSansDateId);
                                ItemCount = ItemCount + 1;

                                $("#Rangbasket > tbody").find("tr:last").after("<tr id=RowBasket>" + a + "</tr>")

                                var ul = document.getElementById("basket");
                                var li = document.createElement('li');
                                li.setAttribute("id", "li" + item.HallSansDateId.toString());
                                li.innerHTML = "<button type='button' data_val='" + item.HallSansDateId.toString() + "' id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                                li.innerHTML += "<a>" + item.SansTime + "</a>";
                                li.innerHTML += "<span>" + item.ShamsiDate + "</span>";
                                li.innerHTML += "<p>" + "1 جلسه" + "</p>";
                                li.innerHTML += "<b>" + item.Price + ' ' + response.d.PriceType + "</b>";
                                ul.appendChild(li);
                            }
                            else
                                Exists = 1;

                            //    Basket_array.push(my_object);

                            //    var a = "<td class='gridRow' style='Direction:ltr;text-align: center;' >" + item.SansTime + "</td><td class='gridRow' style='text-align: center;' >" + item.ShamsiDate + "</td><td class='gridRow' style='text-align: center;' >" + item.Price + "</td>";

                            //    HallSansDateList.push(item.HallSansDateId);
                            //    ItemCount = ItemCount + 1;

                            //    $("#Rangbasket > tbody").find("tr:last").after("<tr id=RowBasket>" + a + "</tr>")

                            //    var ul = document.getElementById("basket");
                            //    var li = document.createElement('li');

                            //    li.innerHTML = "<button type='button' id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                            //    li.innerHTML += "<a>" + item.SansTime + "</a>";
                            //    li.innerHTML += "<span>" + item.ShamsiDate + "</span>";
                            //    li.innerHTML += "<p>" + "1 جلسه" + "</p>";
                            //    li.innerHTML += "<b>" + item.Price + ' ' + response.d.PriceType + "</b>";
                            //    ul.appendChild(li);

                        });

                        if (Exists == 1 && InsertItem == 0)
                            alert('کاربر گرامی،آیتم انتخابی در سبد شما وجود دارد.');
                        else {
                            $('input[name="CountSesstionPeriodic"]').val(ItemCount.toString());
                            $("#Rangbasket > tbody").find("tr:last").after("<tr><td></td><td class='gridRow' id='totalPrice' style= 'text-align: center; ' ></td> <td id='totalPriceCaption' style='text-align: center;color: red;' ></td></tr></tbody></table>");
                            $("#totalPrice").html("مبلغ کل(" + response.d.PriceType + ")");
                            $("#totalPriceCaption").html(response.d.Price);
                        }
                        //for (var i = 0; i < lstdate.length; i++) {
                        //    Basket_array_date.push(BasketId + "_" + lstdate[i]);
                        //}
                        //$('input[name="CountSesstionPeriodic"]').val(ItemCount.toString());
                        //$("#Rangbasket > tbody").find("tr:last").after("<tr><td></td><td class='gridRow' id='totalPrice' style= 'text-align: center; ' ></td> <td id='totalPriceCaption' style='text-align: center;color: red;' ></td></tr></tbody></table>");
                        //$("#totalPrice").html("مبلغ کل(" + response.d.PriceType + ")");
                        //$("#totalPriceCaption").html(response.d.Price);





                        //for (var i = 0; i < lstdate.length; i++) {
                        //    Ritem = Basket_array_date.filter(element => element.substring(element.indexOf('_') + 1) == lstdate[i]);
                        //    if (Ritem.length > 0)
                        //        break;
                        //    else
                        //    {


                        //    }





                        //}
                        //if (Ritem.length)
                        //    alert('کاربر گرامی،آیتم انتخابی در سبد شما وجود دارد.')

                    }

                    //$.each(response.d.HallSansDate, function (index, item) {

                    //    let my_object = {};
                    //    BasketId = BasketId + 1;
                    //    my_object.BasketId = BasketId;
                    //    my_object.ReserveMethod = 65;
                    //    my_object.StartDate = item.ShamsiDate;
                    //    my_object.CountSession = 1;
                    //    my_object.Price = item.Price;
                    //    my_object.HallSansId = $('input[name="HallSansId"]').val();
                    //    my_object.HallSansName = $('input[name="HallSansName"]').val();
                    //    my_object.HallId = document.getElementById("hfHallId").value;
                    //    my_object.HallSportId = $('input[name="HallSportId"]').val();
                    //    my_object.DayId = $('input[name="HallSansDay"]').val();
                    //    my_object.EndDate = $("#EndDateRangeSession").val();
                    //    my_object.Periodic = '0';
                    //    my_object.HallSansDate = HallSansDateSelect;

                    //    Basket_array.push(my_object);





                    //    //insert in basket
                    //    //var a = "<td class='gridRow' style='Direction:ltr;text-align: center;' >" + item.SansTime + "</td><td class='gridRow' style='text-align: center;' >" + item.ShamsiDate + "</td><td class='gridRow' style='text-align: center;' >" + item.Price + "</td>";

                    //    //HallSansDateList.push(item.HallSansDateId);
                    //    //ItemCount = ItemCount + 1;

                    //    //$("#Rangbasket > tbody").find("tr:last").after("<tr id=RowBasket>" + a + "</tr>")

                    //    //var ul = document.getElementById("basket");
                    //    //var li = document.createElement('li');
                    //    //BasketId = BasketId + 1;
                    //    //li.innerHTML = "<button type='button' id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                    //    //li.innerHTML += "<a>" + item.SansTime + "</a>";
                    //    //li.innerHTML += "<span>" + item.ShamsiDate + "</span>";
                    //    //li.innerHTML += "<p>" + "1 جلسه" + "</p>";
                    //    //li.innerHTML += "<b>" + item.Price + ' ' + response.d.PriceType + "</b>";
                    //    //ul.appendChild(li);
                    //    //let my_object = {};
                    //    //my_object.BasketId = BasketId;
                    //    //my_object.ReserveMethod = 65;
                    //    //my_object.StartDate = item.ShamsiDate;
                    //    //my_object.CountSession = 1;
                    //    //my_object.Price = item.Price;
                    //    //my_object.HallSansId = $('input[name="HallSansId"]').val();
                    //    //my_object.HallSansName = $('input[name="HallSansName"]').val();
                    //    //my_object.HallId = document.getElementById("hfHallId").value;
                    //    //my_object.HallSportId = $('input[name="HallSportId"]').val();
                    //    //my_object.DayId = $('input[name="HallSansDay"]').val();
                    //    //my_object.EndDate = $("#EndDateRangeSession").val();
                    //    //my_object.Periodic = '0';
                    //    //my_object.HallSansDate = HallSansDateSelect;
                    //    //Basket_array.push(my_object);


                    //    //insert in basket


                    //});
                    $('#SubmitBasket').prop('disabled', false);
                }
            },
            error: function (err) {
                alert('دوباره تلاش کنید' + err)

                return;
            }
        });
        $('#btnApply').prop('disabled', true);
    }

});

function GetAfterWeek(obj) {

    toggleWeek = parseInt(document.getElementById("hfCountOfWeek").value);//تعداد هفته 
    //3=> 0 7 14  2=>0 7 
   // alert(toggleWeek+' '+CountClick + ' ' + Finish)
    if (CountClick == (toggleWeek - 1) || Finish == 1) {
       
        CountClick--;
        Finish = 1
        if (CountClick == 0) {
            $(obj).html("مشاهده هفته بعد");
            Finish = 0;
        }
        else
            $(obj).html("مشاهده هفته قبل");

        if ($("#rdSelectYear input:checked").val() == undefined || $("#rdSelectYear input:checked").val() == '0')
            GetHallSansRecords($("#hfHallId").val(), (CountClick) * 7);
        else
            GetHallSansRecords($("#hfHallId").val(), (CountClick) * 7, true);

       
    }
    else {
       
       
        CountClick++;
        if (CountClick == (toggleWeek - 1))
            $(obj).html("مشاهده هفته قبل");
        else
            $(obj).html("مشاهده هفته بعد");
        if ($("#rdSelectYear input:checked").val() == undefined || $("#rdSelectYear input:checked").val() == '0')
            GetHallSansRecords($("#hfHallId").val(), 7 * CountClick);
        else
            GetHallSansRecords($("#hfHallId").val(), 7 * CountClick,true);
    }

}

$(document).delegate("#Btncontinu", "click", function () {

    $("#divSecond").show();
    $("#divFirst").hide();



});

$(document).delegate("#btnReturn", "click", function () {

    $("#divFirst").show();
    $("#divSecond").hide();



});
$(document).delegate("#SubmitBasket", "click", function () {


    if (ConfirmForm == 1) {
        if (IsSelectPeriodic == 1)
            $("#divInstallPayment").show();

        $('#divfloatBasket').show();

        $("#BasketBody").html("");

        var ReserveMethod = document.querySelector('input[name="Session"]:checked').value;

        let my_object = {};


        if (ReserveMethod == 'Manysession') {
            HallReserveMethod = 0;


            var countSesstion = $('#drpSession').find('option:selected').text();
            var numb = countSesstion.match(/\d/g);
            numb = numb.join("");
            pCountSession = numb;
            pStartDate = $("#StartDateManysession").text();
            BasketId = BasketId + 1;

            my_object.BasketId = BasketId;
            my_object.ReserveMethod = 63;
            my_object.StartDate = $('input[name="HallSansDate"]').val();
            my_object.CountSession = numb;
            my_object.Price = $('#EndTotalPriceSpan').html();
            my_object.HallSansId = $('input[name="HallSansId"]').val();
            my_object.HallSansName = $('input[name="HallSansName"]').val();
            my_object.HallId = document.getElementById("hfHallId").value;
            my_object.HallSportId = $('input[name="HallSportId"]').val();
            my_object.DayId = $('input[name="HallSansDay"]').val();
            my_object.EndDate = $('#EndDateManysession').html();
            my_object.Periodic = 0;
            my_object.HallSansDate = $('input[name="HallSansDateId"]').val();

            if (Basket_array.length == 0) {//اولین آیتم لیست

                if (numb.toString() == "1") {

                    Basket_array_date.push(BasketId + "_" + $('input[name="HallSansId"]').val() + "_" + my_object.StartDate);

                }
                else {
                    for (var i = 0; i < lstdate.length; i++) {
                        Basket_array_date.push(BasketId + "_" + lstdate[i]);
                    }

                }
                Basket_array.push(my_object);

                var ul = document.getElementById("basket");
                var li = document.createElement('li');
                li.setAttribute("id", "li" + $('input[name="HallSansDateId"]').val());
                li.innerHTML = "<button type='button' data_val='" + $('input[name="HallSansDateId"]').val() + "' id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                li.innerHTML += "<a>" + $('input[name="HallSansName"]').val() + "</a>";
                if (pCountSession > 1) {

                    li.innerHTML += "<span>" + " از " + $('input[name="HallSansDate"]').val() + ' تا ' + $('#EndDateManysession').html() + "</span>";
                }
                else
                    li.innerHTML += "<span>" + $('input[name="HallSansDate"]').val() + "</span>";

                li.innerHTML += "<b>" + $('#EndTotalPriceSpan').html() + ' ' + document.getElementById("HfPriceType").value + "</b>";
                li.innerHTML += "<p>" + countSesstion + "<p/>"
                ul.appendChild(li);

            }
            else {

                var Ritem = '';

                if (lstdate.length > 0)
                    for (var i = 0; i < lstdate.length; i++) {
                        Ritem = Basket_array_date.filter(element => element.substring(element.indexOf('_') + 1) == lstdate[i]);
                        if (Ritem.length > 0)
                            break;
                    }
                Ritem = Basket_array_date.filter(element => element.substring(element.indexOf('_') + 1) == my_object.HallSansId + "_" + my_object.StartDate);


                if (Ritem.length == 0) {//آیتم در سبد خرید موجود نیست

                    Basket_array.push(my_object);
                    if (numb.toString() == "1") {

                        Basket_array_date.push(my_object.BasketId + "_" + my_object.HallSansId + "_" + my_object.StartDate);

                    }
                    else {
                        for (var i = 0; i < lstdate.length; i++) {
                            Basket_array_date.push(my_object.BasketId + "_" + lstdate[i]);
                        }

                    }

                    var ul = document.getElementById("basket");
                    var li = document.createElement('li');

                    li.setAttribute("id", "li" + $('input[name="HallSansDateId"]').val());
                    li.innerHTML = "<button type='button' data_val='" + $('input[name="HallSansDateId"]').val() + "' id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                    li.innerHTML += "<a>" + $('input[name="HallSansName"]').val() + "</a>";
                    if (pCountSession > 1)
                        li.innerHTML += "<span>" + " از " + $('input[name="HallSansDate"]').val() + ' تا ' + $('#EndDateManysession').html() + "</span>";
                    else
                        li.innerHTML += "<span>" + $('input[name="HallSansDate"]').val() + "</span>";

                    li.innerHTML += "<b>" + $('#EndTotalPriceSpan').html() + ' ' + document.getElementById("HfPriceType").value + "</b>";
                    li.innerHTML += "<p>" + countSesstion + "<p/>"
                    ul.appendChild(li);

                }
                else {
                    alert('کاربر گرامی،آیتم انتخابی در سبد شما وجود دارد.')

                }

            }


        }
        else if (ReserveMethod == 'Periodic') {
            HallReserveMethod = 1;
           

            BasketId = BasketId + 1;
            my_object.BasketId = BasketId;
            my_object.ReserveMethod = 64;
            my_object.StartDate = $('input[name="HallSansDate"]').val();
            my_object.CountSession = $('input[name="CountSesstionPeriodic"]').val();
            my_object.Price = $('#ptotalPriceCaption').html();
            my_object.HallSansId = $('input[name="HallSansId"]').val();
            my_object.HallSansName = $('input[name="HallSansName"]').val();
            my_object.HallId = document.getElementById("hfHallId").value;
            my_object.HallSportId = $('input[name="HallSportId"]').val();
            my_object.DayId = $('input[name="HallSansDay"]').val();
            my_object.EndDate = $('#EndDatePeriodic').html();
            my_object.Periodic = $('#drpPriodicSession').find('option:selected').val().split('~')[1];
            my_object.HallSansDate = HallSansDateSelect;
            if (Basket_array.length == 0) { //اولین آیتم لیست

                for (var i = 0; i < lstdate.length; i++) {
                    Basket_array_date.push(BasketId + "_" + lstdate[i]);
                }
                Basket_array.push(my_object);
                var ul = document.getElementById("basket");
                var li = document.createElement('li');
                li.setAttribute("id", "li" + $('input[name="HallSansDateId"]').val());
                li.innerHTML = "<button type='button' data_val='" + $('input[name="HallSansDateId"]').val() + "' id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                li.innerHTML += "<a>" + $('input[name="HallSansName"]').val() + "</a>";
                li.innerHTML += "<span>" + " از " + $('input[name="HallSansDate"]').val() + ' تا ' + $('#EndDatePeriodic').html() + "</span>";
                li.innerHTML += "<p>" + $('input[name="CountSesstionPeriodic"]').val() + " جلسه " + "<p/>"
                li.innerHTML += "<b>" + $('input[name="HallSansPrice"]').val() + ' ' + document.getElementById("HfPriceType").value + "</b>";
                ul.appendChild(li);
            }
            else {

                var Ritem = '';
                for (var i = 0; i < lstdate.length; i++) {
                    Ritem = Basket_array_date.filter(element => element.substring(element.indexOf('_') + 1) == lstdate[i]);
                    if (Ritem.length > 0)
                        break;
                }

                if (Ritem.length == 0) {//آیتم در سبد خرید موجود نیست

                    Basket_array.push(my_object);
                    for (var i = 0; i < lstdate.length; i++) {
                        Basket_array_date.push(my_object.BasketId + "_" + lstdate[i]);
                    }
                    var ul = document.getElementById("basket");
                    var li = document.createElement('li');
                    li.setAttribute("id", "li" + $('input[name="HallSansDateId"]').val());
                    li.innerHTML = "<button type='button' data_val='" + $('input[name="HallSansDateId"]').val() + "'  id='" + BasketId.toString() + "'  style='padding:2px;margin-left: 10px;margin-bottom: 3px; ' class='btn btn-danger basketRemove'><i class='glyphicon glyphicon-remove'></i></button>";
                    li.innerHTML += "<a>" + $('input[name="HallSansName"]').val() + "</a>";
                    li.innerHTML += "<span>" + " از " + $('input[name="HallSansDate"]').val() + ' تا ' + $('#EndDatePeriodic').html() + "</span>";
                    li.innerHTML += "<p>" + $('input[name="CountSesstionPeriodic"]').val() + " جلسه " + "<p/>"
                    li.innerHTML += "<b>" + $('input[name="HallSansPrice"]').val() + ' ' + document.getElementById("HfPriceType").value + "</b>";
                    ul.appendChild(li);
                }
                else {
                    alert('کاربر گرامی،آیتم انتخابی در سبد شما وجود دارد.')
                }


            }
        }
        else {
            HallReserveMethod = 2;

        }

        var countItem = 0;
        var totalPrice = 0;
        for (var key of Object.keys(Basket_array)) {

            countItem = countItem + parseInt(Basket_array[key].CountSession)
            var NumPrice = Basket_array[key].Price.match(/\d/g);
            NumPrice = NumPrice.join("");
            totalPrice = totalPrice + parseFloat(NumPrice)


        }

        $(".basketCountItem").html(countItem.toString());
        $(".floattotalPrice").html(addComma(totalPrice.toString()) + ' ' + document.getElementById("HfPriceType").value);


        $("#myModal").modal("hide");
        $('#btnApply').prop('disabled', false);

    }
}),
    $(document).delegate("#TxtMobile", "keyup", function (e) {

        var t = this.value,
            a = e.which ? e.which : e.keyCode;
        if (a >= 1776 && a <= 1785) {
            i = a - 1728;
            t = String.fromCharCode(i)
        } else if (a >= 1632 && a <= 1641) {
            var i = a - 1584;
            t = String.fromCharCode(i)
        }
        var ctrlKey = 67, vKey = 86;
        if (e.keyCode != ctrlKey && e.keyCode != vKey) {
            t = persianToEnglish($(this).val());
        }
        this.value = t.replace(/[^0-9\.]/g, "")
    }),
    $(document).delegate("#txtCaptcha", "keyup", function (e) {

        var t = this.value,
            a = e.which ? e.which : e.keyCode;
        if (a >= 1776 && a <= 1785) {
            i = a - 1728;
            t = String.fromCharCode(i)
        } else if (a >= 1632 && a <= 1641) {
            var i = a - 1584;
            t = String.fromCharCode(i)
        }
        this.value = t.replace(/[^0-9a-zA-Z\.]/g, "")
    }),
    $(document).delegate("#txtNationalCode", "keyup", function (e) {

        var t = this.value,
            a = e.which ? e.which : e.keyCode;
        if (a >= 1776 && a <= 1785) {
            i = a - 1728;
            t = String.fromCharCode(i)
        } else if (a >= 1632 && a <= 1641) {
            var i = a - 1584;
            t = String.fromCharCode(i)
        }
        var ctrlKey = 67, vKey = 86;
        if (e.keyCode != ctrlKey && e.keyCode != vKey) {
            t = persianToEnglish($(this).val());
        }
        this.value = t.replace(/[^0-9\.]/g, "")
    })

function CaptchaClick(th) {


    var e = Math.floor(1001 * Math.random() + 1);
    $(th).attr("src", "/GenerateCaptcha.ashx?c=" + e.toString())


}
$(document).delegate("#btnedit", "click", function () {
    $("#imgCheck").hide();
    $("#txtDiscount").val('');
    document.getElementById('BasketTicket').style.display = 'none';
    document.getElementById('divLaw').style.display = 'none';
    $('#divHallSans').show();
    $('#divfloatBasket').show();
    $("#SubmitForm").hide();
    $('#chLaw').prop('checked', false);
    // $("#divLaw").show();

});

function LoadInfoForLoginUser() {
    var selected = '';
    if ($('input[type=radio][name=rbSelectUserForBuy]').length > 0)
        selected = $('input[type=radio][name=rbSelectUserForBuy]:checked').val();


    if ((selected == '1') || (document.getElementById("hfUserId").value.length > 0)) {

        $.ajax({
            type: "POST",
            url: "/BuyTicketHall.asmx/GetLoginUserInfo",
            data: {},
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                if (response.d.Name != 'undefined')
                    $("#txtName").val(response.d.Name)

                if (response.d.LastName != 'undefined')
                    $("#txtLastName").val(response.d.LastName)

                if (response.d.Mobile != 'undefined')
                    $("#TxtMobile").val(response.d.Mobile)

                //if (response.d.NationalCode != 'undefined')
                //    $("#txtNationalCode").val(response.d.NationalCode)

                if (response.d.Email != 'undefined')
                    $("#txtEmail").val(response.d.Email)




            },
            error: function () {
                alert("Failed to load data");

            }
        });



    }

}



function persianToEnglish(input) {
    var inputstring = input;
    var persian = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"]
    var english = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"]
    for (var i = 0; i < 10; i++) {
        inputstring = inputstring.toString().replace(persian[i], english[i]);
    }

    return inputstring;
}


$(document).delegate(".CheckloginUser", "click", function () {

    LoadInfoForLoginUser();
});

$('input[type=radio][name=rbSelectUserForBuy]').change(function () {
    if (this.value == '1') {
        //for Me
        LoadInfoForLoginUser();
    }
    else if (this.value == '0') {
        //otherperseon
        $("#txtName").val('')
        $("#txtLastName").val('')
        $("#TxtMobile").val('')
        // $("#txtNationalCode").val('')
        $("#txtEmail").val('')
    }
});


function SetPanelHideShow() {
    var cbx = $("#ChInstallPayment");
    var priceval = 0;


    if ($('input[name="PriceWithoutDiscount"]').val().length > 0)
        priceval = $('input[name="PriceWithoutDiscount"]').val();
    else {

        priceval = $('#TotalPriceBasket').html();
        //if (HallReserveMethod == "0")
        //    priceval = $("#EndTotalPriceSpan0").text();
        //else if (HallReserveMethod == "1")
        //    priceval = $("#ptotalPriceCaption0").text();
        //else
        //    priceval = $("#totalPrice0Caption").text()
    }



    if (cbx.is(":checked")) {
        var nation = '';
        if ($("#hfUserId").val() != '')
            nation = $("#hfUserId").val().split('~')[1];
        //else
        // nation = $("#txtNationalCode").val();

        var info = {
            Nationcode: nation,
            HallId: $("#hfHallId").val(),
            HallSansId: $('input[name="HallSansId"]').val(),
            HallSportId: $('input[name="HallSportId"]').val(),
            HallSansDay: $('input[name="HallSansDay"]').val(),
            HallSansDateparam: $('input[name="HallSansDate"]').val(),
            Price: priceval.replace(",", "")
        };

        if ($("#hfUserId").val().split('~')[1] != undefined || document.getElementById("hfAdmin").value != null) {
            // alert($("#hfUserId").val().split('~')[1]+' '+info.Nationcode + '' + info.HallId + ' ' + info.HallSansId + ' ' + info.HallSportId + ' ' + info.HallSansDay + ' ' + info.HallSansDateparam + ' ' + info.Price);
            $.ajax({
                type: "POST",
                url: "/BuyTicketHall.asmx/TSCheckInstallPayment",
                data: JSON.stringify(info),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    document.getElementById("hfInstallpaymentValue").value = response.d.InstallmentPaymentPrice;
                    var foo = document.getElementById("divInstallPaymentInfo");
                    foo.innerHTML = "";

                    var labelComment = document.createElement("Label");
                    labelComment.innerHTML = "کاربر گرامی ،تاریخ چک ها باید طبق تاریخ های اعلام شده ،از سوی اداره درآمد سازمان فرهنگی تفریحی شهرداری باشد. ";
                    labelComment.setAttribute("style", "color:red");
                    foo.appendChild(labelComment);

                    var linebreak = document.createElement("br");
                    foo.appendChild(linebreak);

                    var labelOnlinePayment = document.createElement("Label");
                    labelOnlinePayment.innerHTML = "مبلغ پرداخت به صورت آنلاین : " + response.d.OnlinePaymentPrice + "  " + document.getElementById("HfPriceType").value;;
                    foo.appendChild(labelOnlinePayment);

                    var linebreak = document.createElement("br");
                    foo.appendChild(linebreak);
                    var labelInstallPayment = document.createElement("Label");
                    labelInstallPayment.innerHTML = "مبلغ پرداخت به صورت اقساط  : " + response.d.InstallmentPaymentPrice + "  " + document.getElementById("HfPriceType").value;;
                    foo.appendChild(labelInstallPayment);
                    var linebreak = document.createElement("br");
                    foo.appendChild(linebreak);
                    if (response.d.Allow) {
                        InstallpaymentCount = response.d.InstallPaymentCount;

                        for (var i = 0; i < response.d.InstallPaymentCount; i++) {

                            var element = document.createElement("input");
                            var label = document.createElement("Label");
                            var spanRequired = document.createElement("Span");
                            label.innerHTML = "شماره چک ";
                            element.setAttribute("type", "text");
                            element.setAttribute("value", "");
                            element.setAttribute("id", "txtcheckNumber" + i.toString());
                            element.setAttribute("style", "width:200px");
                            element.setAttribute("class", "form-control");
                            spanRequired.setAttribute("class", "FB-Rq");
                            spanRequired.setAttribute("Style", "color: Red;");
                            spanRequired.setAttribute("value", "*");
                            label.setAttribute("style", "font-weight:normal");

                            foo.appendChild(label);
                            foo.appendChild(document.createTextNode(" "));
                            foo.appendChild(element);
                            foo.appendChild(document.createTextNode(" "));
                            foo.appendChild(spanRequired);
                            foo.appendChild(document.createTextNode(" "));
                            //<input id="datepicker0" class="form-control" type="text">
                            var element = document.createElement("input");

                            //var label = document.createElement("Label");
                            //label.innerHTML = "تاریخ  چک ";
                            //element.setAttribute("type", "text");
                            //element.setAttribute("id", "datepicker" + i.toString());
                            //element.setAttribute("class", "form-control");
                            //label.setAttribute("style", "font-weight:normal");
                            //var foo = document.getElementById("divInstallPaymentInfo");
                            //foo.appendChild(label);
                            //foo.appendChild(document.createTextNode(" "));
                            //foo.appendChild(element);
                            //foo.appendChild(document.createTextNode(" "));

                            var element = document.createElement("input");
                            var label = document.createElement("Label");
                            label.innerHTML = "مبلغ  چک ";
                            element.setAttribute("type", "text");
                            element.setAttribute("value", "");
                            element.setAttribute("id", "txtcheckPrice" + i.toString());
                            element.setAttribute("style", "width:200px");
                            element.setAttribute("class", "form-control");
                            element.setAttribute("onkeypress", "return IsNumber(event);");
                            element.setAttribute("onkeyup", "format(this);");

                            $(element).keydown(function (e) {
                                if ($.inArray(e.keyCode, [46, 8, 9, 27, 13, 110, 190]) !== -1 ||
                                    (e.keyCode == 65 && e.ctrlKey === true) ||
                                    (e.keyCode >= 35 && e.keyCode <= 39)) {
                                    return;
                                }
                                if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
                                    e.preventDefault();
                                }
                            });
                            label.setAttribute("style", "font-weight:normal");
                            var foo = document.getElementById("divInstallPaymentInfo");
                            foo.appendChild(label);
                            foo.appendChild(document.createTextNode(" "));
                            foo.appendChild(element);
                            foo.appendChild(document.createTextNode("  "));

                            var element = document.createElement("input");
                            var label = document.createElement("Label");
                            label.innerHTML = "بانک ";
                            element.setAttribute("type", "text");
                            element.setAttribute("value", "");
                            element.setAttribute("id", "txtcheckBank" + i.toString());
                            element.setAttribute("style", "width:200px");
                            element.setAttribute("class", "form-control");
                            label.setAttribute("style", "font-weight:normal");
                            var foo = document.getElementById("divInstallPaymentInfo");
                            foo.appendChild(label);
                            foo.appendChild(document.createTextNode(" "));
                            foo.appendChild(element);
                            linebreak = document.createElement("br");
                            foo.appendChild(linebreak);
                           // $("#datepicker" + i.toString()).datepicker();
                        }
                        $("#divInstallPaymentInfo").show();


                    }
                    else {
                        $("#divInstallPaymentInfo").hide();
                        $("#ChInstallPayment").prop('checked', false);
                        //cbx.prop('checked', false);
                        alert("پرداخت به صورت اقساط ، برای سانس انتخابی فعال  نمی باشد .")
                    }
                },
                error: function () {
                    alert("Failed to load data");

                }
            });



        }


        else
            $("#divInstallPaymentInfo").hide();
        //alert('HallSansId:' + $('input[name="HallSansId"]').val() + '  HallSportId:' + $('input[name="HallSportId"]').val() + '  HallSansDay:' + $('input[name="HallSansDay"]').val() + '  HallSansDate:' + $('input[name="HallSansDate"]').val() )





        // 
        //document.getElementById('<%= pnlInstallPayment.ClientID %>').style.display = 'block';
    }
    else {

        $("#divInstallPaymentInfo").hide();

    }
    return false;
}
function format(input) {
    var nStr = input.value + '';
    nStr = nStr.replace(/\,/g, "");
    var x = nStr.split('.');
    var x1 = x[0];
    var x2 = x.length > 1 ? '.' + x[1] : '';
    var rgx = /(\d+)(\d{3})/;
    while (rgx.test(x1)) {
        x1 = x1.replace(rgx, '$1' + ',' + '$2');
    }
    input.value = x1 + x2;
}

$(document).on('click', '.basketRemove', function () {

    // alert(HallSansDateList)
    let removeItem = new Array();
    removeItem = Basket_array.filter(item => item.BasketId == parseInt($(this).attr("id")));
    for (var i = 0; i < Basket_array_date.length; i++) {

        if (Basket_array_date[i].substring(0, Basket_array_date[i].indexOf("_")) == removeItem[0].BasketId) {
            Basket_array_date.splice(i, 1);
            i--;
        }

    }


    Basket_array = Basket_array.filter(item => item.BasketId !== parseInt($(this).attr("id")));

    for (var i = 0; i < Basket_array.length; i++) {
        if (Basket_array[i].ReserveMethod == 65) {//رزرو بازه ای
            let lst = new Array();
            lst = Basket_array[i].HallSansDate.split(',');
            var hallsans = '';
            for (var j = 0; j < lst.length; j++) {

                if (parseInt(lst[j]) !== parseInt($(this).attr("data_val"))) {
                    hallsans += lst[j]+',';
                }

            }
            hallsans= hallsans.substring(0, hallsans.length - 1);
            Basket_array[i].HallSansDate = hallsans;

        }
        //alert(Basket_array[i].HallSansDate)
    }

    var countItem = 0;
    var totalPrice = 0;
    for (var key of Object.keys(Basket_array)) {

        countItem = countItem + parseInt(Basket_array[key].CountSession)
        var NumPrice = Basket_array[key].Price.match(/\d/g);
        NumPrice = NumPrice.join("");
        totalPrice = totalPrice + parseFloat(NumPrice);


    }
    $(this).parent("li").remove();
    $(".basketCountItem").html(countItem.toString());
    $(".floattotalPrice").html(addComma(totalPrice.toString()));
    //alert(Basket_array_date);
    return false;
});


$(document).on('click', '.ConfirmBasket', function () {

    if (Basket_array.length > 0) {
        $('#divHallSans').hide();
        $("#BasketTicket").show();
        var temp = $(".box").html();
        temp = temp.replace(/basketRemove/g, "hideItem");
        $("#BasketBody").html("<table class='grid table table- bordered'  style='background: #f7f7f7;margin - bottom:0'><tbody><tr class='gridHeader'><td style='text- align:center; width: 31 %;'> سانس</td><td style='text- align:center; '>تاریخ</td><td style='text- align:center'>تعداد روز فعال</td> <td style='text- align:center'>قیمت </td> </tr>");
        $("#BasketBody").append(temp);
        var totalPrice = 0;
        for (var key of Object.keys(Basket_array)) {
            var NumPrice = Basket_array[key].Price.match(/\d/g);
            NumPrice = NumPrice.join("");
            totalPrice = totalPrice + parseFloat(NumPrice)

        }
        $("#BasketBody").append("<div style='float:left;font-weight: bold;color: red;'>جمع کل :<span id='TotalPriceBasket'>" + addComma(totalPrice.toString()) + '</span>  ' + document.getElementById("HfPriceType").value + " </div>");
        $('#divfloatBasket').hide();
        if (document.getElementById("hfAdmin").value == 'True') {

            $("#divLaw").hide();
            $("#SubmitForm").show();
        }
        else {
            var input = { HallId: document.getElementById("hfHallId").value };
            $.ajax({
                type: "POST",
                url: "/BuyTicketHall.asmx/GetLawInfo",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        $("#divLaw").show();
                        $("#divLawinfo").html(response.d);
                    }
                    else {
                        $("#divLaw").hide();
                        $("#SubmitForm").show();
                    }

                }
            });
            $("#chLaw").change(function () {
                if ($(this).prop('checked')) {
                    $("#SubmitForm").show();
                } else {
                    $("#SubmitForm").hide();
                }
            });
            // $("#divLaw").show();
        }

        //  $("#SubmitForm").show();
    }
    //alert(Basket_array_date)
    //alert(HallSansDateSelect)
});
function srvTime() {
    var xmlHttp;
    if (window.XMLHttpRequest) {
        //FF, Opera, Safari, Chrome
        xmlHttp = new XMLHttpRequest();
    } else if (window.ActiveXObject) {
        //Old IE Browsers.
        xmlHttp = new ActiveXObject("Microsoft.XMLHTTP");
    }
    xmlHttp.open('HEAD', window.location.href, false);
    xmlHttp.setRequestHeader("Content-Type", "text/html");
    xmlHttp.send('');
    return xmlHttp.getResponseHeader("Date");
}
function calc() {
    if (document.getElementById('chSelectMonth').checked) {
        $("#divShowCalender").show();
        $("#divShowAfterWeek").hide();
        
    } else {
        $("#divShowCalender").hide();
        $("#divShowAfterWeek").show();
    }
}
function ApplyOtherMonth() {
      
   if($("#txtStartDate").val().length>0)  
        GetHallSansRecords($("#hfHallId").val(), 0,false,$("#txtStartDate").val());
}