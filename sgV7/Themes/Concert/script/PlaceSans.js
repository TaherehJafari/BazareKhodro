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
var CorrectIp=false;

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


function GetHallSansRecords(hid, s, fornewyear = null) {

   
    $("#LoadingSave").show();
    var i = {
        Id: hid,
        Step: s,
        Admin: document.getElementById("hfAdmin").value,
        ForNewYear: fornewyear
    };


    $.ajax({
        type: "POST",
        url: "/BuyTicketPlace.asmx/TS00001",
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


        if (document.getElementById('lblMinsession') !== null)
            document.getElementById('lblMinsession').innerHTML = e.d.MinSession;
        if (document.getElementById('lblMaxSession') !== null)
            document.getElementById('lblMaxSession').innerHTML = e.d.MaxSession;
        document.getElementById('lblSansTime').innerHTML = e.d.ShowTime + " دقیقه ";
        document.getElementById('lblPrice').innerHTML = addComma(e.d.Price.toString()) + " " + e.d.PriceType;
        if (newyear !== null)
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
                            + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].ShamsiDate + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].Price + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].CountRemaing + "\" )' data-toggle='modal' > " + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</td > "
                            : t = t + " <td class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "' > <div>" + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</div></td> "

                    else
                        Boolean(e.d["ShowDateInfo"][a].HallSansDate[i].IsActive) ?
                            t = t + "<td  class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "'"
                            + " onclick='GetHallSansInfo(this, " + e.d["HallSportId"] + "," + e.d["ShowDateInfo"][a].HallsansId + "," + e.d["ShowDateInfo"][a].Discount + "," + e.d["ShowDateInfo"][a].DiscountLevel + "," + e.d["ShowDateInfo"][a].HallSansDate[i].HallSansDateId + "," + e.d["ShowDateInfo"][a].HallSansDate[i].DayId
                            + "," + e.d["HasSessionReserve"] + "," + e.d["HasPeriodicReserve"] + "," + e.d["HallRangeReserve"]
                            + ",\" " + e.d["ShowDateInfo"][a].Name
                            + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].ShamsiDate + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].Price + "\",\"" + e.d["ShowDateInfo"][a].HallSansDate[i].CountRemaing + "\" )' data-toggle='modal' > " + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</td > "
                            : t = t + " <td class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "' > <div>" + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</div></td> "


                }


                t = t + '</tr>'


            }
            $("#divshowChair").append(t),
                t = t + '</table></div></div>'

        }
    }


  

    $(document).delegate("#ddlCountTicket", "change", function () {

      
        var AmountwithSiteDiscountforOther = ($('#ddlCountTicket option:selected').text().replace(/,/g, '') - 1) * $('input[name="PriceWithDiscount"]').val().replace(/,/g, '');//قیمت بقیه افراد به غیر از فرد لاگین کرده
        var AmountwithEncouragingMembership = 1 * $('input[name="HallSansPrice"]').val().replace(/,/g, '');
        var AmountWithoutEncouragingMembership = 1 * $('input[name="PriceWithDiscount"]').val().replace(/,/g, '');
        var userinfo = document.getElementById("hfUserId").value.split("~");
        var i = {

            HallId: document.getElementById("hfHallId").value,
            HallSansDateId: $('input[name="HallSansDateId"]').val(),

        };
       
        $.ajax({
            type: "POST",
            url: "/BuyTicketPlace.asmx/TS0006",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
               
                if (document.getElementById("hfIsActiveEncouragingMembership").value.toLowerCase() == 'true' && userinfo[0].length > 0) {
                    var AmountWithDis = 0;
                 
                    if (response.d.Type == "1") //درصدی
                        AmountWithDis = AmountwithEncouragingMembership - AmountwithEncouragingMembership * (response.d.Amount) / 100;
                    else
                        AmountWithDis = AmountwithEncouragingMembership - response.d.Amount;

                    $("#EndTotalPriceSpan").html('<del>' + addComma((AmountwithSiteDiscountforOther + AmountWithoutEncouragingMembership).toString()).toString() + '</del>' + '  ' + addComma((AmountwithSiteDiscountforOther + AmountWithDis).toString()).toString());
                    
                    // $("#EndTotalPriceSpan").html(addComma(($('#ddlCountTicket option:selected').text().replace(/,/g, '') * $('input[name="PriceWithDiscount"]').val().replace(/,/g, '')).toString()));
                    ("#divDescriptionDiscountRegister").show();
                }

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
        ////////////////////////////////////////////
       // alert(AmountwithSiteDiscountforOther+' '+AmountWithoutEncouragingMembership);
        if (document.getElementById("hfReceiveCustomerInfoSeparately").value.toLowerCase() == 'true' && parseInt($('#ddlCountTicket option:selected').text().replace(/,/g, '')) > 1) {

            $("#divSingleInfo").show();
            $("#divGroupingInfo").hide();


            var foo = document.getElementById("divSingleInfo");
            foo.innerHTML = '';
            for (var i = 0; i < parseInt($('#ddlCountTicket option:selected').text().replace(/,/g, '')); i++) {

                var lblname = '';
                var lblFamily = '';
                var lblNationcode = '';
                var lblmobile = '';
                var lblEmail = '';
                lblFamily = "نام خانوادگی";
                lblname = "نام";
                lblNationcode = "کد ملی ";
                lblmobile = "تلفن همراه";
                lblEmail = "ایمیل";

                var div = document.createElement('div');
                div.innerHTML = "<span class='block'></span><span class='FB-Rq' style='color: Red'>*</span><span id='lblName" + i.toString() + "'>" + lblname + "</span>";
                div.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';
                var element = document.createElement("input");
                element.setAttribute("type", "text");
                element.setAttribute("value", "");
                element.setAttribute("id", "txtName" + i.toString());
                element.setAttribute("class", "form-control");
                div.appendChild(element);
                div.innerHTML += "</div>"
                foo.appendChild(div);

                var divFamily = document.createElement('div');
                divFamily.innerHTML = "<span class='block'></span><span class='FB-Rq' style='color: Red'>*</span><span id='lblFamily" + i.toString() + "'>" + lblFamily + "</span>";
                divFamily.className = 'col-md-6 col-sm-6 col-xs-12 form-wrapper form-group';
                var elementdivFamily = document.createElement("input");
                elementdivFamily.setAttribute("type", "text");
                elementdivFamily.setAttribute("value", "");
                elementdivFamily.setAttribute("id", "txtLastName" + i.toString());
                elementdivFamily.setAttribute("class", "form-control");
                divFamily.appendChild(elementdivFamily);
                divFamily.innerHTML += "</div>"
                foo.appendChild(divFamily);

                var divMobile = document.createElement('div');
                divMobile.innerHTML = "<span class='block'></span><span class='FB-Rq' style='color: Red'>*</span><span id='lblMobile" + i.toString() + "'>" + lblmobile + "</span>";
                divMobile.className = 'col-md-6 col-sm-6 col-xs-12 form-wrapper form-group';
                var elementdivFamily = document.createElement("input");
                elementdivFamily.setAttribute("type", "text");
                elementdivFamily.setAttribute("value", "");
                elementdivFamily.setAttribute("id", "TxtMobile" + i.toString());
                elementdivFamily.setAttribute("class", "form-control");
                divMobile.appendChild(elementdivFamily);
                divMobile.innerHTML += "</div>"
                foo.appendChild(divMobile);

                var divCodeMeli = document.createElement('div');
                divCodeMeli.innerHTML = "<span class='block'></span><span class='FB-Rq' style='color: Red'>*</span><span id='lblNationalCode" + i.toString() + "'>" + lblNationcode + "</span>";
                divCodeMeli.className = 'col-md-6 col-sm-6 col-xs-12 form-wrapper form-group';
                var elementdivFamily = document.createElement("input");
                elementdivFamily.setAttribute("type", "text");
                elementdivFamily.setAttribute("value", "");
                elementdivFamily.setAttribute("id", "txtNationalCode" + i.toString());
                elementdivFamily.setAttribute("class", "form-control");
                divCodeMeli.appendChild(elementdivFamily);
                divCodeMeli.innerHTML += "</div>"
                foo.appendChild(divCodeMeli);

                var divEmail = document.createElement('div');
                divEmail.className = 'col-md-6 col-sm-6 col-xs-12 form-wrapper form-group';
                divEmail.innerHTML = "<span class='block'></span><span id='lblEmail" + i.toString() + "'>" + lblEmail + "</span>";
                var elementdivEmail = document.createElement("input");
                elementdivEmail.setAttribute("type", "text");
                elementdivEmail.setAttribute("value", "");
                elementdivEmail.setAttribute("id", "txtEmail" + i.toString());
                elementdivEmail.setAttribute("class", "form-control");
                divEmail.appendChild(elementdivEmail);
                divEmail.innerHTML += "</div></div>"
                foo.appendChild(divEmail);

                var divhr = document.createElement('div');
                divhr.className = 'col-md-12 col-sm-12 col-xs-12 form-wrapper form-group';
                var HR = document.createElement("HR");
                divhr.appendChild(HR);

                foo.appendChild(divhr);

            }
            if (document.getElementById("hfReceiveCustomerInfoSeparately").value.toLowerCase() == 'true')
                LoadInfoForLoginUser()
        }
        else {
            $("#divSingleInfo").hide();
            $("#divGroupingInfo").show();

        }

    });


    $(document).ready(function () {
     
        //document.getElementById('txtip').value=document.getElementById("hfIpForPos").value;
        document.getElementById("hfMinSession").value=1;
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

        toggleWeek = parseInt(document.getElementById("hfCountOfWeek").value);//تعداد هفته 
       
        if(toggleWeek===1)
            $("#divShowAfterWeek").hide();   


        
        $("#divDecscriptionforCreditpayment").hide();
        if (document.getElementById("hfAdmin").value == 'True')
            $("#divDecscriptionforCreditpayment").show();
        else
            $("#divDecscriptionforCreditpayment").hide();



        $("[id*=rdSelectYear] input").on("click", function () {

            var selectedValue = $(this).val();
            var selectedText = $(this).next().html();

            if ($(this).val() == "0") {

                $('#divAfterWeek').show();
                
                GetHallSansRecords($("#hfHallId").val(), 0);
            }
            else {


                $('#divAfterWeek').hide();
                GetHallSansRecords($("#hfHallId").val(), 0, true);
                
            }
        });

    });



    function GetHallSansInfo(tdObj, HallSportId, HallSansId, Discount, DiscountLevel, HallSansDateId, DayId, HasSessionReserve, HasPeriodicReserve, HasRangeReserve, SansName, StartDate, Price,CountRemaing) {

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

        document.getElementById("ddlCountTicket").options.length = 0;
        for (var i = 0; i < CountRemaing; i++) {
            $("#ddlCountTicket").append(
                $('<option></option>').val(i + 1).html(i + 1)
            );
        }


        var dayNamne = "";
        switch (DayId) {
            case 0:
                dayNamne = "شنبه";
                break;
            case 1:
                dayNamne = "یک شنبه";
                break;
            case 2:
                dayNamne = "دوشنبه";
                break;
            case 3:
                dayNamne = "سه شنبه";
                break;
            case 4:
                dayNamne = "چهارشنبه";
                break;
            case 5:
                dayNamne = "پنج شنبه";
                break;
            case 6:
                dayNamne = "جمعه";
        }


        $("#SansTimeSpan").html(dayNamne + ' : ' + StartDate + ' ساعت : ' + SansName);
        var PriceType = document.getElementById("HfPriceType").value;
        $("#PriceType").html(PriceType);
        document.getElementById("hfSiteDiscount").value = Discount;
        document.getElementById("hfDiscountType").value = DiscountLevel;

        let my_object = {};



        if ((($("#hfUserId").val().length == 0) || ($("#hfUserId").val().split('~')[1] == undefined)) || ($("#hfHasInstallmentPayment").val()) == "False" || HasSessionReserve || HasRangeReserve)
            $("#divInstallPayment").hide();
        else
            $("#divInstallPayment").show();





        // $("#spnCountSession").html(document.getElementById("hfMinSession").value);
        $("#spnCountSession").html(1);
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
                    $('input[name="PriceWithDiscount"]').val(PriceWithdiscount);
                }
                else if (discountType == "2")//تخفیف روی سانس
                {

                    var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                    $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '  ' + addComma(PriceWithdiscount.toString()));
                    $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                    $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                    $('input[name="PriceWithDiscount"]').val(PriceWithdiscount);
                
                }
                else if (discountType == "3")//تخفیف روی روز خاصی از سانس
                {

                
                    var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                    $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '  ' + addComma(PriceWithdiscount.toString()));
                    $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                    $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                    $('input[name="PriceWithDiscount"]').val(PriceWithdiscount);

                }
                else if (discountType == "4")//تخفیف روی روز تاریخ خاص
                {


                    var PriceWithdiscount = parseInt(NumPrice) - ((Sitediscount / 100) * parseInt(NumPrice));
                    $("#PriceSpan").html('<del>' + $('input[name=HallSansPriceSession]').val() + '</del>' + '  ' + addComma(PriceWithdiscount.toString()));
                    $("#TotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                    $("#EndTotalPriceSpan").html(addComma(((PriceWithdiscount * MinSession).toString()).toString()));
                    $('input[name="PriceWithDiscount"]').val(PriceWithdiscount);
                }
            }
            else {

                $("#PriceSpan").html(addComma(NumPrice.toString()));
                $("#TotalPriceSpan").html(addComma(((NumPrice * MinSession).toString()).toString()));
                $("#EndTotalPriceSpan").html(addComma(((NumPrice * MinSession).toString()).toString()));
                $('input[name="PriceWithDiscount"]').val($('input[name="HallSansPrice"]').val());//درصورتی که تخفیف  هم تعریف نشده بود قیمت پیش فرض در این متغیر ذخیره میشود تا در همه جا از یک متغییر مقدار قیمت خوانده شود
            }
            ////////////////////////محاسبه تخفیف عضویت
            //دفعه اول تعداد همان یک نفراست پس تخفیف روی کل فاکترر اعمال می شود
            //وقتی تخیف عضویت اعمال می شود فرض براین است که از تخفیف سایت بیشتر است پس بقیه تخفیف ها نادیده گرفته می شود و فقط تخفیف عضویت اعمال می شود
            var AmountwithSiteDiscount = $('#ddlCountTicket option:selected').text().replace(/,/g, '') * $('input[name="PriceWithDiscount"]').val().replace(/,/g, '');
            var AmountwithEncouragingMembership = $('#ddlCountTicket option:selected').text().replace(/,/g, '') * NumPrice; 

       
            var userinfo = document.getElementById("hfUserId").value.split("~");
            var i = {

                HallId: document.getElementById("hfHallId").value,
                HallSansDateId: HallSansDateId,
          
            };
       
            $.ajax({
                type: "POST",
                url: "/BuyTicketPlace.asmx/TS0006",
                data: JSON.stringify(i),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
              
                    if (document.getElementById("hfIsActiveEncouragingMembership").value.toLowerCase() == 'true' && userinfo[0].length > 0) {
                        var AmountWithDis = 0;
                        if (response.d.Type == "1") //درصدی
                            AmountWithDis = AmountwithEncouragingMembership - AmountwithEncouragingMembership * (response.d.Amount) / 100;
                        else
                            AmountWithDis = AmountwithEncouragingMembership - response.d.Amount;
                        $("#EndTotalPriceSpan").html('<del>' + addComma(AmountwithSiteDiscount.toString()).toString() + '</del>' + '  ' + addComma(AmountWithDis.toString()));
                        $("#divDescriptionDiscountRegister").show();
                    }
               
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
       
        
       
            /////////////////////////////////////////


            var $radios = $('input:radio[name=Session]');
            $radios.filter('[value=Manysession]').prop('checked', true);


            BasketId = BasketId + 1;
            my_object.BasketId = BasketId;
            my_object.ReserveMethod = 63;
            my_object.StartDate = $('input[name="HallSansDate"]').val();
            my_object.CountSession = 1;
            my_object.Price = $('#EndTotalPriceSpan').html();
            my_object.HallSansId = $('input[name="HallSansId"]').val();
            my_object.HallSansName = $('input[name="HallSansName"]').val();
            my_object.HallId = document.getElementById("hfHallId").value;
            my_object.HallSportId = $('input[name="HallSportId"]').val();
            my_object.DayId = $('input[name="HallSansDay"]').val();
            my_object.EndDate = $('input[name="HallSansDate"]').val();
            my_object.Periodic = 0;
            my_object.HallSansDate = $('input[name="HallSansDateId"]').val();

            Basket_array = [];
            Basket_array.push(my_object);



        }
        else {
            $("#divSession").hide();
            $("#divBasketBySession").hide();


        }
        LoadInfoForLoginUser();
        $('#divHallSans').hide();

        if (document.getElementById("hfAdmin").value == 'True') {

            $("#divLaw").hide();
            $("#SubmitForm").show();
            $("#BasketTicket").show();
        }
        else {
            var input = { HallId: document.getElementById("hfHallId").value };
            $.ajax({
                type: "POST",
                url: "/BuyTicketPlace.asmx/GetLawInfo",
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
                        $("#BasketTicket").show();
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
        }
        // $('#myModal').modal("show");

    }

    function load(url, callback) {
        var xhr;

        if (typeof XMLHttpRequest !== 'undefined') xhr = new XMLHttpRequest();
        else {
            var versions = ["MSXML2.XmlHttp.5.0",
                            "MSXML2.XmlHttp.4.0",
                            "MSXML2.XmlHttp.3.0",
                            "MSXML2.XmlHttp.2.0",
                            "Microsoft.XmlHttp"]

            for (var i = 0, len = versions.length; i < len; i++) {
                try {
                    xhr = new ActiveXObject(versions[i]);
                    break;
                }
                catch (e) { }
            } // end for
        }

        xhr.onreadystatechange = ensureReadiness;
        xhr.overrideMimeType('text/xml');
        function ensureReadiness() {
           
            if(xhr.readyState ===4 && xhr.status ===0)
            {
                $(".loader").hide();
                alert("شماره آی پی دستگاه کارت خوان صحیح نمی باشد .")
            }
            if (xhr.readyState < 4) {
                return;
            }

            if (xhr.status !== 200) {
                return;
            }
          
            // all is well  
            if (xhr.readyState === 4) {
                callback(xhr);
            }
        }
      
        xhr.open('GET', url, true);
        xhr.send('');
    }


    $(document).delegate("#BtnSubmit", "click", function () {
    
    
 


        var radios = document.getElementsByName('PrintType');

        var selected = 1; //کاربر فقط برای خودش خرید میکند ومانند رزرو بلیت کنسرت اجازه رزروبرای شخص دیگری را ندارد
        if (document.getElementById("hfAdmin").value == 'True')
            selected = 3;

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

        var CustomersInfo = "<root>";
        var CustomerCount = $('#ddlCountTicket option:selected').val();
        var CheckInfoISNULL = 1;
        var CheckExistMobile = 1;
        var CheckNationCode = 1;
        var Mobilelist = new Array();
        if ((document.getElementById("hfReceiveCustomerInfoSeparately").value.toLowerCase() == 'true') && CustomerCount>1)  // get info for each customer
            for (var i = 0; i < CustomerCount; i++) {

                var userinfo = document.getElementById("hfUserId").value.split("~");

                if ($("#txtName" + i.toString()).val() == "" || $("#txtLastName" + i.toString()).val() == "" || $("#TxtMobile" + i.toString()).val() == "" || $("#txtNationalCode" + i.toString()).val() == "" || ("" == $("#txtDesCreditpayment").val() && (document.getElementById("hfAdmin").value.toLowerCase() == 'true')))//|| "" == $("#txtEmail"+ i.toString()).val())
                {
                    CheckInfoISNULL = 0
                    break;
                }

                if (vmsNationalCode($("#txtNationalCode" + i.toString()).val()) == false) {
                    CheckNationCode=0
                    break;
                }

                if (i == 0) {
                    CustomersInfo += "<Item>" + "<UserId>" + userinfo[0] + "</UserId><CustomerName>" + $("#txtName" + i.toString()).val() + "</CustomerName><CustomerFamily>" + $("#txtLastName" + i.toString()).val() + "</CustomerFamily><CustomerMobile>" + $("#TxtMobile" + i.toString()).val().replace(/ /g, "") + "</CustomerMobile><CustomerNationalCode>" + $("#txtNationalCode" + i.toString()).val() + "</CustomerNationalCode><CustomerEmail>"+ $("#txtEmail" + i.toString()).val() + "</CustomerEmail></Item>";
                    Mobilelist.push($("#TxtMobile" + i.toString()).val())
                }
                else {
                    CustomersInfo += "<Item>" + "<UserId></UserId><CustomerName>" + $("#txtName" + i.toString()).val() + "</CustomerName><CustomerFamily>" + $("#txtLastName" + i.toString()).val() + "</CustomerFamily><CustomerMobile>" + $("#TxtMobile" + i.toString()).val().replace(/ /g, "") + "</CustomerMobile><CustomerNationalCode>" + $("#txtNationalCode" + i.toString()).val() + "</CustomerNationalCode><CustomerEmail>" + $("#txtEmail" + i.toString()).val() + "</CustomerEmail></Item>";
                    Mobilelist.push($("#TxtMobile" + i.toString()).val())
                }

                if (Mobilelist.filter(x => x == $("#TxtMobile" + i.toString()).val()).length > 1) {
                    CheckExistMobile = 0;
                    break;
                }

           
            }
        else {

            if ($("#txtName").val() == "" || $("#txtLastName").val() == "" || $("#TxtMobile").val() == "" || $("#txtNationalCode").val() == "" || ("" == $("#txtDesCreditpayment").val() && (document.getElementById("hfAdmin").value.toLowerCase() == 'true')))//|| "" == $("#txtEmail"+ i.toString()).val())
                CheckInfoISNULL = 0

            var userinfo = document.getElementById("hfUserId").value.split("~");

            if (vmsNationalCode($("#txtNationalCode").val()) == false) 
                CheckNationCode = 0

            CustomersInfo += "<Item>" + "<UserId>" + userinfo[0] + "</UserId><CustomerName>" + $("#txtName").val() + "</CustomerName><CustomerFamily>" + $("#txtLastName").val() + "</CustomerFamily><CustomerMobile>" + $("#TxtMobile").val().replace(/ /g, "") + "</CustomerMobile><CustomerNationalCode>" + $("#txtNationalCode").val() + "</CustomerNationalCode><CustomerEmail>" + $("#txtEmail").val() + "</CustomerEmail></Item>";
        
        }

        CustomersInfo += "</root>";
        if (CheckInfoISNULL == 0)
            alert("کاربر گرامی ،اطلاعات کادر های ستاره دار را به طور کامل وارد کنید . ");

        else if (CheckExistMobile == 0)
            alert("کاربر گرامی ،شماره موبایل وارد شده تکراری می باشد . ");

        else if (CheckNationCode == 0)
            alert("کاربر گرامی ،کد ملی وارد شده صحیح نمی باشد . ");
        else
        {
            alert($("#txtDesCreditpayment").val());
       

            var info = {
                BasketItem: Basket_array,
                Name: '',
                LastName: '',
                Mobile: '',
                NationalCode: '',
                Email: '',
                BuyStatusForMe: selected,
                PaymentType: $("#rdPeymentType input:checked").val() == undefined ? null : $("#rdPeymentType input:checked").val(),
                Captcha: $("#txtCaptcha").val(),
                PaymentId: $("#rdPayment input:checked").val() == undefined ? null : $("#rdPayment input:checked").val(),
                PrintType: printTypeWay,
                Admin: document.getElementById("hfAdmin").value,
                DiscountCode: $("#txtDiscount").val() == undefined ? null : $("#txtDiscount").val(),
                CreditPaymentDescription: $("#txtDesCreditpayment").val(),
                CountTicketForReserve: $('#ddlCountTicket option:selected').val() == undefined ? null : $('#ddlCountTicket option:selected').val(),
                CustomerInfo: CustomersInfo
            };
            $("#LoadingSave").show();

            $.ajax({
                type: "POST",
                url: "/BuyTicketPlace.asmx/TS00002",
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
                            else if (e.d.BankType == 6)
                            {
                               // var isSend=false;
                               // var infoinput = {
                                //    IdOrderPayment: e.d.IdOrderPayment,
                                //};
                                //var result=false;
                                //while (!result)
                                //{
                                   
                                //    $.ajax({
                                //        type: "POST",
                                //        url: "/BuyTicketPlace.asmx/CheckPayByPos",
                                //        data: JSON.stringify(infoinput),//postData, //JSON.stringify(data_array),
                                //        contentType: "application/json; charset=utf-8",
                                //        dataType: "json",
                                //        success: function (er) {
                                            
                                //            result=er.d;
                                          
                                //        },
                                //        failure: function (er) {
                                //            result=true;                                   
                                //                 $("#LoadingSave").hide()
                                //        },
                                //        error: function (er) {
                                //            result=true;          
                                //                $("#LoadingSave").hide()
                                //        }
                                //    });
                                //}

                                //window.location = e.d.Url;
                                $(".loader").show();
                                window.setInterval(function(){
                                  
                                    window.location = e.d.Url;
                                }, 30000);  //
                                //////////////////////////////////////////////////////
                                //load('http://' + $("#txtip").val() + '/manager.nuc?pid=80000000&command=00000001&param=' +
                                //   encodeURI('<cpml><command><purchase><amount>' + e.d.Param + '</amount><print>yes</print></purchase><response><status/><posinfo/><transdetails/></response></command></cpml>'),
                                //function (xhr) {
                                //    var xmlDoc = xhr.responseXML;
                                //    var data=xhr.responseText;
                                                                                    
                                //    var parser=new DOMParser();
                                //    var xmlDoc2=parser.parseFromString(data,"text/xml");
                                //    if(xmlDoc2.getElementsByTagName("success")[0].childNodes[0].nodeValue=='no')
                                //        window.location = e.d.Url+"&PosResult=0"
                                //    else
                                //    {
                                //        if(xmlDoc2.getElementsByTagName("rescode")[0].childNodes[0].nodeValue=='00')
                                //            window.location = e.d.Url+"&PosResult="+xmlDoc2.getElementsByTagName("rescode")[0].childNodes[0].nodeValue.toString();
                                //        else
                                //            window.location = e.d.Url+"&PosResult="+xmlDoc2.getElementsByTagName("rescode")[0].childNodes[0].nodeValue.toString();
                                            
                                //    }
                                    
                                //    //alert(xmlDoc.getElementsByTagName("success")[0]);
                                //    //alert(xmlDoc.getElementsByTagName("rrn")[0].childNodes[0].nodeValue);


                                //});
                               
                                ////////////////////////////////////////////////////////
                           
                            }
                            else
                                window.location = e.d.Url

                    }
                   
                    //if(!CorrectIp)
                    //{
                    //    $(".loader").hide();
                    //    alert("شماره آی پی دستگاه کارت خوان صحیح نمی باشد .")
                    //}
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
    var price = parseInt($("#TotalPriceSpan").text().replace(/,/g, ''));
        if ("" == $("#txtDiscount").val()) {

            alert("کد تخفیف را مشخص کنید")
            return null;
        }
        if ("APki2iYD05" != $("#txtDiscount").val()) {

            alert("کد تخفیف صحیح نمی باشد")
            return null;
        }
        
        var count = parseInt($('#ddlCountTicket option:selected').text().replace(/,/g, ''));
        if ('APki2iYD05' == $("#txtDiscount").val()) {
            alert(price.toString() + ' ' + count.toString());
            //$("#EndTotalPriceSpan").html(addComma(((price * count * 50 / 100).toString()).toString()));
            $("#EndTotalPriceSpan").html("<del>" + addComma((price * count).toString()) + "</del>  " + "  با کد تخفیف" + addComma((price * count * 50 / 100).toString()));
        }
            //$("#imgCheck").hide();
        //$("#ChInstallPayment").prop('checked', false);
        //$("#divInstallPaymentInfo").hide();
        ////$("#EndTotalPriceSpan0").html("");
        //// $("#ptotalPriceCaption0").html("");
        ////$("#totalPrice0Caption").html("");

        //if ("" == $("#txtDiscount").val()) {

        //    alert("کد تخفیف را مشخص کنید")
        //    return null;
        //}
        //alert(pCountSession);

        //var i = {

        //    HallId: document.getElementById("hfHallId").value,
        //    HallSansId: hSansId,
        //    Code: $("#txtDiscount").val(),
        //    Admin: document.getElementById("hfAdmin").value,
        //    HallSansDates: HallSansDateSelect,
        //    StartDate: pStartDate,
        //    CountSession: pCountSession,

        //};
        ////alert(i.HallId + ' ' + i.HallSansId + ' ' + i.Code + ' ' + i.Admin + '   HallSansDates' + i.HallSansDates + '   StartDate' +i.StartDate + '   ' +i.CountSession)

        //$.ajax({
        //    type: "POST",
        //    url: "/BuyTicketPlace.asmx/TS00055",
        //    data: JSON.stringify(i),
        //    contentType: "application/json; charset=utf-8",
        //    dataType: "json",
        //    success: function (response) {

        //        if (null != response.d.ErrorMessage && '' != response.d.ErrorMessage)
        //            alert(response.d.ErrorMessage)
        //        else {
        //            if (HallReserveMethod == 0) {
        //                var price = $("#EndTotalPriceSpan0").text();
        //                $('input[name="PriceWithoutDiscount"]').val(response.d.Price.toString());
        //                $("#EndTotalPriceSpan0").html("<del>" + price + "</del>  " + "  با کد تخفیف" + addComma(response.d.Price.toString()));

        //            }
        //            else if (HallReserveMethod == 1) {
        //                var price = $("#ptotalPriceCaption0").text();

        //                $('input[name="PriceWithoutDiscount"]').val(response.d.Price.toString());
        //                $("#ptotalPriceCaption0").html("  با کد تخفیف" + "<del>" + price + "</del>  " + addComma(response.d.Price.toString()));
        //            }
        //            else if (HallReserveMethod == 2) {
        //                var price = $("#totalPrice0Caption").text();
        //                $('input[name="PriceWithoutDiscount"]').val(response.d.Price.toString());

        //                $("#totalPrice0Caption").html("  با کد تخفیف" + "<del>" + price + "</del>  " + addComma(response.d.Price.toString()));

        //            }

        //            $("#imgCheck").show();
        //        }

        //    },
        //    error: function (jqXHR, exception) {

        //        var msg = '';
        //        if (jqXHR.status === 0) {
        //            msg = 'Not connect.\n Verify Network.';
        //        } else if (jqXHR.status == 404) {
        //            msg = 'Requested page not found. [404]';
        //        } else if (jqXHR.status == 500) {
        //            msg = 'Internal Server Error [500].';
        //        } else if (exception === 'parsererror') {
        //            msg = 'Requested JSON parse failed.';
        //        } else if (exception === 'timeout') {
        //            msg = 'Time out error.';
        //        } else if (exception === 'abort') {
        //            msg = 'Ajax request aborted.';
        //        } else {
        //            msg = 'Uncaught Error.\n' + jqXHR.responseText;
        //        }
        //        alert(msg);
        //    },
        //});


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
                url: "/BuyTicketPlace.asmx/TS00003",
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
            //GetHallSansRecords($("#hfHallId").val(), (CountClick) * 7);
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
            //GetHallSansRecords($("#hfHallId").val(), 7 * CountClick);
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
        document.getElementById('divLaw').style.display = 'none';
        $('#divHallSans').show();
        $("#BasketTicket").hide();
        $("#SubmitForm").hide();
    
    
        //$('#ddlCountTicket').val($(this).data('1')).trigger('change');
        $('#ddlCountTicket')
            .val('1')
            .trigger('change');

        $('#ddlCountTicket option[value=1]').attr('selected', 'selected');
    });

    function LoadInfoForLoginUser() {
        var selected = '1';
        if ($('input[type=radio][name=rbSelectUserForBuy]').length > 0)
            selected = $('input[type=radio][name=rbSelectUserForBuy]:checked').val();


        if ((document.getElementById("hfUserId").value.length > 0)) {

            $.ajax({
                type: "POST",
                url: "/BuyTicketPlace.asmx/GetLoginUserInfo",
                data: {},
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {

                    if (document.getElementById("hfReceiveCustomerInfoSeparately").value.toLowerCase() == 'true' && parseInt($('#ddlCountTicket option:selected').text().replace(/,/g, '')) > 1)//نیازی به ورود اطلاعات مشتری  برای تک تک بلیت ها باشد
                    {

                        if (response.d.Name != 'undefined')
                            $("#txtName0").val(response.d.Name)

                        if (response.d.LastName != 'undefined')
                            $("#txtLastName0").val(response.d.LastName)

                        if (response.d.Mobile != 'undefined')
                            document.getElementById("TxtMobile0").value = response.d.Mobile

                        if (response.d.NationalCode != 'undefined')
                            $("#txtNationalCode0").val(response.d.NationalCode)

                        if (response.d.Email != 'undefined')
                            $("#txtEmail0").val(response.d.Email)



                    }
                    else {
                        if (response.d.Name != 'undefined')
                            $("#txtName").val(response.d.Name)

                        if (response.d.LastName != 'undefined')
                            $("#txtLastName").val(response.d.LastName)

                        if (response.d.Mobile != 'undefined')
                            $("#TxtMobile").val(response.d.Mobile)

                        if (response.d.NationalCode != 'undefined')
                            $("#txtNationalCode").val(response.d.NationalCode)

                        if (response.d.Email != 'undefined')
                            $("#txtEmail").val(response.d.Email)

                    }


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
                    url: "/BuyTicketPlace.asmx/TSCheckInstallPayment",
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
                        hallsans += lst[j] + ',';
                    }

                }
                hallsans = hallsans.substring(0, hallsans.length - 1);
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
                    url: "/BuyTicketPlace.asmx/GetLawInfo",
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
