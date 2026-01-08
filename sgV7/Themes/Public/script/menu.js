$(".fa-bars").before("<span style='color: white;padding-left: 9px;'>منو</span>");

$(".navbar-right").before("<li class='dropdown closemenubar' style='position: inherit;'><a class='closemenu'><i class='fa fa-times menu' style='font-size: 22px;padding:10px;color:white!important;'></i></a></li>");
$(".closemenu").click(function () {
    $('#navbar-menu').removeClass('in');
    $(".navbar-toggle i").removeClass("fa fa-times");
    $(".navbar-toggle i").addClass("fa fa-bars");
});