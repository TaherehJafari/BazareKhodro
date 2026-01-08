<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReserveMead.ascx.cs" Inherits="Module_ReserveMead" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="LoginUser" TagName="CheckLoginUser" %>


<script src='<%= ResolveUrl("../Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="../Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="../Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/ModuleCss/Concert_ReserveHall.css")%>' rel="stylesheet" />
<link href='<%=ResolveUrl("../Themes/Public/Paging/ListGallery.css")%>' rel="stylesheet" />
<script src='<%=ResolveUrl("../Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
<script src="../Themes/Public/scripts-main/shamsi.date.js"></script>
<script src="../Themes/Public/scripts-main/kamadatepicker.min.js"></script>
<link href="../Themes/Public/style-main/kamadatepicker.min.css" rel="stylesheet" />
<link href="../Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.css" rel="stylesheet" />

<style>
    img[usemap] {
        height: auto;
        max-width: 100%;
        display: block;
    }

    .google-img iframe {
        width: 100%;
        height: 350px;
    }
</style>

<script>
    function Confirm() {
        // $("#SubmitForm").show();
        $("#SubmitForm2").hide();
        /// $("#block").hide();
        $("#BasketTicket").show()
        //$("#myModal").modal("hide")
    }




</script>

<style>
    .table-sport {
        width: 100%;
        border-spacing: 0px !important;
        border-collapse: inherit !important;
    }

        .table-sport td {
            background-color: rgb(64, 172, 55);
            color: #fff;
            text-align: center;
            cursor: pointer;
        }

    .HallSansReserve {
        background-color: rgb(255, 216, 0) !important;
        color: #000 !important;
        text-align: center !important;
        cursor: not-allowed !important;
    }

    .HallSansExpire {
        background-color: #ccc !important;
        color: #000 !important;
        text-align: center !important;
        cursor: not-allowed !important;
    }

    .HallSansDefault {
        background-color: rgb(64, 172, 55);
        color: #fff;
        text-align: center;
        cursor: pointer;
    }

    .HallSansBuy {
        background-color: rgb(255, 0, 0) !important;
        color: #000 !important;
        text-align: center !important;
        cursor: not-allowed !important;
    }

    .TemporaryHallSansBuy {
        background-color: rgb(239 180 162) !important;
        color: #000 !important;
        text-align: center !important;
        cursor: not-allowed !important;
    }

    .HallSansDeactive {
        background-color: #ccc !important;
        color: #000 !important;
        text-align: center !important;
        cursor: not-allowed !important;
    }

    .table-sport th {
        text-align: center;
    }

    .brl {
        border-left: 1px solid #ccc;
    }

    .first-column {
        font-size: 20px;
        padding: 0 20px;
    }

    .second-column {
        font-size: 20px;
        padding: 12px 20px 0;
    }

    .total-price {
        font-size: 20px;
        padding: 10px 20px 0;
        border-top: 1px solid #ccc;
    }

    .pdt-27 {
        padding-top: 27px;
    }

    .weekDays-selector input {
        display: none !important;
    }

        .weekDays-selector input[type=checkbox] + label {
            display: inline-block;
            border-radius: 6px;
            background: #dddddd;
            height: 40px;
            padding: 3px;
            margin-right: 3px;
            line-height: 40px;
            text-align: center;
            cursor: pointer;
        }

        .weekDays-selector input[type=checkbox]:checked + label {
            background: #2AD705;
            color: #ffffff;
        }

    .HallSansDateGreen {
        padding: 2px 14px 2px 11px;
        background-color: #40ac37;
    }

    .HallSansDateYellow {
        padding: 2px 14px 2px 11px;
        background-color: rgb(255, 216, 0);
    }

    .HallSansDateRed {
        padding: 2px 14px 2px 11px;
        background-color: #ff0000;
    }

    .HallName {
        color: #009688 !important;
        font-size: 12pt;
        font-weight: bold
    }

    .TitlePage {
        display: none;
    }
</style>

