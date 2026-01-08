$.noConflict();
$.datepicker.setDefaults($.datepicker.regional['fa']);
$(function () {

    $('.FB-txtDate').datepicker({
        dateFormat: 'yy/mm/dd',

    });
    //$('.txtDate').datepicker({
    //    dateFormat: 'yy/mm/dd',

    //});
});
$(document).ready(function () {
    $("input[type=radio],select,input[type=text],textarea").change(function (e) {
       // debugger;
        var val = this.value;
        var id = this.id;
       // alert(id);
        if ($(this).attr("isuniq") == "true")
        {
            alert('y');
            
            IsUniq('ddd', '88');
        }                
    });
  
});
$(document).ready(function () {
    function IsUniq(id, valu) {
       // debugger;
       // alert('d');
        $.ajax(
            {
                type: "Post",
                url: "/WebService/WebService.asmx/CheckUnq",
                data: '{"Id":"' + id + '","Value":"' + valu + '","FormId":"' + $("#hfFormId").val() + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                cache: false,
                success: function (response) {
                    alert(response.d);
                    if (response.d == 0) {
                        if ($("#" + id).next("#ERRSPAN").html() == null)
                            $("#" + id).after("<div id='ERRSPAN' style='color:red;' >مقدار وارد شده تکراری است</div>");
                        e.preventDefault();
                    }
                    else {
                        if ($("#" + id).next("#ERRSPAN").html() != null)
                            $("#" + id).css("display", "none");
                    }
                },
                error: function (result) {
                }


            });
    }

});