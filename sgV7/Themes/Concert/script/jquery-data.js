

var Price = 0;
var Tax = 0;
var lblTotalPrice = '';
var lblTicketPrice = '';
var lblRow = "";
var lblTicketPrice = "";
var lblChairNumer = "";
var lblChairType = '';
var lblChair = '';
var lblTax = '';
var lblDiscount = '';
var lblPriceWithDiscount = '';
var ChairRadif = '';
let BlockId = 0;
var EventDayId = 0;
var PriceWithDiscountTicket = 0;
var CustomersInfoChair = new Array;
var CustomersInfoLessChair = new Array;
let cachedJsonResponse = null;

if (document.getElementById("hfShowPrice").value.toLowerCase() == 'false') {

    $("#trMainRow").hide();
    $("#basket > tbody").find("tr:first").find("td:last").hide();
}

if (document.getElementById("hfculture").value.toLowerCase() == 'en-us') {
    lblTotalPrice = "Total Price";
    lblTicketPrice = "Ticket Price";
    lblRow = "Row";
    lblTicketPrice = "TicketPrice";
    lblChairNumer = "ChairNumebr";
    lblChairType = "ChairType";
    lblChair = "Chair";
    lblTax = "Tax";
    lblDiscount = "Discount";
    lblPriceWithDiscount = "PriceWithDiscount";

}
else {
    lblTotalPrice = " مبلغ کل ";
    lblTicketPrice = " مبلغ بلیت ";
    lblRow = " ردیف ";
    lblChairNumer = "شماره صندلی";
    lblChairType = "نوع صندلی";
    lblChair = " صندلی ";
    lblTax = "ارزش افزوده";
    lblDiscount = "تخفیف";
    lblPriceWithDiscount = "مبلغ با تخفیف";
}


if (document.getElementById("hfShowPrice").value.toLowerCase() == 'false') {
    $("#basket > tbody").find("tr:last").hide();
    $("#basket > tbody").find("tr:first").find("td:last").hide();
}

var tablesabad = $("#basket").html();

function ValidateEmail(inputText) {

    var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
    if (inputText.match(mailformat) && (inputText.length > 0))
        return true;
    else
        return false;

}
function ValidateMobile(inputText) {

    var regex = new RegExp("^(\\+98|0)?9\\d{9}$");
    var result = regex.test(cleanMobile(inputText));
    return result;

}
function GetRecords(e, t, a, f) {
    if (e != null)
        BlockId = e;
    if (t != null)
        EventDayId = t;

    //------------------ show div block for temp228 start----------------->
    if (document.getElementById("hfStepsWithoutModal") != undefined && document.getElementById("hfStepsWithoutModal").value.toLowerCase() == 'true' && ($('#plcblock').css('display') != 'none')) {
        $("#plcblock").css("display", "none");
        $("#PlcChair").css("display", "block");
    }
    else if (document.getElementById("hfSingleblock").value.toLowerCase() == 'true' && document.getElementById("hfStepWithModal") != undefined && document.getElementById("hfStepWithModal").value.toLowerCase() == 'true')
        $("#plcblock").css("display", "none");

    //------------------ show div block for temp228 start----------------->
    $("#blockImage").attr("src", ""), $("#TypeChair").html(""), $("#LoadingChair").show(), null != e ? (Block = e, Ev = t, es = a) : (e = Block, t = Ev, a = es);
    var i = {
        Id: e,
        ed: t,
        IdSelect: Seat,
        Admin: document.getElementById("hfAdmin").value,
    };

    if (a != null)
        $("#LbLBlock").html((a.toString() != "0") ? $(a).attr("title").split("\n")[0] : (f != undefined ? f.split("\n")[0] : $("#LbLBlock").html()));

    $.ajax({
        type: "POST",
        url: "/BuyTicket.asmx/TS0001",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: OnSuccess,
        failure: function (e) {
            alert(e.d), $("#LoadingChair").hide()
        },
        error: function (e) {
            alert(JSON.parse(e.responseText).Message), $("#LoadingChair").hide()
        }
    })

    if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'false')//نیازی به ورود اطلاعات مشتری  برای تک تک بلیت ها نباشد
        LoadInfoForLoginUser();
}
function OnSuccess(e) {

    if (!Boolean(e.d["Possibilityofactivitie"])) {

        $("#LoadingChair").hide();
        $("#myModal").modal("hide");
        alert("شما امکان رزرو ندارید")
        return;
    }
    var t = "";
    $("#divshowChair").empty(), $("#table-products > tbody").html("");
    for (var a = 0; a < e.d["ShowChairInfo"].length; a++) {

        t = (t = "<div class='row' t='caption' >") + "<div  class='seatRowHeaderR'>" + e.d["ShowChairInfo"][a].Name + "</div>";
        for (var i = 0; i < e.d["ShowChairInfo"][a].Chair.length; i++)

            Boolean(e.d["ShowChairInfo"][a].Chair[i].NoExist) ?
                (null != e.d["ShowChairInfo"][a].Chair[i].ChairID && DeleteChair(e.d["ShowChairInfo"][a].Chair[i].ChairID),
                    t = t + "<div   class='" + e.d["ShowChairInfo"][a].Chair[i].ClassName + "'" + (null == e.d["ShowChairInfo"][a].Chair[i].Price ? ""
                        : "title=' " + e.d["ShowChairInfo"][a].Chair[i].Price + " '") + ">"
                    + (null == e.d["ShowChairInfo"][a].Chair[i].ChairInRadif ? "" : e.d["ShowChairInfo"][a].Chair[i].ChairInRadif) + " </div>")
                : (t = t + "<div  t='" + e.d["ShowChairInfo"][a].Chair[i].ChairID + "'  dir='rtl' p='" + e.d["ShowChairInfo"][a].Chair[i].Price + "'  classname='" + e.d["ShowChairInfo"][a].Chair[i].ClassName + "'" + (-1 == $.inArray(e.d["ShowChairInfo"][a].Chair[i].ChairID.toString(), Seat) ? " class='ChairActive " + e.d["ShowChairInfo"][a].Chair[i].ClassName + "'" : "class='chairSelect'")
                    + " title='" + lblTicketPrice + ":" +
                    (document.getElementById("hfShowPrice").value.toLowerCase() == 'true' ? e.d["ShowChairInfo"][a].Chair[i].Price + " " + document.getElementById("HfPrice").value : "")
                    + "\r\n " + lblChairNumer + " :" + e.d["ShowChairInfo"][a].Chair[i].ChairInRadif + "\r\n " + lblRow + " :" + e.d["ShowChairInfo"][a].Chair[i].Radif + (e.d["ShowChairInfo"][a].Chair[i].ChairTypeName == "" ? "\r\n " + lblChairType + " :---" : "\r\n " + lblChairType + " :" + e.d["ShowChairInfo"][a].Chair[i].ChairTypeName) + "'>" + e.d["ShowChairInfo"][a].Chair[i].ChairInRadif + " </div>");

        t = t + "<div class='seatRowHeaderL'>" + e.d["ShowChairInfo"][a].Name + "</div></div>", $("#divshowChair").append(t), t = ""

    }

    for (var a = 0; a < e.d["Price"].length; a++) {

        if (Boolean(e.d["Price"][a].IsShowChair) || (Boolean(e.d["Price"][a].IsAdmin)))
            $("#TypeChair").html($("#TypeChair").html() + " <div class='col-md-12 col-sm-12 col-xs-12'> <div class='" + e.d["Price"][a].ClassName + " infoChair'></div>" + e.d["Price"][a].Price + "</div>");

    }

    $("#blockImage").attr("src", "/Upload/Concert/Block/" + e.d["BlockImageName"]);

    $("#LoadingChair").hide();
    if (document.getElementById("hfStepsWithoutModal") == undefined) {
        $("#myModal").modal({
            backdrop: 'static',
            keyboard: false,
            show: 'true'
        });
    }

}
$("#chLaw").change(function () {
    if ($(this).prop('checked')) {
        $("#SubmitForm").show();
    } else {
        $("#SubmitForm").hide();
    }
});

// یکبار دیتا را می‌گیریم و نگه می‌داریم
function getInfoCustomData() {
    return $.ajax({
        type: "POST",
        url: "/BuyTicket.asmx/TS0008",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false // مثل کد قبلی‌ات که sync بود
    }).responseText;
}
// فقط اجازه‌ی ورود عدد (بدون اعشار). اگر خواستی اعشار هم باشه بخش کامنت‌شده رو باز کن.
$(document).on('input', '[id^=txtPriceOfCar]', function () {
    let v = this.value;
    // فقط ارقام نگه دار
    v = v.replace(/\D/g, '');
    if (v !== this.value) {
        this.value = v;
    }
});
$(document).on('input', '[id^=txtNationalCode]', function () {
    let v = this.value;
    // فقط ارقام نگه دار
    v = v.replace(/\D/g, '');
    if (v !== this.value) {
        this.value = v;
    }
});
$(document).on('input', '[id^=txtMobile]', function () {
    let v = this.value;
    // فقط ارقام نگه دار
    v = v.replace(/\D/g, '');
    if (v !== this.value) {
        this.value = v;
    }
});
$(document).on('input', '[id^=txtNumberOfCar]', function () {
    let v = this.value;
    // فقط ارقام نگه دار
    v = v.replace(/\D/g, '');
    if (v !== this.value) {
        this.value = v;
    }
});
function getCachedJsonResponse() {
    if (cachedJsonResponse) return cachedJsonResponse;
    var jqxhrText = getInfoCustomData(); // همونه که تو قبلاً داشتی (سینک)
    cachedJsonResponse = JSON.parse(jqxhrText);
    return cachedJsonResponse;
}

function saveCurrentInfo(customerCount, infoCustom) {
    window.CustomersInfoChair = window.CustomersInfoChair || [];
    window.savedFiles = window.savedFiles || {};

    for (var i = 0; i < customerCount; i++) {
        for (var j = 0; j < infoCustom.length; j++) {
            var field = infoCustom[j];
            var fieldName = field.FieldName;
            var value = '';

            if (fieldName === 'ImageOfCarKart') {
                const input = document.getElementById("fileImageOfCarKart" + i);
                if (input && input.files && input.files[0]) {
                    window.savedFiles[i] = input.files[0]; // نگهداری فایل
                    value = input.files[0].name;
                } else {
                    // اگر پیش‌نمایش URL هست
                    value = $(`[data-customer-index="${i}"] img`).first().attr('src') || '';
                    value = $(`[data-customer-index="${i}"] img`).first().attr('src') || '';
                }
            } else if (fieldName === 'Sex') {
                value = $("input[name='gender" + i + "']:checked").val() || '';
            } else if (fieldName === 'NumberOfCar') {
                var part1 = $("#txtNumberOfCar" + i).val() || '';
                var part2 = $("#txtNumberOfCar_part2_" + i).val() || '';
                var letter = $("#ddlNumberOfCar_letter_" + i).val() || '';
                var part4 = $("#txtNumberOfCar_part4_" + i).val() || '';
                value = `${part1}-${part2}-${letter}-${part4}`;
            } else if (fieldName === 'TypeOfCar') {
                value = $("#ddlTypeOfCar" + i).val() || '';
            } else if (fieldName === 'CompanyOfCar') {
                value = $("#ddlCompanyOfCar" + i).val() || '';
            } else if (fieldName === 'ModelOfCar') {
                value = $("#ddlModelOfCar" + i).val() || '';
            }
            else if (fieldName === 'TypeOfSokht') {
                value = $("#ddlTypeOfSokht" + i).val() || '';
            }
            else {
                value = $("#txt" + fieldName + i).val() || '';


            }

            window.CustomersInfoChair[i * infoCustom.length + j] = value;
        }

        if ($("#txtCountChild").length) {
            window.CustomersInfoChair.push($("#txtCountChild").val());
        }
    }
}
function cleanMobile(value) {
    // تبدیل ارقام فارسی/عربی به لاتین
    const map = {
        '۰': '0', '۱': '1', '۲': '2', '۳': '3', '۴': '4', '۵': '5', '۶': '6', '۷': '7', '۸': '8', '۹': '9',
        '٠': '0', '١': '1', '٢': '2', '٣': '3', '٤': '4', '٥': '5', '٦': '6', '٧': '7', '٨': '8', '٩': '9'
    };
    value = value.replace(/[۰-۹٠-٩]/g, m => map[m] || m);
    // حذف همه فاصله‌ها
    return value.replace(/\s+/g, '');
}


