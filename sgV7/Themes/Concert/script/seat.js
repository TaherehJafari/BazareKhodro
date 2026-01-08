function doit() {
    $.each(Seats, function(n) {
        spaths[n] = {
            name: "x" + n,
            path: Seats[n].Path
        }
    });
    jQuery.fn.vectorMap("addMap", "map", {
        width: w,
        height: h,
        
        paths: spaths
    });
    $.each(Seats, function(n) {
        statusSeats[n] = Seats[n].status
    })
}

function getTooltip(n) {
    var t = Seats[n];
    return '<table class="tooltiptd"><tr><td>موقعیت<\/td><td>' + t.Area + "<\/td><\/tr><tr><td>ردیف<\/td><td>" + t.row + "<\/td><\/tr><tr><td>شماره <\/td><td>" + t.seatNumber + "<\/td><\/tr><tr><td>قیمت<\/td><td>" + t.Price + " ریال<\/td><\/tr><\/table>"
}

function refreshSeatView() {
    mapObj.clearSelectedRegions();
    mapObj.setSelectedRegions(backet);
    $("#tcnt").html(backet.length);
    var n = 0;
    $.each(backet, function(t, i) {
        n += parseInt(Seats[i].Price.replace(",", "").replace(",", "").replace(",", ""))
    });
    $("#tprice").html(itpro(n))
}

function itpro(n) {
    n += "";
    n = n.replace(",", "");
    n = n.replace(",", "");
    n = n.replace(",", "");
    n = n.replace(",", "");
    n = n.replace(",", "");
    n = n.replace(",", "");
    x = n.split(".");
    y = x[0];
    z = x.length > 1 ? "." + x[1] : "";
    for (var t = /(\d+)(\d{3})/; t.test(y);) y = y.replace(t, "$1,$2");
    return y + z
}

function removeFromBasket(n) {
    backet = jQuery.grep(backet, function(t) {
        return t !== n
    })
}

function AddToBasket(n) {
    backet.push(n)
}

function GetRow(n) {
    return '<input id="R_' + n + '" type="hidden" name="seats" value="' + n + '"/>'
}

function AddToTable(n) {
    var t = GetRow(n);
    return $("#basketholder").append(t), 1
}

function removeRow(n) {
    $("#R_" + n + "").remove()
}

function OnClickRemoveBtn(n) {
    removeFromBasket("" + n + "");
    refreshSeatView();
    removeRow(n)
}

function ClickOnCode(n, t) {
    var r = Seats[t],
        i;
    r.status == "Avaible" ? (i = jQuery.inArray(t, backet) != -1, i ? (removeFromBasket(t), removeRow(t)) : (AddToBasket(t), AddToTable(t)), refreshSeatView()) : n.preventDefault()
}

function completwork() {
    $("#loadingIcon").show();
    $("#nextBtn").attr("disabled", "disabled");
    $.ajax({
        type: "POST",
        url: "/booking/CanReserveSignal",
        cache: !1,
        data: $("#target").serialize(),
        success: function(n) {
            n.result ? $("#target").submit() : ($("#alerttmessage").html(n.errormessage), $("#alerttmessage").show(), $("#loadingIcon").hide(), $("#nextBtn").removeAttr("disabled", "disabled"))
        }
    })
}

function renderMap() {
    $("#map").vectorMap({
        map: "map",
        backgroundColor: "#fbfbfb",
        series: {
            regions: [{
                values: statusSeats,
                scale: {
                    Sold: "#e1494a",
                    Avaible: "#6ea93d",
                    blue: "#2196F3",
                    notavailable: "#8f8f8f",
                    Reserve: "#f6d774",
                    obstacle: "#795548"
                }
            }]
        },
        onRegionTipShow: function(n, t, i) {
            Seats[i].status != "Avaible" ? t.html("غیر قابل خرید") : t.html(getTooltip(i));
            ios && ClickOnCode(n, i)
        },
        regionsSelectable: !1,
        regionStyle: {
            initial: {
                fill: "#6ea93d"
            },
            selected: {
                fill: "#569cd1"
            }
        },
        onRegionClick: function(n, t) {
            ClickOnCode(n, t)
        },
        onRegionOver: function() {
            lastscale != -1 && lablesizeOpt(lastscale)
        },
        regionLabelStyle: {
            initial: {
                "font-weight": "normal",
                "font-size": "2",
                fill: "white"
            },
            hover: {
                fill: "white"
            }
        },
        labels: {
            regions: {
                render: function(n) {
                    if (Seats[n].status == "Avaible" || Seats[n].status == "Sold") return Seats[n].seatNumber
                }
            }
        },
        onViewportChange: function(n, t) {
            lastscale = t;
            lablesizeOpt(lastscale)
        }
    });
    mapObj = $("#map").vectorMap("get", "mapObject")
}

function addError() {
    $("#alertdiv").html('<div class="alert warning-border" role="alert"><button type="button" class="close" data-dismiss="alert" aria-label="Close"><span aria-hidden="true">×<\/span><\/button><i class="fa fa-warning"><\/i> <span>خطا<\/span><\/div>')
}

function lablesizeOpt(n) {
    var i = $("#map").vectorMap("get", "mapObject"),
        e, t;
    if (i) {
        var r = i.regions,
            u = 2,
            f = ~~Math.min(Math.max(u * n, u), 23);
        for (e in r) t = r[e].element.label, t && f != 5 && t.node.setAttribute("font-size", f)
    }
}
var backet = [],
    mapObj, statusSeats = {},
    spaths = {},
    lastscale = -1,
    ios = navigator.userAgent.match(/(iPod|iPhone|iPad)/)