<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReserveBelit_V1.ascx.cs" Inherits="Module_ReserveBelit_V1" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="LoginUser" TagName="CheckLoginUser" %>


<link href='<%=ResolveUrl("../Themes/Concert/css/Chair.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="/Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="/Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
<style>
    img[usemap] {
        height: auto;
        max-width: 100%;
        display: block;
    }

    .input-error {
        border-color: red !important;
        box-shadow: 0 0 3px rgba(255,0,0,0.6);
    }

    [id^="txtMobile"] {
        direction: ltr !important;
        text-align: left !important;
    }
</style>
<style>
    .loader {
        border: 16px solid #f3f3f3;
        border-radius: 50%;
        border-top: 16px solid blue;
        border-bottom: 16px solid blue;
        width: 120px;
        height: 120px;
        -webkit-animation: spin 2s linear infinite;
        animation: spin 2s linear infinite;
        margin-top: 50%;
        margin-right: 50%;
    }

    @-webkit-keyframes spin {
        0% {
            -webkit-transform: rotate(0deg);
        }

        100% {
            -webkit-transform: rotate(360deg);
        }
    }

    @keyframes spin {
        0% {
            transform: rotate(0deg);
        }

        100% {
            transform: rotate(360deg);
        }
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
    /////////////////////for CinemaCity
    //$(document).ready(function () {
    //    $("#xxx").prop("checked", true);
    //    document.getElementById('divPlcDiscount').style.display = 'none';
    //});


    //function calc() {

    //    if (document.getElementById('xxx').checked) {
    //        document.getElementById('divPlcDiscount').style.display = 'none';
    //    } else {

    //        document.getElementById('divPlcDiscount').style.display = 'block';
    //    }
    //}

</script>

<div class="Reserv-pg container fullPage">
    <div id="LoadingSave" style="display: none" class="loading">
        <img src="/Themes/Concert/images/loading.gif" />
        <p>در حال اتصال به بانک</p>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 listReserv">
        <asp:HiddenField ID="HfHallId" runat="server" />
        <asp:HiddenField ID="HfPrice" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfCount" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfEvent" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHallIsLessChair" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfAdmin" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfShowPrice" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfSingleblock" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfOneChairRestrictions" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHowToDisplay" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfUserId" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfInternationalNumber" Value="0" runat="server" ClientIDMode="Static" />
        <%--برای دی جی تیکت کد ملی برداشته شد این جا پیش فرض بودن کد ملی هست--%>
        <asp:HiddenField ID="hfShowCodeMeli" runat="server" Value="0" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHasTax" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfTax" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfculture" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfSingleOrGroupInfo" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfIpForPos" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHasDicountByCountTicket" runat="server" Value="false" ClientIDMode="Static" />
        <%--1 for get info for any customer 0 for get info for all customer--%>
        <input id="inpSpilitterMoney" value="<%#ConfigurationManager.AppSettings["SpiliterMoney"].ToString() %>" style="display: none" />

        <div class="col-md-12 col-sm-12 col-xs-12">
            <div class="col-md-10 col-sm-10 col-xs-10">
                <h1 class="concert-title">
                    <asp:HyperLink ID="hrfEvent" runat="server">
                    </asp:HyperLink>
                </h1>
            </div>
            <div class="col-md-2 col-sm-2 col-xs-2 text-left">
                <asp:HyperLink ID="hylinkback" Style="margin-top: 15px; padding: 4px 7px 3px 7px;" CssClass="btn btn-success" runat="server">برگشت</asp:HyperLink>
            </div>

        </div>


        <div class="col-md-12 col-sm-12 col-xs-12 noPad mb-10 baner-concert">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <asp:PlaceHolder ID="PlcBannerImage" runat="server">
                        <Image:Image runat="server" ID="ImageBanerConcert" PublicId="51" />
                    </asp:PlaceHolder>
                </div>

            </div>
        </div>
        <asp:PlaceHolder ID="PlcError" runat="server" Visible="true">
            <div class="col-md-6 col-md-offset-3 col-sm-6 col-xs-12  alert alert-danger text-center">
                <asp:Label ID="LbLError" runat="server" Text=""></asp:Label>
            </div>
        </asp:PlaceHolder>

        <div class="col-md-12 col-sm-12 col-xs-12 location" visible="false" runat="server" id="Salon">
            <span>مکان  : </span>
            <span>
                <asp:Label ID="lblHallName" runat="server" Text=""></asp:Label>
                <p>
                    <asp:HyperLink ID="hrfEventday" runat="server">
                    </asp:HyperLink>

                </p>


            </span>
        </div>

        <div class="col-md-12 col-sm-12 col-xs-12 text-left">
            <asp:Button ID="btnAdmin" Visible="false" runat="server" Text="بازگشت به مدیریت" CssClass="btn btn-success" />
        </div>
        <asp:PlaceHolder ID="PlcData" runat="server" Visible="false">

            <asp:Panel runat="server" ID="Eventday" ClientIDMode="Static" clientId="Eventday" class="col-md-7 col-sm-7 col-xs-12 noPad">



                <asp:Repeater ID="RpCategory" runat="server">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfValueValue" Value='<%#Eval("Id")%>' runat="server"></asp:HiddenField>
                        <div class="list-group col-md-12 col-sm-12 col-xs-12 listSans">
                            <div class="list-group-item active" style="display: none"><%#Eval("Title")%></div>
                            <div class="list-group-item active">لیست غرفه ها</div>

                            <div style="max-height: 400px; overflow-y: scroll;">
                                <asp:Repeater ID="RpEventDay" OnItemDataBound="RpEventDay_ItemDataBound" OnItemCommand="RpEventDay_ItemCommand" runat="server">
                                    <ItemTemplate>
                                        <div class="list-group-item list-group-width">
                                            <div class="border-dash">
                                                <asp:Label ID="lblDesc" runat="server" Text=""></asp:Label>
                                                <div class="div-off text-center" style="display: inline-block;" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                                    <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                                                </div>
                                                <asp:Button ID="Btn" CssClass="certPrint btn btn-success pull-left" runat="server" Text="رزو غرفه" CommandName="Ebuy" CommandArgument='<%#Eval("EventDayId")%> ' />
                                            </div>
                                        </div>

                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad">

                <p>
                    <asp:Literal ID="lblDescription" runat="server"></asp:Literal>
                </p>

            </div>
            <asp:PlaceHolder ID="plcLogin" runat="server" Visible="false">

                <div class="panel panel-default col-md-12 col-sm-12 col-xs-12">
                    <div class="dvFields col-md-12 col-sm-12 col-xs-12 panel-body">
                        <LoginUser:CheckLoginUser runat="server" ID="CheckLoginUser" />


                    </div>
                </div>

            </asp:PlaceHolder>
            <asp:PlaceHolder ID="PlcBlock" runat="server" Visible="false">

                <div class="table-responsive col-md-5 col-sm-5 col-xs-12 noPad listPrice">

                    <asp:Repeater ID="RpPrice" runat="server">
                        <HeaderTemplate>
                            <thead>
                                <table style="background: #fff;" class="table table-bordered">
                                    <tr class="info">
                                        <th>
                                            <asp:Label ID="lblPriceHeader" runat="server" Text='<%#Convert.ToBoolean(hfShowPrice.Value)==true?"قیمت بلیت("+ HfPrice.Value+")":"نوع بلیت" %> '></asp:Label></th>

                                        <asp:Label ID="LblEventDayId" Visible="false" runat="server"> </asp:Label>


                                    </tr>
                            </thead>
                        </HeaderTemplate>
                        <ItemTemplate>

                            <asp:HiddenField ID="hfId" Value='<%#Eval("ChairTypeId")%> ' runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hfChairTypePrice" Value='<%#Eval("ChairTypePrice")%> ' runat="server"></asp:HiddenField>

                            <tbody>
                                <tr>
                                    <td style="min-width: 140px; display: flex;">
                                        <asp:Label ID="lbl" runat="server" Text='<%# string.IsNullOrEmpty(Eval("ChairTypeName").ToString())==true?"":Eval("ChairTypeName")+":"  %> ' Style="float: right"></asp:Label>


                                        <asp:Label ID="lblPrice" runat="server" Visible='<%# Convert.ToBoolean(hfShowPrice.Value)==true?true:false %>' Text='<%# Encrypt.SplitMoney(Eval("ChairTypePrice").ToString())%> '></asp:Label>

                                        <asp:Label ID="lblDiscountPrice" Style="color: black; border-radius: 5pc; text-align: center; font-size: 14px;" runat="server" Visible='<%# Convert.ToBoolean(hfShowPrice.Value)==true?true:false %>'></asp:Label>


                                    </td>

                                    <asp:Label ID="LblDescription" runat="server"></asp:Label>

                                </tr>
                            </tbody>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>

                    <asp:Literal ID="ltBlockPrice" runat="server"></asp:Literal>


                </div>

                <div class="col-md-12 col-sm-12 col-xs-12 noPad static-txt" id="DescriptionChair">
                    <p>برای دیدن جزئیات هر جایگاه، ماوس را بر روی آن نگه دارید. </p>
                    <p>برای انتخاب صندلی در هر جایگاه، بر روی آن کلیک کنید تا نقشه و تعداد صندلیهای هر ردیف نمایش داده شود.</p>
                    <p>در صورتی که چند نفر همزمان یک صندلی را انتخاب نمایند اولویت با کسی است که زودتر وارد مرحله پرداخت شود.</p>
                    <p>برای نمایش صندلی های هر جایگاه روی آن کلیک کنید </p>
                    <div id="divReserveTime" runat="server">
                        <p>در خرید به صورت آنلاین ،  شما 15 دقیقه پس از انتخاب صندلی برای تایید خرید فرصت دارید  .</p>
                    </div>
                    <div id="divReserveByFish" runat="server">
                        <p>در پرداخت از طریق فیش بانکی ، پس از ثبت شماره فیش  و تائید توسط مدیریت ، خرید شما نهایی می شود .</p>
                    </div>
                </div>
                <div id="block" class="col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper">
                    <div class="m-imagemap">

                        <asp:Image ID="imgHallMapImage" class="imagemap__img" usemap="#imagemap1" Style="border-width: 0px;" runat="server" Visible="false" />

                        <asp:Literal ID="literalArea" Mode="PassThrough" runat="server"></asp:Literal>
                    </div>
                </div>
            </asp:PlaceHolder>

        </asp:PlaceHolder>
        <div id="Loadingpage" style="display: none" class="loading">
            <img src="/Themes/Concert/images/loading.gif" />
            <p>در حال بارگزاری</p>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <div id="BasketTicket" style="display: none;" class="panel panel-default">
                <div class="panel-body">

                    <div class="row table-responsive">
                        <table class="grid table table-bordered" id="basket" style="background: #f7f7f7;">
                            <tbody>
                                <tr class="gridHeader">
                                    <td>کنسرت</td>
                                    <td>سانس</td>
                                    <td>جایگاه</td>
                                    <td>نوع صندلی</td>
                                    <td>ردیف</td>
                                    <td>شماره صندلی</td>
                                    <td>قیمت بلیت</td>
                                </tr>
                                <tr id="trMainRow">
                                    <td id="totalPriceCaption" style="text-align: left" colspan="6"></td>
                                    <td class="gridRow" id="totalPrice" style="text-align: left; color: red;" colspan="8"></td>

                                </tr>
                                <tr id="trdiscount" style="display: none;">
                                    <td id="totalPriceWithdiscountCaption" style="text-align: left;" colspan="6"></td>
                                    <td class="gridRow" id="totalPriceWithdiscount" style="text-align: left; color: red;" colspan="8"></td>

                                </tr>
                                <tr id="trTax" style="display: none">
                                    <td id="TaxCaption" style="text-align: left" colspan="6"></td>
                                    <td class="gridRow" id="TaxAmount" style="text-align: left; color: red;" colspan="8"></td>

                                </tr>
                                <tr id="trPricewithTax" style="display: none">
                                    <td id="totalPriceCaptionWithTax" style="text-align: left" colspan="6"></td>
                                    <td class="gridRow" id="totalPriceWithTax" style="text-align: left; color: red;" colspan="8"></td>
                                </tr>
                                <tr id="trPriceTotal" style="display: none">
                                    <td id="endtotalPriceCaption" style="text-align: left" colspan="6"></td>
                                    <td class="gridRow" id="endtotalPrice" style="text-align: left; color: red;" colspan="8"></td>
                                </tr>
                            </tbody>
                        </table>

                    </div>
                    <input id="btnedit" type="button" class="btn primary-wrapper" value="ویرایش" data-toggle="modal" data-target="#myModal" onclick="GetRecords(null, null, null)" />
                </div>
            </div>

            <div id="divLaw" style="display: none; padding: 30px" class="panel panel-default col-md-12 col-sm-12 col-xs-12">
                <div class="alert alert-danger" role="alert">کاربر گرامی ، برای ادامه عملیات رزرو ، قوانین را مطالعه کرده و کادر انتخابی را در حالت انتخاب قرار دهید  </div>
                <input type="checkbox" id="chLaw" name="chLaw" value="" style="display: inline-block; vertical-align: top">
                <div id="divLawinfo" style="display: inline-block"></div>

            </div>

            <div class="panel panel-default" id="SubmitForm" style="display: none;">

                <div class="panel-body">
                    <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                        <div class="panel panel-default" id="UserInfoForm" >
                            <div class="panel-heading">مشخصات کاربر</div>
                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-4">
                                        <strong>نام:</strong>
                                        <asp:Label ID="lblName" runat="server" />
                                    </div>
                                    <div class="col-md-4">
                                        <strong>موبایل:</strong>
                                        <asp:Label ID="lblMobile" runat="server" />
                                    </div>
                                    <div class="col-md-4">
                                        <strong>کد ملی:</strong>
                                        <asp:Label ID="lblcodeMeli" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="divSelectUser" runat="server">

                            <input type="radio" name="rbSelectUserForBuy" value="1" checked>خرید بلیت برای خودم
                            <br>
                            <input type="radio" name="rbSelectUserForBuy" value="0">خرید بلیت برای شخص دیگری
                            <br>
                            <br />
                            <p>اگر رزرو را برای فرد دیگری تهیه مینمایید، مشخصات ایشان را وارد کنید.</p>
                        </div>



                        <div id="divSelectLessChair" visible="false" runat="server" clientidmode="static">
                            <%--برای حالت بدون انتخاب صندلی--%>

                            <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">

                                <div class="col-md-12 col-sm-12 col-xs-12 form-group form-wrapper" style="margin-top: 17px; margin-bottom: 21px;">
                                    <span id="SelectedBlockForLessChair"></span>
                                </div>

                                <div id="divCountTicket" runat="server" class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                    <span class="block"></span>
                                    <span class="FB-Rq" style="color: Red">*</span>
                                    <span id="lblCountTicket">تعداد خودرو </span>
                                    <asp:DropDownList ID="drpTicketCount" class="form-control" ClientIDMode="Static" runat="server"></asp:DropDownList>
                                </div>

                                <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                    <span class="block"></span>
                                    <span class="FB-Rq" style="color: Red">*</span>
                                    <asp:Label ID="lblPriceTicket" Style="display: none;" runat="server" Text="Label"></asp:Label>
                                    <span id="lblPriceTicket">قیمت (ریال)</span>
                                    <select id="drpPriceTicket" class="form-control">
                                    </select>
                                </div>

                            </div>

                        </div>

                        <div id="divGroupingInfo">
                            <asp:Literal ID="LiteralGroupingInfo" Mode="PassThrough" runat="server"></asp:Literal>
                            <%--  <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red">*</span>
                                <span id="TxtName">نام</span>
                                <input id="txtName" class="form-control" type="text" value="test"/>
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group" >
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblFamil">نام خانوادگی</span>
                                <input id="txtLastName" class="form-control" type="text" value="test" />
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblMobile">تلفن همراه </span>
                                <input id="TxtMobile" maxlength="11" class="form-control" type="text" />
                            </div>

                            <div id="divShowNationCode" style="display: none" class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblNationalCode">کد ملی</span>
                                <input id="txtNationalCode" maxlength="10" class="form-control" type="text" />
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group " style="display:none">
                                <span class="block"></span>
                                <span id="lblEmail">ایمیل </span>
                                <input id="txtEmail" class="form-control" type="text" />
                            </div>--%>
                            <div id="divCountChild" runat="server" visible="false" class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                                <span class="block"></span>
                                <span id="lblChildCountTicket">تعداد کودکان زیر 5 سال </span>
                                <input id="txtCountChild" class="form-control" type="text" />
                            </div>
                        </div>
                        <%---------------------------------------------------%>
                        <div id="divSingleInfo" style="display: none;">
                        </div>
                        <%---------------------------------------------------%>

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
                        <div id="divDecscriptionforCreditpayment" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-wrapper">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>

                                <span id="spanDecscriptionforCreditpayment">لطفا توضیحاتی برای خرید اعتباری  ، در کادر زیر وارد کنید </span>

                                <textarea name="txtDesCreditpayment" id="txtDesCreditpayment" style="background-color: #e6e7e9" class="form-control" cols="40" rows="5"></textarea>
                            </div>
                        </div>
                        <div id="divPrintWay" runat="server" class="col-md-8 col-sm-12 col-xs-12 form-wrapper form-group ">
                            <div>
                                <span class="block"></span>
                                <span id="lblTypePrint">روش چاپ بلیت </span>
                                <br />
                                <input name="PrintType" value="1" type="radio" checked />
                                گروهی<br />
                                <input name="PrintType" value="0" type="radio" />
                                تکی
                               
                            </div>

                        </div>
                        <asp:PlaceHolder ID="plcKartDiscount" runat="server" Visible="false">

                            <div class="col-md-8 col-sm-12 col-xs-12 form-wrapper form-group ">
                                <input type="checkbox" id="xxx" name="xxx" onclick="calc();" />
                                <label for="scales">جهت پرداخت از کارت تخفیف استفاده می کنم</label>

                            </div>
                        </asp:PlaceHolder>
                        <asp:PlaceHolder ID="PlcDiscount" runat="server">
                            <div id="divPlcDiscount" class="col-md-8 col-sm-12 col-xs-12 form-wrapper form-group ">
                                <div class="col-md-3">
                                    <span id="lblDiscount">کد تخفیف </span>
                                    <%-- <span class="FB-Rq" style="color: Red;">*</span>--%>
                                    <input id="txtDiscount" class="form-control" type="text" style="width: 100% !important" />
                                </div>
                                <div class="col-md-2">
                                    <input id="BtnShowDiscount" class="btn btn-success" type="button" value="بررسی کد تخفیف" style="margin-top: 32px;" />
                                </div>
                                <div class="col-md-1">
                                    <img alt="" src="/Themes/Public/img/tick-icon.png" style="margin-top: 22px; display: none" id="imgCheck" />
                                </div>
                            </div>
                        </asp:PlaceHolder>
                        <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center">
                            <div id="divDiscount" style="margin-top: 25px; color: #ea1c1c; font-size: 14px;"></div>



                        </div>
                        <div id="PlcPayment" runat="server" clientidmode="static">
                            <%-- <asp:PlaceHolder ID="PlcPayment" runat="server">--%>
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                                <span class="block"></span><span id="lblPaymentType" class=" w-label">روش پرداخت </span>
                                <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;" ID="rdPeymentType" runat="server" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                    DataValueField="Id">
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <%--  </asp:PlaceHolder>--%>

                        <div id="divBank" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                                <span class="block"></span><span id="lblBank" class=" w-label">بانک </span>
                                <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;" ID="rdPayment" runat="server" DataTextField="Text" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                    DataValueField="Id">
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div id="divShowWalletAccount" style="display: none" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group alert-success " style="padding: 8px">
                                <asp:Label ID="lblWalletAccount" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center">
                            <input id="BtnSubmit" class="btn btn-success mb-10" type="button" value="تایید و پرداخت" />
                            <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger mb-10" Text="بازگشت" OnClick="btnDelete_Click" />
                        </div>
                        <div class="loader" style="display: none;"></div>
                    </div>
                </div>
            </div>

            <div class="panel panel-default alert alert-danger" style="display: none;" id="LessChairUserGroupAccess">
                <div class="panel-body alert alert-danger">
                    <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                        کاربر گرامی ،درحال حاضر امکان رزرو برای شما وجود ندارد.
                    </div>
                </div>

            </div>






        </div>
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
            <div class="modal-dialog ">
                <div id="LoadingChair" style="display: none" class="loading">
                    <img src="/Themes/Concert/images/loading.gif" />
                    <p>در حال بارگزاری</p>
                </div>
                <div class="modal-content">

                    <div class="modal-header">
                        <div class="row">
                            <h4 class="modal-title" id="myModalLabel">نمایش جایگاه صندلی</h4>
                            <div class="col-md-2 col-sm-2 col-xs-2">
                                <img alt="تصویر جایگاه" id="blockImage" width="170" height="115" title="تصویر جایگاه" class="img-responsive" />

                            </div>
                            <div class="col-md-3 col-sm-3 col-xs-3">

                                <div class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairBuy"></div>
                                    فروخته شده
                                </div>
                                <div id="divbuNotEnter" visible="false" runat="server" class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairBuyAndNotEnter"></div>
                                    فروخته شده ولی حضور پیدا نکرده
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairReserve"></div>
                                    رزرو
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairSelect"></div>
                                    انتخاب شما
                                </div>

                                <div id="TypeChair">
                                </div>
                            </div>



                            <div class="col-md-6 col-sm-6 col-xs-6">
                                <div class="col-md-12 col-sm-12 col-xs-12">

                                    <asp:Label ID="LblEventName" runat="server" ClientIDMode="Static" Text="" CssClass="EventName"></asp:Label>
                                    <asp:Label ID="LblEventDayName" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                    <asp:Label ID="LbLBlock" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                    <div class="row">
                                        برای دیدن مشخصات صندلی، ماوس را بر روی آن نگه دارید.
برای انتخاب صندلی و خرید آن، بر روی آن کلیک کنید و برای حذف آن از سبد خرید، میتوانید دوباره روی آن صندلی، کلیک نمایید.
                                    </div>

                                </div>



                            </div>


                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-danger" id="Cancel" data-dismiss="modal">برگشت</button>
                        <button type="button" id="SubmitBasket" class="btn btn-success">ثبت و ادامه</button>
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
        <div class="col-md-12 col-sm-12 col-xs-12 noPad google-img" runat="server" visible="false" id="Framegoogle">
            <asp:Literal ID="ltGoogle" runat="server"></asp:Literal>
        </div>
    </div>
</div>


<script type="text/javascript">
    $(window).load(function () {
        if ($('#slider img').length > 0) {
            $('#slider').nivoSlider();
        }
    });
    $('.certPrint').val('ثبت نام اینترنتی غرفه');
    $('.headerCaption').val('ثبت نام اینترنتی غرفه');

</script>


<script src='<%= ResolveUrl("../Themes/Concert/script/jquery.jmap.min.js")%>' type="text/javascript"></script>
<script>
    $(window).load(function () {
        $("img[usemap]").jMap();
    });
    var imgMap = $('#imagemap1').html();
    if (imgMap != undefined) {
        imgMap = imgMap.replaceAll('صندلی', 'غرفه');
        $('#imagemap1').html(imgMap);
    }
</script>
<script>
    window.addEventListener('DOMContentLoaded', function () {
        // تغییر عنوان ستون "قیمت بلیت(ریال)" به "قیمت"
        const priceHeader = document.querySelector('#ctl00_ContentPlaceHolder2_ctl00_RpPrice_ctl00_lblPriceHeader');
        if (priceHeader) {
            priceHeader.textContent = 'قیمت (ریال )';
        }

        // حذف ستون جایگاه (هم از عنوان و هم از ردیف‌های بعدی)
        const table = document.querySelector('.table-bordered');
        if (table) {
            const rows = table.querySelectorAll('tr');
            rows.forEach(row => {
                // حذف سلول دوم (ستون جایگاه) در هر ردیف
                if (row.cells.length > 1) {
                    row.deleteCell(1);
                }
            });
        }
    });
</script>


<script src='<%= ResolveUrl("../Themes/Concert/script/jquery-data.js?v=9")%>' type="text/javascript"></script>