function renderAllFields(i) {

    var jsonResponse = getCachedJsonResponse ? getCachedJsonResponse() : JSON.parse(getInfoCustomData());

    var foo = document.getElementById("divSingleInfo");
    // دقت کن اینجا innerHTML = '' نیست چون بیرونِ حلقه پاک می‌کنی

    for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {
        var field = jsonResponse.d["infocustom"][j];

        // گرفتن مقدار قبلی بر اساس i و j
        var x = (jsonResponse.d["infocustom"].length) * i + j;
        var itemvalue = (typeof window.CustomersInfoChair !== 'undefined') ? window.CustomersInfoChair[x] : null;

        // انتخاب نام نمایشی
        var lblname = ($("#hfculture").val().toLowerCase() === 'en-us') ? field.FieldName : field.UserShowText;

        if (field.FieldName !== 'Sex') {
            if (field.FieldName === 'NumberOfCar') {
                const row = {
                    IsMandatory: field.IsMandatory,
                    Description: field.Description,
                    UserShownText: lblname
                };
                const plateElem = buildNumberOfCarGrouping(row, itemvalue, i);
                foo.appendChild(plateElem);
            }
            else if (field.FieldName === 'TypeOfCar') {
                const row = {
                    IsMandatory: field.IsMandatory,
                    Description: field.Description,
                    UserShownText: lblname
                };
                const elem = buildTypeOfCarGrouping(row, itemvalue, i);
                foo.appendChild(elem);
            }
            else if (field.FieldName === 'TypeOfSokht') {
                const row = {
                    IsMandatory: field.IsMandatory,
                    Description: field.Description,
                    UserShownText: lblname
                };
                const elem = buildTypeOfSokht(row, itemvalue, i);
                foo.appendChild(elem);
            }
            else if (field.FieldName === 'CompanyOfCar') {
                const row = {
                    IsMandatory: field.IsMandatory,
                    Description: field.Description,
                    UserShownText: lblname
                };
                const elem = buildCompanyOfCarGrouping(row, itemvalue, i);
                foo.appendChild(elem);
            }
            else if (field.FieldName === 'ModelOfCar') {
                const row = {
                    IsMandatory: field.IsMandatory,
                    Description: field.Description,
                    UserShownText: lblname
                };
                const elem = buildModelOfCarGrouping(row, itemvalue, i);
                foo.appendChild(elem);
            }
            else if (field.FieldName === 'ImageOfCarKart') {
               
                const row = {
                    IsMandatory: field.IsMandatory,
                    Description: field.Description,
                    UserShownText: lblname
                };
                const elem = buildImageOfCarKartGrouping(row, itemvalue, i);
                foo.appendChild(elem);
            }
            else {
                var div = $("<div>", { class: 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper' });
                div.append("<span class='block'></span>");
                if (field.IsMandatory)
                    div.append("<span class='FB-Rq' style='color: Red'>*</span>");
                div.append("<span id='lbl" + field.FieldName + i + "'>" + lblname + "</span>");

                var input = $("<input>", {
                    type: 'text',
                    id: 'txt' + field.FieldName + i,
                    class: 'form-control',
                    value: itemvalue || ''
                });
                input.val(itemvalue || '');
                if (field.FieldName === 'CompanyPhone')
                    input.attr("onkeyup", "onlyNumber(this.id)");

                div.append(input);
                //  اضافه کردن توضیحات در صورت وجود
                if (field.Description && field.Description.trim() !== "") {
                    var desc = $("<span>", {
                        class: "text-muted",
                        style: "font-size:12px; display:block; margin-top:4px;"
                    }).html(field.Description);

                    div.append(desc);
                }
                foo.appendChild(div[0]);
            }
        } else {
            var div = $("<div>", { class: 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper' });
            div.append("<span class='block'></span>");
            if (field.IsMandatory)
                div.append("<span class='FB-Rq' style='color: Red'>*</span>");
            div.append("<span id='lbl" + field.FieldName + i + "'>" + lblname + "</span>");

            var divMan = $("<div>").append("<label for='male" + i + "'>مرد</label>");
            var male = $("<input>", {
                type: 'radio',
                value: '0',
                id: 'male' + i,
                name: 'gender' + i
            });
            if (itemvalue != undefined && itemvalue.toString() === "0")
                male.attr("checked", "checked");
            divMan.append(male);

            var divFemale = $("<div>").append("<label for='female" + i + "'>زن</label>");
            var female = $("<input>", {
                type: 'radio',
                value: '1',
                id: 'female' + i,
                name: 'gender' + i
            });
            if (itemvalue != undefined && itemvalue.toString() === "1")
                female.attr("checked", "checked");
            divFemale.append(female);

            div.append(divMan, divFemale);
            foo.appendChild(div[0]);
        }
    }

    // جداکننده آخر
    var divhr = $("<div>", { class: 'col-md-12 col-sm-12 col-xs-12 form-wrapper form-group' });
    divhr.append("<hr>");
    foo.appendChild(divhr[0]);
}
$(document).on('input', '[id^=txtPriceOfCar]', function () {
    const el = this;
    const oldValue = el.value;
    const selectionStart = el.selectionStart;

    // مقدار خام بدون غیررقمی
    const digitsOnly = oldValue.replace(/\D/g, '');

    // افزودن جداکننده هزارگان
    const formatted = digitsOnly.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    // حساب کردن تعداد رقم‌هایی که قبل از caret بودند
    const digitsBeforeCursor = oldValue.slice(0, selectionStart).replace(/\D/g, '').length;

    // تنظیم مقدار جدید
    el.value = formatted;

    // تعیین مکان‌نما جدید: رفتن تا جایی که همان تعداد رقم دیده شود
    let cnt = 0;
    let newPos = 0;
    for (let i = 0; i < formatted.length; i++) {
        if (/\d/.test(formatted[i])) {
            cnt++;
        }
        newPos = i + 1;
        if (cnt === digitsBeforeCursor) break;
    }
    // اگر از اول هیچ رقمی قبل نبوده، کرسر اول بمونه
    if (digitsBeforeCursor === 0) newPos = 0;

    // تنظیم selection (ایمن)
    el.setSelectionRange(newPos, newPos);
});
function parsePrice(str) {
    return parseInt(str.replace(/,/g, ''), 10) || 0;
}
function normalizeDigits(str) {
    if (!str || typeof str !== 'string') return str;
    const map = {
        '۰': '0', '۱': '1', '۲': '2', '۳': '3', '۴': '4', '۵': '5', '۶': '6', '۷': '7', '۸': '8', '۹': '9',
        '٠': '0', '١': '1', '٢': '2', '٣': '3', '٤': '4', '٥': '5', '٦': '6', '٧': '7', '٨': '8', '٩': '9'
    };
    return str.replace(/[۰-۹٠-٩]/g, m => map[m] || m);
}
$(document).on('input', '[id^=txtMobile]', function () {
    let raw = this.value;
    raw = normalizeDigits(raw);
    raw = raw.replace(/\D/g, ''); // فقط ارقام
    if (raw.length > 11) raw = raw.slice(0, 11); // حداکثر 11 رقم

    // فرمت ساده برای نمایش: 0912 345 6789
    let formatted = raw;
    if (raw.length > 4 && raw.length <= 7) {
        formatted = raw.slice(0, 4) + ' ' + raw.slice(4);
    } else if (raw.length > 7) {
        formatted = raw.slice(0, 4) + ' ' + raw.slice(4, 7) + ' ' + raw.slice(7);
    }
    this.value = formatted;
});

// اعتبارسنجی هنگام خروج از فیلد
$(document).on('blur', '[id^=txtMobile]', function () {
    let v = normalizeDigits(this.value).replace(/\s+/g, '');
    const pattern = /^09\d{9}$/; // 11 رقم، شروع با 09

    // پاک کردن خطا قبلی
    $(this).removeClass('input-error');
    $(this).next('.mobile-error').remove();

    if (!pattern.test(v)) {
        $(this).addClass('input-error');
        $(this).after("<div class='mobile-error' style='color:red;font-size:12px;margin-top:2px;'>فرمت موبایل معتبر نیست. مثال صحیح: 09123456789</div>");
    }
});
function getPersianYear() {
    const dtf = new Intl.DateTimeFormat('fa-IR-u-ca-persian', { year: 'numeric' });
    const parts = dtf.formatToParts(new Date());
    const yearPart = parts.find(p => p.type === 'year');
    if (yearPart && yearPart.value) {
        const normalized = normalizeDigits(yearPart.value);
        const parsed = parseInt(normalized, 10);
        if (!isNaN(parsed)) return parsed;
    }
    // اگر به هر دلیلی نشد، به عنوان fallback سال گریگوری می‌دن
    return new Date().getFullYear();
}

function buildNumberOfCarGrouping(row, previousValue, index) {
    const userType = 'NumberOfCar';
    const container = document.createElement('div');
    container.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';

    // بلوک و ستاره اجباری
    container.innerHTML = "<span class='block'></span>";
    if (Boolean(row.IsMandatory)) {
        container.innerHTML += "<span class='FB-Rq' style='color: Red'>*</span>";
    }

    // برچسب
    const lbl = document.createElement('span');
    lbl.id = 'lbl' + userType + index;
    lbl.textContent = row.UserShownText || userType;
    container.appendChild(lbl);

    // ساختار پلاک
    const plateWrapper = document.createElement('div');
    plateWrapper.className = 'plate-container';
    plateWrapper.style.display = 'flex';
    plateWrapper.style.alignItems = 'center';
    plateWrapper.style.gap = '5px';
    plateWrapper.style.direction = 'rtl';

    // بخش "ایران" و دو رقم اول
    const leftDiv = document.createElement('div');
    const iranSpan = document.createElement('span');
    iranSpan.textContent = 'ایران';
    leftDiv.appendChild(iranSpan);

    const part1 = document.createElement('input');
    part1.type = 'text';
    part1.maxLength = 2;
    part1.placeholder = '11';
    part1.className = 'plate-part';
    part1.style.width = '30px';
    part1.style.textAlign = 'center';
    part1.id = 'txt' + userType + index;
    leftDiv.appendChild(part1);
    plateWrapper.appendChild(leftDiv);

    // سه رقم وسط
    const part2 = document.createElement('input');
    part2.type = 'text';
    part2.maxLength = 3;
    part2.placeholder = '123';
    part2.className = 'plate-part';
    part2.style.width = '50px';
    part2.style.textAlign = 'center';
    part2.id = 'txt' + userType + '_part2_' + index;
    plateWrapper.appendChild(part2);

    // حرف
    const letterSelect = document.createElement('select');
    letterSelect.className = 'plate-part';
    letterSelect.style.width = '50px';
    letterSelect.style.textAlign = 'center';
    letterSelect.id = 'ddl' + userType + '_letter_' + index;
    const letters = ['الف', 'ب', 'پ', 'ت', 'ث', 'ج', 'چ', 'ح', 'خ', 'د', 'ذ', 'ر', 'ز', 'ژ', 'س', 'ش', 'ص', 'ض', 'ط', 'ظ', 'ع', 'غ', 'ف', 'ق', 'ک', 'گ', 'ل', 'م', 'ن', 'و', 'ه', 'ی'];
    letters.forEach(l => {
        const opt = document.createElement('option');
        opt.value = l;
        opt.textContent = l;
        letterSelect.appendChild(opt);
    });
    plateWrapper.appendChild(letterSelect);

    // دو رقم انتهایی
    const part4 = document.createElement('input');
    part4.type = 'text';
    part4.maxLength = 2;
    part4.placeholder = '99';
    part4.className = 'plate-part';
    part4.style.width = '40px';
    part4.style.textAlign = 'center';
    part4.id = 'txt' + userType + '_part4_' + index;
    plateWrapper.appendChild(part4);

    // مقدار قبلی اگر موجود بود پُر کن (پشتیبانی از رشته یا آبجکت)
    if (previousValue) {
        if (typeof previousValue === 'string') {
            // فرض قالب: "11-123-ب-99" یا جداکننده‌های مشابه
            const parts = previousValue.split(/[-_،\s]/);
            if (parts[0]) part1.value = parts[0];
            if (parts[1]) part2.value = parts[1];
            if (parts[2]) letterSelect.value = parts[2];
            if (parts[3]) part4.value = parts[3];
        } else if (typeof previousValue === 'object') {
            if (previousValue.part1) part1.value = previousValue.part1;
            if (previousValue.part2) part2.value = previousValue.part2;
            if (previousValue.letter) letterSelect.value = previousValue.letter;
            if (previousValue.part4) part4.value = previousValue.part4;
        }
    }

    container.appendChild(plateWrapper);
    if (row.Description && row.Description.trim() !== "") {
        var $desc = $("<span>", {
            class: "text-muted",
            css: {
                fontSize: "12px",
                display: "block",
                marginTop: "4px"
            }
        }).html(row.Description);

        container.appendChild($desc[0]); 
    }
    return container;
}
function buildTypeOfCarGrouping(row, previousValue, index) {

    var userType = 'TypeOfCar';
    var $container = $("<div>", {
        class: "col-md-6 col-sm-6 col-xs-12 form-group form-wrapper"
    });

    $container.append("<span class='block'></span>");
    if (Boolean(row.IsMandatory)) {
        $container.append("<span class='FB-Rq' style='color: Red'>*</span>");
    }

    var lblText = row.UserShownText || userType;
    var $label = $("<span>", { id: 'lbl' + userType }).text(lblText);
    $container.append($label);

    var $select = $("<select>", {
        id: 'ddl' + userType + index,
        class: "form-control"
    });

    $select.append($("<option>", { value: "" }).text("لطفاً انتخاب کنید"));
    $container.append($select); // ابتدا select را اضافه کن تا بعد از پر شدن نمایش داده شود

    $.ajax({
        url: "/BuyTicket.asmx/GetTypeOfCarOptions",
        method: "POST",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,  // غیرهمزمان
        success: function (data) {
            var options = data.d;
            options.forEach(function (item) {
                var $option = $("<option>", { value: item.Id }).text(item.Desc);
                $select.append($option);
            });
            if (previousValue) {
                $select.val(previousValue);
            }
        },
        error: function () {
            console.error("خطا در دریافت گزینه‌های نوع خودرو");
        }
    });
    //  توضیحات
   
    if (row.Description && row.Description.trim() !== "") {
        var desc = document.createElement("span");
        desc.className = "text-muted";
        desc.style.fontSize = "12px";
        desc.style.display = "block";
        desc.style.marginTop = "4px";
        desc.innerHTML = row.Description;
        $container[0].appendChild(desc);
    }
    return $container[0]; // برمی‌گرداند HTMLElement خام
}
function buildTypeOfSokht(row, previousValue, index) {

    var userType = 'TypeOfSokht';
    var $container = $("<div>", {
        class: "col-md-6 col-sm-6 col-xs-12 form-group form-wrapper"
    });

    $container.append("<span class='block'></span>");
    if (Boolean(row.IsMandatory)) {
        $container.append("<span class='FB-Rq' style='color: Red'>*</span>");
    }

    var lblText = row.UserShownText || userType;
    var $label = $("<span>", { id: 'lbl' + userType }).text(lblText);
    $container.append($label);

    var $select = $("<select>", {
        id: 'ddl' + userType + index,
        class: "form-control"
    });

    $select.append($("<option>", { value: "" }).text("لطفاً انتخاب کنید"));
    $container.append($select); // ابتدا select را اضافه کن تا بعد از پر شدن نمایش داده شود

    $.ajax({
        url: "/BuyTicket.asmx/GetTypeOfSokht",
        method: "POST",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,  // غیرهمزمان
        success: function (data) {
            var options = data.d;
            options.forEach(function (item) {
                var $option = $("<option>", { value: item.Id }).text(item.Desc);
                $select.append($option);
            });
            if (previousValue) {
                $select.val(previousValue);
            }
        },
        error: function () {
            console.error("خطا در دریافت گزینه‌های نوع سوخت");
        }
    });
    //  توضیحات
    if (row.Description && row.Description.trim() !== "") {
        var desc = document.createElement("span");
        desc.className = "text-muted";
        desc.style.fontSize = "12px";
        desc.style.display = "block";
        desc.style.marginTop = "4px";
        desc.innerHTML = row.Description;
        $container[0].appendChild(desc);
    }

    return $container[0]; // برمی‌گرداند HTMLElement خام
}

function buildCompanyOfCarGrouping(row, previousValue, index) {
    var userType = 'CompanyOfCar';
    var $container = $("<div>", {
        class: "col-md-6 col-sm-6 col-xs-12 form-group form-wrapper"
    });

    $container.append("<span class='block'></span>");
    if (Boolean(row.IsMandatory)) {
        $container.append("<span class='FB-Rq' style='color: Red'>*</span>");
    }

    var lblText = row.UserShownText || userType;
    var $label = $("<span>", { id: 'lbl' + userType }).text(lblText);
    $container.append($label);

    var $select = $("<select>", {
        id: 'ddl' + userType + index,
        class: "form-control"
    });

    $select.append($("<option>", { value: "" }).text("لطفاً انتخاب کنید"));
    $container.append($select); // اول اضافه کن تا UI ناپایدار نشه

    $.ajax({
        url: "/BuyTicket.asmx/GetCompanyOfCarOptions",
        method: "POST",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (data) {
            var options = data.d;
            options.forEach(function (item) {
                var $option = $("<option>", { value: item.Id }).text(item.Desc);
                $select.append($option);
            });
            if (previousValue) {
                $select.val(previousValue);
            }
        },
        error: function () {
            console.error("خطا در دریافت گزینه‌های شرکت خودرو");
        }
    });
    //  توضیحات
    if (row.Description && row.Description.trim() !== "") {
        var desc = document.createElement("span");
        desc.className = "text-muted";
        desc.style.fontSize = "12px";
        desc.style.display = "block";
        desc.style.marginTop = "4px";
        desc.innerHTML = row.Description;
        $container[0].appendChild(desc);
    }

    return $container[0];
}
function buildModelOfCarGrouping(row, previousValue, index) {
    var userType = 'ModelOfCar';
    var $container = $("<div>", {
        class: "col-md-6 col-sm-6 col-xs-12 form-group form-wrapper"
    });

    $container.append("<span class='block'></span>");
    if (Boolean(row.IsMandatory)) {
        $container.append("<span class='FB-Rq' style='color: Red'>*</span>");
    }

    var lblText = row.UserShownText || userType;
    var $label = $("<span>", { id: 'lbl' + userType }).text(lblText);
    $container.append($label);

    var $select = $("<select>", {
        id: 'ddl' + userType + index,
        name: 'ddl' + userType + index,
        class: "form-control"
    });

    // گزینه پیش‌فرض
    $select.append($("<option>", { value: "" }).text("انتخاب کنید"));

    // سال‌ها از ۲۰ سال قبل تا سال جاری (فارسی)
    var currentYear = getPersianYear();

    for (var year = currentYear - 20; year <= currentYear; year++) {
        var $opt = $("<option>", { value: year }).text(year);
        $select.append($opt);
    }

    // مقدار قبلی اگر بود ست کن
    if (previousValue !== undefined && previousValue !== null && previousValue !== "") {
        $select.val(previousValue);
    }

    $container.append($select);
    //  توضیحات
    if (row.Description && row.Description.trim() !== "") {
        var desc = document.createElement("span");
        desc.className = "text-muted";
        desc.style.fontSize = "12px";
        desc.style.display = "block";
        desc.style.marginTop = "4px";
        desc.innerHTML = row.Description;
        $container[0].appendChild(desc);
    }
    return $container[0];
}
// هر بار فایل عوض شد، در savedFiles ذخیره‌ش کن
$(document).on('change', '[id^=fileImageOfCarKart]', function () {
    const parts = this.id.split('_');
    const index = parts[1]; // فرض بر اینه id مثل fileImageOfCarKart_0 است
    if (!window.savedFiles) window.savedFiles = {};
    if (this.files && this.files[0]) {
        window.savedFiles[index] = this.files[0];
    }
});
function buildImageOfCarKartGrouping(row, previousValue, index) {
    var userType = 'ImageOfCarKart';
    var $container = $("<div>", {
        class: "col-md-6 col-sm-6 col-xs-12 form-group form-wrapper"
    });
    
    $container.append("<span class='block'></span>");
    if (Boolean(row.IsMandatory)) {
        $container.append("<span class='FB-Rq' style='color: Red'>*</span>");
    }

    var lblText = row.UserShownText || userType;
    var $label = $("<span>", { id: 'lbl' + userType }).text(lblText);
    $container.append($label);

    // ورودی فایل
    var $input = $("<input>", {
        type: "file",
        id: 'file' + userType + index,
        name: 'file' + userType + index,
        class: "form-control",
        accept: "image/*"
    });
    $container.append($input);
   
    if (row.Description && row.Description.trim() !== "") {
        var $desc = $("<span>", {
            class: "text-muted",
            css: {
                fontSize: "12px",
                display: "block",
                marginTop: "4px"
            }
        }).html(row.Description);
        $container.append($desc);
    }

    return $container[0];
}
function restoreSavedFiles(count) {
    if (!window.savedFiles) return;
    for (var i = 0; i < count; i++) {
        const file = window.savedFiles[i];
        if (!file) continue;
        const input = document.getElementById("fileImageOfCarKart" + i);
        if (input) {
            const dt = new DataTransfer();
            dt.items.add(file);
            input.files = dt.files;
        }
    }
}
function GetRecordsLessChair(e, t, a, f) {

    // alert($(a).length)
    BlockId = e;

    if ($(a).length > 0 && parseInt($(a).attr('title').split(':')[1].replace(")", "")) == 1) {
        $("#LoadingChair").show(),
            $("#block").hide(),
            (Block = e, Ev = t, es = a);

        if (document.getElementById("hfAdmin").value == 'True') {

            $("#divLaw").hide();

        }
        if ($("#plcblock").length > 0)
            $("#plcblock").hide()

        var lesschiarInfo = {
            eId: document.getElementById("hfEvent").value,
            edId: Ev,
            bIdless: e,
        };
        var i = {
            Id: e,
            HallIsLessChair: document.getElementById("hfHallIsLessChair").value,
            EventId: document.getElementById("hfEvent").value,
            EventDayId: Ev,
            Chaircount: $('#drpTicketCount option:selected').val()
        };

        if ($('#SelectedBlockForLessChair').length > 0) {
            var item = $(a).attr('title').split(/\n/);
            $('#SelectedBlockForLessChair').text("میز انتخابی شما : " + item.toString().split(',')[0].split(')')[0].split('(')[0]);
            $('#SelectedBlockForLessChair').addClass("alert alert-info");
        }


        $.ajax({
            type: "POST",
            url: "/BuyTicket.asmx/TS0004",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                var Dropdown = $("#drpPriceTicket");
                Dropdown.find('option').remove();

                $.each(response.d, function (index, item) {
                    if (index == 0)
                        CalculatorPrice(1, item.Name.replace(/,/g, ''))

                    Dropdown.append(
                        $('<option></option>').val(item.Id).html(item.Name)
                    );

                });

                $("#LoadingChair").hide()
                $("#DescriptionChair").hide();
                //////////////////////////////////////////

                $.ajax({
                    type: "POST",
                    url: "/BuyTicket.asmx/TSCheckUserGroupAccess",
                    data: JSON.stringify(lesschiarInfo),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        if (response.d) {

                            $.ajax({
                                type: "POST",
                                url: "/BuyTicket.asmx/GetLawInfo",
                                data: {},
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                success: function (response) {
                                    if (response.d.length > 0) {
                                        $("#divLaw").show();
                                        $("#divLawinfo").html(response.d);
                                        if ($("#step1") != undefined) {
                                            if ($("#chLaw").length > 0 && $("#chLaw").prop('checked')) {
                                                $("#SubmitForm").show();
                                            }
                                            else
                                                $("#SubmitForm").hide();
                                        }
                                    }
                                    else
                                        $("#SubmitForm").hide();
                                    $("#LessChairUserGroupAccess").hide();
                                }
                                //else {
                                //    $("#divLaw").hide();
                                //    $("#SubmitForm").show();
                                //    $("#LessChairUserGroupAccess").hide();
                                //}

                                //}
                            });


                        }
                        else {
                            $("#SubmitForm").hide();
                            $("#LessChairUserGroupAccess").show();

                        }



                    },
                    error: function () {
                        alert("Failed to load data");
                        $("#LoadingChair").hide()
                    }
                });

                ///////////////////////////////////////


            },
            error: function () {
                alert("Failed to load data");
                $("#LoadingChair").hide()
            }
        });
        //if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'false')//نیازی به ورود اطلاعات مشتری  برای تک تک بلیت ها نباشد
        //LoadInfoForLoginUser();
    }
    else {

        $("#LoadingChair").show(),
            $("#block").hide(),
            (Block = e, Ev = t, es = a);

        if (document.getElementById("hfAdmin").value == 'True') {

            $("#divLaw").hide();

        }
        if ($("#plcblock").length > 0)
            $("#plcblock").hide()

        var lesschiarInfo = {
            eId: document.getElementById("hfEvent").value,
            edId: Ev,
            bIdless: e,
        };
        var i = {
            Id: e,
            HallIsLessChair: document.getElementById("hfHallIsLessChair").value,
            EventId: document.getElementById("hfEvent").value,
            EventDayId: Ev,
            Chaircount: $('#drpTicketCount option:selected').val()
        };

        $.ajax({
            type: "POST",
            url: "/BuyTicket.asmx/TS0004",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                var Dropdown = $("#drpPriceTicket");
                Dropdown.find('option').remove();

                $.each(response.d, function (index, item) {
                    if (index == 0)
                        CalculatorPrice(1, item.Name.replace(/,/g, ''))

                    Dropdown.append(
                        $('<option></option>').val(item.Id).html(item.Name)
                    );

                });

                $("#LoadingChair").hide()
                $("#DescriptionChair").hide();
                //////////////////////////////////////////

                $.ajax({
                    type: "POST",
                    url: "/BuyTicket.asmx/TSCheckUserGroupAccess",
                    data: JSON.stringify(lesschiarInfo),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        if (response.d) {
                            if ($("#divLaw").length > 0) {
                                $.ajax({
                                    type: "POST",
                                    url: "/BuyTicket.asmx/GetLawInfo",
                                    data: {},
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    success: function (response) {
                                        if (response.d.length > 0) {
                                            $("#divLaw").show();
                                            $("#divLawinfo").html(response.d);
                                            if ($("#step1") != undefined) {
                                                if ($("#chLaw").length > 0 && $("#chLaw").prop('checked')) {
                                                    $("#SubmitForm").show();
                                                }
                                                else
                                                    $("#SubmitForm").hide();
                                            }
                                        }
                                        else {
                                            $("#divLaw").hide();
                                            $("#SubmitForm").show();
                                            $("#LessChairUserGroupAccess").hide();
                                        }
                                    }
                                    //else {
                                    //    $("#divLaw").hide();
                                    //    $("#SubmitForm").show();
                                    //    $("#LessChairUserGroupAccess").hide();
                                    //}

                                    //}
                                });
                            }
                            else {
                                $("#divLaw").hide();
                                $("#SubmitForm").show();
                            }

                        }
                        else {
                            $("#SubmitForm").hide();
                            $("#LessChairUserGroupAccess").show();

                        }



                    },
                    error: function () {
                        alert("Failed to load data");
                        $("#LoadingChair").hide()
                    }
                });

                ///////////////////////////////////////


            },
            error: function () {
                alert("Failed to load data");
                $("#LoadingChair").hide()
            }
        });
        //if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'false')//نیازی به ورود اطلاعات مشتری  برای تک تک بلیت ها نباشد

        //LoadInfoForLoginUser();

    }
    if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true') {
        $("#divSingleInfo").show();
        $("#divGroupingInfo").hide();
        renderAllFields(0);
        ////////////////////////////////////////////////////////دریافت لیست فیلد های ثبت نام///////////////////////////////////////////////////////
        //$("#divSingleInfo").show();
        //$("#divGroupingInfo").hide();
        //var foo = document.getElementById("divSingleInfo");
        //foo.innerHTML = '';

        //    for (var i = 0; i < 1; i++) {

        //        var jqxhr = $.ajax({
        //            type: "POST",
        //            url: "/BuyTicket.asmx/TS0008",
        //            data: {},
        //            contentType: "application/json; charset=utf-8",
        //            dataType: "json",
        //            global: false,
        //            async: false,
        //            success: function (data) {
        //                return data;
        //            }
        //        });
        //        var jsonResponse = JSON.parse(jqxhr.responseText);

        //        for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {

        //            if (jsonResponse.d["infocustom"][j].FieldName !== 'Sex') {

        //                ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //                var x = (jsonResponse.d["infocustom"].length) * i + j;
        //                itemvalue = CustomersInfoChair[x];
        //                ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //                if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
        //                    lblname = jsonResponse.d["infocustom"][j].FieldName;
        //                else
        //                    lblname = jsonResponse.d["infocustom"][j].UserShowText;

        //                var div = document.createElement('div');
        //                div.innerHTML = "<span class='block'></span>";
        //                if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory))
        //                    div.innerHTML += "<span class='FB-Rq' style = 'color: Red' >*</span>";

        //                div.innerHTML += "<span id='lbl" + jsonResponse.d["infocustom"][j].FieldName + i.toString() + "'>" + lblname + "</span>";
        //                div.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';
        //                var element = document.createElement("input");
        //                element.setAttribute("type", "text");
        //                if (itemvalue != undefined)
        //                    element.setAttribute("value", itemvalue);
        //                else
        //                    element.setAttribute("value", "");
        //                element.setAttribute("id", "txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString());
        //                element.setAttribute("class", "form-control");
        //                if (jsonResponse.d["infocustom"][j].FieldName == 'CompanyPhone')
        //                    element.setAttribute("onkeyup", "onlyNumber(this.id)");
        //                div.appendChild(element);
        //                div.innerHTML += "</div>"
        //                foo.appendChild(div);

        //            }
        //            else {
        //                ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //                var x = (jsonResponse.d["infocustom"].length) * i + j;
        //                itemvalue = CustomersInfoChair[x];
        //                ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //                if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
        //                    lblname = jsonResponse.d["infocustom"][j].FieldName;
        //                else
        //                    lblname = jsonResponse.d["infocustom"][j].UserShowText;

        //                var div = document.createElement('div');
        //                div.innerHTML = "<span class='block'></span>";
        //                if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory))
        //                    div.innerHTML += "<span class='FB-Rq' style = 'color: Red' >*</span>";

        //                div.innerHTML += "<span id='lbl" + jsonResponse.d["infocustom"][j].FieldName + i.toString() + "'>" + lblname + "</span>";
        //                div.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';
        //                var divman = document.createElement('div');
        //                divman.innerHTML = "<label for='male" + i.toString() + "'>مرد</label>";
        //                var element = document.createElement("input");
        //                element.setAttribute("type", "radio");
        //                element.setAttribute("value", "0");
        //                element.setAttribute("id", "male" + i.toString());
        //                element.setAttribute("name", "gender" + i.toString());
        //                if (itemvalue != undefined && itemvalue.toString() == "0")
        //                    element.setAttribute("checked", "checked");
        //                divman.appendChild(element);
        //                div.appendChild(divman);
        //                var divfemale = document.createElement('div');
        //                divfemale.innerHTML = "<label for='female" + i.toString() + "'>زن</label>";
        //                var element = document.createElement("input");
        //                element.setAttribute("type", "radio");
        //                element.setAttribute("value", "1");
        //                element.setAttribute("id", "female" + i.toString());
        //                element.setAttribute("name", "gender" + i.toString());
        //                if (itemvalue != undefined && itemvalue.toString() == "1")
        //                    element.setAttribute("checked", "checked");
        //                divfemale.appendChild(element);
        //                div.appendChild(divfemale);
        //                div.innerHTML += "</div>";
        //                foo.appendChild(div);

        //            }


        //        }
        //        var divhr = document.createElement('div');
        //        divhr.className = 'col-md-12 col-sm-12 col-xs-12 form-wrapper form-group';
        //        var HR = document.createElement("HR");
        //        divhr.appendChild(HR);
        //        foo.appendChild(divhr);
        //        ////////////////////////////////////////////////////////دریافت لیست فیلد های ثبت نام///////////////////////////////////////////////////////
        //    }
    }

}

