window.onload = () => {
    let sit = document.querySelectorAll('.sit');
    let phonemenutoggler = document.querySelector('.phone-menu-toggler');
    let phonemenu = document.querySelector('.header-menu-container ul');

    sit.forEach((element) => element.addEventListener("click", () => {
        if(!element.classList.contains('reserved')) {
            if(element.classList.contains('selected')) {
                element.style.backgroundColor = '#55bda7';
                element.classList.remove('selected');
            } else {
                element.style.backgroundColor = '#e39229';
                element.classList.add('selected');
            }
        } 
    }))

    phonemenutoggler.addEventListener('click', () => {
        if(window.getComputedStyle(phonemenu).display == 'none') {
            phonemenu.style.display = 'block';
        } else {
            phonemenu.style.display = 'none';
        }
    })

    console.log("Theme Coded by: https://mmzand.ir");
}