function validateAmount() {
    var $amount = $('#txtTopUpAmount'),
        $err = $('#errAmount'),
        val = $.trim($amount.val());

    if (val === '' || isNaN(val) || parseInt(val, 10) < 10000) {
        $err.show();
        $amount.focus();
        return false;
    }
    $err.hide();
    return true;
}

function startTopUpAjax() {

    if (typeof (Page_ClientValidate) === 'function') {
        if (!Page_ClientValidate('btnTopUp')) {
            return false; // اگر اعتبارسنجی شکست، جلوی ارسال فرم را بگیر
        }
    }

    var amount = $('#txtTopUpAmount').val().trim().replace(/,/g, '');

    // دکمه را موقتاً غیرفعال و پیام وضعیت...
    $('#btnTopUp').prop('disabled', true);
    $('#lblTopUpMessage').text('درحال اتصال به بانک...');
    var e = {

        paymentId: $("#rdPayment input:checked").val() == undefined ? selectedText == undefined ? null : selectedText : $("#rdPayment input:checked").val(),
        amount: amount,

    };
    $.ajax({
        type: "POST",
        url: "/WalletService.asmx/StartTopUp",
        data: JSON.stringify(e),   // ورودی متد
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (e) {
            $('#btnTopUp').prop('disabled', false);
            //var d = resp.d || resp;                 // .d در PageMethods کلاسیک
            //if (d.IsSuccess) {
            //    window.location.href = d.RedirectUrl;   // هدایت به بانـک
            //} else {
            //    $('#lblTopUpMessage').text(d.Message);
            //}
            if (null != e.d.Message) {
                alert(e.d.Message)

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

        },
        error: function () {
            $('#btnTopUp').prop('disabled', false);
            $('#lblTopUpMessage').text('خطا در ارتباط با سرور');
        }
    });

    return false;   // همیشه مانع پست‌بک می‌شویم
}

/* پنهان کردن ستاره در حین تایپ */
$(function () {
    $('#txtTopUpAmount').on('input', function () {
        if ($.trim(this.value) !== '') $('#errAmount').hide();
    });
});
function allowOnlyNumbers(evt) {
    var charCode = (evt.which) ? evt.which : evt.keyCode;

    // اعداد 0 تا 9 در کیبورد
    if (charCode >= 48 && charCode <= 57)
        return true;

    // اجازه backspace، delete، arrow keys
    if (charCode === 8 || charCode === 46 || charCode === 37 || charCode === 39)
        return true;

    return false;
}
$(function () {
    $('.form-control').filter('#<%= txtFrom.ClientID %>, #<%= txtTo.ClientID %>')
        .datepicker({
            format: 'yyyy/mm/dd',
            autoclose: true,
            orientation: 'bottom auto',
            language: 'fa',      // برای RTL
            rtl: true
        });
});
function formatNumber(el) {
    // حذف هر چیزی به جز عدد
    var value = el.value.replace(/,/g, '').replace(/\D/g, '');
    // اضافه کردن جداکننده سه رقمی
    if (value) {
        el.value = value.replace(/\B(?=(\d{3})+(?!\d))/g, ",");
    } else {
        el.value = "";
    }
}
function formatNumberAndClean(el) {
    // حذف همه ویرگول‌ها
    let raw = el.value.replace(/,/g, '');

    // اگه خالی بود یا صفر شد، خالی بگذار
    if (!raw) {
        el.value = '';
        return;
    }

    // فقط اعداد
    raw = raw.replace(/\D/g, '');

    // فرمت سه‌رقمی
    el.value = raw.replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}

// این تابع قبل از ارسال فرم، ویرگول‌ها رو حذف می‌کنه
function removeCommasBeforeSubmit() {
    var txt = document.getElementById("txtTopUpAmount");
    if (txt) {
        txt.value = txt.value.replace(/,/g, '');
    }
}
function validateAmount(sender, args) {
    var val = args.Value;
    var num = parseInt(val.replace(/,/g, '').trim(), 10);
    args.IsValid = !isNaN(num) && num >= 10000 && num <= 100000000;

}

