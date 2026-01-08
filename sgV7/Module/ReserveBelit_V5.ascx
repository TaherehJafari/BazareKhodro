<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReserveBelit_V5.ascx.cs" Inherits="Module_ReserveBelit_V5" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="LoginUser" TagName="CheckLoginUser" %>
<%@ Register Src="~/Module/ImageWithDescription.ascx" TagPrefix="Image" TagName="ImageWithDescription" %>



<link href='<%=ResolveUrl("../Themes/Concert/css/Chair-V5.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="/Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="/Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
<style>
    img[usemap] {
        height: auto;
        max-width: 100%;
        display: block;
    }

    @media(max-width:760px) {

        .showChair .row {
            margin: 0px !important;
            flex-wrap: inherit;
        }

        .showChair {
            overflow-x: scroll !important;
            overflow-y: hidden;
        }
    }

    @media(min-width:760px) {

        .showChair .row {
            margin: 0px !important;
            flex-wrap: inherit;
        }

        .showChair {
            overflow-y: hidden;
        }
    }

    .disable-block {
        cursor: not-allowed;
    }

    .table > tbody > tr > td, .table > tbody > tr > th, .table > tfoot > tr > td, .table > tfoot > tr > th, .table > thead > tr > td, .table > thead > tr > th {
        padding: 6px !important;
        line-height: 1.42857143;
        vertical-align: top;
        border-top: none !important;
    }

    /*.gridRow.Price {
        vertical-align: top;
        display: block !important;
        margin-top: 34px;
        border-right: none;
    }*/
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
      0% { -webkit-transform: rotate(0deg); }
      100% { -webkit-transform: rotate(360deg); }
    }

    @keyframes spin {
      0% { transform: rotate(0deg); }
      100% { transform: rotate(360deg); }
    }
</style>
<script>
    $(document).ready(function () {
        $("#Salon").css("display", "none");
        $("#Framegoogle").css("display", "none");
        $("#divshowprice").css("display", "none");
        $("#LbLBlock").css("display", "none");

        // $("#totalPriceCaption").classList.add("select-info__checkout--total-item col text-end");
        //$("#totalPriceCaption").css("class", "select-info__checkout--total-item col text-end");
    })

    function Confirm() {
        // $("#SubmitForm").show();
        $("#SubmitForm2").hide();
        /// $("#block").hide();
        $("#BasketTicket").show()
        //$("#myModal").modal("hide")
    }
    function calc() {

        if (document.getElementById('xxx').checked) {
            document.getElementById('divPlcDiscount').style.display = 'none';
        } else {

            document.getElementById('divPlcDiscount').style.display = 'block';
        }
    }
</script>

