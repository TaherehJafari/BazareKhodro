
function Like(TId, TType, Tlike, elm) {

   
    var i = {
        TableId: TId,
        TableType: TType,
        TypeLike: Tlike
    };
    
    $.ajax({
        dataType: "json",
        type: "POST",
        url: "/WebService/WebService.asmx/like",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            if ((response.d.Up.toString() == 0) && (response.d.Down.toString() == 0)) {
                alert("شما قبلا رای داده اید")
                return;
            }
            $(elm).parent().parent(".div-like").find("#lblUp").html(response.d.Up.toString())
            $(elm).parent().parent(".div-like").find("#lblDown").html(response.d.Down.toString())


        }
        , error: function (e) {
            alert(JSON.parse(e.responseText).Message)
        }
    });
}
