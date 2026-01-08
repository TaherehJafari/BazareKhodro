var svgPath = window.svgPath || '/layout/images/icomoon/symbol-defs.svg';
const spriteAjax = new XMLHttpRequest();

spriteAjax.open('GET', svgPath, true);
spriteAjax.send();
spriteAjax.onload = function (data) {
    if (spriteAjax.status != 404) {
        let div = document.createElement('div');
        div.innerHTML = spriteAjax.responseText;
        document.body.insertBefore(div, document.body.childNodes[0]);
    }
}

$("#mce-Mobile").keyup(function (e) {
    var t = this.value,
        a = e.which ? e.which : e.keyCode;
    if (a >= 1776 && a <= 1785) {
        i = a - 1728;
        t = String.fromCharCode(i)
    } else if (a >= 1632 && a <= 1641) {
        var i = a - 1584;
        t = String.fromCharCode(i)
    }
    this.value = t.replace(/[^0-9\.]/g, "")
});
function CheckMobile() {
    var regex = new RegExp("^(\\+98|0)?9\\d{9}$");
    var result = regex.test($("#mce-Mobile").val());
    return result;
}
function validateEmail(email) {
    var re = /\S+@\S+\.\S+/;
    return re.test(email);
}
function ContactSave() {

    var error = false;
    if ($("#mce-EMAIL").val().length == 0 || $("#mce-FNAME").val().length == 0 || $("#mce-LNAME").val().length == 0 || $("#mce-Mobile").val().length == 0 || $("#mce-Description").val().length == 0)
        error = true;
    if (error) {
        alert("فیلد های ستاره دار را وارد کنید");
        return;
    }
    else if (!validateEmail($("#mce-EMAIL").val())) {
        alert("فرمت ایمیل صحیح نمی باشد");
        return;
    }
    else if (!CheckMobile($("#mce-Mobile").val())) {
        alert("فرمت موبایل صحیح نمی باشد");
        return;
    }

    // alert($("#mce-EMAIL").val() + ' ' + $("#mce-FNAME").val() + ' ' + $("#mce-LNAME").val() + ' ' + $("#mce-Mobile").val())
    $.ajax({
        dataType: "json",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: '{"mceEMAIL":"' + $("#mce-EMAIL").val() + '","mceFNAME":"' + $("#mce-FNAME").val() + '","mceLNAME":"' + $("#mce-LNAME").val() + '","mceMobile":"' + $("#mce-Mobile").val() + '","mceDescription":"' + $("#mce-Description").val() + '"}',
        url: "/WebMethods.aspx/SaveContact",
        success: function (data) {
            alert('اطلاعات با موفقیت ثبت شد');
            $("#mce-EMAIL").val('');
            $("#mce-FNAME").val('');
            $("#mce-LNAME").val('');
            $("#mce-Mobile").val('');


        },
        error: function (error) {
            //console.log(error);
            alert(error);
        }
    });
}




function onClassChange(element, callback) {
    const observer = new MutationObserver((mutations) => {
        mutations.forEach((mutation) => {
            if (
                mutation.type === 'attributes' &&
                mutation.attributeName === 'class'
            ) {
                callback(mutation.target);
            }
        });
    });
    observer.observe(element, { attributes: true });
    return observer.disconnect;
}

const hamburgers = document.querySelectorAll('a.naviToggle')
const reservationButtons = document.querySelectorAll('a#bodrum_all')

