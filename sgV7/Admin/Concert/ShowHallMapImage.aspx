<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ShowHallMapImage.aspx.cs" Inherits="Admin_Concert_ShowHallMapImage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

   <%-- <link href="../../Themes/Concert/css/Chair.css" rel="stylesheet" />--%>
 <link href='<%#ResolveUrl("../../Themes/Concert/css/"+CssName)%>' rel="stylesheet" />
    <style>
        img[usemap] {
            height: auto;
            max-width: 100%;
            display: block;
        }

    .modal {
        position: fixed;
           left: 0;
        right: 0;
        margin-left: auto;
        margin-right: auto;
        z-index: 1050;
        display: none;
        overflow: hidden;
        -webkit-overflow-scrolling: touch;
        outline: 0;
         width: 1115px!important;
    }
    .modal-dialog {
        margin:0 auto;
        width:100%!important;
    }
        .modal-content {
            overflow: hidden;
            margin: 0 auto;
        }
    </style>
     <script>


         function GetRecords(blockId) {
            
             var i = {
                 Id: blockId

             };
             $.ajax({
                 type: "POST",
                 url: "ShowHallMapImage.aspx/TS0001",
                 data: JSON.stringify(i),
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: OnSuccess,
                 failure: function (e) {
                     alert(e.d), $("#LoadingChair").hide()

                 },
                 error: function (e) {
                     alert(JSON.parse(e.responseText).Message), $("#LoadingChair").hide()

                 }
             });
         }
         function OnSuccess(e) {

             $("#divshowChair").empty()

             for (var a = 0; a < e.d["ShowChairInfo"].length; a++) {
                 t = (t = "<div class='row' t='caption' >") + "<div  class='seatRowHeaderR'>" + e.d["ShowChairInfo"][a].Name + "</div>";
                 for (var i = 0; i < e.d["ShowChairInfo"][a].Chair.length; i++)
                     t = t + "<div   class='" + e.d["ShowChairInfo"][a].Chair[i].ClassName + "' " + ">" + (null == e.d["ShowChairInfo"][a].Chair[i].ChairInRadif ? "" : e.d["ShowChairInfo"][a].Chair[i].ChairInRadif) + " </div>";
                 t = t + "<div class='seatRowHeaderL'>" + e.d["ShowChairInfo"][a].Name + "</div></div>", $("#divshowChair").append(t), t = ""
             }

             $("#LoadingChair").hide();


         }

         </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <span style="color:white"><h3>مشاهده چیدمان جایگاه های سالن</h3></span>
    
     <div style="text-align: left;">
        <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"  
            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
            runat="server" />
    </div>
     <div id="block" style="text-align: center;" class="span12 noPad scroll-wrapper">
            <asp:Label ID="LbLBlock" ClientIDMode="Static" runat="server" Text=""></asp:Label>
            <div class="m-imagemap">
                <asp:Image ID="imgHallMapImage" class="imagemap__img" usemap="#imagemap1" Style="border-width: 0px;" runat="server" Visible="false" />
                <asp:Literal ID="literalArea" Mode="PassThrough" runat="server"></asp:Literal>
            </div>
        </div>
    <div class="span12">
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div id="LoadingChair" style="display: none" class="loading">
                    <img src="/Themes/Concert/images/loading.gif" />
                    <p>در حال بارگزاری</p>
                </div>
                <div class="modal-content">

                    <div class="modal-header" dir="rtl" style="float: right;width: 100%;">
                        <button type="button"  style="float:right !important"  class="close" data-dismiss="modal">&times;</button>

                    </div>

                    <div class="modal-body">


                        <div class="FitContent">
                            <div id="divshowChair" class="showChair"></div>
                        </div>

                    </div>

                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
        </div>
        <script src='<%= ResolveUrl("~/Themes/Concert/script/jquery.jmap.min.js")%>' type="text/javascript"></script>
        <script>

            $(window).load(function () {
                $("img[usemap]").jMap();
            });

        </script>



</asp:Content>

