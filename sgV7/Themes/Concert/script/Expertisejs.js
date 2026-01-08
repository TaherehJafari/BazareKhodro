
function addComma(e) {

    var splitter = document.getElementById("inpSpilitterMoney").value;
    for (var t = new RegExp("(-?[0-9]+)([0-9]{3})"); t.test(e);) e = e.replace(t, "$1" + splitter + "$2");
    return e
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
document.addEventListener("DOMContentLoaded", function () {
    const cfg = window.ExpertisePageConfig;
    if (!cfg) {
        console.error("⚠️ ExpertisePageConfig not found");
        return;
    }

    const lblTotal = document.getElementById(cfg.lblTotalPriceId);
    const ddlCars = document.getElementById(cfg.ddlCarsId);

    // 🧮 تغییر مبلغ لحظه‌ای وقتی تیک‌ها عوض میشن
    document.addEventListener('change', function (e) {
        // ✅ محاسبه مجموع کارشناسی‌ها
        if (e.target.classList.contains('chkExpertise')) {
            let total = 0;
            document.querySelectorAll('.chkExpertise').forEach(chk => {
                if (chk.checked) total += parseInt(chk.dataset.price || "0");
            });
            if (lblTotal) lblTotal.innerText = total.toLocaleString('fa-IR');
        }

        // ✅ نمایش بانک فقط برای پرداخت آنلاین
        if (e.target.name === cfg.rdPeymentTypeName) {
            const bankDiv = document.getElementById("divBank");
            if (e.target.value === "1")
                bankDiv.style.display = 'block';
            else
                bankDiv.style.display = 'none';
        }
    });

    // 🧾 کلیک روی دکمه پرداخت
    const btnPay = document.getElementById("btnPay");
    if (btnPay) {
        btnPay.addEventListener("click", function () {
            const total = lblTotal ? lblTotal.innerText.replace(/,/g, '') : "0";
            const paymentTypeInput = document.querySelector(`input[name="${cfg.rdPeymentTypeName}"]:checked`);
            const bankInput = document.querySelector(`input[name="${cfg.rdPaymentName}"]:checked`);

            if (!paymentTypeInput) {
                alert("لطفاً روش پرداخت را انتخاب کنید.");
                return;
            }

            const paymentType = parseInt(paymentTypeInput.value);
            const bankId = bankInput ? parseInt(bankInput.value) : 0;
            const carDetailId = ddlCars ? parseInt(ddlCars.value) : 0;
            const userId = cfg.userId || 0;
            if (userId === 0) {
                alert("برای ادامه لطفاً وارد حساب کاربری شوید.");
                return;
            }
            alert(userId)
            // 🔹 جمع‌آوری کارشناسی‌ها
            const items = [];
            document.querySelectorAll('.chkExpertise').forEach(chk => {
                if (chk.checked) {
                    const container = chk.closest('.checkbox');
                    const expertiseId = container.querySelector('input[id*="hfExpertiseId"]').value;
                    const price = chk.getAttribute('data-price');
                    items.push({ ExpertiseId: parseInt(expertiseId), Price: parseInt(price) });
                }
            });

            if (items.length === 0) {
                alert("لطفاً حداقل یک نوع کارشناسی انتخاب کنید.");
                return;
            }

            const totalPrice = items.reduce((sum, i) => sum + i.Price, 0);
            if (lblTotal) lblTotal.innerText = totalPrice.toLocaleString();

            const data = {
                userId: userId,
                carDetailId: carDetailId,
                paymentType: paymentType,
                bankId: bankId,
                totalPrice: totalPrice,
                expertiseItemsJson: JSON.stringify(items)
            };
            $.ajax({
                type: "POST",
                url: "/ExpertiseOp.asmx/StartExpertisePayment",
                data: JSON.stringify(data),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (e) {
                   
                    if (null != e.d.Message) {
                        $("#LoadingSave").hide()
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
                    $("#LoadingSave").hide()
                },
                failure: function (e) {
                    alert(e.d), $("#LoadingSave").hide()
                },
                error: function (e) {
                    alert(e.d), $("#LoadingSave").hide()
                }
            })
           
        });
    }
});


