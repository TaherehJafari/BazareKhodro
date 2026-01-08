function IsNumber(e) {
    var keycode;
    if (window.event) keycode = window.event.keyCode;
    else if (e) keycode = e.which;
    if (keycode > 31 && (keycode < 48 || keycode > 57))
        return false;
    return true;
}


function setIframeHeight(iframeId) /** IMPORTANT: All framed documents *must* have a DOCTYPE applied **/
{
    var ifDoc, ifRef = document.getElementById(iframeId);

    try {
        ifDoc = ifRef.contentWindow.document.documentElement;
    }
    catch (e) {
        try {
            ifDoc = ifRef.contentDocument.documentElement;
        }
        catch (ee) {
        }
    }

    if (ifDoc) {
        ifRef.height = 1;
        ifRef.height = ifDoc.scrollHeight;

        /* For width resize, enable below.  */

        // ifRef.width = 1;
        // ifRef.width = ifDoc.scrollWidth; 
    }
}

function OpenAdd(Id, Page) {

    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:250px;overflow:scroll; name="I1" src='+Page+'?Id='+Id+'></iframe>');


    $("#Add").dialog('open');


}

// Dialog Link


function selectedRowInGridView() {

    return confirm('آیا برای حذف مطمئن هستید؟');

}

function ConfirmMessageOfGrid() {
    return confirm('آیا از تایید مطمئن هستید؟');
}

function DenyMessageOfGrid() {
    return confirm('آیا از عدم تایید مطمئن هستید؟');
}


function success(comment1) {

    $.blockUI({

   
        theme: false,              // true to enable jQuery UI CSS support 
        draggable: true,                  // draggable option requires jquery UI 
        // only used when theme == true 
        message: '<p style="font-family:tahoma;width:auto">' + comment1 + '</p>',   // message to display 
        timeout: 1500                   // close block after 3 seconds (good for demos, etc) 
    });
}



