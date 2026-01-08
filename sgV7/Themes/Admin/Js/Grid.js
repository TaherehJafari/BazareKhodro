function IsNumber(e) {
    var keycode;
    if (window.event) keycode = window.event.keyCode;
    else if (e) keycode = e.which;
    if (keycode > 31 && (keycode < 48 || keycode > 57))
        return false;
    return true;
}
function AllowAlphabet(e) {
    isIE = document.all ? 1 : 0
    keyEntry = !isIE ? e.which : event.keyCode;
    if (((keyEntry >= '65') && (keyEntry <= '90')) || ((keyEntry >= '97') && (keyEntry <= '122')) || ((keyEntry >= '48') && (keyEntry <= '57')) || (keyEntry == '46') || (keyEntry == '32') || (keyEntry == '45') || (keyEntry == '8'))
        return true;
    else {
        alert('فقط حروف انگلیسی');
        return false;
    }
}
function ConfirmDelete() {

    if (confirm('آیا برای حذف مطمئن هستید؟') == true)
        return true;
    else
        return false;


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

   
   $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:500px; name="I1" src='+Page+'?Id='+Id+'></iframe>');


    $("#Add").dialog('open');


}
function OpenAdddownloadTicket(EventId, Page) {


    $("#Add").empty();


    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:500px; name="I1" src=' + Page + '?EventId=' + EventId + '></iframe>');


    $("#Add").dialog('open');


}
//Page, Halltype
function OpenAddBlockwithHallType(Page,hallType) {

  
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?Halltype=' + hallType  + '></iframe>');


    $("#Add").dialog('open');


}

function OpenAddHallSportInfo(Page, HallId,Id,HallType, HallName) {

    
    
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?HallId=' + HallId + '&Id=' + Id + '&HallType=' + HallType + '&HallName=' + HallName.replace(/\s/g, '+') + ' ></iframe>');


    $("#Add").dialog('open');


}
function OpenAddUserAccess(Page, HallId,Id,HallName) {


    
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?HallId=' + HallId + '&Id=' + Id + '&HallName=' + HallName.replace(/\s/g, '+') + ' ></iframe>');


    $("#Add").dialog('open');


}
function OpenAddNationAccess(Page, AccessId,Type) {
  
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?AccessId=' + AccessId + '&Type=' + Type +'></iframe>');


    $("#Add").dialog('open');


}
function OpenAddDiscountHallAccess(Page, DiscountId,HallType, DiscountName) {


    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?DiscountId=' + DiscountId + '&HallType=' + HallType + '&DiscountName=' + DiscountName.replace(/\s/g, '+') + '></iframe>');


    $("#Add").dialog('open');


}

function OpenAddSansReserveMethod(Page, HallId, Id, CountRecord, HallName,ExpireDate,StartDate) {

    
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?HallId=' + HallId + '&Count=' + CountRecord + '&Id=' + Id + '&EndDate=' + ExpireDate + '&StartDate=' + StartDate + '&HallName=' + HallName.replace(/\s/g, '+') + '></iframe>');


    $("#Add").dialog('open');


}



function OpenAddtwo(Id, Direction, BlockName, Page) {

   
   $("#Add").empty();

   $("#Add").append('<iframe id="I1"  onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;height:500px; name="I1" src=' + Page + '?Id=' + Id + '&Direction=' + Direction + '&BlockName=' + BlockName.replace(/\s/g, '') + '></iframe>');


    $("#Add").dialog('open');


}
function OpenAddForChangeOrder(Id, Direction, BlockName, Page) {

   

    $("#Add").empty();

    $("#Add").append('<iframe id="I1"  onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;height:500px; name="I1" src=' + Page + '?Id=' + Id + '&Direction=' + Direction  + '&ChangeOrder=1'+ '&BlockName=' + BlockName+'></iframe>');


    $("#Add").dialog('open');


}
function OpenAddEventDay(Id, EventName,Page) {

  
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?Id=' + Id + '&EventName=' + EventName + '></iframe>');


    $("#Add").dialog('open');


}
function OpenAddParam(Id, Page,Param) {

    
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?Id=' + Id + '&Param=' + Param + '></iframe>');
    

    $("#Add").dialog('open');


}
function OpenAddHalltype(Id, Page, Halltype) {
   
  
    $("#Add").empty();

    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:450px; name="I1" src=' + Page + '?Id=' + Id + '&Halltype=' + Halltype + '></iframe>');


    $("#Add").dialog('open');


}
function OpenAddForAddChair(edId, EventId, HallType,Page, Name) {


    $("#Add").empty();

    $("#Add").append('<iframe id="I1"  onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;height:450px; name="I1" src=' + Page + '?edId=' + edId + '&EventId=' + EventId + '&HallType=' + HallType + '&Name=' + Name + '></iframe>');


    $("#Add").dialog('open');


}

function OpenAddParamNew(Id, Page, EventId, EventDayId, ColorNumber, ChairTypeId, BlockName) {

    
    $("#Add").empty();
    //alert('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px; name="I1" src=' + Page + '?Id=' + Id +'></iframe>')
    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;height:450px; name="I1" src=' + Page + '?Id=' + Id + '&EventId=' + EventId + '&EventDayId=' + EventDayId + '&ColorNumber=' + ColorNumber + '&ChairTypeId=' + ChairTypeId + '&BlockName=' + BlockName + '></iframe>');

    //$("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px; name="I1" src=' + Page + '?Id=' + Id + '&BlockId=' + BlockId + '&EventId=' + EventId + '&EventDayId=' + EventDayId + '&ColorNumber=' + ColorNumber + '&ChairTypeId=' + ChairTypeId + '&BlockName=' + BlockName + '></iframe>');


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
        timeout: 2500                   // close block after 3 seconds (good for demos, etc) 1500 default
    });



}


//function OpenHallSansSetting(Id,SansTime,PriceType) {
   
//    $("#Add").empty();

//    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight(this.id)"  style="border: 1px dotted #000000; background-color: White;width:750px;height:500px;" name="I1" src=AddHallSansSetting.aspx?Id=' + Id + '&SansTime=' + SansTime + '&PriceType=' + PriceType + '></iframe>');
//    $("#Add").dialog('open');


//}