function CalculatorPrice(Count, PriceChair) {

    var splitter = document.getElementById("inpSpilitterMoney").value;
    var PriceWithoutSpiliter = PriceChair.replace(splitter, '');
    Price = parseFloat(persianToEnglish(PriceWithoutSpiliter)) * Count;

    if (document.getElementById("hfHasTax").value.toLowerCase() == 'true') {
        $('#trTax').show();
        let TaxRait = document.getElementById("hfTax").value;
        let PriceWithTax = Math.round(parseFloat(Price.toString()) + (parseFloat(Price.toString()) * parseFloat(TaxRait.toString().replace("/", ".")) / 100));


        $("#divDiscount").html("<div style='background-color: #a4b1b1;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;' >" + lblTicketPrice + " : <span style='text-align: left;float: left;padding-left: 10px;'>" + addComma(Price.toString()) + " " + document.getElementById("HfPrice").value + "</span></div><div style='background-color: #939e9d;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;'>" + lblTax + "  : <span style='text-align: left;float: left;padding-left: 10px;'> " + addComma((parseFloat(Price.toString()) * parseFloat(TaxRait.toString().replace("/", ".")) / 100).toString()) + " " + document.getElementById("HfPrice").value + "</span></div><div style='background-color: #73c183;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;'>" + lblTotalPrice + ": <span style='text-align: left;float: left;padding-left: 10px;'>" + addComma(PriceWithTax.toString()) + " " + document.getElementById("HfPrice").value + "</span></div>");
    }
    else {

        if ($("#step1") != undefined) {
            $("#divDiscount").html("<div>" + "<span>" + addComma(((Price).toString()).toString()) + " " + document.getElementById("HfPrice").value + "</span></div>");
        }
        else
            $("#divDiscount").html("<div style='background-color: #a4b1b1;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;' >" + lblTicketPrice + " : <span style='text-align: left;float: left;padding-left: 10px;'>" + addComma(((Price).toString()).toString()) + " " + document.getElementById("HfPrice").value + "</span></div>");
    }



}


