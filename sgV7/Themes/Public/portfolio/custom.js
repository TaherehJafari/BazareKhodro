(function($) {

$(document).ready(function(){
    var swiperSlider = new Swiper('.swiper-parent',{
        paginationClickable: false,
        slidesPerView: 1,
        grabCursor: true,
        autoplay: 3000,
        speed: 1000,
        autoplayHoverPause: true,
        onSwiperCreated: function(swiper){
            $('[data-caption-animate]').each(function(){
                var $toAnimateElement = $(this);
                var toAnimateDelay = $(this).attr('data-caption-delay');
                var toAnimateDelayTime = 0;
                if( toAnimateDelay ) { toAnimateDelayTime = Number( toAnimateDelay ) + 750; } else { toAnimateDelayTime = 750; }
                if( !$toAnimateElement.hasClass('animated') ) {
                    $toAnimateElement.addClass('not-animated');
                    var elementAnimation = $toAnimateElement.attr('data-caption-animate');
                    setTimeout(function() {
                        $toAnimateElement.removeClass('not-animated').addClass( elementAnimation + ' animated');
                    }, toAnimateDelayTime);
                }
            });
        },
        onSlideChangeStart: function(swiper){
            $('#slide-number-current').html(swiper.activeIndex + 1);
            $('[data-caption-animate]').each(function(){
                var $toAnimateElement = $(this);
                var elementAnimation = $toAnimateElement.attr('data-caption-animate');
                $toAnimateElement.removeClass('animated').removeClass(elementAnimation).addClass('not-animated');
            });
        },
        onSlideChangeEnd: function(swiper){
            $('#slider .swiper-slide').each(function(){
                if($(this).find('video').length > 0) { $(this).find('video').get(0).pause(); }
            });
            $('#slider .swiper-slide:not(".swiper-slide-active")').each(function(){
                if($(this).find('video').length > 0) {
                    if($(this).find('video').get(0).currentTime != 0 ) $(this).find('video').get(0).currentTime = 0;
                }
            });
            if( $('#slider .swiper-slide.swiper-slide-active').find('video').length > 0 ) { $('#slider .swiper-slide.swiper-slide-active').find('video').get(0).play(); }

            $('#slider .swiper-slide.swiper-slide-active [data-caption-animate]').each(function(){
                var $toAnimateElement = $(this);
                var toAnimateDelay = $(this).attr('data-caption-delay');
                var toAnimateDelayTime = 0;
                if( toAnimateDelay ) { toAnimateDelayTime = Number( toAnimateDelay ) + 300; } else { toAnimateDelayTime = 300; }
                if( !$toAnimateElement.hasClass('animated') ) {
                    $toAnimateElement.addClass('not-animated');
                    var elementAnimation = $toAnimateElement.attr('data-caption-animate');
                    setTimeout(function() {
                        $toAnimateElement.removeClass('not-animated').addClass( elementAnimation + ' animated');
                    }, toAnimateDelayTime);
                }
            });
        }
    });

    if(typeof swiperSlider.slides != 'undefined'){
        $('#slider-arrow-left').on('click', function(e){
            e.preventDefault();
            swiperSlider.swipePrev();
        });

        $('#slider-arrow-right').on('click', function(e){
            e.preventDefault();
            swiperSlider.swipeNext();
        });

        $('#slide-number-current').html(swiperSlider.activeIndex + 1);
        $('#slide-number-total').html(swiperSlider.slides.length);
    }
});


$(document).ready(function($) {

    var ocPortfolio = $("#oc-portfolio");

    ocPortfolio.owlCarousel({
        margin: 1,
        autoplay: true,
        autoplayHoverPause: true,
        dots: false,
        nav: true,
        navText : ['<i class="icon-angle-left"></i>','<i class="icon-angle-right"></i>'],
        responsive:{
            0:{ items:1 },
            600:{ items:2 },
            1000:{ items:3 },
            1200:{ items:4 }
        }
    });

});



$(document).ready(function($) {

    var ocClients = $("#oc-clients");

    ocClients.owlCarousel({
        margin: 30,
        loop: true,
        nav: false,
        autoplay: true,
        dots: false,
        autoplayHoverPause: true,
        responsive:{
            0:{ items:2 },
            480:{ items:3 },
            768:{ items:4 },
            992:{ items:5 },
            1200:{ items:6 }
        }
    });


    $('.webform-component-checkboxes label').on('click', function(){
        description = $(this).closest('.webform-component-checkboxes').find('.description');
        if(description.hasClass('show')){
            $(this).closest('.webform-component-checkboxes').find('.description').addClass('hide');        
            $(this).closest('.webform-component-checkboxes').find('.description').removeClass('show');        
        }else{
            $(this).closest('.webform-component-checkboxes').find('.description').addClass('show');        
            $(this).closest('.webform-component-checkboxes').find('.description').removeClass('hide');        
        }
    });

});

$(window).load(function(){

    var $container = $('#portfolio');

    $container.isotope({layoutMode: 'fitRows', transitionDuration: '0.65s' });

    $('#portfolio-filter a').click(function(){
        $('#portfolio-filter li').removeClass('activeFilter');
        $(this).parent('li').addClass('activeFilter');
        var selector = $(this).attr('data-filter');
        $container.isotope({ filter: selector });
        return false;
    });

    $('#portfolio-shuffle').click(function(){
        $container.isotope('updateSortData').isotope({
            sortBy: 'random'
        });
    });

    $(window).resize(function() {
        $container.isotope('layout');
    });
});

}(jQuery));