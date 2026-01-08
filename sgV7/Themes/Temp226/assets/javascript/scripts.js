function mouseIN(a) {
  a.style.filter = "grayscale(0%)";
}

function mouseOUT(r) {
  r.style.filter = "grayscale(100%)";
}

function openclosemenu(t) {
  if ($(t).attr("data-pos") == "open") {
    $(t).attr("data-pos", "close");
    var menubox = $(t).attr("data-menu");
    $("." + menubox).css("display", "none");
  } else {
    $(t).attr("data-pos", "open");
    var menubox = $(t).attr("data-menu");
    $("." + menubox).css("display", "block");
  }
}