<div class="Reserv-pg container fullPage">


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
        <%--برای دی جی تیکت کد ملی برداشته شد این جا پیش فرض بودن کد ملی هست--%>
        <asp:HiddenField ID="hfShowCodeMeli" runat="server" Value="0" ClientIDMode="Static" />
        <asp:HiddenField ID="hfHasTax" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfTax" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfculture" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfSingleOrGroupInfo" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfStepWithModal" runat="server" Value="true" ClientIDMode="Static" />
        <%--1 for get info for any customer 0 for get info for all customer--%>
        <input id="inpSpilitterMoney" value="<%#ConfigurationManager.AppSettings["SpiliterMoney"].ToString() %>" style="display:none" />
          <asp:HiddenField ID="hfHasDicountByCountTicket" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HyperLink ID="hrfEvent" runat="server" Style="display: none;"> </asp:HyperLink>
        <section id="select-time">
            <div class="container">
                <!------------------ concert-banner start ------------------>
                <%-- <div class="concert-banner">
                    <div class="d-grid h-100">
                        <Image:ImageWithDescription runat="server" ID="ImageWithDescription" PublicId="51" FkId='<%#Int32.Parse(EventId.ToString()) %>' Cssclass="float-left" />
                    </div>
                </div>--%>
                <!------------------ concert-banner end ------------------>
                <!------------------ buy-process start ------------------>
                <div class="col-md-12 col-sm-12 col-xs-12 location" visible="false" runat="server" id="Salon" clientidmode="Static" clientid="Salon">
                    <span>سالن اجرا : </span>
                    <span>
                        <asp:Label ID="lblHallName" runat="server" Text=""></asp:Label>
                        <p>
                            <asp:HyperLink ID="hrfEventday" runat="server">
                            </asp:HyperLink>

                        </p>


                    </span>
                </div>
                <asp:PlaceHolder ID="PlcError" runat="server" Visible="true">
                    <div class="col-md-6 col-md-offset-3 col-sm-6 col-xs-12  alert alert-danger text-center">
                        <asp:Label ID="LbLError" runat="server" Text=""></asp:Label>
                    </div>
                </asp:PlaceHolder>
                <div class="steps-container" id="steps" runat="server">
                    <span id="spnStep" class="steps-progress-line s2"></span>
                    <%-- <asp:Label ID="lblSansStepCaption" runat="server" Text="انتخاب صندلی" class="buy-process--text"></asp:Label>--%>
                    <span class="steps step-one">

                        <span class="step-inner-span">
                            <span></span>
                            <span></span>
                            <span></span>
                            <span></span>

                            1
                        </span>
                    </span>

                    <span class="steps step-two">
                        <span class="step-inner-span">
                            <span></span>
                            <span></span>
                            <span></span>
                            <span></span>

                            2
                        </span>
                    </span>

                    <span class="steps step-three">
                        <span class="step-inner-span">
                            <span></span>
                            <span></span>
                            <span></span>
                            <span></span>

                            3
                        </span>
                    </span>

                    <span class="steps step-four">
                        <span class="step-inner-span">
                            <span></span>
                            <span></span>
                            <span></span>
                            <span></span>

                            4
                        </span>
                    </span>
                </div>

                <!------------------ buy-process end ------------------>
                <!------------------ select-time start ------------------>
                <asp:Panel runat="server" ID="Eventday" ClientIDMode="Static" clientId="Eventday">
                    <div class="select-time">
                        <div class="all-sans-container">

                            <asp:Repeater ID="RpCategory" runat="server">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfValueValue" Value='<%#Eval("Id")%>' runat="server"></asp:HiddenField>
                                    <div class="" style="width: 100%">
                                        <div class="list-group-item active"><%#Eval("Title")%></div>
                                        <div style="max-height: 400px; overflow-y: scroll;">
                                            <asp:Repeater ID="RpEventDay" OnItemDataBound="RpEventDay_ItemDataBound" OnItemCommand="RpEventDay_ItemCommand" runat="server">
                                                <ItemTemplate>
                                                    <li id="RpEventdayli" runat="server" class="select-time__item">
                                                        <p class="select-time__item--date">
                                                            <asp:Label ID="lblEventdayDate" runat="server" Text=""></asp:Label>
                                                        </p>
                                                        <p class="select-time__item--time">
                                                            <asp:Label ID="lblEventdaTime" runat="server" Text=""></asp:Label>
                                                        </p>
                                                        <%--<a href="#" class="select-time__item--btn btn disabled">اتمام</a>--%>
                                                        <%--<a href="#" class="select-time__item--btn btn">انتخاب</a>--%>
                                                        <div class="div-off text-center" style="display: inline-block;" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                                            <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                                                        </div>
                                                        <asp:LinkButton ID="Btn" OnClientClick="SelectEventDay();" runat="server" Text="انتخاب" CommandName="Ebuy" CommandArgument='<%#Eval("EventDayId")%> ' />
                                                    </li>


                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Repeater ID="RpEventDay" OnItemDataBound="RpEventDay_ItemDataBound" OnItemCommand="RpEventDay_ItemCommand" runat="server">
                                <ItemTemplate>

                                    <div class="sans-container">
                                        <div class="sans-inner-container">
                                            <span></span>
                                            <span></span>
                                            <span></span>
                                            <span></span>

                                            <div class="sans-info-container">
                                                <p>
                                                    <span>
                                                        <asp:Label ID="lblEventdayDate" runat="server" Text=""></asp:Label>
                                                    </span>

                                                    <span>
                                                        <asp:Label ID="lblEventdayDate_date" runat="server" Text=""></asp:Label>
                                                    </span>

                                                    <span>
                                                        <asp:Label ID="lblEventdaTime" runat="server" Text=""></asp:Label>
                                                    </span>
                                                </p>

                                                <span class="sans-dashed-line"></span>
                                            </div>

                                            <div class="sans-status-container">
                                                <p>
                                                    وضعیت: <span>
                                                        <asp:Label ID="lblSansStatus" runat="server" Text=" در حال فروش"></asp:Label></span>
                                                </p>
                                                <div class="sale-button-container">
                                                    <asp:LinkButton ID="hfLink" runat="server" Text="انتخاب" CommandName="Ebuy" CommandArgument='<%#Eval("EventDayId")%> '>
                                                         <span></span>
                                    <span></span>
                                    <span></span>
                                    <span></span>
    
                                    رزرو سانس
                                                    </asp:LinkButton>
                                                    <%--  <asp:HyperLink ID="hfLink" runat="server" CommandName="Ebuy" CommandArgument='<%#Eval("EventDayId")%> ' class="sold-out-button sale-button">
                                    <span></span>
                                    <span></span>
                                    <span></span>
                                    <span></span>
    
                                    رزرو سانس
                               </asp:HyperLink>--%>
                                                </div>
                                                <%--<div class="sale-button-container">--%>
                                                <%-- <div class="div-off text-center" style="display: inline-block;" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                            <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                                        </div>--%>
                                                <%--<asp:LinkButton ID="Btn" OnClientClick="SelectEventDay();" runat="server" Text="انتخاب" CommandName="Ebuy" CommandArgument='<%#Eval("EventDayId")%> ' />--%>
                                                <%--  <a href="" class="sold-out-button sale-button">
                                                        <span></span>
                                                        <span></span>
                                                        <span></span>
                                                        <span></span>

                                                        رزرو سانس
                                                    </a>--%>
                                                <%--</div>--%>
                                            </div>
                                        </div>
                                    </div>



                                </ItemTemplate>
                            </asp:Repeater>

                        </div>


                    </div>
                </asp:Panel>
                <!------------------ select-time end ------------------>
                <!------------------ select-block ------------------>
                <asp:Panel ID="pnlBlock" ClientIDMode="Static" runat="server" Visible="false">
                    <div id="divshowprice">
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
                    </div>
                    <div id="plcblock">
                        <div class="select-chair mb-5">
                            <ul class="select-time__text-list nav flex-column mb-5" style="text-align:center;">
                                <h3 class="select-time--header">انتخاب جایگاه و صندلی</h3>
                                <li class="select-time__text-item">لطفا جایگاه مورد نظر را انتخاب کرده و پس از آن  صندلی خود را انتخاب کنید </li>

                            </ul>
                            <asp:Literal ID="ltBlockPrice" runat="server"></asp:Literal>

                            <div id="block" style="display: flex; justify-content: center;">
                                <asp:Image ID="imgHallMapImage" class="imagemap__img" usemap="#imagemap1" Style="border-width: 0px;" runat="server" Visible="false" />
                                <asp:Literal ID="literalArea" Mode="PassThrough" runat="server"></asp:Literal>
                            </div>

                        </div>
                    </div>
                    <!------------------ select-chair start ------------------>
                    <div id="PlcChair" style="display: none;">
                        <%-- <div class="row">
                            <h4>نمایش جایگاه صندلی</h4>
                            <div class="col-md-2 col-sm-2 col-xs-2">
                                <img alt="تصویر جایگاه" id="blockImage" width="170" height="115" title="تصویر جایگاه" class="img-responsive" />

                            </div>
                            <div class="col-md-3 col-sm-3 col-xs-3">

                                <div class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairBuy"></div>
                                    فروخته شده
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
                        <div class="FitContent">
                            <div id="divshowChair" class="showChair"></div>
                        </div>
                        <div class="">
                            <button type="button" id="SubmitBasket" class="reserve-button">

                                <span></span>
                                <span></span>
                                <span></span>
                                <span></span>
                                ثبت و ادامه</button>


                        </div>--%>
                    </div>
                    <!------------------ select-chair end ------------------>

                </asp:Panel>
                <!------------------ select-block end ------------------>
                <!------------------ select-info start ------------------>
                <%--<asp:Panel runat="server" ID="PnlSubmitform" ClientIDMode="Static" clientId="PnlSubmitform" Visible="false">--%>
                <div id="LoadingSave" style="display: none" class="loading">
                    <img src="/Themes/Concert/images/loading.gif" />
                    <p>لطفا منتظر بمانید</p>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <div id="BasketTicket" style="display: none;" class="panel panel-default">
                        <div class="panel-body">

                            <div class="row table-responsive">
                                <table class="grid table table-bordered" id="basket" style="background: #f7f7f7; margin-right: 12px;">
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
                                        <tr>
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
                                    </tbody>
                                </table>

                            </div>
                            <%--<input id="" type="button" class="btn primary-wrapper" value="ویرایش" data-toggle="modal" data-target="#myModal" onclick="GetRecords(null, null, null)" />--%>
                            <button type="button" id="btnedit" data-toggle="modal" data-target="#myModal" onclick="GetRecords(null, null, null)" class="event reserve-button">

                                <span></span>
                                <span></span>
                                <span></span>
                                <span></span>
                                ویرایش</button>
                        </div>
                    </div>
                </div>
                <div class="panel panel-default" id="SubmitForm">

                    <%--<div id="BasketTicket" class="col-lg-6">
                                <div class="select-info__part mb-3">
                                    <div class="reserve-info-container">
                                        <div class="reserve-info-inner-container">
                                            
                                            <div class="row table-responsive"  style="text-align: center;padding-left: 13px;padding-right: 20px;padding-top: 6px;font-size:12px;">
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
                                                        <tr>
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
                                                    </tbody>
                                                </table>

                                            </div>
                                            <div class="reserve-info-purchase">
                                                <span class="reserve-info-slash"></span>
                                                <span class="reserve-info-slash"></span>

                                                <span class="reserve-info-dashed"></span>
                                                <button type="button" id="BtnSubmit" class="reserve-button">

                                                    <span></span>
                                                    <span></span>
                                                    <span></span>
                                                    <span></span>
                                                    پرداخت</button>

                                                <a href="" class="reserve-button cancel">
                                                    <span></span>
                                                    <span></span>
                                                    <span></span>
                                                    <span></span>

                                                    لغو 
                                                </a>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                             
                            </div>--%>

                    <div class="panel-body">
                        <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                            <div id="divSelectUser" runat="server">

                                <input type="radio" name="rbSelectUserForBuy" value="1" checked>خرید بلیت برای خودم
                            <br>
                                <input type="radio" name="rbSelectUserForBuy" value="0">خرید بلیت برای شخص دیگری
                            <br>
                            </div>
                            <br />
                            <p>اگر بلیت را برای فرد دیگری تهیه مینمایید، مشخصات ایشان را وارد کنید.</p>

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

                            <div id="divGroupingInfo">
                                 <asp:Literal ID="LiteralGroupingInfo" Mode="PassThrough" runat="server"></asp:Literal>
                               <%-- <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                    <span class="block"></span>
                                    <span class="FB-Rq" style="color: Red">*</span>
                                    <span id="TxtName">نام</span>
                                    <input id="txtName" class="form-control" type="text" />
                                </div>
                                <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group">
                                    <span class="block"></span>
                                    <span class="FB-Rq" style="color: Red;">*</span>
                                    <span id="lblFamil">نام خانوادگی</span>
                                    <input id="txtLastName" class="form-control" type="text" />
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
                                <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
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
                             <asp:PlaceHolder ID="plcKartDiscount" runat="server">

                            <div class="col-md-8 col-sm-12 col-xs-12 form-wrapper form-group ">
                                <input type="checkbox" id="xxx"  name="xxx" onclick="calc();" />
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
                                    <div class="col-md-3">
                                        <button type="button" id="BtnShowDiscount" class="event reserve-button">

                                            <span></span>
                                            <span></span>
                                            <span></span>
                                            <span></span>
                                            بررسی کد تخفیف</button>
                                    </div>
                                    <div class="col-md-1">
                                        <img alt="" src="/Themes/Public/img/tick-icon.png" style="margin-top: 22px; display: none" id="imgCheck" />
                                    </div>
                                </div>
                            </asp:PlaceHolder>
                            <div class="col-md-4 col-sm-12 col-xs-12">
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

                            <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center">
                                <%--<input id="" class="btn btn-success mb-10" type="button" value="تایید و پرداخت" />--%>
                                <button type="button" id="BtnSubmit" class="event reserve-button" style="display: inline-block">

                                    <span></span>
                                    <span></span>
                                    <span></span>
                                    <span></span>
                                    تایید و پرداخت</button>
                                <asp:LinkButton ID="btnDelete" runat="server" class="return reserve-button" Style="display: inline-block" OnClick="btnDelete_Click">
                                    <span></span>
                                    <span></span>
                                    <span></span>
                                    <span></span>
                                  بازگشت
                                </asp:LinkButton>
                            </div>
                            <%--<asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger mb-10" Text="بازگشت" OnClick="btnDelete_Click" />--%>
                              <div class="loader" style="display:none;"></div>

                            <%-- <span></span>
                                            <span></span>
                                            <span></span>
                                            <span></span>--%>
                        </div>
                    </div>
                </div>


                <%--   <form action="">
                        <div class="row">
                            <div class="col-lg-6">
                                <div>
                                    <div id="divSelectUser" runat="server">

                                        <input type="radio" name="rbSelectUserForBuy" value="1" checked>خرید بلیت برای خودم
                            <br>
                                        <input type="radio" name="rbSelectUserForBuy" value="0">خرید بلیت برای شخص دیگری
                            <br>
                                    </div>

                                    <p>اگر بلیت را برای فرد دیگری تهیه مینمایید، مشخصات ایشان را وارد کنید.</p>
                                </div>
                                <div id="divSelectLessChair" visible="false" runat="server" clientidmode="static">
                              

                                    <div class="row pb-12">



                                        <div class="col-sm-6 form-group">
                                            <span class="block"></span>
                                            <span class="FB-Rq" style="color: Red">*</span>
                                            <span id="lblCountTicket">تعداد بلیت </span>
                                            <asp:DropDownList ID="drpTicketCount" class="form-control form-select" ClientIDMode="Static" runat="server"></asp:DropDownList>
                                        </div>

                                        <div class="col-sm-6 form-group">
                                            <span class="block"></span>
                                            <span class="FB-Rq" style="color: Red">*</span>
                                            <asp:Label ID="lblPriceTicket" runat="server" Text="Label"></asp:Label>

                                            <select id="drpPriceTicket" class="form-control form-select">
                                            </select>
                                        </div>

                                    </div>

                                </div>
                                <div id="divGroupingInfo">
                                    <div class="row pb-12">
                                        <div class="col-sm-6">
                                            <span for="InputFirstName" class="form-label">نام</span>
                                            <span class="FB-Rq" style="color: Red">*</span>
                                            <input type="txtName" class="form-control" id="txtName" placeholder="لطفا نام خود را وارد کنید">
                                        </div>
                                        <div class="col-sm-6">
                                            <span for="InputLastName" class="form-label">نام خانوادگی</span>
                                            <span class="FB-Rq" style="color: Red">*</span>
                                            <input type="txtLastName" class="form-control" id="txtLastName" placeholder="لطفا نام خانوادگی خود را وارد کنید">
                                        </div>
                                    </div>
                                    <div class="row pb-12">
                                        <div class="col-sm-6">
                                            <span for="InputMobile" class="form-label">موبایل</span>
                                            <span class="FB-Rq" style="color: Red">*</span>
                                            <input type="TxtMobile" class="form-control" id="TxtMobile" placeholder="09xxxxxxxx مثال">
                                        </div>
                                        <div class="col-sm-6">
                                            <span class="block"></span>
                                            
                                            <span id="lblNationalCode">کد ملی</span>
                                            <input id="txtNationalCode" maxlength="10" class="form-control" type="text" />
                                        </div>
                                    </div>



                                </div>
                                <div id="divSingleInfo" style="display: none;">
                                </div>
                                <div class="row pb-12">

                                    <div class="col-sm-6">
                                        <div>
                                            <div id="PlcPayment" runat="server" clientidmode="static">

                                                <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                                                    <span class="block"></span><span id="lblPaymentType" class=" w-label">روش پرداخت </span>
                                                    <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12 " Style="display: block;" ID="rdPeymentType" runat="server" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                                        DataValueField="Id">
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>
                                        </div>
                                        <div>
                                            <div id="divBank" runat="server" clientidmode="static">
                                                <span for="rdPayment" class="form-label">انتخاب درگاه بانکی</span>
                                                <asp:DropDownList ID="rdPayment" DataTextField="Text" DataValueField="Id" ClientIDMode="Static" CssClass="form-control form-select" runat="server"></asp:DropDownList>

                                            </div>
                                        </div>



                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <div class="col-sm-6">
                                        <span for="Inputcaptcha" class="form-label">لطفا متن تصویر زیر را وارد کنید</span>
                                        <span class="FB-Rq" style="color: Red">*</span>
                                        <input type="text" class="form-control" id="txtCaptcha" placeholder="لطفا متن تصویر را وارد کنید">
                                    </div>
                                    <div class="captcha col-sm-6 d-flex justify-content-center align-items-end">
                                        <div id="Imgc">
                                            <img runat="server" alt="" onclick="CaptchaClick(this);" id="Img_Captcha" class="chapta" />

                                        </div>

                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:PlaceHolder ID="PlcDiscount" runat="server">

                                            <div class="col-sm-5" style="display: inline-block;">
                                                <span class="form-label" id="lblDiscount">کد تخفیف </span>
                                                <input id="txtDiscount" class="form-control" type="text" style="width: 100% !important" />
                                            </div>
                                            <div class="col-sm-5" style="display: inline-block;">
                                                <button type="button" id="BtnShowDiscount" class="reserve-button">

                                                    <span></span>
                                                    <span></span>
                                                    <span></span>
                                                    <span></span>
                                                    بررسی کد تخفیف</button>

                                            </div>
                                            <div class="col-sm-2" style="display: inline-block;">

                                                <img alt="" src="/Themes/Public/img/tick-icon.png" style="margin-top: 22px; display: none" id="imgCheck" />
                                            </div>

                                        </asp:PlaceHolder>
                                    </div>


                                </div>
                                <div id="divPrintWay" runat="server" class="row mb-3 form-wrapper form-group ">
                                    <div>
                                        <span class="block"></span>
                                        <span id="lblTypePrint">روش چاپ بلیت </span>
                                        <br />
                                        <input name="PrintType" value="1" type="radio" checked />
                                        گروهی
                                            <input name="PrintType" value="0" type="radio" />
                                        تکی
                               
                                    </div>
                                </div>
                                <div id="divDecscriptionforCreditpayment" runat="server" clientidmode="static">
                                    <div class="col-md-12 col-sm-12 col-xs-12 form-wrapper">
                                        <span class="block"></span>
                                        <span class="FB-Rq" style="color: Red;">*</span>

                                        <span id="spanDecscriptionforCreditpayment">لطفا توضیحاتی برای خرید اعتباری  ، در کادر زیر وارد کنید </span>

                                        <textarea name="txtDesCreditpayment" id="txtDesCreditpayment" style="background-color: #e6e7e9; width: 100%;" class="form-control" cols="40" rows="5"></textarea>
                                    </div>
                                </div>



                              
                            </div>
                           
                        </div>
                    </form>--%>
            </div>
        </section>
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
                    <div class="">
                     