const navigation = {
    isOpen: false,
    close: function () {
        document.body.classList.remove('reservationOpen', 'naviOpen')
        hamburgers.forEach(burger => burger.classList.remove('active'))
        reservationButtons.forEach(burger => burger.classList.remove('active'))
        this.isOpen = false

        const scrollY = document.body.style.top
        document.body.style.position = ''
        document.body.style.top = ''
        window.scrollTo(0, parseInt(scrollY || '0') * -1)
    },

    open: function () {
        document.body.classList.add('naviOpen')
        document.body.classList.remove('showSpaces')
        hamburgers.forEach(burger => burger.classList.add('active'))
        this.isOpen = true

        document.body.style.top = `-${window.scrollY}px`
        document.body.style.position = 'fixed'
    },

    toggle: function () {
        if (this.isOpen) {
            this.close()
        } else {
            this.open()
        }
    },
    init: function () {
        document.querySelectorAll('nav[data-desktop] a[href]').forEach(link => {
            const href = link.hasAttribute('href') ? link.getAttribute('href') : null
            if (href && (href === location.href || href === location.pathname)) {
                link.classList.add('active')
            }
        })

        const lists = document.querySelector('nav[data-desktop] .lists')
        if (lists && lists.childElementCount == 2) {
            lists.querySelectorAll('ul ul').forEach(ul => ul.classList.add('hidden-md'))
        }
    },
}
const reservation = {
    step: 1,
    place: null,
    space: null,
    spaceType: null,
    panel: null,
    checkAvailButtonId: null,
    checkAvailButtonLinkId: null,
    destinations: [],
    spaces: [],
    spacesButtons: [],
    images: [],

    open: function () {
        navigation.open()
        reservationButtons.forEach(burger => burger.classList.add('active'))
        document.body.classList.add('reservationOpen')
    },
    close: function () {
        navigation.close()
        reservationButtons.forEach(burger => burger.classList.remove('active'))
    },

    selectPlace: function (place) {
        this.place = place
        this.step = 2
        this.panel.setAttribute('data-step', 2)
        this.panel.querySelector('.space-panel').setAttribute('data-place', place)
        this.space = 'all'
        this.changeImage('all')


        console.log(this.step, this.place)

        const allSpace = this.spaces.filter(s => s.getAttribute('data-space') == `${this.place}_${this.space}`)
        if (allSpace[0]) {
            allSpace[0].checked = true
            this.setType(allSpace[0])
            this.selectSpaceInfoButton(allSpace[0])
        }
    },

    selectSpace: function (space) {
        this.setType(space)
        const spc = space.getAttribute('data-space').split('_')

        this.selectSpaceInfoButton(space)

        if (spc[1]) {
            this.changeImage(spc[1])
        } else {
            this.changeImage(space.getAttribute('data-space'))
        }
    },

    selectSpaceInfoButton(space) {
        this.panel.querySelectorAll('.space-button').forEach(btn => btn.classList.remove('active'))
        this.panel.querySelector(`.space-button[data-space="${space.getAttribute('data-space')}"]`)?.classList.add('active')
    },

    setType(space) {
        let type = null

        if (space.hasAttribute('data-venue')) {
            type = 'venue'
            this.initialiseSevenRooms(space.getAttribute('data-venue'))
        }
        if (space.hasAttribute('data-link')) {
            type = 'link'
        }
        this.spaceType = type
        this.panel.querySelector('.space-panel').setAttribute('data-type', type)
    },

    changeImage: function (space) {
        this.images.forEach(i => i.classList.remove('top'))
        if (space) {
            const img = this.images.filter(img => img.getAttribute('data-space') == `${this.place}_${space}`)
            if (img[0]) {
                img[0].classList.add('top')
            }
        }
    },

    initialiseSevenRooms(venueId) {

        const options = {
            venueId: venueId,
            allVenues: [],
            triggerId: this.checkAvailButtonId,
            type: 'reservations',
            styleButton: false
        }

        if (venueId == 'templatemykonosgroup') {
            options.allVenues = this.spaces.filter(space => {
                return space.getAttribute('data-space').startsWith('mykonos_') && space.hasAttribute('data-venue') && space.getAttribute('data-venue') != 'templatemykonosgroup'
            }).map(space => space.getAttribute('data-venue'))
        }

        if (venueId == 'templatebodrumgroup') {
            options.allVenues = this.spaces.filter(space => {
                return space.getAttribute('data-space').startsWith('bodrum_') && space.hasAttribute('data-venue') && space.getAttribute('data-venue') != 'templatebodrumgroup'
            }).map(space => space.getAttribute('data-venue'))
        }

        SevenroomsWidget.init(options)
    },

    init: function () {
        this.panel = document.querySelector('nav[data-reservation]')
        if (!this.panel) return

        this.destinations = Array.from(this.panel.querySelectorAll('a[data-place]'))
        this.spaces = Array.from(this.panel.querySelectorAll('input[data-space]'))
        this.images = Array.from(this.panel.querySelectorAll('.img[data-space]'))
        this.checkAvailButtonId = 'sr-checkAvailability'
        this.checkAvailButtonLinkId = 'lk-checkAvailability'

        this.destinations.forEach(dest => {
            dest.addEventListener('click', (e) => {
                e.preventDefault()
                this.destinations.forEach(d => d.classList.remove('active'))
                dest.classList.add('active')
                this.selectPlace(dest.getAttribute('data-place'))
            })
        })

        const spaceInfoControls = this.panel.querySelector('.spaceInfoControls .space-toggles')
        this.spaces.forEach(space => {
            space.addEventListener('click', e => {
                this.selectSpace(space)
            })

            if (spaceInfoControls) {
                const spacePlace = space.parentElement.getAttribute('data-place')
                const spaceId = space.getAttribute('data-space')
                const button = document.createElement('span')
                button.classList.add('space-button')
                button.setAttribute('data-space', spaceId)
                button.setAttribute('data-place', spacePlace)
                button.addEventListener('click', e => {
                    this.selectSpace(space)
                    space.checked = true
                })
                button.innerHTML = document.querySelector(`label[for="$"]`)?.innerHTML || 'error'
                this.spacesButtons.push(button)
                spaceInfoControls.append(button)
            }
        })

        this.panel.querySelector('.spaceInfoTrigger')?.addEventListener('click', e => {
            e.preventDefault()
            this.panel.classList.add('showImageImpression')
        })
        this.panel.querySelector('.closer')?.addEventListener('click', e => {
            e.preventDefault()
            this.panel.classList.remove('showImageImpression')
        })

        document.getElementById(this.checkAvailButtonLinkId)?.addEventListener('click', (e) => {
            e.preventDefault()
            if (this.spaceType === 'link') {
                const actualSpace = this.spaces.filter(input => input.checked == true)
                if (actualSpace.length) {
                    const link = actualSpace[0].getAttribute('data-link')
                    window.open(link)
                }
            }
        })

        Array.from(document.querySelectorAll('a[data-sevenrooms][data-place][data-space]')).forEach(resButton => {
            resButton.addEventListener('click', e => {
                e.preventDefault()
                const place = resButton.getAttribute('data-place').toLowerCase()
                const spc = resButton.getAttribute('data-space').toLowerCase()

                const hits = this.spaces.filter(space => {
                    return space.dataset.space === `${place}_${spc}`
                })
                if (!hits.length) return console.log('No reservation information found!')

                const reservationSpace = hits[0]

                if (reservationSpace.dataset.link) {
                    window.open(reservationSpace.dataset.link)
                } else if (reservationSpace.dataset.venue) {
                    this.initialiseSevenRooms(reservationSpace.dataset.venue)
                    document.getElementById(this.checkAvailButtonId)?.dispatchEvent(new Event('click'))
                }
            })
        })
    }
}
document.addEventListener('DOMContentLoaded', () => {
    navigation.init()
    reservation.init()
});
hamburgers.forEach(burger => {
    burger.addEventListener('click', e => {
        e.preventDefault()
        e.stopPropagation();
        navigation.toggle()
    })

    onClassChange(burger, function (el) {
        el.classList.contains('active')
            ? el.querySelectorAll('.naviToggle i span').forEach((span, index) => index == 0 ? span.classList.add('hidden') : index == 1 ? span.classList.remove('hidden') : false)
            : el.querySelectorAll('.naviToggle i span').forEach((span, index) => index == 1 ? span.classList.add('hidden') : index == 0 ? span.classList.remove('hidden') : false)
    })

})
reservationButtons.forEach(resButton => {
    resButton.addEventListener('click', e => {
        e.stopPropagation();
        e.preventDefault()
        if (document.body.classList.contains('reservationOpen')) {
            reservation.close()
        } else {
            reservation.open()
        }
    })
})

