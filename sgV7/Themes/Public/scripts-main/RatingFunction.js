
$(document).ready(function () {

    $(".rating-star-black .star").mouseleave(function () {
        $("#" + $(this).parent().attr('id') + " .star").each(function () {
            $(this).removeClass("filled");
            $(this).addClass("outline");

        });

    });


    $(".rating-star-black .star").mouseenter(function () {

        var hoverval = $(this).attr("rating");
        $(this).prevUntil().addClass("filled");
        $(this).addClass("filled");
        $("#RAT").html(hoverval);
    });

    $(".rating-star-black .star").click(function () {
        var v = $(this).attr('rating');
        var NewScore = 0;
        var updateP = "#" + $(this).parent().attr('id') + ' .CurrentScore';
        var TableId = $("#" + $(this).parent().attr('id') + ' .TableId').val();
        var TableTypeId = $("#" + $(this).parent().attr('id') + ' .TableType').val();
        $("#" + $(this).parent().attr('id') + " .YourScore").html("امتیاز شما :&nbsp;<b style=color:#ff9900;font-size:15px'>");
        var i = { TableId: TableId, TableType: TableTypeId, Score: v };
        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/RatingSave",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (parseInt(response.d, 10) === -1)
                    alert("کاربر گرامی ،شما یکبار امتیاز خود را ثبت کرده اید.");
                else {
                    setNewScore(updateP, response.d);
                    alert("کاربر گرامی ،امتیاز شما با موفقیت ثبت شد.");
                }

            }
            , error: function (e) {
                alert(e.d);
            }
        });
    });


});
function setNewScore(container, data) {
    $(container).html(data);

}
