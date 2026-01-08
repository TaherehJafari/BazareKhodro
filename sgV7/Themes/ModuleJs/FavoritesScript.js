   

$(document).ready(function () {
     
    var userId = document.getElementById('HiddenField1').value;
    var url = window.location.pathname;
    var tableId = url.split("/")[2];
    var TypeTable = url.split("/")[1];
    var TypeId = 0;
    switch (TypeTable) {
        case 'Product':
            TypeId=10
            break;
        case 'BlogPosts':
            TypeId = 7
            break;
        case 'News':
            TypeId = 5
            break;
            }
    
    AddClass(tableId, TypeId, userId)
    
});

function AddFavorite(TId, TType, UId, elm) {
   
    var i = {
        TableId: TId,
        TableType: TType,
        UserId: UId
    };

    $.ajax({
        dataType: "json",
        type: "POST",
        url: "/WebService/WebService.asmx/AddFavorite",
        data: JSON.stringify(i),
        contentType: "application/json; charset=utf-8",
        success: function (response) {
           
            if (response.d.Access)
            {

               
                if (!$("#favorite").hasClass("heartPost"))
                    $("#favorite").toggleClass("far fas fa-heart fa-heart");
                   // $("#favorite").toggleClass(" fa-heart fa-heart-o");
                else
                    $("#favorite").toggleClass("far fas fa-heart fa-heart");

                //$('.heart.fa').toggleClass("fa-heart fa-heart-o");
                //$('.heartPost.fa').toggleClass("fa-heartPost fa-heartPost-o");

            }
           
            else 
                $('#btnmodal').trigger('click');

        }
        , error: function (e) {
            alert(JSON.parse(e.responseText).Message)
        }
    });
}

 function AddClass(TId, TType, UId) {

        
        var i = {
            TableId: TId,
            TableType: TType,
            UserId: UId
        };

        $.ajax({
            dataType: "json",
            type: "POST",
            url: "/WebService/WebService.asmx/AddClass",
            data: JSON.stringify(i),
            contentType: "application/json; charset=utf-8",
            success: function (response) {
               
                if (Boolean(response.d)) {
                    
                    if (!$("#favorite").hasClass("heartPost"))
                        $("#favorite").toggleClass("far fas fa-heart fa-heart");
                        //$("#favorite").toggleClass("fa-heart fa-heart-o");
                    else
                        $("#favorite").toggleClass("far fas fa-heart fa-heart");
                }


                //else
                //{
                  
                //    $("#favorite").toggleClass("fa-heart");
                //}
                   
            }
            , error: function (e) {
                alert(JSON.parse(e.responseText).Message)
            }
        });
}

