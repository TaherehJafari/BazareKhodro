function SaveSocialReport(type, productId, producerId, linkaddress) {

    var i = {
        Type: type,
        ProducerId: producerId,
        ProductId: productId,
        LinkAddress: linkaddress
    };
    $.ajax({
        dataType: "json",
        type: "POST",
        url: "/WebService/WebService.asmx/SaveSocialReport",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        success: function (response) {


        }

        , error: function (e) {
            alert(JSON.parse(e.responseText).Message)
        }
    });
}