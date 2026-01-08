$(document).ready(function () {
  $('body > *').persiaNumber();
  
  //home-slider
  $(".home-slider__wrapper").owlCarousel({
    rtl: true,
    autoplay: true,
    loop: true,
    nav: false,
    dots: true,
    items: 1,
    slideSpeed: 2500,
    smartSpeed: 2500,
    animateOut: 'fadeOut'
  });
});