<style>
    .floatBasket {
        position: fixed;
        bottom: -100%;
        right: calc(50% - 384px);
        z-index: 100;
        color: #fff;
        padding: 5px 20px;
        cursor: pointer;
        text-align: center;
        font-size: 14px;
        height: auto;
        border-top-right-radius: 8px;
        border-top-left-radius: 8px;
        box-shadow: 0 0 40px rgb(0 0 0 / 10%);
        transition: all .2s ease;
        -moz-transition: all .2s ease;
        -webkit-transition: all .2s ease;
        -ms-transition: all .2s ease;
        -o-transition: all .2s ease;
        top: 3%;
    }

        .floatBasket span {
            color: #333;
            background: #fff;
            float: right;
            line-height: 36px;
            width: 36px;
            height: 36px;
            border-radius: 4px;
            -moz-border-radius: 4px;
            -webkit-border-radius: 4px;
            -ms-border-radius: 4px;
            -o-border-radius: 4px;
            opacity: 1;
        }

        .floatBasket p {
            float: left;
            font-size: 16px;
            position: relative;
            margin-top: -30px;
            margin-left: 10px;
        }

    @media(max-width:1086px) {
        .footer {
            width: 100% !important;
        }
    }

    .footer {
        position: relative;
        bottom: 0;
        left: 0;
        right: 0;
        height: 46px;
        background: #288c1f;
        color: #fff;
        z-index: 99;
        width: 100%;
        margin: 0 auto;
        border-radius: 4px;
        position: relative;
        top: 9%;
        display: inline-block;
        width: 46%;
        float: inline-end;
    }

    .box ul {
        list-style: none;
        background: #fff;
        border: 1px solid #eee;
        font-size: 16px;
        padding: 20px;
        letter-spacing: -0.5px;
        border-radius: 4px;
        -moz-border-radius: 4px;
        -webkit-border-radius: 4px;
        -ms-border-radius: 4px;
        -o-border-radius: 4px;
    }

        .box ul li span {
            font-size: 13px;
            color: #888;
            position: relative;
            top: -1px;
            display: inline-block;
            margin-left: 10px;
        }

        .box ul li a {
            color: #000;
            position: relative;
            top: -1px;
            display: inline-block;
            margin-left: 10px;
        }

        .box ul li b {
            float: left;
            color: #000;
            display: inline-block;
            margin-left: 10px;
        }

        .box ul li p {
            display: inline-block;
            color: black;
            /*margin-right: 39px;*/
            font-size: 13px;
        }

    #basket li a {
        color: #000;
        position: relative;
        top: -1px;
        display: inline-block;
        margin-left: 10px;
    }

    #basket li span {
        font-size: 13px;
        color: #888;
        position: relative;
        top: -1px;
        display: inline-block;
        margin-left: 10px;
    }

    #basket li b {
        float: left;
        color: #000;
        display: inline-block;
        margin-left: 10px;
    }

    #basket li p {
        display: inline-block;
        color: black;
        /*margin-right: 39px;*/
        font-size: 13px;
    }

    #BasketBody ul {
        list-style: none;
        background: #fff;
        border: 1px solid #eee;
        font-size: 16px;
        padding: 20px;
        letter-spacing: -0.5px;
        border-radius: 4px;
        -moz-border-radius: 4px;
        -webkit-border-radius: 4px;
        -ms-border-radius: 4px;
        -o-border-radius: 4px;
    }

    .hideItem {
        display: none;
    }
</style>
<style type="text/css">
    .loading2 {
        /*display: none;*/
        position: fixed;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        width: 100%;
        background: rgba(0,0,0,0.55) url(Themes/Concert/images/loading1.gif) no-repeat center center;
        z-index: 10000;
    }
</style>