const underlineLinkSelector = '.button.tertiary, nav a, .spaces a'
document.querySelectorAll(underlineLinkSelector).forEach(link => {
    if (link.textContent) link.setAttribute('data-text', link.textContent)
})

const addSvgIcon = (elem, iconName) => {
    elem.innerHTML = elem.innerHTML + `<svg class="icon-${iconName}"><use xlink:href="#icon-${iconName}"></use></svg>`
}
const addNaviIcons = function () {
    document.querySelectorAll('li.has-sub').forEach(iconItem => {
        const link = iconItem.children[0]
        link.querySelectorAll('svg').forEach(svg => svg.remove())
        if (window.innerWidth >= 1024) {
            if (iconItem.classList.contains('nav-plus')) {
                addSvgIcon(link, 'menu_arrow')
            }
        } else {
            if (iconItem.classList.contains('nav-plus')) {
                addSvgIcon(link, 'add')
                addSvgIcon(link, 'remove_L')
            } else {
                addSvgIcon(link, 'expand_down_L')
            }
        }
    })
}
addNaviIcons()

function debounce(func) {
    var timer;
    return function (event) {
        if (timer) clearTimeout(timer);
        timer = setTimeout(func, 100, event);
    };
}

window.addEventListener('resize', debounce(function (e) {
    addNaviIcons()
}))
document.querySelectorAll('li.has-sub').forEach(iconItem => {
    const link = iconItem.children[0]
    link.addEventListener('click', function (e) {
        e.preventDefault()
        this.classList.toggle('active')
    })
})

