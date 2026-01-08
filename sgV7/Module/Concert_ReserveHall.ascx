<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert_ReserveHall.ascx.cs" Inherits="Module_Concert_ReserveHall" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>



<script src='<%= ResolveUrl("../Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="../Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="../Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/ModuleCss/Concert_ReserveHall.css")%>' rel="stylesheet" />
<link href='<%=ResolveUrl("../Themes/Public/Paging/ListGallery.css")%>' rel="stylesheet" />
<script src='<%=ResolveUrl("../Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<%--<script type="text/javascript">
    $(document).ready(function () {
        $('.listgalleryTitle').css('margin-bottom', '0');
        $('.listgallery').css('float', 'none');
    });
</script>--%>
<div class="EventPage-pg container fullPage">
    <div class="EventPage col-md-12 col-sm-12 col-xs-12">
          
        <div class="col-md-12 col-sm-12 col-xs-12  galery-cinema">
            <div class="ribbon"><span>۵% تخفیف</span></div>
            <div id="divCinemaGallery" runat="server" class="col-md-8 col-sm-8 col-xs-12  gallery-height" style="padding: 0 0 0 7px;">
                <div class="col-md-12 col-sm-12 col-xs-12 noPad mb-10 baner-concert">
                    <div class="slider-wrapper theme-default">
                        <div id="slider" class="nivoSlider">
                            <asp:PlaceHolder ID="plcGallery" runat="server"></asp:PlaceHolder>
                        </div>
                    </div>
                </div>
            </div>

            <div id="div1" runat="server" class="col-md-4 col-sm-4 col-xs-12" style="padding: 0 7px 0 0;">            
                <div class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                    <h4 class="col-md-6 col-sm-6 col-xs-6 noPad">
                        <i class="far fa-money-bill-alt fa-size"></i>
                        <span>قیمت هر سانس</span>
                        </h4>
                    <h4 class="col-md-6 col-sm-6 col-xs-6 noPad">
                        <del class="pull-left">40000 تومان</del>
                        <span class="pull-left">50000 تومان</span>
                    </h4>                                                            
                </div>

                 <div class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                    <h4>
                        <i class="glyphicon glyphicon-time fa-size"></i>
                        <span>زمان هر سانس</span>
                        <span class="pull-left">90 دقیقه</span>
                    </h4>
                </div>
              <%--  <div class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                    <h4>
                        <i class="glyphicon glyphicon-map-marker fa-size"></i>
                        <span>منطقه</span>
                        <span class="pull-left">غرب</span>
                    </h4>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                    <h4>
                        <i class="glyphicon glyphicon-hdd fa-size"></i>
                        <span>سایز زمین</span>
                        <span class="pull-left">5 به 5</span>
                    </h4>
                </div>--%>
                <div class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                    <h4>
                        <i class="glyphicon glyphicon-user fa-size"></i>
                        <span>مدیریت</span>
                        <span class="pull-left">آقای ملکی</span>
                    </h4>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 teal-text">
                    تقویم این مجموعه کاملا به روز می باشد، می توانید سانس دلخواه خود را آنلاین رزرو کنید.
                </div>
            </div>

        </div>
        <div id="divDes" runat="server" class="col-md-12 col-sm-12 col-xs-12 galery-cinema">
            <h3 class="darkRed">رزرو آنلاین</h3>
            <div class="col-md-12 col-sm-12 col-xs-12 reserve-online">
                <p>
                    برای رزرو وقت روی زمان مورد نظر خود در تقویم کلیک کنید.
                </p>
                <p>
                    بعضی سانس ها قیمت متفاوتی از قیمت اصلی مجموعه دارند که بر روی آن ها نوشته شده شده است.
                </p>
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <button class="btn btn-primary">مشاهده هفته بعد</button>
            </div>
           
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 galery-cinema">

        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 galery-cinema">
             <asp:Label ID="lblDes" runat="server" Text=""></asp:Label>
            توضیحات
        </div>



    </div>

</div>

<script type="text/javascript">
    $(window).load(function () {
        if ($('#slider img').length > 0) {
            $('#slider').nivoSlider({ effect: 'fade' });
        }
    });
</script>

<style>
    @media(max-width:425px) {
        .EventPage {
            padding: 0;
        }

        .galery-cinema iframe {
            height: 300px;
        }
    }
</style>
