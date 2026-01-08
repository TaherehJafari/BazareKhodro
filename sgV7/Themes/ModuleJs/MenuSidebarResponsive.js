$(document).ready(function () {
    var trigger = $('.hamburger'), overlay = $('.overlay'), isClosed = !1; trigger.click(function () { hamburger_cross() }); function hamburger_cross() { if (isClosed == !0) { overlay.hide(); trigger.removeClass('is-open'); trigger.addClass('is-closed'); isClosed = !1 } else { overlay.show(); trigger.removeClass('is-closed'); trigger.addClass('is-open'); isClosed = !0 } }
    $('[data-toggle="offcanvas"]').click(function () { $('#wrapper').toggleClass('toggled') })
})