<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Onlinetheater.ascx.cs" Inherits="Module_Onlinetheater" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/GalleryPopup.ascx" TagPrefix="GalleryPopup" TagName="GalleryPopup" %>




<script type="text/javascript">
    function getData() {
        var playStatus = "controls";
        var Repeat = "";
        var retVal = "<video id='TizerVideo' width='100%' height='100%' " + playStatus + Repeat + "><source src='" + '<%= this.TizerAddressval %>' + "' type='video/mp4'></video>";
        $("#Play").empty();
        $("#Play").append(retVal);


    }

    function getDataVideo() {
        var playStatus = "controls";
        var Repeat = "";
        var retVal = "<video id='FilmVideo'  width='100%' height='100%' " + playStatus + Repeat + "><source src='" + '<%= this.FilmAddressval %>' + "' type='video/mp4'></video>";
        $("#PlayFilm").empty();
        $("#PlayFilm").append(retVal);


    }

    function closeModal() {
        document.getElementById('TizarModdal').style.display = "none";
        document.getElementById('TizerVideo').src = '';
    }
    function closeModalFilm() {
        document.getElementById('VideoModdal').style.display = "none";
        document.getElementById('FilmVideo').src = '';
    }
</script>
<script type="text/javascript">
    $(document).ready(function () {
        var currentDate = new Date();

        $('.clock').each(function (index) {

            var val = $(this).parent().find("input").val();
            if (val > 0) {
                clock = $(this).FlipClock(val, {
                    clockFace: 'DailyCounter',
                    countdown: true,
                    showSeconds: true
                });
            }

        });

        $('.clockAccessTime').each(function (index) {

            var val = $(this).parent().find("input").val();
            if (val > 0) {
                clock = $(this).FlipClock(val, {
                    clockFace: 'DailyCounter',
                    countdown: true,
                    showSeconds: true
                });
            }


        });


    });

</script>

<link href='<%=ResolveUrl("~/Themes/Public/Timer/flipclock.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("~/Themes/Public/Timer/flipclock.js")%>' type="text/javascript"></script>
<link href='<%=ResolveUrl("~/Themes/Public/scripts-main/date.js")%>' rel="stylesheet" />