$(document).delegate("#drpPriceTicket", "change", function () {

    var splitter = document.getElementById("inpSpilitterMoney").value;
    CalculatorPrice($('#drpTicketCount option:selected').val(), $('#drpPriceTicket option:selected').text().replace(splitter, ''))
});
$(document).delegate("#drpTicketCount", "change", function () {

    CustomersInfoLessChair = [];
    var Childerncount = 0;
    if ($("#txtCountChild").val() != undefined)
        Childerncount = $("#txtCountChild").val();

    var CustomerCount = 0;
    CustomerCount = $('#drpTicketCount option:selected').val();
    var splitter = document.getElementById("inpSpilitterMoney").value;
    var i = {
        Id: BlockId,
        HallIsLessChair: document.getElementById("hfHallIsLessChair").value,
        EventId: document.getElementById("hfEvent").value,
        EventDayId: Ev,
        Chaircount: $('#drpTicketCount option:selected').val()
    };

    $.ajax({
        type: "POST",
        url: "/BuyTicket.asmx/TS0004",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {

            var Dropdown = $("#drpPriceTicket");
            Dropdown.find('option').remove();

            $.each(response.d, function (index, item) {
                if (index == 0)
                    CalculatorPrice($('#drpTicketCount option:selected').val(), item.Name.replace(/,/g, ''))

                Dropdown.append(
                    $('<option></option>').val(item.Id).html(item.Name)
                );

            });
        }
    });

    CalculatorPrice($('#drpTicketCount option:selected').val(), $('#drpPriceTicket option:selected').text().replace(splitter, ''))

    if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true') {
        var newCount = parseInt($(this).val(), 10) || 1;
        var CustomerCount = newCount; // همین برداشت جدید
        document.getElementById("divGroupingInfo").innerHTML = '';
        $("#divSingleInfo").show();
        $("#divGroupingInfo").hide();
        ///////////////////////////////////////دریافت مشخصات///////////////////////////////////////
        // گرفتن مشخصات (یک‌بار)
        var jsonResponse = getCachedJsonResponse();
        var infoCustom = jsonResponse.d["infocustom"];

        // حفظ مقدار قبلی اگر قبلاً رندر شده
        var prevCount = window.currentCustomerCount || 0;

        if (prevCount > 0) {
            saveCurrentInfo(prevCount, infoCustom);
        }

        // پاک کردن و رندر دوباره با حفظ قبلی‌ها
        var foo = document.getElementById("divSingleInfo");
        foo.innerHTML = '';

        for (var i = 0; i < newCount; i++) {
            renderAllFields(i); // این تابع از CustomersInfoChair مقدار قبلی می‌گیره
        }
        restoreSavedFiles(newCount);
        // به‌روزرسانی شمارنده
        window.currentCustomerCount = newCount;

        //if ($("#hfSingleOrGroupInfo").val().toLowerCase() === 'true') {
        LoadInfoForLoginUser();
        //}
        //var jqxhr = $.ajax({
        //    type: "POST",
        //    url: "/BuyTicket.asmx/TS0008",
        //    data: {},
        //    contentType: "application/json; charset=utf-8",
        //    dataType: "json",
        //    global: false,
        //    async: false,
        //    success: function (data) {
        //        return data;
        //    }
        //});
        //var jsonResponse = JSON.parse(jqxhr.responseText);

        //for (var i = 0; i < CustomerCount; i++) {


        //    for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {


        //        if (jsonResponse.d["infocustom"][j].FieldName !== 'Sex') {
        //                  CustomersInfoLessChair.push($("#txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString()).val());
        //        }
        //        else {
        //                 CustomersInfoLessChair.push($("input[type='radio'][name='gender" + i.toString() + "']:checked").val());
        //        }

        //    }
        //    if ($("#txtCountChild").val() != undefined)
        //        CustomersInfoLessChair.push(Childerncount);
        //}

        //var foo = document.getElementById("divSingleInfo");
        //foo.innerHTML = '';
        //for (var i = 0; i < CustomerCount; i++) {

        //    var lblname = '';
        //    var lblFamily = '';
        //    var lblNationcode = '';
        //    var lblmobile = '';
        //    var lblEmail = '';
        //    if (document.getElementById("hfculture").value.toLowerCase() == 'en-us') {
        //        lblFamily = "Last Name";
        //        lblname = "Name";
        //        lblNationcode = "National Code";
        //        lblmobile = "Mobile";
        //        lblEmail = "Email";
        //    }
        //    else {
        //        lblFamily = "نام خانوادگی";
        //        lblname = "نام";
        //        lblNationcode = "کد ملی ";
        //        lblmobile = "تلفن همراه";
        //        lblEmail = "ایمیل";
        //    }

        //    for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {
        //        var itemvalue = '';
        //        if (jsonResponse.d["infocustom"][j].FieldName !== 'Sex') {

        //            ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //            var x = (jsonResponse.d["infocustom"].length) * i + j;
        //            itemvalue = CustomersInfoLessChair[x];

        //            ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
        //                lblname = jsonResponse.d["infocustom"][j].FieldName;
        //            else
        //                lblname = jsonResponse.d["infocustom"][j].UserShowText;

        //            var div = document.createElement('div');
        //            div.innerHTML = "<span class='block'></span>";
        //            if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory))
        //                div.innerHTML += "<span class='FB-Rq' style = 'color: Red' >*</span>";

        //            div.innerHTML += "<span id='lbl" + jsonResponse.d["infocustom"][j].FieldName + i.toString() + "'>" + lblname + "</span>";
        //            div.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';
        //            var element = document.createElement("input");
        //            element.setAttribute("type", "text");
        //            if (itemvalue != undefined)
        //                element.setAttribute("value", itemvalue);
        //            else
        //                element.setAttribute("value", "");
        //            element.setAttribute("id", "txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString());
        //            element.setAttribute("class", "form-control");
        //            if (jsonResponse.d["infocustom"][j].FieldName == 'CompanyPhone')
        //                element.setAttribute("onkeyup", "onlyNumber(this.id)");
        //            div.appendChild(element);
        //            div.innerHTML += "</div>"
        //            foo.appendChild(div);

        //        }
        //        else {
        //            ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //            var x = (jsonResponse.d["infocustom"].length) * i + j;
        //            itemvalue = CustomersInfoLessChair[x];
        //            ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
        //            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
        //                lblname = jsonResponse.d["infocustom"][j].FieldName;
        //            else
        //                lblname = jsonResponse.d["infocustom"][j].UserShowText;

        //            var div = document.createElement('div');
        //            div.innerHTML = "<span class='block'></span>";
        //            if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory))
        //                div.innerHTML += "<span class='FB-Rq' style = 'color: Red' >*</span>";

        //            div.innerHTML += "<span id='lbl" + jsonResponse.d["infocustom"][j].FieldName + i.toString() + "'>" + lblname + "</span>";
        //            div.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';
        //            var divman = document.createElement('div');
        //            divman.innerHTML = "<label for='male" + i.toString() + "'>مرد</label>";
        //            var element = document.createElement("input");
        //            element.setAttribute("type", "radio");
        //            element.setAttribute("value", "0");
        //            element.setAttribute("id", "male" + i.toString());
        //            element.setAttribute("name", "gender" + i.toString());
        //            if (itemvalue != undefined && itemvalue.toString() == "0")
        //                element.setAttribute("checked", "checked");
        //            divman.appendChild(element);
        //            div.appendChild(divman);
        //            var divfemale = document.createElement('div');
        //            divfemale.innerHTML = "<label for='female" + i.toString() + "'>زن</label>";
        //            var element = document.createElement("input");
        //            element.setAttribute("type", "radio");
        //            element.setAttribute("value", "1");
        //            element.setAttribute("id", "female" + i.toString());
        //            element.setAttribute("name", "gender" + i.toString());
        //            if (itemvalue != undefined && itemvalue.toString() == "1")
        //                element.setAttribute("checked", "checked");
        //            divfemale.appendChild(element);
        //            div.appendChild(divfemale);
        //            div.innerHTML += "</div>";
        //            foo.appendChild(div);

        //        }


        //    }

        //    var divhr = document.createElement('div');
        //    divhr.className = 'col-md-12 col-sm-12 col-xs-12 form-wrapper form-group';
        //    var HR = document.createElement("HR");
        //    divhr.appendChild(HR);

        //    foo.appendChild(divhr);

        //}
        //if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true')
        //    LoadInfoForLoginUser()
    }

    else {
        $("#divSingleInfo").hide();
        $("#divGroupingInfo").show();

    }




});


$(function () {


    var radios = $("[id*=rdPeymentType] input[type=radio]");
    radios.change(function () {

        if ($(this).val() == "1") {
            $("#divBank").show();
            $("#divDecscriptionforCreditpayment").hide();
            $("#divShowWalletAccount").hide();

        }

        else if ($(this).val() == "2") {
            $("#divBank").hide();
            $("#divDecscriptionforCreditpayment").show();
            $("#divShowWalletAccount").hide();
        }
        else if ($(this).val() == "7") {
            $("#divBank").hide();
            $("#divShowWalletAccount").show();
        }
        else {
            $("#divBank").hide();
            $("#divDecscriptionforCreditpayment").hide();
            $("#divShowWalletAccount").hide();
        }

    });
});



function addComma(e) {

    var splitter = document.getElementById("inpSpilitterMoney").value;
    for (var t = new RegExp("(-?[0-9]+)([0-9]{3})"); t.test(e);) e = e.replace(t, "$1" + splitter + "$2");
    return e
}

function DeleteChair(e) {///////////////////////////////////////////////////////



    let PriceWithTax = 0;
    Seat = jQuery.grep(Seat, function (t) {
        return t != e
    });
    if (document.getElementById("hfHasTax").value.toLowerCase() == 'true') {
        var splitter = document.getElementById("inpSpilitterMoney").value;
        Price -= parseInt($("#RowBasket" + e).find(".Price").html().replace(splitter, "").split(" ")[0]);
        Tax = document.getElementById("hfTax").value;
        PriceWithTax = parseFloat(Price.toString()) + (parseFloat(Price.toString()) * parseFloat(Tax.toString().replace("/", ".")) / 100);
        $("#totalPriceCaption").html(lblTicketPrice + "(" + document.getElementById("HfPrice").value + ")");
        $("#totalPrice").html(addComma(Price.toString()));
        $("#TaxCaption").html(lblTax + "(" + document.getElementById("HfPrice").value + ")");
        $("#TaxAmount").html(addComma(parseFloat(Price * parseFloat(Tax.toString().replace("/", ".")) / 100).toString()));
        $('#trPricewithTax').show();
        $("#totalPriceCaptionWithTax").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");
        $("#totalPriceWithTax").html(addComma(PriceWithTax.toString()));
    }
    else {
        var splitter = document.getElementById("inpSpilitterMoney").value;
        Price -= parseInt($("#RowBasket" + e).find(".Price").html().replace(splitter, "").split(" ")[0]);
        $("#totalPriceCaption").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");
        $("#totalPrice").html(addComma(Price.toString()));
    }
    $("#RowBasket" + e).remove();

    if ($("#select-chair__receipt-item--span").html() != undefined)
        $("#select-chair__receipt-item--span").html(Seat.length)

    if ($("#select-chair__receipt-item--span--price").html() != undefined)
        $("#select-chair__receipt-item--span--price").html(Price.toString() + ' ' + document.getElementById("HfPrice").value)
}

function postRefId(e) {
    var t = document.createElement("form");
    t.setAttribute("method", "POST"), t.setAttribute("action", "https://bpm.shaparak.ir/pgwchannel/startpay.mellat"), t.setAttribute("target", "_self");
    var a = document.createElement("input");
    a.setAttribute("name", "RefId"), a.setAttribute("value", e), t.appendChild(a), document.body.appendChild(t), t.submit(), document.body.removeChild(t)
}

