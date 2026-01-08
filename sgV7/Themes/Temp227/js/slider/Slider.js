window.onload = function () {
    var sliderContainer = document.querySelector('.slider-container');
    var prev = document.querySelector('.slider-prev');
    var next = document.querySelector('.slider-next');
    var $slidesElem = $('.slide');
    var $slideHeaderElem = $('.slide-description-header');
    var $slideDescriptionElem = $('.slide-description-text');
    var tilesContainer = document.querySelectorAll('.tiles-container');
    var $slides = $('.slide').length - 1;
    var $currentSlide = 0;
    var background = "";
    if ($currentSlide > $slidesElem.length)
         background = tilesContainer[$currentSlide + 1].getAttribute('data-bg');
    else
        background = tilesContainer[$currentSlide].getAttribute('data-bg');
    var slideDescription = document.querySelectorAll('.slide-description');
    var slideDescriptionImg = document.querySelectorAll('.slide-description img');
    var slideButtons = document.querySelectorAll('.slide-buttons');
    var timer;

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
        var thisText = $slideDescriptionElem[$currentSlide].getAttribute('data-text');
       var createElem = document.createElement('span');
                    createElem.innerHTML = thisText; 
            $slideDescriptionElem[$currentSlide].appendChild(createElem);
       
        var thisText = $slideHeaderElem[$currentSlide].getAttribute('data-text');
        
           var createElem = document.createElement('span');
           
             createElem.innerHTML = thisText; 
            $slideHeaderElem[$currentSlide].appendChild(createElem);
     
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
            var sliderWidth = sliderContainer.getBoundingClientRect();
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
            background = tilesContainer[$currentSlide].getAttribute('data-bg');
        }
       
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
        background = tilesContainer[$currentSlide].getAttribute('data-bg');
       
        sliderTilesAnimate('next');
        sliderTextAnimate();
    }
}