<style>
.center-block{border: solid 5px #a1a2ad;}
.img-gallery{border:unset!important}
.tn3.album{z-index:10}
@media(max-width:559px){
.time3 {
  height: 392px !important;
}}
@font-face {
    font-family: BYekan;
    src: url(/Themes/Public/Fonts/BYekan.eot?#) format('eot'),url(/Themes/Public/Fonts/BYekan.woff) format('woff'),url(/Themes/Public/Fonts/BYekan.ttf) format('truetype')
}
    .flip-clock-divider .flip-clock-label {
        color:white!important; font-family: BYekan;
    }
    .flip-clock-wrapper {
        margin-top: 30px;
    }
    .timer-baner2 {
        position: absolute;

z-index: 10;
right: 54px;
font-family: sans-serif;
color: white;
    }

    .timer-baner {
        position: absolute;
top: 365px!important;
z-index: 10;
right: 56px;
font-family: sans-serif;
    }
     .timer-baner3 {
           position: absolute;
top:443px;
z-index: 10;
right: 56px;
font-family: sans-serif;
    }
</style>
<style>
    .button {
        border: none;
        color: white;
        padding: 15px 32px;
        text-align: center;
        text-decoration: none;
        display: inline-block;
        font-size: 16px;
        margin: 4px 2px;
        cursor: pointer;
      
    }

    .button1 {
        background-color: #4CAF50;
border-radius: 10px;
font-family: BYekan;
font-size: 14px;
position: relative;
top: 12px;
padding: 10px;
    }
    /* Green */
    .button2 {
        background-color: #008CBA;
        border-radius: 10px;
font-family: BYekan;
font-size: 14px;
position: relative;
top: 12px;
padding: 10px;
    }
     .button3 {
        background-color: #008CBA;
        border-radius: 10px;
font-family: BYekan;
font-size: 14px;
position: relative;
top: 12px;
padding: 10px;
width:74%;

    }
    /* Blue */
    .SpanComming {
        border: none;
   
        padding: 15px 32px;
        text-align: center;
        text-decoration: none;
        display: inline-block;
        font-size: 16px;
        margin: 4px 2px;
        color: #3aa33c;
        width: 100%;
      font-family: BYekan;
      border-radius: 10px;
	  text-align: end;
    }
	
</style>
<style>
@media(max-width:1452px){
.time3{
height: 547px!important;
	}
}
@media(max-width:1389px){
.time3{
height: 547px!important;
	}}

@media(max-width:1371px){
.time3{
height: 547px!important;
	}
.timer-baner2{top: 200px!important;}
}
	@media(max-width:1204px){
	.timer-baner2 {
  top: 154px !important;
}
	}
	@media(max-width:1199px){
	.timer-baner2 {
  top: 212px !important;
}	
.timer-baner {
  top: 400px !important;
}

}
	@media(max-width:1100px){
	.timer-baner3 {
	top: 486px!important;}
	.timer-baner2 {
  top: 264px !important;
}
.timer-baner{
  top: 453px !important;
}
}
@media(max-width:1088px){
.ban2 {
  top: 347px !important;
}}
@media(max-width:993px){
.timer-baner2 {
  top: 207px !important;
}
.timer-baner {
  top: 417px !important;
}
.ban2{
top: 251px !important;}
}

@media(max-width:989px){
.timer-baner3 {
    top: 405px!important;
}
.timer-baner2 {
  top:166px !important;
}
.ban2{
top: 265px !important;}
}
.timer-baner {
  top: 374px !important;
}
.time12{height:391px!important}
}

@meida(max-width:768px){
.timer-baner .flip-clock-wrapper{
position: relative;
right: -3%!important;}
.time3 {
  height: 427px !important;
}
}
@media(max-width:718px){

.timer-baner3 {
    top: 353px!important;
}
.time12{height:310px!important}
.ban2{
top: 196px !important;}
.sans{margin-top: 0px!important;}
.s{font-size:17px!important}
.timer-baner {
  top: 321px !important;
}
.time3 {
  height: 455px !important;
}
.timer-baner2{
top: 124px !important;}
}

@media(max-width:662px){
.time3 {
  height: 384px !important;
}
.flip-clock-wrapper{
position: relative;
right: -9%!important;
}
.timer-baner {
  top: 289px !important;
}
}
@media(max-width:555px){
.timer-baner3 {
    top: 321px!important;
}
.sans{font-size: 15px!important;}
.sans1{font-size: 15px!important;}
}
@media(max-width:496px){
.ban2{
top: 137px !important;}
.time3 {
  height: 343px !important;
}
.timer-baner {
  top: 257px !important;
}
.sans{font-size: 17px!important;}
.sans1{font-size: 17px!important;}
}
@media(max-width:488px){
.timer-baner2 {
  top: 108px !important;
  right: 8%;

}
.flip-clock-wrapper {
  margin-top: 8px!important;
}
.sans {
  font-size: 15px !important;
}
.sans1 {
  font-size: 15px !important;
}
}
@media(max-width:457px){
.time3 {
  height: 341px !important;
}
.sans{font-size: 14px!important;}
.sans1{font-size: 14px!important;}
.timer-baner2 {
  top: 102px !important;
  right: 3%;
}
.timer-baner {
  top: 239px !important;
}
.timer-baner .flip-clock-wrapper{
position: relative;
right: -9%!important;}

}
@media(max-width:429px){
.time12{
height:246px!important
}
.time13{
height:341px!important
}
.matn{
margin-top: -26px;
}}
@media(max-width:415px){
.time12{
height:246px!important
}
.time13{
height:341px!important
}
.button1{padding: 5px!important;}
.button2{padding: 5px!important;}
.matn{margin-top: -23px;}
.button3{width: 90%!important;}
 .flip-clock-wrapper {
  margin-top: 11px;
}
.timer-baner3{
    top: 346px!important;
}}
@media(max-width:390px){
.time12 {
  height: 247px !important;
}
.time3 {
    height:386px !important;
}
}
@media(max-width:385px){
.time12{
height:226px!important
}
.time13{
height:341px!important
}}
@media(max-width:376px){
.time12{
height:246px!important
}
.time13{
height:341px!important
}
.matn {
  margin-top: -36px;
}
.sans1 {
  font-size: 12px !important;
}
.timer-baner2{
top: 113px !important;
right: 26px;}
.sans {
  font-size: 12px !important;
}}
.ban2{
  top: 271px;}

</style>

  <link href='<%=ResolveUrl("~/Themes/Public/Gallery/skins/tn3/tn3.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("~/Themes/Public/Paging/ListGallery.css")%>' rel="stylesheet" />
    <script type="text/javascript">
        $(document).ready(function () {
            $('.listgalleryTitle').css('margin-bottom', '0');
            $('.listgallery').css('float', 'none');
        });
    </script>

   

<div class="row">

    <asp:Image ID="imgBaner" runat="server" class="img-responsive Image-timer time3" Style="width:100%"></asp:Image>
    <div class="timer-baner2">
        
           
                <div class="col-lg-6 col-md-6 col-xs-6 col-sm-6">
                    <asp:Image ID="imgEvent" runat="server" Width="100%" AlternateText="تصویر برنامه" class="img-responsive Image-timer"  Style="border-radius: 10px;"></asp:Image>
                </div>
                <div class="col-lg-6 col-md-6 col-xs-6 col-sm-6 matn" style="vertical-align: top; padding: 5px;">
                    <div   style="font-weight: bold;
font-size: 30px;
font-family: BYekan;">
                        <h1><asp:Label ID="lblTitle" runat="server" Text="" cssClass="s"></asp:Label></h1>
                    </div>
                    <div style="
font-size: 19px;
margin-top:18px;font-family: BYekan;line-height: 2;" class="sans">
                        <span class="sans" style="font-weight: bold;font-size:21px;"><i class="fa fa-clock" style="padding-left:0px;color: #3aa33c;"></i> مدت زمان سانس :</span><asp:Label ID="lblAccessTime" runat="server" Text=""></asp:Label>
                    </div>
                    <div  class="sans1" style="
font-size: 19px;
margin-top: 10px;font-family: BYekan;">
                        <span  class="sans1" style="font-weight: bold;font-size: 19px;"><i class="fas fa-file-invoice-dollar" style="color:#3aa33c;padding-left:0px;"></i> قیمت بلیت :</span>
                        <asp:Label ID="lblPrice" runat="server" Text=""></asp:Label>
                    </div>
                    
                  <div>  <div class="button button3" style="cursor: none !important" id="divBuy" runat="server" visible="false">قبلا خریداری کرده اید</div></div>
                    <asp:LinkButton ID="btnSubmit" CssClass="button button2" runat="server">خرید بلیت </asp:LinkButton>
                      <div id="btnShowVideo" runat="server" visible="false"  style="cursor: pointer"  data-toggle="modal" data-target="#VideoModdal" class="button button1" onclick='<%# "getDataVideo();" %>'>تماشای فیلم</div>
                     <div class="button button3" style="cursor: none !important; background-color: red !important" id="divExpireTime" runat="server" visible="false">زمان شما ،برای تماشای آنلاین به پایان رسیده است.</div>
                     <div id="btnShowTizer" runat="server" style="cursor: pointer" data-toggle="modal" data-target="#TizarModdal" class="button button1" onclick='<%# "getData();" %>'>تماشای تیزر</div>
                </div>
            
            
              
                   
                    
             
       
    </div>
    <div class="timer-baner" dir="ltr">
        <br />
          <br />
        <div id="divCaptioncomming" runat="server" visible="false" class="SpanComming">زمان باقی مانده تا فعال شدن امکان خرید<i class="fa fa-clock" style="padding-left: 6px;"></i></div>
        <asp:HiddenField ID="hdDate" runat="server" />
        <div class="clock"></div>
    </div>
    <div class="timer-baner3" dir="ltr">
        <asp:HiddenField ID="hdDateAccessTime" runat="server"  />
        <div id="divCaptionAccessTime" runat="server" visible="false" class="SpanComming">زمان باقی مانده برای تماشای آنلاین<i class="fa fa-clock" style="padding-left: 6px;"></i></div>
        <div class="clockAccessTime"></div>
    </div>
    </div>

    <%--  </ItemTemplate>
        </asp:Repeater>--%>
<div class="row">
    
    </div>
<div class="row">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad" style="padding: 18px;


background: linear-gradient(#121010, #8a8b8a);
color: white;
border: solid 1px #c6c6c0;
border-radius: 10px;
margin-top: 5px;
margin-bottom: 5px;">

        <p>
            <asp:Literal ID="lblDescription" runat="server"></asp:Literal>
        </p>

    </div>
    </div>
<div id="divSlider" runat="server" visible="false" class="row" style="padding: 18px;background-color: #e9eaea;border: solid 1px #c6c6c0;border-radius: 10px;margin-top: 5px;margin-bottom: 5px;">
    <%--<div id="myCarousel" class="carousel slide" data-ride="carousel">
        <div class="carousel-inner">
            <asp:Repeater ID="rpSlider" runat="server" OnItemCreated="rpImage_ItemCreated">
                <ItemTemplate>
                    <div class="item link-black">
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                            <asp:Image ID="Image2" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class="img-responsive Image-timer" Style="width: 100%;"></asp:Image>

                        </asp:HyperLink>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <a class="left carousel-control" href="#myCarousel" data-slide="next">
            <span class="glyphicon glyphicon-chevron-right"></span>
            <span class="sr-only">بعدی</span>
        </a>
        <a class="right carousel-control" href="#myCarousel" data-slide="prev">
            <span class="glyphicon glyphicon-chevron-left"></span>
            <span class="sr-only">قبلی</span>
        </a>
    </div>--%>
	<h4 style="font-weight: bold;padding: 5px;top: 6px;margin-top: -12px;">گالری تصاویر</h4>
     <asp:PlaceHolder ID="plcGallery" runat="server"></asp:PlaceHolder>

    <script type="text/javascript">
        $(".item:first").addClass("active");
    </script>
   
       
</div>


<div class="modal fade" id="TizarModdal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="exampleModalLabel">تماشای تیزر <%= this.FilmTitleval %></h5>
           <span class="close cursor" data-dismiss="modal" aria-label="Close" onclick="closeModal();">&times;</span>
     
      </div>
      <div class="modal-body">
       <div class="col-md-12 col-sm-8 col-xs-12 play-film noPad" style="text-align:center;">
            <div id="Play">
                
            </div>
        </div>
      </div>
      <div class="modal-footer">
       
      </div>
    </div>
  </div>
</div>

<div class="modal fade" id="VideoModdal" tabindex="-1" role="dialog" aria-labelledby="VideoModalLabel" aria-hidden="true">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="VideoModalLabel">تماشای فیلم <%= this.FilmTitleval %></h5>
      <span class="close cursor" data-dismiss="modal" aria-label="Close" onclick="closeModalFilm();">&times;</span>
      </div>
      <div class="modal-body">
       <div class="col-md-12 col-sm-8 col-xs-12 play-film noPad" style="text-align:center;">
            <div id="PlayFilm">
                
            </div>
        </div>
      </div>
      <div class="modal-footer">
       
      </div>
    </div>
  </div>
</div>
<script type="text/javascript">
        $(".item:first").addClass("active");
        if ($(".clock").is(':empty')) {
            $(".timer-baner2").css("top", "202px");

        } else {
            $(".timer-baner2").css("top", "179px");
            $(".timer-baner3").css("top", "429px");

        }
        if ($(window).width() < 750) {
            $(".time3").attr("src", "");
            $(".time3").css("background-color", "black");
        } else {

        }
        $(document).ready(function () {
            if ($(".clock").is(':empty')) {

                $(".time3").addClass("time12");
                $(".time3").removeClass("time13");
            } else {
                $(".time3").removeClass("time12");
                $(".time3").addClass("time13");
            };
        });
</script>