function postEghtesadNovin(url, param) {

    var t = document.createElement("form");
    t.setAttribute("method", "POST");
    t.setAttribute("action", url);
    t.setAttribute("target", "_self");

    var token = document.createElement("input");
    token.setAttribute("name", "token");
    token.setAttribute("value", param);
    t.appendChild(token);

    var languge = document.createElement("input");
    languge.setAttribute("name", "language");
    languge.setAttribute("value", "fa");
    t.appendChild(languge);

    document.body.appendChild(t),
        t.submit(),
        document.body.removeChild(t)

}
function postBankSaman(param, url) {

    var t = document.createElement("form");
    t.setAttribute("method", "POST");
    t.setAttribute("action", url);
    t.setAttribute("target", "_self");

    var token = document.createElement("input");
    token.setAttribute("name", "Token");
    token.setAttribute("value", param);
    t.appendChild(token);


    document.body.appendChild(t),
        t.submit(),
        document.body.removeChild(t)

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
var Block = 0,
    Ev = 0,
    es = "",
    Seat = new Array
    , DiscountCode = Array;
// SeatSelectted = new Array
$("#SubmitForm").hide();



function CaptchaClick(th) {


    var e = Math.floor(1001 * Math.random() + 1);
    $(th).attr("src", "/GenerateCaptcha.ashx?c=" + e.toString())


}


$(document).delegate("#SubmitBasket", "click", function () {

    $("#Loadingpage").show();
    if ($("#spnStep") != undefined && ($('#SubmitForm').length > 0)) {
        $("#spnStep").addClass("steps-progress-line s4")
        //var result = [];
        //ChairRadif.split(',').forEach(function (item) {
        //    if (result.indexOf(item) < 0) {
        //        result.push(item);
        //    }
        //});
        //alert(result)

    }
    if ($("#lblCountTicketBasket") != undefined && ($('#lblCountTicketBasket').length > 0)) {
        $("#lblCountTicketBasket").html(Seat.length)
    }

    var rnd = Math.floor(1001 * Math.random() + 1);

    $("#Framegoogle").hide();
    var basketError = '';
    var SingleChair = '';
    var MaxSelectChair = '';
    var lblname = '';
    var lblFamily = '';
    var lblNationcode = '';
    var lblmobile = '';
    var lblEmail = '';
    var EmailError = '';

    if (document.getElementById("hfculture").value.toLowerCase() == 'en-us') {
        basketError = "The cart is empty. Please select a chair.";
        SingleChair = "The chairs of your choice create a single chair ";
        MaxSelectChair = "Maximum number of tickets selected per purchase : ";
        lblFamily = "Last Name";
        lblname = "Name";
        lblNationcode = "National Code";
        lblmobile = "Mobile";
        lblEmail = "Email";
        EmailError = "The email address is invalid";
    }
    else {
        basketError = "سبد خرید خالی است. لطفا صندلی را انتخاب کنید.";
        SingleChair = "صندلی‌های انتخابی شما باعث ایجاد صندلی تکی شده است";
        MaxSelectChair = "حداکثر تعداد بلیت انتخابی در هر بار خرید : ";
        lblFamily = "نام خانوادگی";
        lblname = "نام";
        lblNationcode = "کد ملی ";
        lblmobile = "تلفن همراه";
        lblEmail = "ایمیل";
        EmailError = "فرمت ایمیل وارد شده معتبر نمی باشد";
    }

    var e = !0;
    0 == Seat.length && (e = !1, alert(basketError))

        , (document.getElementById("hfAdmin").value == 'False') && (Seat.length > parseInt(document.getElementById("hfCount").value)) && (e = !1, alert(MaxSelectChair + document.getElementById("hfCount").value))//+ " عدد است."

        , 1 == e && document.getElementById("hfOneChairRestrictions").value.toLowerCase() == 'true' && (jQuery.each(Seat, function (t, a) {
            var i = $("[t=" + a + "]"),
                t = i.parent().children().index(i);
            if (i.parent().children().eq(t - 1).attr("class").indexOf("ChairActive") >= 0) {
                var r = i.parent().children().eq(t - 2).attr("class");
                if (r.indexOf("ChairActive") < 0 || void 0 === r) return e = !1, !1
            } if (i.parent().children().eq(t + 1).attr("class").indexOf("ChairActive") >= 0) {
                var n = i.parent().children().eq(t + 2).attr("class");
                if (n.indexOf("ChairActive") < 0 || void 0 === n) return e = !1, !1
            }
        }), 0 == e && alert(SingleChair))
        , 1 == e && ($("#BasketTicket").show(), $("#myModal").modal("hide"), $("#block").hide())
    //, 1 == e && ($("#SubmitForm").show(), $("#BasketTicket").show(), $("#myModal").modal("hide"), $("#block").hide())

    if (e == 1) {

        if ($("#Img_Captcha").attr("src") == "" || $("#Img_Captcha").attr("src") == undefined)
            $("#Img_Captcha").attr("src", "/GenerateCaptcha.ashx?c=" + rnd.toString());

        if ($("#totalPrice").html() != '')
            $("#btnedit").show();


        if (Seat.length > 0 && (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true')) {

            $("#divSingleInfo").show();
            $("#divGroupingInfo").hide();
            var SeatRang = new Array();
            SeatRang = Seat;
            SeatRang.sort(function (a, b) {
                return a - b;
            });


            var foo = document.getElementById("divSingleInfo");
            foo.innerHTML = '';


            for (var i = 0; i < Seat.length; i++) {

                // var htmlsdsds = SeatSelectted[i].split("\n");
                var divRowCaption = document.createElement('div');
                //divRowCaption.innerHTML = "<span>" + htmlsdsds[2] + ' ' + htmlsdsds[1] + "</div>";
                divRowCaption.innerHTML = "<span>" + lblRow + $(".SeatSelected" + Seat[i].toString() + "_1").html() + lblChair + $(".SeatSelected" + Seat[i].toString() + "_2").html() + "</div>";
                divRowCaption.className = 'col-md-12 col-sm-12 col-xs-12 form-group form-wrapper';
                divRowCaption.innerHTML += "</div>"
                foo.appendChild(divRowCaption);

                ////////////////////////////////////////////////////////دریافت لیست فیلد های ثبت نام///////////////////////////////////////////////////////
                var jqxhr = $.ajax({
                    type: "POST",
                    url: "/BuyTicket.asmx/TS0008",
                    data: {},
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    global: false,
                    async: false,
                    success: function (data) {
                        return data;
                    }
                });
                var jsonResponse = JSON.parse(jqxhr.responseText);

                for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {

                    if (jsonResponse.d["infocustom"][j].FieldName !== 'Sex') {

                        ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
                        var x = (jsonResponse.d["infocustom"].length) * i + j;
                        itemvalue = CustomersInfoChair[x];
                        ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
                        if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                            lblname = jsonResponse.d["infocustom"][j].FieldName;
                        else
                            lblname = jsonResponse.d["infocustom"][j].UserShowText;

                        var div = document.createElement('div');
                        div.innerHTML = "<span class='block'></span>";
                        if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory))
                            div.innerHTML += "<span class='FB-Rq' style = 'color: Red' >*</span>";

                        div.innerHTML += "<span id='lbl" + jsonResponse.d["infocustom"][j].FieldName + i.toString() + "'>" + lblname + "</span>";
                        div.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';
                        var element = document.createElement("input");
                        element.setAttribute("type", "text");
                        if (itemvalue != undefined)
                            element.setAttribute("value", itemvalue);
                        else
                            element.setAttribute("value", "");
                        element.setAttribute("id", "txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString());
                        element.setAttribute("class", "form-control");
                        if (jsonResponse.d["infocustom"][j].FieldName == 'CompanyPhone')
                            element.setAttribute("onkeyup", "onlyNumber(this.id)");
                        div.appendChild(element);
                        div.innerHTML += "</div>"
                        foo.appendChild(div);

                    }
                    else {
                        ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
                        var x = (jsonResponse.d["infocustom"].length) * i + j;
                        itemvalue = CustomersInfoChair[x];
                        ///////////////////////گرفتن مشخصاتی که قبلا وارد شده //////////////////
                        if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                            lblname = jsonResponse.d["infocustom"][j].FieldName;
                        else
                            lblname = jsonResponse.d["infocustom"][j].UserShowText;

                        var div = document.createElement('div');
                        div.innerHTML = "<span class='block'></span>";
                        if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory))
                            div.innerHTML += "<span class='FB-Rq' style = 'color: Red' >*</span>";

                        div.innerHTML += "<span id='lbl" + jsonResponse.d["infocustom"][j].FieldName + i.toString() + "'>" + lblname + "</span>";
                        div.className = 'col-md-6 col-sm-6 col-xs-12 form-group form-wrapper';
                        var divman = document.createElement('div');
                        divman.innerHTML = "<label for='male" + i.toString() + "'>مرد</label>";
                        var element = document.createElement("input");
                        element.setAttribute("type", "radio");
                        element.setAttribute("value", "0");
                        element.setAttribute("id", "male" + i.toString());
                        element.setAttribute("name", "gender" + i.toString());
                        if (itemvalue != undefined && itemvalue.toString() == "0")
                            element.setAttribute("checked", "checked");
                        divman.appendChild(element);
                        div.appendChild(divman);
                        var divfemale = document.createElement('div');
                        divfemale.innerHTML = "<label for='female" + i.toString() + "'>زن</label>";
                        var element = document.createElement("input");
                        element.setAttribute("type", "radio");
                        element.setAttribute("value", "1");
                        element.setAttribute("id", "female" + i.toString());
                        element.setAttribute("name", "gender" + i.toString());
                        if (itemvalue != undefined && itemvalue.toString() == "1")
                            element.setAttribute("checked", "checked");
                        divfemale.appendChild(element);
                        div.appendChild(divfemale);
                        div.innerHTML += "</div>";
                        foo.appendChild(div);

                    }


                }
                ////////////////////////////////////////////////////////دریافت لیست فیلد های ثبت نام///////////////////////////////////////////////////////

                var divhr = document.createElement('div');
                divhr.className = 'col-md-12 col-sm-12 col-xs-12 form-wrapper form-group';
                var HR = document.createElement("HR");
                divhr.appendChild(HR);

                foo.appendChild(divhr);

            }

            if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'false')
                LoadInfoForLoginUser()
        }
        else {

            $("#divSingleInfo").hide();
            $("#divGroupingInfo").show();

        }
        if ($("#step1") != undefined && ($('#SubmitForm').css('display') != 'none')) {
            //("#step1").removeClass("active");
            // $("#step2").removeClass("active");
            $("#step3").addClass("active");
            $("#pnlBlock").css("display", "none");

        }

        ///////////////////////////////////////محاسبه تخفیف به ازای تعداد بلیت//////////////////
        if (document.getElementById("hfHasDicountByCountTicket").value.toLowerCase() == 'true') {

            var chairSeat = "<r>";
            for (var i = 0; i < Seat.length; i++) {
                chairSeat += "<it><id>" + Seat[i] + "</id></it>";
            }
            chairSeat += "</r>";

            var i = {
                EventId: document.getElementById("hfEvent").value,
                BId: BlockId,
                EDId: EventDayId,
                CountTicket: Seat.length,
                ChairList: chairSeat
            };

            $.ajax({
                type: "POST",
                url: "/BuyTicket.asmx/TS0007",
                data: JSON.stringify(i),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function (index, item) {

                        PriceWithDiscountTicket = parseFloat(item.PriceWithDiscount);
                        let TaxRait = document.getElementById("hfTax").value;

                        if (PriceWithDiscountTicket > 0) {
                            $('#trdiscount').show();
                            $("#totalPriceWithdiscountCaption").html(item.DiscountCaption + "(" + document.getElementById("HfPrice").value + ")");
                            $("#totalPriceWithdiscount").html(addComma(item.Discount.toString()));
                            if (document.getElementById("hfHasTax").value.toLowerCase() == 'true') {
                                var tax = $("#TaxAmount").html().replace(',', '');
                                var TaxAmount = parseFloat(PriceWithDiscountTicket * parseFloat(TaxRait.toString().replace("/", ".")) / 100);
                                $("#TaxAmount").html(addComma(TaxAmount.toString()));
                                PriceWithDiscountTicket += parseFloat(TaxAmount);
                                $("#totalPriceWithTax").html(addComma(PriceWithDiscountTicket.toString()));
                                $("#trPricewithTax").show();
                                $("#totalPriceCaptionWithTax").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");
                            }
                            else {
                                $("#trPriceTotal").show();
                                $("#endtotalPrice").html(addComma(PriceWithDiscountTicket.toString()));
                                $("#endtotalPriceCaption").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");


                            }


                        }
                        else {
                            $('#trdiscount').hide();
                        }

                    });

                },
                error: function () {

                }
            });

        }
        ///////////////////////////////////////محاسبه تخفیف به ازای تعداد بلیت//////////////////
        ///////////////////////////////////////محاسبه تخفیف به ازای گروه کاربری//////////////////
        var chairSeat = "<r>";
        for (var i = 0; i < Seat.length; i++) {
            chairSeat += "<it><id>" + Seat[i] + "</id></it>";
        }
        chairSeat += "</r>";

        var i = {
            EventId: document.getElementById("hfEvent").value,
            BId: BlockId,
            EDId: EventDayId,
            CountTicket: Seat.length,
            ChairList: chairSeat
        };

        $.ajax({
            type: "POST",
            url: "/BuyTicket.asmx/TS0009",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                $.each(response.d, function (index, item) {

                    PriceWithDiscountTicket = parseFloat(item.PriceWithDiscount);
                    let TaxRait = document.getElementById("hfTax").value;

                    if (item.Discount > 0) {
                        $('#trdiscount').show();
                        $("#totalPrice").html(addComma(item.Price.toString()));
                        $("#totalPriceWithdiscountCaption").html(item.DiscountCaption + "(درصد)");
                        $("#totalPriceWithdiscount").html(addComma(item.Discount.toString()));
                        if (document.getElementById("hfHasTax").value.toLowerCase() == 'true') {
                            var tax = $("#TaxAmount").html().replace(',', '');
                            var TaxAmount = parseFloat(PriceWithDiscountTicket * parseFloat(TaxRait.toString().replace("/", ".")) / 100);
                            $("#TaxAmount").html(addComma(TaxAmount.toString()));
                            PriceWithDiscountTicket += parseFloat(TaxAmount);
                            $("#totalPriceWithTax").html(addComma(PriceWithDiscountTicket.toString()));
                            $("#trPricewithTax").show();
                            $("#totalPriceCaptionWithTax").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");
                        }
                        else {
                            $("#trPriceTotal").show();
                            $("#endtotalPrice").html(addComma(PriceWithDiscountTicket.toString()));
                            $("#endtotalPriceCaption").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");


                        }


                    }
                    else {
                        $('#trdiscount').hide();
                    }

                });

            },
            error: function () {
                alert('ffffffffffff')
            }
        });


        ///////////////////////////////////////محاسبه تخفیف به ازای تعداد بلیت//////////////////

        if ($("#divLaw").length > 0) {
            $.ajax({
                type: "POST",
                url: "/BuyTicket.asmx/GetLawInfo",
                data: {},
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d.length > 0) {
                        $("#divLaw").show();
                        $("#divLawinfo").html(response.d);
                        if ($("#step1") != undefined) {

                            if ($("#chLaw").length > 0 && $("#chLaw").prop('checked')) {
                                $("#SubmitForm").show();
                            }
                            else
                                $("#SubmitForm").hide();
                        }
                    }
                    else {
                        $("#divLaw").hide();
                        $("#SubmitForm").show();
                    }
                }
            });
        }
        else {
            $("#divLaw").hide();
            $("#SubmitForm").show();
        }
    }

    $("#Loadingpage").hide();
})
    , $(document).delegate("#Cancel", "click", function () {
        $("#basket").html(tablesabad);
        //$("#basket > tbody > tr").not(":first").not(":last").not(".tr-empty").remove(),
        $("#totalPriceDes").html("")
            , $("#totalPrice").html(""), Price = 0, Seat = new Array, $("#myModal").modal("hide")
        if (document.getElementById("hfSingleblock").value.toLowerCase() == 'true') {
            $("#Eventday").attr("style", "display:inline");
            $("#Eventday").attr("class", "col-md-7 col-sm-7 col-xs-12");

        }
        else {
            $("#block").show();
            if ($("#spnStep") != undefined)
                $("#plcblock").css("display", "block");
        }
        //$("#BasketTicket").hide();
        $("#SubmitForm").hide();

    })
    , $(document).delegate(".ChairActive", "click", function () {//////////////////////////////////////////////////////////////////////////////

        // Begin  for Temp228Mster

        // if (document.getElementById("hfMaster") != null && document.getElementById("hfMaster") != undefined)
        //    if (document.getElementById("hfMaster").value.toLowerCase() == "temp228master") {
        //        alert('ffffffffff')
        //        $(this).addClass(" d-flex justify-content-center align-items-center")
        //    }
        // End       for Temp228Mster

        // alert($(this).class)
        //  $(this).addClass("ChairActive22222 "); //+ $(this).attr("classname")
        var e = $(this).attr("t"),
            t = $(this).attr("title"),
            a = ($("#LblEventName").html() == undefined ? "" : "<td class='gridRow' >" + $("#LblEventName").html() + "</td>") + ($("#LblEventDayName").html() == undefined ? "" : "<td class='gridRow' >" + $("#LblEventDayName").html() + "</td>") + "<td class='gridRow' >" + $("#LbLBlock").html() + "</td>";
        Seat.push(e);

        if ($("#select-chair__receipt-item--span").html() != undefined)
            $("#select-chair__receipt-item--span").html(Seat.length)


        var index = 0;

        var splitter = document.getElementById("inpSpilitterMoney").value;
        for (var i = t.split("\n"), r = i.length - 1; r >= 0; r--) {
            if (0 == r) {
                var n = i[r].substr(i[r].indexOf(":") + 1);
                Price += parseInt(n.replaceAll(splitter, "").split(" ")[0]),
                    a = a + "<td style='display:" + (document.getElementById("hfShowPrice").value.toLowerCase() == 'true' ? 'block' : 'none') + "'   class='gridRow Price' >" + n + "</td>"
            }
            else a = a + "<td class='gridRow SeatSelected" + e + "_" + index.toString() + "'>" + i[r].substr(i[r].indexOf(":") + 1) + "</td>";
            index = index + 1;
            //ChairRadif = ChairRadif + ',' + (i[r].substr(i[r].indexOf(":") + 1)).toString();
            if ($("#spnStep") != undefined) {
                if (r == 2 && i[r].substr(i[r].indexOf(":") + 1).length > 0)
                    ChairRadif = ChairRadif + i[r].substr(i[r].indexOf(":") + 1) + ',';

            }
        }

        if ($("#basket > tbody>.tr-empty") != undefined)
            $("#basket > tbody>.tr-empty:first").remove();






        if (document.getElementById("hfHasTax").value.toLowerCase() == 'true') {
            $('#trTax').show();
            let TaxRait = document.getElementById("hfTax").value;
            let PriceWithTax = parseFloat(Price.toString()) + (parseFloat(Price.toString()) * parseFloat(TaxRait.toString().replace("/", ".")) / 100);
            $("#basket > tbody").find("tr:first").after("<tr id=RowBasket" + e + " class='select-info__checkout--item col text-center' >" + a + "</tr>"),
                $(this).removeClass($(this).attr("class"))
                , $(this).addClass("chairSelect")
                , $("#totalPriceCaption").html(lblTicketPrice + "(" + document.getElementById("HfPrice").value + ")"), $("#totalPrice").html(addComma(Price.toString()))

            $("#TaxCaption").html(lblTax + "(" + document.getElementById("HfPrice").value + ")");
            var TaxAmount = parseFloat(Price * parseFloat(TaxRait.toString().replace("/", ".")) / 100);
            $("#TaxAmount").html(addComma(TaxAmount.toString()));
            $('#trPricewithTax').show();
            $("#totalPriceCaptionWithTax").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");

            if (parseFloat(PriceWithDiscountTicket > 0))
                PriceWithTax = PriceWithDiscountTicket + TaxAmount;
            $("#totalPriceWithTax").html(addComma(PriceWithTax.toString()));

            ////    , $("#totalPriceCaptionWithTax").html("مبلغ کل بعلاوه 9 درصد مالیات بر ارزش افزوده(" + document.getElementById("HfPrice").value + ")"), $("#totalPriceWithTax").html(addComma(PriceWithTax.toString()))

        }
        else
            $("#basket > tbody").find("tr:first").after("<tr id=RowBasket" + e + " class='select-info__checkout--item col text-center'>" + a + "</tr>"), $(this).removeClass($(this).attr("class")), $(this).addClass("chairSelect"), $("#totalPriceCaption").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")"), $("#totalPrice").html(addComma(Price.toString()))

        if ($("#select-chair__receipt-item--span--price").html() != undefined)
            $("#select-chair__receipt-item--span--price").html(Price.toString() + ' ' + document.getElementById("HfPrice").value)
        // Begin  for Temp228Mster
        $(this).addClass("d-flex justify-content-center align-items-center")

    })
    , $(document).delegate(".chairSelect", "click", function () {

        DeleteChair($(this).attr("t")),
            $(this).removeClass("chairSelect"),
            $(this).addClass("ChairActive " + $(this).attr("classname"))
    })
    , $(document).ready(function () {
        const initialCount = parseInt($("#drpTicketCount").val(), 10) || 1;
        window.currentCustomerCount = initialCount;
        //------------------ sort step for temp228 start----------------->
        if ($("#step1") != undefined && ($('#Eventday').css('display') != 'none'))
            $("#step1").addClass("active");
        else if ($("#step2") != undefined && ($('#PlcBlock').css('display') != 'none')) {
            $("#step1").addClass("active");
            $("#step2").addClass("active");
        }
        if ($("#step1") != undefined && document.getElementById("hfHallIsLessChair").value.toLowerCase() == 'true') {
            $("#basket").hide();
            $("#LessChairBasket").show();

        }

        if ($("#spnStep") != undefined && ($('#Eventday').css('display') != 'none')) {
            $("#spnStep").addClass("steps-progress-line s2")

        }
        else if ($("#spnStep") != undefined && ($('#PlcBlock').css('display') != 'none')) {
            $("#spnStep").addClass("steps-progress-line s3")

        }

        //------------------ sort step for temp228 end----------------->
        if (document.getElementById("hfShowCodeMeli") != null && document.getElementById("hfShowCodeMeli").value == "1")
            $("#divShowNationCode").show();


        //$("#Img_Captcha").on("click", function () {

        //    alert('hi')
        //    //$.ajax({
        //    //    type: "POST",
        //    //    contentType: "application/json; charset=utf-8",
        //    //    url: "/BuyTicket.asmx/UpdateCaptchaText",
        //    //    dataType: "json",
        //    //    success: function (e) { }
        //    //});
        //   // var e = Math.floor(1001 * Math.random() + 1);
        //   // $(this).attr("src", "/GenerateCaptcha.ashx?c=" + e.toString())
        //})

    })

    , jQuery("#txtMobile").keyup(function (e) {

        if (document.getElementById("hfInternationalNumber") != null && document.getElementById("hfInternationalNumber").value == "0") {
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
        }
    });