<%--                        <button type="button" id="Cancel"  data-dismiss="modal" class="return reserve-button">

                            <span></span>
                            <span></span>
                            <span></span>
                            <span></span>
                            برگشت</button>--%>
                        <asp:LinkButton ID="LinkButton1"  runat="server" class="return reserve-button" Style="display: inline-block" OnClick="LinkButton1_Click">
                                    <span></span>
                                    <span></span>
                                    <span></span>
                                    <span></span>
                                  بازگشت
                                </asp:LinkButton>
                        <button type="button" id="SubmitBasket" style="display: inline-block;margin-right: 12px;" class="event reserve-button">

                            <span></span>
                            <span></span>
                            <span></span>
                            <span></span>
                            ثبت و ادامه</button>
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
        <div class="col-md-12 col-sm-12 col-xs-12 noPad google-img" runat="server" visible="false" id="Framegoogle" clientidmode="Static" clientid="Framegoogle">
            <asp:Literal ID="ltGoogle" runat="server"></asp:Literal>
        </div>





        <asp:PlaceHolder ID="PlcData" runat="server" Visible="false">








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






        </asp:PlaceHolder>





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

<script src='<%= ResolveUrl("../Themes/Concert/script/jquery-data.js?v=4")%>' type="text/javascript"></script>
