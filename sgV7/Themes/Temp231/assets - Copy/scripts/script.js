window.onload = () => {
    var $line = $('.line');
    var $items = $('.header-static-nav ul li');
    var $closemodal = $('.closemodal');
    var $openmodal = $('.openmodal');
    var $selfmodal = $('.self-modal');
    var $openphonemenu = $('.openphonemenu');
    var headermenu = document.querySelector('.header-menu');
    var sliderContainer = document.querySelector('.slider-container');
    var prev = document.querySelector('.slider-prev');
    var next = document.querySelector('.slider-next');
    var $slidesElem = $('.slide');
    var $slideHeaderElem = $('.slide-description-header');
    var $slideDescriptionElem = $('.slide-description-text');

    var $slides = $('.slide').length - 1;
    var $currentSlide = 0;
    var tilesContainer = document.querySelectorAll('.tiles-container');
    var background = '';
    if (tilesContainer.length > 0)
        background = tilesContainer[$currentSlide + 1].getAttribute('data-bg');

    var slideDescription = document.querySelectorAll('.slide-description');
    var slideDescriptionImg = document.querySelectorAll('.slide-description img');
    var slideButtons = document.querySelectorAll('.slide-buttons');
    var timer;
    var modalimages = document.querySelectorAll('.modalswiper .swiper-slide img');
    var opensubsubmenu = document.querySelectorAll('.opensub-submenu');
    var subsubmenu = document.querySelectorAll('.sub-submenu');
    var submenu = document.querySelectorAll('.submenu');
    var hasdropdown = document.querySelectorAll('.hasdropdown');

    $(window).scroll(function () {
        if ($(document).scrollTop() > 100) {
            $('header').css({ 'background-color': '#020c2e', 'border-bottom': '6px solid #275caa' });
        } else {
            $('header').css({ 'background-color': 'transparent', 'border-bottom': '6px solid transparent' });
        }
    });

    if ($(window).width() < 992) {
        hasdropdown.forEach((element, index) => element.addEventListener('click', () => {
            if (window.getComputedStyle(submenu[index]).opacity == '0') {
                for (var i = 0; i < submenu.length; i++) {
                    submenu[i].style.opacity = '0';
                    submenu[i].style.visibility = 'hidden';
                }

                submenu[index].style.opacity = '1';
                submenu[index].style.visibility = 'visible';
            } else {
                submenu[index].style.opacity = '0';
                submenu[index].style.visibility = 'hidden';
            }
        }));
    }

    opensubsubmenu.forEach((element, index) => element.addEventListener('click', () => {
        if (window.getComputedStyle(subsubmenu[index]).display == 'none') {
            subsubmenu[index].style.display = 'block';
        } else {
            subsubmenu[index].style.display = 'none';
        }
    }));

    $closemodal.on('click', function () {
        $('body').css('overflow', 'auto');
        $selfmodal.css({ 'visibility': 'hidden', 'opacity': '0' });
    })

    $openmodal.on('click', function () {
        $('body').css('overflow', 'hidden');
        $selfmodal.css({ 'visibility': 'visible', 'opacity': '1' });
    })

    $openphonemenu.on('click', function () {

        if (window.getComputedStyle(headermenu).opacity == '0') {
            headermenu.style.visibility = 'visible';
            headermenu.style.opacity = '1';
        } else {
            headermenu.style.visibility = 'hidden';
            headermenu.style.opacity = '0';
        }
    })

    const swiper = new Swiper('.swiper', {
        // Optional parameters
        direction: 'horizontal',
        slidesPerView: 2,
        spaceBetween: 40,

        // Navigation arrows
        navigation: {
            nextEl: '.swiper-button-next',
            prevEl: '.swiper-button-prev',
        },

        breakpoints: {
            '1024': {
                slidesPerView: 6,
                spaceBetween: 40,
            },
            '768': {
                slidesPerView: 4,
                spaceBetween: 40,
            }
        }
    });

    const topswiper = new Swiper('.topswiper', {
        // Optional parameters
        direction: 'horizontal',
        loop: true,
        slidesPerView: 1,

        // Navigation arrows
        navigation: {
            nextEl: '.swiper-button-next',
            prevEl: '.swiper-button-prev',
        }
    });

    const modalswiper = new Swiper('.modalswiper', {
        // Optional parameters
        direction: 'horizontal',
        loop: true,
        slidesPerView: 1,

        // Navigation arrows
        navigation: {
            nextEl: '.swiper-button-next',
            prevEl: '.swiper-button-prev',
        }
    });

    const productswiper = new Swiper('.productswiper', {
        // Optional parameters
        direction: 'horizontal',
        slidesPerView: 1,
        spaceBetween: 5,

        breakpoints: {
            '1024': {
                slidesPerView: 5,
                spaceBetween: 5,
            },
            '768': {
                slidesPerView: 3,
                spaceBetween: 5,
            }
        }
    });

    const videoswiper = new Swiper('.videoswiper', {
        // Optional parameters
        direction: 'horizontal',
        slidesPerView: 1,
        spaceBetween: 40,

        // Navigation arrows
        navigation: {
            nextEl: '.swiper-button-next',
            prevEl: '.swiper-button-prev',
        },

        breakpoints: {
            '1024': {
                slidesPerView: 3,
                spaceBetween: 40,
            },
            '768': {
                slidesPerView: 2,
                spaceBetween: 40,
            }
        }
    });

    $line.css({
        left: window.innerWidth
    });

    $items.mouseover(function () {
        $line.css({
            width: jQuery(this).find('> a').outerWidth()
        });
        $line.css({
            left: jQuery(this).find('> a').offset().left - jQuery(this).parent().offset().left
        });
    })

    $items.mouseout(function () {
        $line.css({
            width: '0px'
        });
        $line.css({
            left: window.innerWidth
        });
    })

    function isEven(n) {
        return n % 2 == 0;
    }

    function sliderTextAnimate() {
        if (slideDescriptionImg[$currentSlide]) {
            slideDescriptionImg[$currentSlide].style.opacity = '1';
            slideDescription[$currentSlide].style.top = '40%';
        }
        if (slideButtons[$currentSlide]) {
            slideButtons[$currentSlide].style.transition = '1s';
            slideButtons[$currentSlide].style.transitionDelay = '1s';
            slideButtons[$currentSlide].style.opacity = '1';
            slideButtons[$currentSlide].style.transform = 'translateY(0px)';
        }
        var thisText = "";
        if ($slideDescriptionElem[$currentSlide] != undefined)
            thisText = $slideDescriptionElem[$currentSlide].getAttribute('data-text');

        var splitText = thisText.split(" ");
        for (var i = 0; i < splitText.length; i++) {
            var createElem = document.createElement('span');
            createElem.setAttribute('class', 'slider-appear-text');
            if (isEven(i)) {
                createElem.setAttribute('class', 'slider-appear-text slider-appear-text-1');
            } else {
                createElem.setAttribute('class', 'slider-appear-text slider-appear-text-2');
            }
            createElem.innerHTML = splitText[i];
            if ($slideDescriptionElem[$currentSlide] != undefined)
                 $slideDescriptionElem[$currentSlide].appendChild(createElem);
        }
        var thisText = $slideHeaderElem[$currentSlide].getAttribute('data-text');
        var splitText = thisText.split(" ");
        for (var i = 0; i < splitText.length; i++) {
            var createElem = document.createElement('span');
            createElem.setAttribute('class', 'slider-appear-text');
            if (isEven(i)) {
                createElem.setAttribute('class', 'slider-appear-text slider-appear-text-1');
            } else {
                createElem.setAttribute('class', 'slider-appear-text slider-appear-text-2');
            }
            createElem.innerHTML = splitText[i];
            $slideHeaderElem[$currentSlide].appendChild(createElem);
        }
    }

    function sliderTilesAnimate(nav) {
        if (nav == 'prev') {
            if ($currentSlide == $slidesElem.length - 1) {
                var fakeBackground = tilesContainer[1].getAttribute('data-bg');
                tilesContainer[$currentSlide].setAttribute('style', 'background-image: url(' + fakeBackground + ');');
            } else if ($currentSlide + 2 > $slidesElem.length - 1) {
                var fakeBackground = tilesContainer[0].getAttribute('data-bg');
                tilesContainer[$currentSlide].setAttribute('style', 'background-image: url(' + fakeBackground + ');');
            } else {
                var fakeBackground = tilesContainer[$currentSlide + 2].getAttribute('data-bg');
                tilesContainer[$currentSlide].setAttribute('style', 'background-image: url(' + fakeBackground + ');');
            }
            var sliderWidth = sliderContainer.getBoundingClientRect();
            var divide = sliderWidth.width / 5;
            var divide1 = (Math.floor(divide / 3) + Math.floor(divide / 3));
            var style = 'px;background: url(' + background + ') padding-box fixed center;background-size: cover;';
            var area1 = (sliderWidth.width * sliderWidth.height);
            var area2 = (divide * divide1);
            var count = Math.floor(area1 / area2);
            for (var i = 0; i < count; i++) {
                var tile = document.createElement('div');
                if (isEven(i)) {
                    tile.setAttribute('class', 'slide-blocks slider-appear-text-1');
                } else {
                    tile.setAttribute('class', 'slide-blocks slider-appear-text-2');
                }
                tile.setAttribute('style', 'width:' + divide + 'px;height:' + divide1 + style);
                tilesContainer[$currentSlide].appendChild(tile);
            }
            setTimeout(() => {
                var hide = document.querySelectorAll('.slide-blocks');
                for (var i = 0; i < hide.length; i++) {
                    hide[i].style.opacity = '0';
                }
                tilesContainer[$currentSlide].setAttribute('style', 'background-image: url(' + background + ');');
            }, 800);
        } else {
            var sliderWidth = 0;
            sliderContainer.getBoundingClientRect();
            var divide = sliderWidth.width / 5;
            var divide1 = Math.floor(divide / 3 + divide / 3);
            var style = 'px;background: url(' + background + ') padding-box fixed center;background-size: cover;';
            var area1 = (sliderWidth.width * sliderWidth.height);
            var area2 = (divide * divide1);
            var count = Math.floor(area1 / area2);
            for (var i = 0; i < count; i++) {
                var tile = document.createElement('div');
                if (isEven(i)) {
                    tile.setAttribute('class', 'slide-blocks slider-appear-text-1');
                } else {
                    tile.setAttribute('class', 'slide-blocks slider-appear-text-2');
                }
                tile.setAttribute('style', 'width:' + divide + 'px;height:' + divide1 + style);
                tilesContainer[$currentSlide].appendChild(tile);
            }
            setTimeout(() => {
                var hide = document.querySelectorAll('.slide-blocks');
                for (var i = 0; i < hide.length; i++) {
                    hide[i].style.visibility = 'hidden';
                }
                tilesContainer[$currentSlide].setAttribute('style', 'background-image: url(' + background + ');');
            }, 800);
        }
    }

    sliderTilesAnimate('none');
    sliderTextAnimate();

    prev.addEventListener('click', () => prevF());

    next.addEventListener('click', () => nextF());

    if ($(window).width() <= 768) {
        timer = setInterval(function () {
            nextF();
        }, 5000)
    } else {
        sliderContainer.addEventListener('mouseenter', function () {
            if (timer) { clearInterval(timer); }
        })

        sliderContainer.addEventListener('mouseleave', function () {
            timer = setInterval(function () {
                nextF();
            }, 5000)
        })
    }

    function prevF() {
        if ($currentSlide > 0) {
            $currentSlide = $currentSlide - 1;
        } else {
            $currentSlide = $slides;
        }

        for (var $i = 0; $i < $slidesElem.length; $i++) {
            $slidesElem[$i].classList.remove('active');
            if ($slideDescriptionElem != null && $slideDescriptionElem.length > 0)
                $slideDescriptionElem[$i].innerHTML = "";
            $slideHeaderElem[$i].innerHTML = "";
            tilesContainer[$i].innerHTML = "";
            tilesContainer[$i].setAttribute('style', 'background-image: url(' + tilesContainer[$i].getAttribute('data-bg') + ');');
            if (slideDescriptionImg[$i]) {
                slideDescriptionImg[$i].style.opacity = '0';
            }
            if (slideButtons[$i]) {
                slideButtons[$i].style.transition = '0s';
                slideButtons[$i].style.transitionDelay = '0s';
                slideButtons[$i].style.opacity = '0';
                slideButtons[$i].style.transform = 'translateY(50px)';
            }
        }

        $slidesElem[$currentSlide].classList.add('active');
        if ($currentSlide >= $slidesElem.length - 1) {
            background = tilesContainer[0].getAttribute('data-bg');
        } else {
            background = tilesContainer[$currentSlide + 1].getAttribute('data-bg');
        }
        sliderTilesAnimate('prev');
        sliderTextAnimate();
    }

    function nextF() {
        if ($slides > $currentSlide) {
            $currentSlide = $currentSlide + 1;
        } else {
            $currentSlide = 0;
        }

        for (var $i = 0; $i < $slidesElem.length; $i++) {
            $slidesElem[$i].classList.remove('active');
            if ($slideDescriptionElem[$i] != undefined)
                $slideDescriptionElem[$i].innerHTML = "";
            if ($slideHeaderElem[$i] != undefined)
                $slideHeaderElem[$i].innerHTML = "";
            tilesContainer[$i].innerHTML = "";
            tilesContainer[$i].setAttribute('style', 'background-image: url(' + tilesContainer[$i].getAttribute('data-bg') + ');');
            if (slideDescriptionImg[$i]) {
                slideDescriptionImg[$i].style.opacity = '0';
            }
            if (slideButtons[$i]) {
                slideButtons[$i].style.transition = '0s';
                slideButtons[$i].style.transitionDelay = '0s';
                slideButtons[$i].style.opacity = '0';
                slideButtons[$i].style.transform = 'translateY(50px)';
            }
        }

        $slidesElem[$currentSlide].classList.add('active');
        if ($currentSlide >= $slidesElem.length - 1) {
            background = tilesContainer[0].getAttribute('data-bg');
        } else {
            background = tilesContainer[$currentSlide + 1].getAttribute('data-bg');
        }
        sliderTilesAnimate('next');
        sliderTextAnimate();
    }

    console.log("Theme by: https://mmzand.ir");





}