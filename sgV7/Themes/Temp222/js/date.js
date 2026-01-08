 //<reference path="jquery-3.6.0.min.js" />

$(document).ready(function () {
    function date() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/WebService/date.asmx/datetimeWithName",
            data: "{}",
            dataType: "json",
            success: function (data) {

                var myArr = JSON.parse(data.d);
                $(".thisDate").text(myArr[0].date);
                datetim();


            },
            error: function (result) {
                //  alert("Error");
            }
        });
    }
    date();

});