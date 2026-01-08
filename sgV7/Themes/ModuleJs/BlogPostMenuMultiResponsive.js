function adaptBlog() {
    $(".rmm-blog").each(function () {
        var s = 0;
        $(".rmm-blog-menu").children("li").each(function () {
      
            $(this).parent().hasClass("rmm-blog-menu") && ((s = $(this).outerWidth()) > 0 && s)
        }), s = (s = $(".rmm-blog").css("max-width")).replace("px", ""), $(this).parent().width() > s ? ($(".rmm-blog-menu").removeClass("rmm-blog-mobile"), $(".rmm-blog-menu ul").removeClass("rmm-blog-subview"), $(".rmm-blog-menu li").removeClass("rmm-blog-subover-hidden"), $(".rmm-blog-menu li").removeClass("rmm-blog-subover-visible"), $(".rmm-blog-menu a").removeClass("rmm-blog-subover-header"), $(".rmm-blog-toggled").removeClass("rmm-blog-closed"), $(".rmm-blog-toggled").hide()) : ($(".rmm-blog-menu").addClass("rmm-blog-mobile"), $(".rmm-blog-toggled").show(), $(".rmm-blog-toggled").addClass("rmm-blog-closed"))
    })
}

function responsiveMultiBlog() {
    $(".rmm-blog").each(function () {
        $(this).find("ul").addClass("rmm-blog-submenu"), $(this).find("ul:first").addClass("rmm-blog-menu"), $(this).find("ul:first").removeClass("rmm-blog-submenu"), $(this).find(".rmm-blog-submenu").prepend('<li class="rmm-blog-back"><a href="#">back</a></li>'), $(this).find("ul").prev().addClass("rmm-blog-dropdown");
        var s = 0,
            e = 0;
        $(".rmm-blog-menu").children("li").each(function () {
            $(this).parent().hasClass("rmm-blog-menu") && ((e = $(this).outerWidth()) > 0 && (s += e), console.log(e))
        }), $.support.leadingWhitespace ? $(this).css("max-width", s + 5 + "px") : $(this).css("width", s + 5 + "px");
        var m = "";
        m += '<div class="rmm-blog-toggled rmm-blog-view rmm-blog-closed">', m += '<div class="rmm-blog-toggled-controls">', m += '<div class="rmm-blog-toggled-title">Menu</div>', m += '<div class="rmm-blog-toggled-button"><span>&nbsp;</span><span>&nbsp;</span><span>&nbsp;</span></div>', m += "</div>", m += "</div>", $(this).prepend(m)
    }), $(".rmm-blog-dropdown").click(function (s) {
        if ($(this).parents(".rmm-blog-menu").hasClass("rmm-blog-mobile")) {
            s.preventDefault(), s.stopPropagation(), $(this).next().addClass("rmm-blog-subview");
            var e = $(this).parent().index();
            $(this).parent().parent().children("li").each(function () {
                e == $(this).index() ? ($(this).removeClass("rmm-blog-subover-hidden"), $(this).addClass("rmm-blog-subover-visible")) : ($(this).removeClass("rmm-blog-subover-visible"), $(this).addClass("rmm-blog-subover-hidden"))
            }), $(this).addClass("rmm-blog-subover-header")
        }
    }), $(".rmm-blog-back a").click(function () {
        $(this).parent().parent().prev().removeClass("rmm-blog-subover-header"), $(this).parent().parent().removeClass("rmm-blog-subview"), $(this).parent().parent().parent().parent().find("li").removeClass("rmm-blog-subover-hidden")
    }), $(".rmm-blog-toggled, .rmm-blog-toggled .rmm-blog-button").click(function () {
        $(this).is(".rmm-blog-closed") ? $(this).removeClass("rmm-blog-closed") : $(this).addClass("rmm-blog-closed")
    })
}
jQuery(window).load(function () {
    responsiveMultiBlog(), adaptBlog()
}), $(window).resize(function () {
  
    adaptBlog()
}),
    function (s) {
        s(document).on("click", "#left ul.nav li.parent > a > span.sign", function () {
            s(this).find("span:first").toggleClass("icon-minus")
        }), s("#left ul.nav li.parent.active > a > span.sign").find("span:first").addClass("icon-minus"), s("#left ul.nav li.current").parents("ul.children").addClass("in")
    }(window.jQuery);