if (document.getElementById("hfInternationalNumber") != null && document.getElementById("hfInternationalNumber").value == "1") //بین المللی
{
    $("#divCountrySelect").show();

}
else if (document.getElementById("hfInternationalNumber") != null && document.getElementById("hfInternationalNumber").value == "0") {
    if ((document.getElementById("hfRerserveVersion") != undefined) && document.getElementById("hfRerserveVersion").value == "2")
        $('#txtMobile').css("width", "94%");

    $("#divCountrySelect").hide();
}

jQuery("#txtCaptcha").keyup(function (e) {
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
    jQuery("#txtNationalCode").keyup(function (e) {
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

    , $(document).delegate("#BtnShowDiscount", "click", function () {


        $("#imgCheck").hide();
        $("#basket > tbody").find("#RowDiscount").remove();
        $("#totalPrice").html(addComma(Price.toString()));
        if ("" == $("#txtDiscount").val()) {
            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                alert("Enter the discount code");
            else
                alert("کد تخفیف را مشخص کنید")
            return null;
        }

        var i = {

            EventId: document.getElementById("hfEvent").value,
            EventDayId: Ev,
            BlockId: Block,

            Code: $("#txtDiscount").val(),
            Admin: document.getElementById("hfAdmin").value,
            Chair: Seat,

            PriceId: $('#drpPriceTicket option:selected').val() == undefined ? null : $('#drpPriceTicket option:selected').val(),
            Count: $('#drpTicketCount option:selected').val() == undefined ? null : $('#drpTicketCount option:selected').val(),
            BuyType: document.getElementById("hfHallIsLessChair").value,
        };


        $.ajax({
            type: "POST",
            url: "/BuyTicket.asmx/TS0005",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                if (null != response.d.ErrorMessage && '' != response.d.ErrorMessage)
                    alert(response.d.ErrorMessage)
                else {

                    if (document.getElementById("hfHallIsLessChair").value.toLowerCase() == 'false') {
                        $('#trdiscount').show();
                        $("#totalPrice").html("<b style='text-decoration:line-through'>" + addComma(Price.toString()) + "</b>");
                        $("#totalPriceWithdiscountCaption").html(lblDiscount + "(" + document.getElementById("HfPrice").value + ")");
                        if (response.d.Price.toString() == "0")
                            $("#totalPriceWithdiscount").html(addComma(Price.toString()));
                        else
                            $("#totalPriceWithdiscount").html(addComma((Price - response.d.Price).toString()));
                        if (document.getElementById("hfHasTax").value.toLowerCase() == 'true') {

                            let TaxRait = document.getElementById("hfTax").value;
                            let PriceWithTax = parseFloat(response.d.Price.toString()) + (parseFloat(response.d.Price.toString()) * parseFloat(TaxRait.toString().replace("/", ".")) / 100);

                            /// $("#basket > tbody").find("tr:first").after("<tr id=RowBasket" + e + ">" + a + "</tr>"), $(this).removeClass($(this).attr("class")), $(this).addClass("chairSelect"), $("#totalPriceCaption").html("مبلغ کل(" + document.getElementById("HfPrice").value + ")"), $("#totalPrice").html(addComma(Price.toString()))
                            //  , $("#totalPriceCaptionWithTax").html("مبلغ کل با مالیات(" + document.getElementById("HfPrice").value + ")"), $("#totalPriceWithTax").html(addComma(PriceWithTax.toString()))
                            $('#trTax').show();
                            $("#TaxCaption").html(lblTax + "(" + document.getElementById("HfPrice").value + ")");
                            $("#TaxAmount").html(addComma(parseFloat(response.d.Price * parseFloat(TaxRait.toString().replace("/", ".")) / 100).toString()));
                            $('#trPricewithTax').show();
                            $("#totalPriceCaptionWithTax").html(lblTotalPrice + "(" + document.getElementById("HfPrice").value + ")");
                            $("#totalPriceWithTax").html(addComma(PriceWithTax.toString()))
                        }
                        else
                            $("#basket > tbody").find("tr:last").after("<tr style='" + (document.getElementById("hfShowPrice").value.toLowerCase() == 'true' ? '' : 'display:none') + "' id='RowDiscount'><td id='totalPriceCaption' style='text-align: left' colspan='" + ($("#basket > tbody").find("tr:first td").length - 1).toString() + "'> " + lblDiscount + "</td>" +
                                "<td class='gridRow' id='totalPriceDes' style='text-align: left; color: red;' >" + addComma(response.d.Price.toString()) + "</td></tr>")




                        //$("#basket > tbody").find("tr:last").after("<tr style='" + (document.getElementById("hfShowPrice").value.toLowerCase() == 'true' ? '' : 'display:none') + "' id='RowDiscount'><td id='totalPriceCaption' style='text-align: left' colspan='" + ($("#basket > tbody").find("tr:first td").length - 1).toString() + "'> تخفیف</td>" +
                        //    "<td class='gridRow' id='totalPriceDes' style='text-align: left; color: red;' >" + addComma(response.d.Price.toString()) + "</td></tr>")

                    }
                    else {
                        if (document.getElementById("hfShowPrice").value.toLowerCase() == 'true')
                            if (document.getElementById("hfHasTax").value.toLowerCase() == 'true') {
                                let TaxRait = document.getElementById("hfTax").value;
                                let PriceWithTax = parseFloat(response.d.Price.toString()) + (parseFloat(response.d.Price.toString()) * parseFloat(TaxRait.toString().replace("/", ".")) / 100);

                                $("#divDiscount").html("<div style='background-color: #a4b1b1;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;' >" + lblTicketPrice + ":<span style='text-align: left;float: left;padding-left: 10px;'> " + addComma(Price.toString()) + " " + document.getElementById("HfPrice").value + "</span></div><div style='background-color: #d88f8f;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;' >" + lblDiscount + "  : <span style='text-align: left;float: left;padding-left: 10px;'>" + addComma((Price - response.d.Price).toString()) + " " + document.getElementById("HfPrice").value + "</span></div><div style='background-color: #939e9d;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;'>" + lblTax + "  :<span style='text-align: left;float: left;padding-left: 10px;'> " + addComma(parseFloat(response.d.Price * parseFloat(TaxRait.toString().replace("/", ".")) / 100).toString()) + " " + document.getElementById("HfPrice").value + "</span></div><div style='background-color: #73c183;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;'>" + lblTotalPrice + ": <span style='text-align: left;float: left;padding-left: 10px;'>" + addComma(PriceWithTax.toString()) + " " + document.getElementById("HfPrice").value + " </span></div>");
                            }
                            else
                                $("#divDiscount").html("<div style='background-color: #a4b1b1;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;' >" + lblTicketPrice + ":<span style='text-align: left;float: left;padding-left: 10px;'>" + addComma(Price.toString()) + " " + document.getElementById("HfPrice").value + "</span> </div><div style='background-color: #d88f8f;color: white;text-align: justify;padding-right: 10px;border-radius: 0px;' >" + lblPriceWithDiscount + ":<span style='text-align: left;float: left;padding-left: 10px;'> " + addComma(response.d.Price.toString()) + " " + document.getElementById("HfPrice").value + "</span></div>");
                    }
                    $("#imgCheck").show();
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

        //if ("" == $("#txtDiscount").val())
        //    alert("تخفیف را مشخص کنید")
        //else
        //    if (parseInt($("#txtDiscount").val()) > 100)
        //        alert("تخفیف باید زیر صد باشد")

        //    else {


        //        $("#divDiscount").html("مبلغ:" + addComma((Price - (Price * parseInt($("#txtDiscount").val()) / 100)).toString()));
        //    }
    })
    , $(document).delegate("#btnedit", "click", function () {
        $('#trdiscount').hide();
        $("#imgCheck").hide();
        $("#txtDiscount").val('');
        if ($("#spnStep") != undefined) {
            $("#BasketTicket").hide();
            $("#SubmitForm").hide();
            $("#PlcChair").css("display", "block");
        }
        ////////////////////////////////////////////////
        //var CustomersInfo = new Array;
        var Childerncount = 0;
        if ($("#txtCountChild").val() != undefined)
            Childerncount = $("#txtCountChild").val();
        var CustomerCount = 0;
        CustomerCount = Seat.length;
        CustomersInfoChair = [];

        var jqxhr = $.ajax({
            type: "POST",
            url: "/BuyTicket.asmx/TS0008",
            data: {},
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            global: false,
            async: false,
            success: function (data) {
                return data;
            }
        });
        var jsonResponse = JSON.parse(jqxhr.responseText);
        for (var i = 0; i < CustomerCount; i++) {


            for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {

                if (jsonResponse.d["infocustom"][j].FieldName !== 'Sex')
                    CustomersInfoChair.push($("#txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString()).val());
                else
                    CustomersInfoChair.push($("input[type='radio'][name='gender" + i.toString() + "']:checked").val());

            }
            if ($("#txtCountChild").val() != undefined)
                CustomersInfoChair.push(Childerncount);
            //}
        }


        ////////////////////////////////////////////////
    })

    , $(document).delegate("#BtnSubmit", "click", function () {


        var radios = document.getElementsByName('PrintType');
        var selected = 3;// حالتی که نیاز به لاگین کاربر برای خرید بلیت نیست ولی کاربر لاگین است



        if ($('input[type=radio][name=rbSelectUserForBuy]').length > 0 && $('input[type=radio][name=rbSelectUserForBuy]:checked').val() != undefined)
            selected = $('input[type=radio][name=rbSelectUserForBuy]:checked').val();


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



        let CustomersInfo = "<root>";
        var CustomerCount = 0;
        if (document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'true') //خرید بدون انتخاب صندلی
            CustomerCount = $('#drpTicketCount option:selected').val();
        else
            CustomerCount = Seat.length;

        var Mobilelist = new Array();

        //alert(CustomerCount)
        if ((document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true') && ((((document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'true'))) || (document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'false'))) {// get info for each customer

            for (var i = 0; i < CustomerCount; i++) {

                var userinfo = "";
                if (document.getElementById("hfUserId").value != "" && i == 0)
                    userinfo = document.getElementById("hfUserId").value.split("~")[0];


                var Childerncount = 0;
                if ($("#txtCountChild").val() != undefined)
                    Childerncount = $("#txtCountChild").val();
                ////////////////////////////////////گرفتن فیلد های مشخصات و بررسی اعتبار ستجی///////////////////////////////////////
                var jqxhr = $.ajax({
                    type: "POST",
                    url: "/BuyTicket.asmx/TS0008",
                    data: {},
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    global: false,
                    async: false,
                    success: function (data) {
                        return data;
                    }
                });
                var jsonResponse = JSON.parse(jqxhr.responseText);

                for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {

                    if (jsonResponse.d["infocustom"][j].FieldName !== 'Sex') {

                        if ((jsonResponse.d["infocustom"][j].FieldName == 'TypeOfCar' || jsonResponse.d["infocustom"][j].FieldName == 'CompanyOfCar' || jsonResponse.d["infocustom"][j].FieldName == 'ModelOfCar' || jsonResponse.d["infocustom"][j].FieldName == 'TypeOfSokht') && Boolean(jsonResponse.d["infocustom"][j].IsMandatory)) {

                            var ddl = document.getElementById("ddl" + jsonResponse.d["infocustom"][j].FieldName + i.toString());

                            if (ddl.value === "") {
                                alert("لطفا یک گزینه را انتخاب کنید");
                                ddl.focus(); // مکان‌نما را روی dropdown قرار می‌دهد
                                return false; // مانع ارسال فرم می‌شود
                            }

                        }
                        else if (jsonResponse.d["infocustom"][j].FieldName == 'ImageOfCarKart' && Boolean(jsonResponse.d["infocustom"][j].IsMandatory)) {
                            var fileInput = document.getElementById("file" + jsonResponse.d["infocustom"][j].FieldName + i.toString());

                            if (fileInput.files.length === 0) {
                                alert("لطفا یک فایل انتخاب کنید.");
                                fileInput.focus(); // برای بعضی مرورگرها ممکنه کار نکنه، ولی اکثر مدرن‌ها پشتیبانی می‌کنن
                                return false;
                            }
                        }
                        else if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory) && $("#txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString()).val() == "") {
                            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                                alert("Dear user, enter the details of the buyers in full.")
                            else
                                alert("کاربر گرامی ،مشخصات خریداران را به طور کامل وارد کنید . ");

                            $("#txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString()).focus();
                            return;
                        }

                    }
                    else {
                        if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory) && $("input[type='radio'][name='gender" + i.toString() + "']:checked").val() == undefined) {
                            {
                                if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                                    alert("Dear user, enter the details of the buyers in full.")
                                else
                                    alert("کاربر گرامی ،مشخصات خریداران را به طور کامل وارد کنید . ");
                                document.getElementsByName('gender' + i.toString())[0].focus();
                                return;
                            }
                        }
                    }
                }

                CustomersInfo += "<Item>" + "<UserId>" + userinfo + "</UserId>";
                for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {
                    var fieldName = jsonResponse.d["infocustom"][j].FieldName;
                    if (jsonResponse.d["infocustom"][j].FieldName !== 'Sex') {

                        if ($("#txt" + fieldName + i.toString()).length > 0) {
                            if (fieldName === 'NumberOfCar') {
                                // ترکیب پلاک: part1-part2-letter-part4
                                var part1 = $(`#txtNumberOfCar${i}`).val() || '';
                                var part2 = $(`#txtNumberOfCar_part2_${i}`).val() || '';
                                var letter = $(`#ddlNumberOfCar_letter_${i}`).val() || '';
                                var part4 = $(`#txtNumberOfCar_part4_${i}`).val() || '';
                                value = `${part1}-${part2}-${letter}-${part4}`;
                                CustomersInfo += "<Customer" + fieldName + ">" +
                                    value +
                                    "</Customer" + fieldName + ">";
                            }
                            else {
                                let formatted = '';
                                let rawMobile = '';

                                if (fieldName == "Mobile") {
                                    formatted = $("#txt" + fieldName + i.toString()).val(); // مثلاً "0912 345 6789"
                                    rawMobile = cleanMobile(formatted); // "09123456
                                }
                                else if (fieldName == "PriceOfCar") {
                                    formatted = $("#txt" + fieldName + i.toString()).val(); // مثلاً "0912 345 6789"
                                    rawMobile = parsePrice(formatted); // "09123456

                                }
                                else
                                    rawMobile = $("#txt" + fieldName + i.toString()).val();
                                // متن یا DropDown با id = txtX
                                CustomersInfo += "<Customer" + fieldName + ">" +
                                    rawMobile +
                                    "</Customer" + fieldName + ">";
                            }
                        }
                        else if ($("#ddl" + fieldName + i.toString()).length > 0) {
                            // DropDown با id = ddlX
                            CustomersInfo += "<Customer" + fieldName + ">" +
                                $("#ddl" + fieldName + i.toString()).val() +
                                "</Customer" + fieldName + ">";
                        }
                        else if ($("#file" + fieldName + i.toString()).length > 0) {
                            var fileInput = $("#file" + fieldName + i.toString())[0];
                            var fileName = fileInput.files.length > 0 ? fileInput.files[0].name : "";
                            CustomersInfo += "<Customer" + fieldName + ">" +
                                fileName +
                                "</Customer" + fieldName + ">";
                        }
                        //CustomersInfo += "<Customer" + jsonResponse.d["infocustom"][j].FieldName + ">" + $("#txt" + jsonResponse.d["infocustom"][j].FieldName + i.toString()).val() + "</Customer" + jsonResponse.d["infocustom"][j].FieldName + ">";
                    }
                    else
                        CustomersInfo += "<Customer" + jsonResponse.d["infocustom"][j].FieldName + ">" + $("input[type='radio'][name='gender" + i.toString() + "']:checked").val() + "</Customer" + jsonResponse.d["infocustom"][j].FieldName + ">";

                    if (Boolean(jsonResponse.d["infocustom"][j].IsMandatory) && (jsonResponse.d["infocustom"][j].FieldName == "Mobile"))
                    //    Mobilelist.push(cleanMobile($("#txtMobile" + i.toString()).val()))
                    {
                        var currentMobile = cleanMobile($("#txtMobile" + i.toString()).val());
                        if (Mobilelist.includes(currentMobile)) {
                            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                                alert("Dear user, the entered mobile number is duplicate.");
                            else
                                alert("کاربر گرامی، شماره موبایل وارد شده تکراری می‌باشد.");

                            $("#txtMobile" + i.toString()).focus();
                            return;
                        }

                        // اگر تکراری نبود، اضافه کن
                        Mobilelist.push(currentMobile);
                    }
                    //if (Mobilelist.length>1 && Mobilelist.filter(x => x == cleanMobile($("#txtMobile" + i.toString()).val()).length > 1)) {
                    //    if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                    //        alert("Dear user, the entered mobile number is duplicate.")
                    //    else
                    //        alert("کاربر گرامی ،شماره موبایل وارد شده تکراری می باشد . ");

                    //    $("#txtMobile" + (CustomerCount - 1).toString()).focus();
                    //    return;
                    //}
                }
                CustomersInfo += "<CustomerChildCount>" + Childerncount + "</CustomerChildCount></Item>";


            }

        }
        else {


            var jqxhr = $.ajax({
                type: "POST",
                url: "/BuyTicket.asmx/TS0008",
                data: {},
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                global: false,
                async: false,
                success: function (data) {
                    return data;
                }
            });
            var jsonResponse = JSON.parse(jqxhr.responseText);
            //check for IsMandatory

            for (var i = 0; i < jsonResponse.d["infocustom"].length; i++) {
                if (jsonResponse.d["infocustom"][i].FieldName !== 'Sex') {
                    if ((jsonResponse.d["infocustom"][i].FieldName == 'TypeOfCar' || jsonResponse.d["infocustom"][i].FieldName == 'CompanyOfCar' || jsonResponse.d["infocustom"][i].FieldName == 'ModelOfCar' || jsonResponse.d["infocustom"][i].FieldName == 'TypeOfSokht') && Boolean(jsonResponse.d["infocustom"][i].IsMandatory)) {

                        var ddl = document.getElementById("ddl" + jsonResponse.d["infocustom"][i].FieldName);
                        if (ddl.value === "") {
                            alert("لطفا یک گزینه را انتخاب کنید");
                            ddl.focus(); // مکان‌نما را روی dropdown قرار می‌دهد
                            return false; // مانع ارسال فرم می‌شود
                        }

                    }
                    else if (jsonResponse.d["infocustom"][i].FieldName == 'ImageOfCarKart' && Boolean(jsonResponse.d["infocustom"][i].IsMandatory)) {
                        var fileInput = document.getElementById("file" + jsonResponse.d["infocustom"][i].FieldName);
                        if (fileInput.files.length === 0) {
                            alert("لطفا یک فایل انتخاب کنید.");
                            fileInput.focus(); // برای بعضی مرورگرها ممکنه کار نکنه، ولی اکثر مدرن‌ها پشتیبانی می‌کنن
                            return false;
                        }
                    }
                    else
                        if (Boolean(jsonResponse.d["infocustom"][i].IsMandatory) && $("#txt" + jsonResponse.d["infocustom"][i].FieldName).val() == "") {
                            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                                alert("Dear user, enter the details of the buyers in full.")
                            else
                                alert("کاربر گرامی ،مشخصات خریداران را به طور کامل وارد کنید . ");


                            $("#txt" + jsonResponse.d["infocustom"][i].FieldName).focus();
                            return;
                        }

                }
                else {
                    if (Boolean(jsonResponse.d["infocustom"][i].IsMandatory) && $("input[type='radio'][name='gender']:checked").val() == undefined) {
                        {
                            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                                alert("Dear user, enter the details of the buyers in full.")
                            else
                                alert("کاربر گرامی ،مشخصات خریداران را به طور کامل وارد کنید . ");
                            document.getElementsByName('gender')[0].focus();

                            return;
                        }
                    }
                }
            }


            if (($("#txtNationalCode").length > 0) && vmsNationalCode($("#txtNationalCode").val()) == false) {
                if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                    alert("The national code entered is incorrect.")
                else
                    alert("کد ملی وارد شده صحیح نمی باشد.");
                $("#txtNationalCode").focus();
                return;
            }
            if (($("#txtEmail").length > 0) && ($("#txtEmail").val().length > 0) && ValidateEmail($("#txtEmail").val()) == false) {
                if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                    alert("The email address is invalid");
                else
                    alert("فرمت ایمیل وارد شده صحیح نمی باشد");
                $("#txtEmail").focus();
                return;
            }
            if (($("#txtMobile").length > 0) && ValidateMobile($("#txtMobile").val()) == false) {
                if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                    alert("The Mobile Number is invalid");
                else
                    alert("فرمت موبایل وارد شده صحیح نمی باشد");
                $("#txtMobile").focus();
                return;
            }



            var userinfo = document.getElementById("hfUserId").value.split("~");

            var Childerncount = 0;
            if ($("#txtCountChild").val() != undefined)
                Childerncount = $("#txtCountChild").val();

            CustomersInfo += "<Item>" + "<UserId>" + userinfo[0] + "</UserId>";
            for (var i = 0; i < jsonResponse.d["infocustom"].length; i++) {
                var fieldName = jsonResponse.d["infocustom"][i].FieldName;
                if (fieldName !== 'Sex') {
                    if ($("#txt" + fieldName).length > 0) {
                        if (fieldName === 'NumberOfCar') {
                            // ترکیب پلاک: part1-part2-letter-part4
                            var part1 = $('#txtNumberOfCar').val() || '';
                            var part2 = $('#txtNumberOfCar_part2').val() || '';
                            var letter = $('#ddlNumberOfCar_letter').val() || '';
                            var part4 = $('#txtNumberOfCar_part4').val() || '';
                            value = `${part1}-${part2}-${letter}-${part4}`;
                            alert(part1 + ' ' + part2 + ' ' + letter + ' ' + part4);
                            CustomersInfo += "<Customer" + fieldName + ">" +
                                value +
                                "</Customer" + fieldName + ">";
                        }

                        else {
                            let formatted = '';
                            let rawMobile = '';

                            if (fieldName == "Mobile") {
                                formatted = $("#txt" + fieldName).val(); // مثلاً "0912 345 6789"
                                rawMobile = cleanMobile(formatted); // "09123456
                            }
                            else if (fieldName == "PriceOfCar") {
                                formatted = $("#txt" + fieldName).val(); // مثلاً "0912 345 6789"
                                rawMobile = parsePrice(formatted); // "09123456

                            }
                            else
                                rawMobile = $("#txt" + fieldName).val();
                            // متن یا DropDown با id = txtX
                            CustomersInfo += "<Customer" + fieldName + ">" +
                                rawMobile +
                                "</Customer" + fieldName + ">";
                        }
                    }
                    else if ($("#ddl" + fieldName).length > 0) {
                        // DropDown با id = ddlX
                        CustomersInfo += "<Customer" + fieldName + ">" +
                            $("#ddl" + fieldName).val() +
                            "</Customer" + fieldName + ">";
                    }
                    else if ($("#file" + fieldName).length > 0) {
                        var fileInput = $("#file" + fieldName)[0];
                        var fileName = fileInput.files.length > 0 ? fileInput.files[0].name : "";
                        CustomersInfo += "<Customer" + fieldName + ">" +
                            fileName +
                            "</Customer" + fieldName + ">";
                    }

                   
                }
                else

                    CustomersInfo += "<Customer" + jsonResponse.d["infocustom"][i].FieldName + ">" + $("input[type='radio'][name='gender']:checked").val() + "</Customer" + jsonResponse.d["infocustom"][i].FieldName + ">";

            }
            CustomersInfo += "<CustomerChildCount>" + Childerncount + "</CustomerChildCount></Item>";



        }




        CustomersInfo += "</root>";

        if ("" == $("#txtCaptcha").val()) {
            if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                alert("Dear user, enter the Captcha.")
            else
                alert("کاربر گرامی ،تصویر امنیتی را وارد نمایید . ");

            $("#txtCaptcha").focus();
            return;
        }

        if ($("#txtDesCreditpayment").val() == "" && document.getElementById("hfAdmin").value == 'True' && $("#rdPeymentType input:checked").val() == 2) {
            alert("کاربر گرامی ،کادر توضیحات را تکمیل کنید ! . ");
            $("#txtDesCreditpayment").focus();
            return;
        }
        //if ((((document.getElementById("hfShowCodeMeli") != null && document.getElementById("hfShowCodeMeli").value == "0")) || "" != $("#txtNationalCode").val()) && "" != $("#txtName").val() && "" != $("#txtLastName").val() && "" != document.getElementById("txtMobile").value && ($("#txtFishNumber").val() != undefined || "" != $("#txtFishNumber").val()) && ($("#txtPaymentDate").val() != undefined || "" != $("#txtPaymentDate").val())
        //    && "" != $("#txtCaptcha").val()) {
       // if (($("#txtFishNumber").val() != undefined || "" != $("#txtFishNumber").val()) && ($("#txtPaymentDate").val() != undefined || "" != $("#txtPaymentDate").val())) {

            if (0 == Seat.length && document.getElementById("hfHallIsLessChair").value.toLowerCase() == 'false') {
                $("#LoadingSave").hide()
                if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
                    alert("Please select a chair.")
                else
                    alert("لطفا صندلی را انتخاب کنید.");
                return;
            }


            if ($("#rdPeymentType input:checked").val() != undefined && $("#rdPeymentType input:checked").val() == "1")
                $("#LoadingSave").show();

            var ddlpayment = $("[id*=rdPayment]");
            var selectedText = ddlpayment.val();//ddlpayment.find("option:selected").text();

            ///////////////fileupload///////////////
            let formData = new FormData();

            // حلقه برای همه مشتری‌ها (CustomerCount)
            for (var i = 0; i < CustomerCount; i++) {
                for (var j = 0; j < jsonResponse.d["infocustom"].length; j++) {
                    var fieldName = jsonResponse.d["infocustom"][j].FieldName;
                    
                    if (fieldName === 'ImageOfCarKart') {
                        if ((document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true') && ((((document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'true'))) || (document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'false'))) {
                            var fileInput = document.getElementById("file" + fieldName + i.toString());

                            if (fileInput && fileInput.files && fileInput.files.length > 0) {
                                var key = "file" + fieldName + i; // کلید مشخص
                                formData.append(key, fileInput.files[0]);

                            }
                        }
                        else {
                            var fileInput = document.getElementById("file" + fieldName);

                            if (fileInput && fileInput.files && fileInput.files.length > 0) {
                                var key = "file" + fieldName; // کلید مشخص
                                formData.append(key, fileInput.files[0]);

                            }
                        }

                    }
                }


            }

            // اضافه کردن CustomersInfo و دیگر دیتاها به FormData
            //formData.append("CustomersInfo", CustomersInfo);
            //formData.append("EventId", document.getElementById("hfEvent").value)
            ///////////////fileupload///////////////
            let uploadAndContinue = function () {

                var e = {
                    Discount: $("#txtDiscount").val() == undefined ? null : $("#txtDiscount").val(),
                    PaymentType: $("#rdPeymentType input:checked").val() == undefined ? null : $("#rdPeymentType input:checked").val(),
                    EventId: document.getElementById("hfEvent").value,
                    EventDayId: Ev,
                    BlockId: Block,
                    CustomerInfo: CustomersInfo,
                    PaymentId: $("#rdPayment input:checked").val() == undefined ? selectedText == undefined ? null : selectedText : $("#rdPayment input:checked").val(),
                    Captcha: $("#txtCaptcha").val(),
                    Chair: Seat,
                    Admin: document.getElementById("hfAdmin").value,
                    PriceId: $('#drpPriceTicket option:selected').val() == undefined ? null : $('#drpPriceTicket option:selected').val(),
                    Count: $('#drpTicketCount option:selected').val() == undefined ? null : $('#drpTicketCount option:selected').val(),
                    BuyType: document.getElementById("hfHallIsLessChair").value,
                    PrintType: printTypeWay,
                    BuyStatusForMe: selected,
                    CheckForRequiredNationCode: document.getElementById("hfShowCodeMeli") == null ? true : document.getElementById("hfShowCodeMeli").value,
                    InternationalNumber: document.getElementById("hfInternationalNumber") == null ? 0 : document.getElementById("hfInternationalNumber").value,
                    CreditPaymentDescription: $("#txtDesCreditpayment").val() == undefined ? '' : $("#txtDesCreditpayment").val()
                    // PaymentDate: $("#txtPaymentDate").val(),
                    //FishNumer: $("#txtFishNumber").val()
                    //1 for me and 0 for other person ,
                };
                $.ajax({
                    type: "POST",
                    url: "/BuyTicket.asmx/TS0003",
                    data: JSON.stringify(e),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (e) {

                        if (null != e.d.Message) {
                            $("#LoadingSave").hide()
                            alert(e.d.Message)
                            if (e.d.Message.includes('امنیتی'))
                                $("#txtCaptcha").focus();
                            return;
                        }
                        else {

                            if (e.d.BankType == 2)
                                postRefId(e.d.Param)
                            else if (e.d.BankType == 3)
                                postTejId(e.d.Param, e.d.Url)
                            else if (e.d.BankType == 8)
                                postBankSaman(e.d.Param, e.d.Url)
                            else if (e.d.BankType == 12 || e.d.BankType == 17 || e.d.BankType == 18) {
                                window.location = e.d.Url;

                            }
                            else if (e.d.BankType == 15)//اقتصاد نوین
                                postEghtesadNovin(e.d.Url, e.d.Param);

                            else if (e.d.BankType == 6) {
                                $(".loader").show();
                                doPCPOS(e.d.Param, e.d.Url);
                                
                               

                            }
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
            }
            
            if (formData.keys().next().done === false) { // اگر FormData خالی نیست
               
                $.ajax({
                    url: '/FileUploaderHandler.ashx',
                    type: 'POST',
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function (response) {
                        if (response && response.Success && response.Files && response.Files.length > 0) {
                            if ((document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true') && ((((document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'true'))) || (document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'false'))) {
                                
                                let i = 0;
                                CustomersInfo = CustomersInfo.replace(/(<CustomerImageOfCarKart>)(.*?)(<\/CustomerImageOfCarKart>)/g, function (match, p1, p2, p3) {
                                    let savedName = response.Files[i] ? response.Files[i].SavedName : "";
                                    i++;
                                    return p1 + savedName + p3;
                                });

                            }
                            else {
                               
                                let f = response.Files[0]; // اولین فایل
                                CustomersInfo = CustomersInfo.replace(
                                    /<CustomerImageOfCarKart>[\s\S]*?<\/CustomerImageOfCarKart>/,
                                    "<CustomerImageOfCarKart>" + f.SavedName + "</CustomerImageOfCarKart>");
                                
                                }

                        }
                        uploadAndContinue(); // ادامه TS0003
                    },
                    error: function () {
                        alert("خطا در آپلود فایل‌ها.");
                        uploadAndContinue();
                    }
                });
            }
            else {
                uploadAndContinue(); // اگر فایلی انتخاب نشده، مستقیم TS0003
            }
       // }
        //else {
        //    $("#LoadingSave").hide()
        //    if (document.getElementById("hfculture").value.toLowerCase() == 'en-us')
        //        alert("Filling in starred information is required.")
        //    else
        //        alert("پر کردن اطلاعات ستاره دار الزامی می باشد")
        //}

    });
var doPCPOS = function (param, url) {

    var req_params = new Object();
    req_params.PR = "000000";
    req_params.AM = param;
    req_params.CU = "364";
    req_params.R1 = "";
    req_params.R2 = "";
    req_params.T1 = "";
    req_params.T2 = "";
    req_params.AD = "";
    req_params.PD = "1";
    req_params.ST = "1=500,2=500".split(',');
    req_params.AV = "تت=23, بب=27,کک=28".split(',');

    $.ajax({
        type: "POST",
        url: 'http://127.0.0.1:8088/pcpos',
        data: JSON.stringify(req_params),
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (result) {

            if (result.resp_code == -1) {
                alert("خطا در پرداخت از طریق دستگاه کارت خوان" + url)
                window.location = url;
            }
            else
                window.location = url;

        },
        error: function (errMsg) {

            $(".loader").hide();
            alert("خطا در پرداخت از طریق دستگاه کارت خوان" + url)
            window.location = url;
        }
    });

}

function doPCPOS2(param, url) {

    var req_params = new Object();
    req_params.PR = "000000";
    req_params.AM = param;
    req_params.CU = "364";
    req_params.R1 = "";
    req_params.R2 = "";
    req_params.T1 = "";
    req_params.T2 = "";
    req_params.AD = "";
    req_params.PD = "1";
    req_params.ST = "1=500,2=500".split(',');
    req_params.AV = "تت=23, بب=27,کک=28".split(',');

    $.ajax({
        url: 'http://127.0.0.1:8088/pcpos',
        type: 'POST',
        data: JSON.stringify(req_params),
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (result) {
            //var result = JSON.stringify(result, null, "\t");

            if (result.resp_code == -1) {
                alert("خطا در پرداخت از طریق دستگاه کارت خوان" + url)
                window.location = url;
            }
            else
                window.location = url;
            $(".loader").hide();
        },
        error: function (result) {
            //Handle error
            $(".loader").hide();
            alert("خطا در پرداخت از طریق دستگاه کارت خوان" + url)
            window.location = url;
        }
    });

    //$.ajax({
    //    type: "POST",
    //    url: "http://127.0.0.1:8088/pcpos",
    //    data: JSON.stringify(req_params),
    //    contentType: "application/json; charset=utf-8",
    //    async: true,
    //    dataType: 'jsonp',   //you may use jsonp for cross origin request
    //    crossDomain: true,
    //    timeout: 120 * 1000,
    //    success: function (response) {

    //        alert('ffdsfsdfsdfsdf' + response.length)
    //    },
    //    failure: function (errMsg) {
    //        alert(errMsg);
    //    }
    //});

}


function vmsNationalCode(input) {
    if (!input || typeof input !== 'string') return false;
    input = normalizeDigits(input).trim();

    if (!/^\d{10}$/.test(input)) return false;

    // همه ارقام تکراری (مثلاً 1111111111)
    if (/^([0-9])\1{9}$/.test(input)) return false;

    var check = parseInt(input[9], 10);
    var sum = 0;
    for (var i = 0; i < 9; ++i) {
        sum += parseInt(input[i], 10) * (10 - i);
    }
    sum %= 11;
    return (sum < 2 && check === sum) || (sum >= 2 && check + sum === 11);
}
$(document).on('input', '[id^=txtNationalCode]', function () {
    let v = normalizeDigits(this.value).replace(/\D/g, '');
    if (v.length > 10) v = v.slice(0, 10);
    this.value = v; // فقط رقم نمایش داده بشه
});

$(document).on('blur', '[id^=txtNationalCode]', function () {
    const raw = this.value.replace(/\s+/g, '');
    $(this).removeClass('input-error');
    $(this).next('.national-error').remove();

    if (!vmsNationalCode(raw)) {
        $(this).addClass('input-error');
        $(this).after("<div class='national-error' style='color:red;font-size:12px;margin-top:2px;'>کد ملی معتبر نیست.</div>");
    }
});

$('input[type=radio][name=rbSelectUserForBuy]').change(function () {
    if (this.value == '1') {
        //for Me
        LoadInfoForLoginUser();
    }
    else if (this.value == '0') {
        //otherperseon
        $("#txtName").val('')
        $("#txtName").prop("readonly", false);
        $("#txtLastName").val('')
        $("#txtLastName").prop("readonly", false);
        document.getElementById("txtMobile").value = ''
        $("#txtMobile").prop("readonly", false);
        $("#txtNationalCode").val('')
        $("#txtNationalCode").prop("readonly", false);
        $("#txtEmail").val('')
        $("#txtEmail").prop("readonly", false);
    }
});

function LoadInfoForLoginUser() {


    var selected = '';
    if ($('input[type=radio][name=rbSelectUserForBuy]').length > 0)
        selected = $('input[type=radio][name=rbSelectUserForBuy]:checked').val();

    //if ((selected == undefined) && (document.getElementById("hfUserId").value.length > 0))
    // selected = '3';//کاربر لاگین کرده ولی برنامه نیازی به خرید با لاگین ندارد

    if ((selected == '1') || (document.getElementById("hfUserId").value.length > 0)) {
        
        $.ajax({
            type: "POST",
            url: "/BuyTicket.asmx/GetLoginUserInfo",
            data: {},
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

              
                if (document.getElementById("hfSingleOrGroupInfo").value.toLowerCase() == 'true'
                    // && (document.getElementById("hfHallIsLessChair").value.toString().toLowerCase() == 'false' || $('#drpTicketCount option:selected').val() > 1)
                )//نیازی به ورود اطلاعات مشتری  برای تک تک بلیت ها باشد
                {

                    if (response.d.Name != 'undefined' && response.d.Name != null && response.d.Name.length > 0)
                        $("#txtName0")
                            .val(response.d.Name)   // مقداردهی
                            .prop("readonly", true); // readonly کردن

                    if (response.d.LastName != 'undefined' && response.d.LastName != null && response.d.LastName.length > 0)
                        $("#txtLastName0")
                            .val(response.d.LastName)   // مقداردهی
                            .prop("readonly", true); // readonly کردن

                    if (response.d.Mobile != 'undefined' && response.d.Mobile != null && response.d.Mobile.length > 0)
                        $("#txtMobile0")
                            .val(response.d.Mobile)   // مقداردهی
                            .prop("readonly", true); // readonly کردن

                    if (response.d.NationalCode != 'undefined' && response.d.NationalCode != null && response.d.NationalCode.length > 0)
                        $("#txtNationalCode0")
                            .val(response.d.NationalCode)   // مقداردهی
                            .prop("readonly", true); // readonly کردن
                    if (response.d.Email != 'undefined' && response.d.Email != null && response.d.Email.length > 0)
                        $("#txtEmail0")
                            .val(response.d.Email)   // مقداردهی
                            .prop("readonly", true); // readonly کردن


                }
                else {

                    if (response.d.Name != 'undefined')
                        $("#txtName").val(response.d.Name)

                    if (response.d.LastName != 'undefined')
                        $("#txtLastName").val(response.d.LastName)

                    if (response.d.Mobile != 'undefined')
                        //   $("#txtMobile").val(response.d.Mobile)
                        document.getElementById("txtMobile").value = response.d.Mobile

                    if (response.d.NationalCode != 'undefined')
                        $("#txtNationalCode").val(response.d.NationalCode)

                    if (response.d.Email != 'undefined')
                        $("#txtEmail").val(response.d.Email)


                    $("#txtName").prop("readonly", true);
                    $("#txtLastName").prop("readonly", true);
                    $("#txtMobile").prop("readonly", true);
                    $("#txtNationalCode").prop("readonly", true);
                    $("#txtEmail").prop("readonly", true);
                }



            },
            error: function () {
                alert("Failed to load data");

            }
        });



    }
    else {
            $("#txtName").prop("readonly", false);
        $("#txtLastName").prop("readonly", false);
        $("#txtMobile").prop("readonly", false);
        $("#txtNationalCode").prop("readonly", false);
        $("#txtEmail").prop("readonly", false);
        }

}

$(document).delegate(".CheckloginUser", "click", function () {

    LoadInfoForLoginUser();
});

function persianToEnglish(input) {
    var inputstring = input;
    var persian = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"]
    var english = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"]
    for (var i = 0; i < 10; i++) {
        inputstring = inputstring.toString().replace(persian[i], english[i]);
    }

    return inputstring;
}
function toEnglishDigits(num) {

    const id = {
        '۰': '0',
        '۱': '1',
        '۲': '2',
        '۳': '3',
        '۴': '4',
        '۵': '5',
        '۶': '6',
        '۷': '7',
        '۸': '8',
        '۹': '9',
    }
    return num ? num.toString().replace(/[^0-9.]/g, function (w) {
        return id[w] || w
    }) : null
}
function onlyNumber(id) {
    var DataVal = document.getElementById(id).value;
    document.getElementById(id).value = DataVal.replace(/[^0-9]/g, '');
}

// When the user scrolls down 20px from the top of the document, show the button

//function scrollFunction() {
//    if (document.body.scrollTop > 20 || document.documentElement.scrollTop > 20) {

//        document.body.scrollTop = 400;
//        document.documentElement.scrollTop =400;
//    }
//}

// When the user clicks on the button, scroll to the top of the document