<div class="Reserv-pg container fullPage">
    <div id="LoadingSave" style="display: none; text-align: center" class="loading2">
        <img src="/Themes/Concert/images/loading1.gif" />
        <%-- <p>در حال اتصال به بانک</p>--%>
    </div>
    <%-- <asp:UpdateProgress id="updateProgress" runat="server">
    <ProgressTemplate>
        <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0; right: 0; left: 0; z-index: 9999999; background-color: #000000; opacity: 0.7;">
            <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader.gif" AlternateText="Loading ..." ToolTip="Loading ..." style="padding: 10px;position:fixed;top:45%;left:50%;" />
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>--%>
    <div class="col-md-12 col-sm-12 col-xs-12 listReserv">
        <asp:HiddenField ID="hfHallId" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="HfPriceType" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfCount" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfAdmin" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfShowPrice" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfUserId" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfSiteDiscount" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfDiscountType" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfMinSession" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfMaxSession" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHallName" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfDiscountHallSans" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfDiscountDay" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHasInstallmentPayment" Value="0" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfInstallpaymentValue" Value="0" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHallType" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfCountOfWeek" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="serverDateTime" runat="server" />
        <asp:HiddenField ID="hfNewYear" ClientIDMode="Static" Value="0" runat="server" />
        <asp:HiddenField ID="hfUserGroupAccessLevelId" ClientIDMode="Static" Value="0" runat="server" />

        <input type="hidden" value="" name="HallSansId" />
        <input type="hidden" value="" name="HallSportId" />
        <input type="hidden" value="" name="HallSansPrice" />
        <input type="hidden" value="" name="HallSansPriceSession" />
        <input type="hidden" value="" name="HallSansPriceRange" />
        <input type="hidden" value="" name="HallSansName" />
        <input type="hidden" value="" name="HallSansDay" />
        <input type="hidden" value="" name="HallSansDate" />
        <input type="hidden" value="" name="HallSansDateStart" />
        <input type="hidden" value="" name="PriceType" />
        <input type="hidden" value="" name="Price" />
        <input type="hidden" value="" name="PriceWithoutDiscount" />
        <input type="hidden" value="" name="CountSesstionPeriodic" />
        <input type="hidden" value="" name="HallSansDateId" />

        <%-- <div class="col-md-12 col-sm-12 col-xs-12">
            <div class="col-md-10 col-sm-10 col-xs-10">
                <h1 class="concert-title">
                    <asp:HyperLink ID="hrfEvent" runat="server">
                    </asp:HyperLink>
                </h1>
            </div>
            <div class="col-md-2 col-sm-2 col-xs-2 text-left">
                <asp:HyperLink ID="hylinkback" Style="margin-top: 15px; padding: 4px 7px 3px 7px;" CssClass="btn btn-success" runat="server">برگشت</asp:HyperLink>
            </div>

        </div>--%>



        <asp:PlaceHolder ID="PlcError" runat="server" Visible="true">
            <div class="col-md-6 col-md-offset-3 col-sm-6 col-xs-12  alert alert-danger text-center">
                <asp:Label ID="LbLError" runat="server" Text=""></asp:Label>
            </div>
        </asp:PlaceHolder>
        <br />


        <div class="col-md-12 col-sm-12 col-xs-12 text-left">
            <asp:Button ID="btnAdmin" Visible="false" runat="server" Text="بازگشت به مدیریت" CssClass="btn btn-success" />
        </div>
        <asp:PlaceHolder ID="PlcData" runat="server" Visible="false">


            <div class="col-md-12 col-sm-12 col-xs-12  galery-cinema">
                <div id="divDiscountlevel" runat="server" class="ribbon">
                    <asp:Label ID="lblDiscountlevel" runat="server" Text="تخفیف"></asp:Label>
                </div>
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
                        <h4>
                            <i class="glyphicon glyphicon-map-marker fa-size"></i>
                            <asp:Label ID="lblHallName" runat="server" Text="" CssClass="HallName"></asp:Label>

                        </h4>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                        <h4 class="col-md-6 col-sm-6 col-xs-6 noPad">
                            <i class="far fa-money-bill-alt fa-size"></i>
                            <asp:Label ID="lblPriceCaption" runat="server" Text=""></asp:Label>
                        </h4>
                        <h4 class="col-md-6 col-sm-6 col-xs-6 noPad">
                            <asp:Label ID="lblPriceDiscount" runat="server" Text=""> </asp:Label>

                            <%-- <del class="pull-left">40000 تومان</del>--%>
                            <span class="pull-left">
                                <asp:Label ID="lblPrice" ClientIDMode="Static" runat="server" Text=""> </asp:Label></span>
                        </h4>



                    </div>

                    <div class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                        <h4>
                            <i class="glyphicon glyphicon-time fa-size"></i>
                            <asp:Label ID="lblSansCaption" runat="server" Text=""></asp:Label>
                            <span class="pull-left">
                                <asp:Label ID="lblSansTime" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                            </span>
                        </h4>
                    </div>

                    <div id="divMinSession" visible="false" runat="server" class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                        <h4>
                            <i class="glyphicon glyphicon-hdd fa-size"></i>
                            <span>حداقل تعداد جلسات</span>
                            <span class="pull-left">
                                <asp:Label ID="lblMinsession" ClientIDMode="Static" runat="server" Text=""></asp:Label></span>
                        </h4>
                    </div>
                    <div id="divMaxSession"  visible="false" runat="server" class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                        <h4>
                            <i class="glyphicon glyphicon-hdd fa-size"></i>
                            <span>حداکثر تعداد جلسات</span>
                            <span class="pull-left">
                                <asp:Label ID="lblMaxSession" ClientIDMode="Static" runat="server" Text=""></asp:Label></span>
                        </h4>
                    </div>
                    <div id="divManager" runat="server" class="col-md-12 col-sm-12 col-xs-12 detail-hall">
                        <h4>
                            <i class="glyphicon glyphicon-user fa-size"></i>
                            <span>مدیریت</span>
                            <span class="pull-left">
                                <asp:Label ID="lblManager" ClientIDMode="Static" runat="server" Text=""></asp:Label></span>
                        </h4>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 teal-text">
                        <asp:Label ID="lblTitlePage" runat="server" Text="" CssClass="TitlePage"></asp:Label>

                    </div>
                </div>

            </div>

            <div id="divHallSans" class="panel panel-default col-md-12 col-sm-12 col-xs-12">

                <div class="dvFields col-md-12 col-sm-12 col-xs-12 panel-body">
                    <asp:PlaceHolder ID="plcLogin" runat="server" Visible="true">
                        <LoginUser:CheckLoginUser runat="server" ID="CheckLoginUser" />
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="plcUnder18" runat="server" Visible="false">
                        <div class="col-md-12 col-sm-12 col-xs-12alert alert-danger alert alert-danger" style="padding: 13px;margin-top: 12px;color:black" role="alert">
                            <asp:Label ID="lblUnder18Alert" runat="server" Text=""></asp:Label>
                        </div>
                    </asp:PlaceHolder>

                    <div id="plcHallsans" runat="server" clientidmode="static" visible="false">
                        <div class="panel panel-default col-md-12 col-sm-12 col-xs-12" style="border-color: #428bca !important;">
                            <div class="panel-body">

                                <div style="font-weight: bold; font-size: 22px;">رزرو آنلاین</div>

                                <div style="margin-top: 15px;">

                                    <div id="divSansInfo" runat="server" style="display: inline-block;">
                                    </div>

                                </div>
                            </div>
                        </div>
                        <div class="panel panel-default col-md-12 col-sm-12 col-xs-12" id="divForNewYear" runat="server" style="border-color: #428bca !important;">
                            <div class="panel-body">
                                <%--   <asp:RadioButtonList ID="rdSelectYear" runat="server" OnSelectedIndexChanged="rdSelectYear_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="0">سال جاری</asp:ListItem>
                                    <asp:ListItem Value="1">سال آینده</asp:ListItem>
                                </asp:RadioButtonList>--%>
                                <asp:RadioButtonList runat="server" ID="rdSelectYear" ClientIDMode="Static">
                                    <asp:ListItem Selected="True" Value="0">سال جاری</asp:ListItem>
                                    <asp:ListItem Value="1">سال آینده</asp:ListItem>

                                </asp:RadioButtonList>

                            </div>
                        </div>
                        <span id="divAfterWeek" class="col-md-2 col-sm-12"  clientidmode="Static" runat="server" style="margin-bottom: 28px;">
                            <div id="divShowAfterWeek" onclick="GetAfterWeek(this,1);" class="btn btn-primary btn-view">مشاهده هفته بعد</div>
                        </span>
                         <span id="divBeforWeek" class="col-md-10 col-sm-12"  clientidmode="Static" runat="server" style="margin-bottom: 28px;">
                            <div id="divShowBeforWeek" onclick="GetAfterWeek(this,-1);" class="btn btn-primary btn-view">مشاهده هفته قبل</div>
                        </span>
                        <div class="col-md-9 col-sm-12  footer floatBasket" style="display: none" id="divfloatBasket" data-toggle="modal" data-target="#exampleModal">
                            <span class="basketCountItem">0</span>
                            <h4 style="text-align: center; cursor: pointer"><i class="glyphicon glyphicon-shopping-cart"></i>سبد خرید شما</h4>
                            <%--   <button type="button" class="btn btn-primary" data-toggle="modal" data-target="#exampleModal">
                Launch demo modal
            </button>--%>
                            <p class="floattotalPrice">0</p>
                        </div>
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                            <h2><span style="font-weight: bold;" id="dateinfoSpan"></span></h2>

                        </div>
                        <div id="divshowChair" class="showChair">
                        </div>
                        <div id="divEmpty" style="background-color: #eee; border-radius: 8px; padding: 8px;"></div>
                        <div id="divHelper" class="col-md-12 col-sm-12 col-xs-12 noPad">
                            <div class="col-md-3 col-sm-3 col-xs-3">
                                <strong>راهنمای تقویم: </strong>

                            </div>
                            <div class="col-md-9 col-sm-9 col-xs-9">
                                <ul style="list-style-type: none;" class="legend col-md-12 col-sm-12 col-xs-12 noPad">
                                    <li class="col-md-4 col-sm-4 col-xs-12 text-left noPad"><span class="HallSansDateGreen" style="margin-left: 5px;"></span>قابل رزرو </li>
                                    <li class="col-md-4 col-sm-4 col-xs-12 text-left noPad"><span class="HallSansDateYellow" style="margin-left: 5px;"></span>درحال رزرو (تا ۱۵ دقیقه) </li>
                                    <li class="col-md-3 col-sm-4 col-xs-12 text-left noPad"><span class="HallSansDateRed" style="margin-left: 5px;"></span>رزرو شده </li>

                                </ul>

                            </div>

                        </div>

                    </div>
                </div>
            </div>

            <div class="panel panel-default col-md-12 col-sm-12 col-xs-12 noPad">

                <p>
                    <asp:Literal ID="lblDescription" runat="server"></asp:Literal>
                </p>

            </div>

        </asp:PlaceHolder>

        <div id="BasketTicket" style="display: none;" class="panel panel-default col-md-12 col-sm-12 col-xs-12">
            <div style="border-bottom: solid 1px #e62b2b; margin-top: 7px; padding: 7px 5px; font-weight: bold; color: #e62b2b;">
                <asp:Label ID="lblBasketTitle" runat="server" Text="Label"></asp:Label>
            </div>
            <div class="panel-body" style="background-color: white !important; color: black !important">

                <div id="BasketBody" class="col-md-7 col-sm-7 col-xs-12 noPad">
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <input id="btnedit" type="button" class="btn btn-info mb-10" value="ویرایش" />
                </div>

            </div>

        </div>

        <div id="divLaw" style="display: none; padding: 30px" class="panel panel-default col-md-12 col-sm-12 col-xs-12">
            <div class="alert alert-danger" role="alert">کاربر گرامی ، برای ادامه عملیات رزرو ، قوانین را مطالعه کرده و کادر انتخابی را در حالت انتخاب قرار دهید  </div>
            <input type="checkbox" id="chLaw" name="chLaw" value="" style="display: inline-block; vertical-align: top">
            <div id="divLawinfo" style="display: inline-block"></div>

        </div>


        <div class="panel panel-default col-md-12 col-sm-12 col-xs-12" style="display: none;" id="SubmitForm">
            <div>
                <div class="dvFields col-md-12 col-sm-12 col-xs-12 ">
                    <div id="divSelectUser" runat="server" visible="false">

                        <input type="radio" name="rbSelectUserForBuy" value="1" checked>خرید برای خودم
                            <br>
                        <input type="radio" name="rbSelectUserForBuy" value="0">خرید برای شخص دیگری
                            <br>
                    </div>
                    <br />
                    <p>
                        <asp:Label ID="lblReserveCaption" runat="server" Text=""></asp:Label>
                    </p>


                    <div id="divSelectLessChair" visible="false" runat="server" clientidmode="static">
                        <%--برای حالت بدون انتخاب صندلی--%>

                        <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">



                            <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red">*</span>
                                <span id="lblCountTicket">تعداد بلیت </span>
                                <asp:DropDownList ID="drpTicketCount" class="form-control" ClientIDMode="Static" runat="server"></asp:DropDownList>
                            </div>

                            <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red">*</span>
                                <asp:Label ID="lblPriceTicket" runat="server" Text="Label"></asp:Label>

                                <select id="drpPriceTicket" class="form-control">
                                </select>
                            </div>

                        </div>

                    </div>


                    <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                        <span class="block"></span>
                        <span class="FB-Rq" style="color: Red">*</span>
                        <span id="TxtName">نام</span>
                        <input id="txtName" class="form-control" type="text" />
                    </div>
                    <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                        <span class="block"></span>
                        <span class="FB-Rq" style="color: Red;">*</span>
                        <span id="lblFamil">نام خانوادگی</span>
                        <input id="txtLastName" class="form-control" type="text" />
                    </div>
                    <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                        <span class="block"></span>
                        <span class="FB-Rq" style="color: Red;">*</span>
                        <span id="lblMobile">تلفن همراه </span>
                        <input id="TxtMobile" maxlength="11" class="form-control" type="text" />
                    </div>

                    <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                        <span class="block"></span>
                        <span id="lblEmail">ایمیل </span>
                        <input id="txtEmail" class="form-control" type="text" />
                    </div>

                    <div style="" class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                        <span class="block"></span>
                        <span class="FB-Rq" style="color: Red;">*</span>
                        <span id="lblImage">تصویر امنیتی </span>
                        <div id="Imgc">
                            <img runat="server" alt="" onclick="CaptchaClick(this);" id="Img_Captcha" class="chapta" />
                        </div>
                        <p>در صورت ناخوانا بودن روی تصویر کلیک کنید.</p>
                        <input id="txtCaptcha" class="form-control" type="text" />

                    </div>

                    <asp:PlaceHolder ID="PlcDiscount" runat="server" Visible="false">
                        <div class="col-md-8 col-sm-12 col-xs-12 form-wrapper form-group ">
                            <div class="col-md-3">
                                <span id="lblDiscount">کد تخفیف </span>
                                <%-- <span class="FB-Rq" style="color: Red;">*</span>--%>
                                <input id="txtDiscount" class="form-control" type="text" style="width: 100% !important" />
                            </div>
                            <div class="col-md-3">
                                <input id="BtnShowDiscount" class="btn btn-success" type="button" value="بررسی کد تخفیف" style="margin-top: 28px;" />
                            </div>
                            <div class="col-md-2">
                                <img alt="" src="/Themes/Public/img/tick-icon.png" style="margin-top: 25px; display: none" id="imgCheck" />
                            </div>
                        </div>
                    </asp:PlaceHolder>
                    <div class="col-md-4 col-sm-12 col-xs-12">
                        <div id="divDiscount" style="margin-top: 25px; color: #ea1c1c; font-size: 14px;"></div>
                    </div>
                    <div id="PlcPayment" runat="server">
                        <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                            <span class="block"></span><span id="lblPaymentType" class=" w-label">روش پرداخت </span>
                            <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;" ID="rdPeymentType" runat="server" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                DataValueField="Id">
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div id="divInstallPayment" runat="server" clientidmode="static" class="col-md-12 col-sm-6 col-xs-12 form-inline form-group">

                        <asp:CheckBox ID="ChInstallPayment" runat="server" ClientIDMode="Static" Text="پرداخت به صورت اقساط" onclick="SetPanelHideShow()" />

                    </div>
                    <div id="divInstallPaymentInfo" class="col-md-12 col-sm-6 col-xs-12 form-inline form-group pnlInstallpaymentInfo" style="display: none; padding: 9px;">
                    </div>
                    <div id="divBank" runat="server" clientidmode="static">
                        <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                            <span class="block"></span><span id="lblBank" class=" w-label">بانک </span>
                            <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;" ID="rdPayment" runat="server" DataTextField="Text" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                DataValueField="Id">
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div id="divDecscriptionforCreditpayment" runat="server" clientidmode="static">
                        <div class="col-md-12 col-sm-12 col-xs-12 form-wrapper">
                            <span class="block"></span>
                            <span class="FB-Rq" style="color: Red;">*</span>

                            <span id="spanDecscriptionforCreditpayment">لطفا دلیل خرید اعتباری و یا اطلاعات مربوط به جلسه کنسل شده را در کادر زیر وارد کنید </span>

                            <textarea name="txtDesCreditpayment" id="txtDesCreditpayment" style="background-color: #e6e7e9" class="form-control" cols="40" rows="5"></textarea>
                        </div>
                    </div>
                    <br />
                    <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center" style="margin-top: 12px;">
                        <input id="BtnSubmit" class="btn btn-success mb-10" type="button" value="تایید و پرداخت" />
                        <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger mb-10" Text="بازگشت" />
                    </div>
                </div>
            </div>
        </div>



        <div class="modal fade" id="exampleModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="exampleModalLabel">لیست سانس های انتخابی شما</h5>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body box">
                        <ul id="basket">
                        </ul>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">بستن</button>
                        <button type="button" id="ConfirmBasket" data-dismiss="modal" class="btn btn-primary ConfirmBasket">نهایی کردن سبد خرید</button>
                    </div>
                </div>
            </div>
        </div>

        <%--</div>--%>
        <%--</div>--%>
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog modal-lg">
                <!-- Modal content-->
                <div class="modal-content col-md-12 col-sm-12 col-xs-12">

                    <div class="modal-header col-md-12 col-sm-12 col-xs-12">
                        <%--  <button type="button" class="close" data-dismiss="modal">&times;</button>--%>
                        <h3 class="modal-title"><span id="ModalTitle"></span></h3>
                    </div>
                    <div class="modal-body col-md-12 col-sm-12 col-xs-12">
                        <div id="divFirst">
                            <div class="col-md-6 col-sm-6 col-xs-12 brl">

                                <div id="divSession" class="form-group col-md-12 col-sm-12 col-xs-12" style="margin-bottom: 30px; padding-left: 0px !important; font-weight: bold; padding-right: 0px;">
                                    <input type="radio" name="Session" checked="checked" onclick="handleClick(this);" value="Manysession" />
                                    جلسه ای
                                    <br />
                                    <select id="drpSession" style="width: 22%; height: 36px; display: inline-block;" onchange="drpSessionChange(this)" class="form-control target"></select>

                                    <span class="pull-center">از تاریخ <span style="font-weight: bold; display: inline-block;" id="StartDateManysession"></span>لغایت تاریخ  <span style="font-weight: bold;" id="EndDateManysession"></span></span>

                                </div>
                                <div id="divperiodic" class="form-group col-md-12 col-sm-12 col-xs-12 " style="margin-bottom: 30px; font-weight: bold; direction: rtl; padding-left: 0px !important; padding-right: 0px;">

                                    <input type="radio" name="Session" onclick="handleClick(this);" value="Periodic" />
                                    دوره ای
                                     <br />
                                    <div style="display: none;" id="divMainPeriodic">
                                        <select id="drpPriodicSession" style="width: 26%; height: 36px; display: inline-block; float: right; padding: 7px;" onchange="drpPriodicSessionChange(this)" class="form-control target"></select>
                                        <span class="pull-right">از تاریخ <span style="font-weight: bold; display: inline-block;" id="StartDatePeriodic"></span></span>
                                        <span class="pull-right">لغایت تاریخ <span style="font-weight: bold; display: inline-block;" id="EndDatePeriodic"></span></span>
                                    </div>

                                </div>
                                <div id="divRange" class="form-group col-md-12 col-sm-12 col-xs-12 " style="padding-left: 0px !important; padding-right: 0px;">
                                    <input type="radio" name="Session" onclick="handleClick(this);" value="Rangesession" />
                                    بازه تاریخی
                                    <br />
                                    <div style="display: none;" id="divRangeSession">
                                        <span class="pull-right">از تاریخ <span style="font-weight: bold; display: inline-block;" id="StartDateRangesession"></span></span>
                                        &nbsp;<span class="pull-center">  لغایت تاریخ </span>
                                        <div style="display: inline-block;">

                                            <input style="width: 125px;" type="text" id="EndDateRangeSession" />

                                        </div>

                                        <div id="DivDays" class="weekDays-selector" style="padding-top: 13px;">

                                            <input type="checkbox" id="weekday-sat" value="0" class="weekday" />
                                            <label for="weekday-sat">شنبه</label>
                                            <input type="checkbox" id="weekday-sun" value="1" class="weekday" />
                                            <label for="weekday-sun">یکشنبه</label>
                                            <input type="checkbox" id="weekday-mon" value="2" class="weekday" />
                                            <label for="weekday-mon">دوشنبه</label>
                                            <input type="checkbox" id="weekday-tue" value="3" class="weekday" />
                                            <label for="weekday-tue">سه شنبه</label>
                                            <input type="checkbox" id="weekday-wed" value="4" class="weekday" />
                                            <label for="weekday-wed">چهارشنبه</label>
                                            <input type="checkbox" id="weekday-thu" value="5" class="weekday" />
                                            <label for="weekday-thu">پنج شنبه</label>
                                            <input type="checkbox" id="weekday-fri" value="6" class="weekday" />
                                            <label for="weekday-fri">جمعه</label>
                                        </div>
                                        <div class="pull-left">
                                            <button type="button" id="btnApply" class="btn btn-info">مشاهده</button>
                                        </div>
                                    </div>
                                </div>
                                <hr />
                                <div id="divDiscountCode" style="display: none;" class="form-group col-md-12 col-sm-12 col-xs-12 " style="padding-left: 0px !important;">
                                    <label aria-hidden="true" style="left: auto; right: 0px; position: absolute;">کد تخفیف</label>
                                    <input aria-label="کد تخفیف" type="text">
                                    <i aria-hidden="true" class="v-icon v-icon--link fa fa-check theme--light"></i>
                                </div>
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-12" style="max-height: 334px; overflow: auto;">
                                <div style="display: none;" id="divBasketByRange" class="panel panel-default">
                                    <div>
                                        <%--class="panel-body"--%>

                                        <div id="divRangbasket" class="row table-responsive" style="max-height: 300px; overflow: auto;">
                                            <table class="grid table table-bordered" id="Rangbasket" style="background: #f7f7f7; margin-bottom: 0px;">
                                                <tbody>
                                                    <tr class="gridHeader" style="background: #bfbfbf; font-weight: bold;">
                                                        <td style="text-align: center">ساعت سانس</td>
                                                        <td style="text-align: center">تاریخ سانس</td>
                                                        <td style="text-align: center">قیمت سانس</td>
                                                    </tr>

                                                </tbody>
                                            </table>

                                        </div>

                                    </div>
                                </div>
                                <div id="divBasketBySession" class="table-responsive">
                                    <table class="table table-bordered" style="background: #f5f5f5;">
                                        <tbody>
                                            <tr class="form-group">
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblSans" runat="server" Text=""></asp:Label></td>
                                                <td><span id="SansTimeSpan"></span></td>
                                            </tr>
                                            <tr class="form-group" style="text-align: right">

                                                <td>تعداد سانس </td>
                                                <td><span id="spnCountSession"></span></td>
                                            </tr>
                                            <tr class="form-group">
                                                <td>قیمت هر سانس </td>
                                                <td>
                                                    <span id="PriceSpan"></span>

                                                </td>
                                            </tr>

                                            <tr class="form-group">
                                                <td>قیمت کل</td>

                                                <td><span id="TotalPriceSpan"></span></td>
                                            </tr>

                                            <tr class="form-group" style="color: #96001c; font-size: 15px; font-weight: 900;">
                                                <td>مبلغ قابل پرداخت  (<span id="PriceType"></span>)</td>
                                                <td><span id="EndTotalPriceSpan"></span></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div style="display: none" id="divBasketByPeriodic" class="panel panel-default">
                                    <div>
                                        <%--class="panel-body"--%>

                                        <div id="divPeriodic" class="row table-responsive">
                                            <table class="grid table table-bordered" id="basketPeriodic" style="background: #f7f7f7; margin-bottom: 0">
                                                <tbody>
                                                    <tr class="gridHeader" style="background: #bfbfbf; font-weight: bold;">
                                                        <td style="text-align: center">سانس</td>
                                                        <td style="text-align: center">عنوان دوره</td>
                                                        <td style="text-align: center">قیمت</td>
                                                    </tr>

                                                </tbody>
                                            </table>

                                        </div>

                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer col-md-12 col-sm-12 col-xs-12">

                                <button type="button" id="btnCancel" class="btn btn-danger" data-dismiss="modal">انصراف</button>
                                <input id="SubmitBasket" class="btn btn-success mb-10" type="button" value="ادامه" />


                            </div>
                        </div>

                    </div>






                </div>




            </div>
        </div>
        <div class="panel panel-default col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-12 col-sm-12 col-xs-12 noPad google-img" runat="server" visible="false" id="Framegoogle">
                <asp:Literal ID="ltGoogle" runat="server"></asp:Literal>
            </div>
        </div>
        <%-- <div class="panel panel-default col-md-12 col-sm-12 col-xs-12" id="SubmitForm">
                <div class="panel-body">
                    <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad google-img" runat="server" visible="true" id="Framegoogle">
           
         <asp:Literal ID="ltGoogle" runat="server"></asp:Literal>
            </div>

                        </div>
                    </div>
        </div>--%>
    </div>
</div>


<script type="text/javascript">
    $(window).load(function () {
        if ($('#slider img').length > 0) {
            $('#slider').nivoSlider();
        }
    });
</script>

<script src='<%= ResolveUrl("../Themes/Concert/script/jquery.jmap.min.js")%>' type="text/javascript"></script>
<script>
    $(window).load(function () {
        $("img[usemap]").jMap();
    });
</script>
<script src='<%= ResolveUrl("../Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("../Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.fa.min.js")%>' type="text/javascript"></script>