window.onload = function () {
    window.setTimeout(function () {
        document.getElementsByTagName('html')[0].classList.remove('is-initial-load');
        document.getElementsByTagName('html')[0].classList.add('was-initial-load');
    }, 1000);
    document.getElementsByTagName('body')[0].classList.add('quick-onload');
    document.getElementsByClassName('barba-outer')[0].classList.remove('sn-pt-enter');
}

const naviDropdown = document.querySelector('body .container > nav')
document.querySelectorAll('nav a[data-image]').forEach(link => {
    const imageUrl = link.getAttribute('data-image')
    const naviImpressionImg = document.createElement('img')
    naviImpressionImg.src = imageUrl
    document.querySelector('.image-impression').append(naviImpressionImg)

    link.addEventListener('mouseenter', function (e) {
        naviDropdown.classList.add('showImage')
        naviImpressionImg.classList.add('top')
    })
    link.addEventListener('mouseleave', function (e) {
        naviDropdown.classList.remove('showImage')
        naviImpressionImg.classList.remove('top')
    })
})

const form = document.querySelector('.m_020_newsletter form')
var selection = document.querySelector('.m_020_newsletter form') !== null;
if (selection) {
    const tagsInput = form.querySelector('input[type="hidden"][name="tags"]')
    const tags = Array.from(form.querySelectorAll('input[type="checkbox"][name^="tag_"]'))
    const tagHandler = e => {
        tagsInput.value = tags.filter(tag => tag.checked).map(tag => tag.value)
    }
    tags.forEach(tag => tag.addEventListener('click', tagHandler))
    const inputs = Array.from(form.querySelectorAll('.form-field input[type="text"], .form-field input[type="email"]'))
    inputs.forEach(inp => {
        inp.addEventListener('keyup', e => {
            if (inp.value == '') {
                inp.parentNode.classList.remove('filled')
            }
            else {
                inp.parentNode.classList.add('filled')
            }
        })
    })
}
document.querySelectorAll('.spaceToggle').forEach(toggle => {
    toggle.querySelector('.select-navi').addEventListener('click', e => {
        e.preventDefault()
        document.body.classList.toggle('showSpaces')
    })
})

function contentBodrum() {
    document.getElementById('contentBodrum').scrollIntoView({ behavior: 'smooth', block: 'start' });
}

