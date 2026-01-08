
var toggleWeek = 7;

function OnReportHall(s) {

    if (s === 0)
        toggleWeek = 7;
    else
        toggleWeek = 0;

    

    var HallId = chkCategoryHall.GetValue();
   
    if (HallId == null) {
        alert('لطفا سالن مورد نظر را انتخاب کنید .')
        return;
    }
  
   
    var i = {
        Id: HallId,
        Step: s,
        intputStartDate: document.getElementById('StartDate').value,
        intputEnddate: document.getElementById('EndDate').value ,
    };
   
    $.ajax({
        type: "POST",
        url: "/BuyTicketHall.asmx/GetHallSportForAdmin",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            
            OnSuccessHall(data, s);
        },
        failure: function (e) {
            alert(e.d), $("#LoadingChair").hide()
        },
        error: function (e) {
            alert(JSON.parse(e.responseText).Message), $("#LoadingChair").hide()
        }
    })

    function OnSuccessHall(e, s) {
       
        
        if (document.getElementById('StartDate').value=="")
            document.getElementById('StartDate').value = e.d["StartDate"];

        if (document.getElementById('EndDate').value=="")
             document.getElementById('EndDate').value = e.d["EndDate"];

        if (String(e.d["IsOk"]).toLowerCase()=='true') {

            document.getElementById('pnlinfo').style.display = 'block';
            $('#lblHallName').text(e.d["HallName"]);
            $('#lblSansTime').text(" از " + e.d["StartDate"].toString() + " تا " + e.d["EndDate"].toString());
            try {
                var input = $("#StartDate").val();

                var m = moment.from(input, 'fa', 'YYYY-MM-DD');

                if (m.isValid()) {
                    miladiStartDate = m.locale('en').format('YYYY-MM-DD');
                } else {
                    miladiStartDate = "input is not a jalali date"
                }

            }
            catch (e) {
                miladiStartDate = "input is not a date";
            }
          
            listDay = e;
            var t = "";

            if (e.d["ShowDateInfo"] == null) {
                $("#divShowAfterWeek").hide();
                $("#divHelper").hide();
                $("#divEmpty").show();
                $("#divEmpty").append("<p>سانس فعالی برای نمایش وجود ندارد.</p>")
            }
            else {

                $("#divEmpty").hide();
                $("#divshowChair").empty()
                t = (t = "<div ><div class='table-responsive'><table id='SansTime' class='table table-bordered table-sport'><thead><tr><th> زمان سانس </th>")

                for (j = 0; j < 7; j++)//ساخت هدر جدول
                {
                    var tomorrow = new Date(miladiStartDate.toString());
                    if (s == 0)
                        tomorrow.setDate(tomorrow.getDate() + j);
                    else
                        tomorrow.setDate(tomorrow.getDate() + s + j);
                    var persianDate = ToShamsi(null, tomorrow);
                    t = t + '<th>' + persianDate + '</th>';
                }
                t = t + '</tr></thead><tbody></tbody>'

                for (var a = 0; a < e.d["ShowDateInfo"].length; a++)//لیست سانس ها
                {

                    if (e.d["ShowDateInfo"][a].Discount.toString() !== "0" && e.d["ShowDateInfo"][a].DiscountLevel.toString() !== "1")
                        t = t + "<tr><th style='direction: ltr;text-align: right;' scope='row'><span id=spnDiscountSans  style='Color:white;direction:rtl;float:left;padding: 2px;background-color:red;border-radius: 15px;font-size: 11px;'>" + "تخفیف " + e.d["ShowDateInfo"][a].Discount.toString() + "%" + "</span>" + "  " + (e.d["ShowDateInfo"][a].Caption.length > 0 ? "(" + e.d["ShowDateInfo"][a].Caption + ")" : "") + e.d["ShowDateInfo"][a].Name + "</th>"
                    else
                        t = t + "<tr><th class='rotate' style='direction: ltr;text-align: right;width: 20%;' scope='row'><div class='row'><div class='col-md-6 col1' style='display:inline-block'>" +
                            "  " + (e.d["ShowDateInfo"][a].Caption.length > 0 ? "(" + e.d["ShowDateInfo"][a].Caption + ")" : "") + e.d["ShowDateInfo"][a].Name + "</div> <div style='display:inline-block' class='col-md-6'> <div>طرف قرارداد</div><div> کد ملی</div><div>تاریخ شروع</div><div>تاریخ پایان</div> <div>شماره تماس</div></div></div>" + "</th>"


                    for (var i = 0; i < e.d["ShowDateInfo"][a].HallSansDate.length; i++) {

                        t = t + " <td class='" + e.d["ShowDateInfo"][a].HallSansDate[i].ClassName + "' > <div>" + e.d["ShowDateInfo"][a].HallSansDate[i].Caption + "</div></td> "


                    }


                    t = t + '</tr>'


                }
                $("#divshowChair").append(t),
                    t = t + '</table></div></div>'

            }
        }
        else
        {
           
            alert('کاربر گرامی ،تاریخ های وارد شده معتبر نمی یاشد . دوره سانس از ' + e.d["StartDate"].toString() + ' تا ' + e.d["EndDate"].toString()+' می باشد ')
            
        }
    }


    var t = "";
    
    $("#divshowChair").empty()
    t = (t = "<div><div class='table-responsive'><table id='SansTime' class='table table-bordered table-sport'><thead><tr><th></th>")
    var today = $("#StartDate").val();
    var miladiStartDate = "";
    try {
        var input = $("#StartDate").val();
       
        var m = moment.from(input, 'fa', 'YYYY-MM-DD');
        
        if (m.isValid()) {
              miladiStartDate = m.locale('en').format('YYYY-MM-DD');
        } else {
            miladiStartDate = "input is not a jalali date"
        }

    }
    catch (e) {
        miladiStartDate = "input is not a date";
    }
    
    var d = new Date(miladiStartDate.toString());
   
    for (j = 0; j < 7; j++)//ساخت هدر جدول
    {
       
       
        var tomorrow = d;
        
        if (s == 0)
           tomorrow.setDate(tomorrow.getDate() + j);
        else
            tomorrow.setDate(tomorrow + s + j);
      
       
        var persianDate = ToShamsi(null, tomorrow);
        
        t = t + '<th>' + persianDate + '</th>';
    }
    t = t + '</tr></thead><tbody></tbody>'


    $("#divshowChair").append(t),
        t = t + '</table></div></div>'
}
$(document).ready(function () {
   // OnReportHall(0);
});

function GetAfterWeek(obj) {
    if (toggleWeek == 7) {
        $(obj).html("مشاهده هفته قبل");
        OnReportHall(toggleWeek);
    }
    else {
        $(obj).html("مشاهده هفته بعد");
        OnReportHall(toggleWeek);
    }
}