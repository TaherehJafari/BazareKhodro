$(document).ready(function () {
    //alert($('.countdown').length);
   // $('div.countdown').each(function (i, d) {
    $('div.countdown').each(function (i, d) {

        var startdate = $(d).data('sdate');
        var countDownDate;
        var item;

        countDownDate = new Date(startdate).getTime();
        item = d.id;
        //alert(startdate + '' + countDownDate)
        var x = setInterval(function () {

            // Get today's date and time
            var now = new Date().getTime();

            // Find the distance between now and the count down date
            var distance = countDownDate - now;

            // Time calculations for days, hours, minutes and seconds
            var days = Math.floor(distance / (1000 * 60 * 60 * 24));
            var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
            var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
            var seconds = Math.floor((distance % (1000 * 60)) / 1000);

            // Output the result in an element with id="demo"
            var cmpdate =(new Date(startdate)-new Date());
            if (cmpdate>0)
            document.getElementById(item).innerHTML = days + "<span class='timer-txt'>روز</span>" + hours + "<span class='timer-txt'>ساعت</span>"
                + minutes + "<span class='timer-txt'>دقیقه</span>" + seconds + "<span class='timer-txt'>ثانیه</span>";



            // If the count down is over, write some text 
            if (distance < 0) {
                clearInterval(x);
                document.getElementById("demo").innerHTML = "EXPIRED";
            }
        }, 1000);

    });
});
