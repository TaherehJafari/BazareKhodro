<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReserveBelit_V4.ascx.cs" Inherits="Module_ReserveBelit_V4" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="LoginUser" TagName="CheckLoginUser" %>
<%@ Register Src="~/Module/ImageWithDescription.ascx" TagPrefix="Image" TagName="ImageWithDescription" %>
<%@ Register Src="~/Module/CountryPhoneNumberPrefix.ascx" TagPrefix="uc1" TagName="CountryPhoneNumberPrefix" %>



<link href='<%=ResolveUrl("../Themes/Concert/css/Chair-V4.css")%>' rel="stylesheet" />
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
    /*@media(min-width:360px) {
        .showChair {
            overflow: hidden !important;
        }
    }*/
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
    //$(".chairSelect").append("chairSelect d-flex justify-content-center align-items-center");
</script>

<div class="Reserv-pg container fullPage">


    <div class="col-md-12 col-sm-12 col-xs-12">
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
        <asp:HiddenField ID="hfStepsWithoutModal" Value="true" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfMaster" Value="true" runat="server" ClientIDMode="Static" />
         <asp:HiddenField ID="hfHasDicountByCountTicket" runat="server" Value="false" ClientIDMode="Static" />
        <%--1 for get info for any customer 0 for get info for all customer--%>
        <input id="inpSpilitterMoney" value="<%#ConfigurationManager.AppSettings["SpiliterMoney"].ToString() %>" style="display: none" />

        <div id="breadcrumb" class="my-4 pb-3">
            <div class="container">
                <nav>
                    <ol class="breadcrumb">
                        <% if (Session["Admin"] != null)
                            { %>
                        <li class="breadcrumb-item"><a href="/Admin/Concert/EventManage.aspx">مدیریت</a></li>
                        <% } %>
                        <li class="breadcrumb-item"><a href="/Temp228Index.aspx">برنامه ها</a></li>
                        <li class="breadcrumb-item active" aria-current="page">
                            <asp:HyperLink ID="hrfEvent" runat="server">
                            </asp:HyperLink></li>
                    </ol>
                </nav>

            </div>
            <%--<asp:HyperLink ID="hylinkback" Style="margin-top: 15px; padding: 4px 7px 3px 7px;" CssClass="btn btn-success" runat="server">برگشت</asp:HyperLink>--%>
        </div>
        <section id="select-time">
            <div class="container">
                <!------------------ concert-banner start ------------------>
                <div class="concert-banner">
                    <div class="d-grid h-100">
                        <Image:ImageWithDescription runat="server" ID="ImageWithDescription" PublicId="51" FkId='<%#Int32.Parse(EventId.ToString()) %>' Cssclass="float-left" />
                    </div>
                </div>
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
                <div id="buy-process" class="my-5">
                    <ul class="nav justify-content-md-evenly justify-content-center align-items-center">
                        <li id="step1" class="nav-item buy-process__item col">
                            <a class="nav-link buy-process__link px-sm-3 px-2" href="#">
                                <div class="buy-process--shape">
                                    <span class="buy-process--shape-num">1</span>
                                </div>
                                <p class="buy-process--text">انتخاب سانس</p>
                            </a>
                        </li>
                        <li id="step2" class="nav-item buy-process__item col">
                            <a class="nav-link buy-process__link px-sm-3 px-2" href="#">
                                <div class="buy-process--shape">
                                    <span class="buy-process--shape-num">2</span>
                                </div>
                                <p class="buy-process--text">
                                    <asp:Label ID="lblSansStepCaption" runat="server" Text="انتخاب صندلی" class="buy-process--text"></asp:Label>
                                </p>
                            </a>
                        </li>
                        <li id="step3" class="nav-item buy-process__item col">
                            <a class="nav-link buy-process__link px-sm-3 px-2" href="#">
                                <div class="buy-process--shape">
                                    <span class="buy-process--shape-num">3</span>
                                </div>
                                <p class="buy-process--text">تکمیل اطلاعات و پرداخت</p>
                            </a>
                        </li>
                        <%--<li id="step4" class="nav-item buy-process__item col">
                            <a class="nav-link buy-process__link px-sm-3 px-2" href="#">
                                <div class="buy-process--shape">
                                    <span class="buy-process--shape-num">4</span>
                                </div>
                                <p class="buy-process--text">پرداخت</p>
                            </a>
                        </li>
                        <li id="step5" class="nav-item buy-process__item col">
                            <a class="nav-link buy-process__link px-sm-3 px-2" href="#">
                                <div class="buy-process--shape">
                                    <span class="buy-process--shape-num">5</span>
                                </div>
                                <p class="buy-process--text">دریافت بلیت</p>
                            </a>
                        </li>--%>
                    </ul>
                </div>
                <!------------------ buy-process end ------------------>
                <!------------------ select-time start ------------------>
                <asp:Panel runat="server" ID="Eventday" ClientIDMode="Static" clientId="Eventday">
                    <div class="select-time">
                        <ul class="select-time__text-list nav flex-column mb-5">
                            <h3 class="select-time--header">انتخاب سانس</h3>
                            <li class="select-time__text-item">لطفا سانس اجرا را انتخاب کنید</li>
                            <li class="select-time__text-item">لطفا در انتخاب صندلی دقت فرمایید، پس از اتمام خرید امکان جابجایی یا کنسلی وجود ندارد.</li>
                            <li class="select-time__text-item">جهت ورود به سالن، رعایت حجاب اسلامی الزامی میباشد.</li>
                            <div id="divReserveTime" runat="server" visible="false">
                                <p>در خرید به صورت آنلاین ،  شما 15 دقیقه پس از انتخاب صندلی برای تایید خرید فرصت دارید  .</p>
                            </div>
                            <div id="divReserveByFish" runat="server">
                                <p>در پرداخت از طریق فیش بانکی ، پس از ثبت شماره فیش  و تائید توسط مدیریت ، خرید شما نهایی می شود .</p>
                            </div>
                        </ul>
                        <ul class="select-time__list nav justify-content-sm-between justify-content-center">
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
                        </ul>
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
                            <ul class="select-time__text-list nav flex-column mb-5">
                                <h3 class="select-time--header">انتخاب جایگاه و صندلی</h3>
                                <li class="select-time__text-item">لطفا جایگاه مورد نظر را انتخاب کرده و پس از آن  صندلی خود را انتخاب کنید </li>

                            </ul>
                            <asp:Literal ID="ltBlockPrice" runat="server"></asp:Literal>

                            <div id="block">
                                <asp:Image ID="imgHallMapImage" class="imagemap__img" usemap="#imagemap1" Style="border-width: 0px;" runat="server" Visible="false" />
                                <asp:Literal ID="literalArea" Mode="PassThrough" runat="server"></asp:Literal>
                            </div>

                        </div>
                    </div>
                    <!------------------ select-chair start ------------------>
                    <div id="PlcChair" style="display: none;">
                        <div class="select-chair mb-5">
                            <div class="row align-items-center mb-4">
                                <ul class="select-chair__receipt-list col-md-6 nav justify-content-lg-around justify-content-sm-start justify-content-center mb-md-0 mb-3">
                                    <li class="select-chair__receipt-item d-flex justify-content-start align-items-center mb-lg-0 mb-2">
                                        <img src="/themes/temp228/assets/images/chair-default.svg" alt="" class="me-2">
                                        <p class="select-chair__receipt-item--p">تعداد صندلی های انتخاب شده:</p>
                                        <span class="select-chair__receipt-item--span "><span id="select-chair__receipt-item--span">0</span></span>
                                    </li>
                                    <li class="select-chair__receipt-item d-flex justify-content-start align-items-center mb-lg-0 mb-2">
                                        <img src="/themes/temp228/assets/images/receipt-item.svg" alt="" class="me-2">
                                        <p class="select-chair__receipt-item--p">مبلغ کل:</p>
                                        <span class="select-chair__receipt-item--span"><span id="select-chair__receipt-item--span--price">0</span></span>
                                        <asp:Label ID="LbLBlock" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                    </li>
                                </ul>
                                <ul class="select-chair__info-list col-md-6 nav justify-content-sm-between justify-content-center">
                                    <li class="select-chair__info-item d-flex justify-content-start align-items-center mb-lg-0 mb-2">
                                        <img src="/themes/temp228/assets/images/chair-5.svg" alt="" class="me-1">
                                        <p class="select-chair__receipt-item--p">فروخته شده</p>
                                    </li>
                                    <li class="select-chair__info-item d-flex justify-content-start align-items-center mb-lg-0 mb-2">
                                        <img src="/themes/temp228/assets/images/chair-4.svg" alt="" class="me-1">
                                        <p class="select-chair__receipt-item--p">قابل خرید</p>
                                    </li>
                                    <li class="select-chair__info-item d-flex justify-content-start align-items-center mb-lg-0 mb-2">
                                        <img src="/themes/temp228/assets/images/chair-3.svg" alt="" class="me-1">
                                        <p class="select-chair__receipt-item--p">انتخاب شما</p>
                                    </li>
                                    <li class="select-chair__info-item d-flex justify-content-start align-items-center mb-lg-0 mb-2">
                                        <img src="/themes/temp228/assets/images/chair-2.svg" alt="" class="me-1">
                                        <p class="select-chair__receipt-item--p">رزرو</p>
                                    </li>
                                    <li class="select-chair__info-item d-flex justify-content-start align-items-center mb-lg-0 mb-2">
                                        <img src="/themes/temp228/assets/images/chair-1.svg" alt="" class="me-1">
                                        <p class="select-chair__receipt-item--p">غیرقابل خرید</p>
                                    </li>
                                </ul>
                            </div>
                            <div class="select-chair__select">
                                <br />
                                <div id="divshowChair" class="showChair"></div>
                                <br />
                                <a id="SubmitBasket" class="select-chair__select--btn btn">انتخاب</a>
                                <%--<a href="#" class="select-chair__select--btn btn">انتخاب</a>--%>
                            </div>
                        </div>
                    </div>
                    <!------------------ select-chair end ------------------>
                    <%-- <!------------------ basket start ------------------>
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
                            <input id="btnedit" type="button" class="btn primary-wrapper" value="ویرایش" data-toggle="modal" data-target="#myModal" onclick="GetRecords(null, null, null)" />
                        </div>
                    </div>
                       <!------------------ basket end ------------------>--%>
                </asp:Panel>
                <!------------------ select-block end ------------------>
                <!------------------ select-info start ------------------>
                <%--<asp:Panel runat="server" ID="PnlSubmitform" ClientIDMode="Static" clientId="PnlSubmitform" Visible="false">--%>
                <div id="LoadingSave" style="display: none" class="loading">
                    <img src="/Themes/Concert/images/loading.gif" />
                    <p>در حال اتصال به بانک</p>
                </div>
                <div id="SubmitForm">
                    <div class="select-info mb-5">
                        <form action="">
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
                                        <%--برای حالت بدون انتخاب صندلی--%>

                                        <div class="row mb-3">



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
                                    <div id="divGroupingInfo" class="row mb-3">
                                         <asp:Literal ID="LiteralGroupingInfo" Mode="PassThrough" runat="server"></asp:Literal>
                                      <%--  <div class="row mb-3">
                                            <div class="col-sm-6">
                                                <label for="InputFirstName" class="form-label">نام</label>
                                                <span class="FB-Rq" style="color: Red">*</span>
                                                <input type="txtName" class="form-control" id="txtName" placeholder="لطفا نام خود را وارد کنید">
                                            </div>
                                            <div class="col-sm-6">
                                                <label for="InputLastName" class="form-label">نام خانوادگی</label>
                                                <span class="FB-Rq" style="color: Red">*</span>
                                                <input type="txtLastName" class="form-control" id="txtLastName" placeholder="لطفا نام خانوادگی خود را وارد کنید">
                                            </div>
                                        </div>
                                        <div class="row mb-3">
                                            <div class="col-sm-6">
                                                
                                           <span class="block"></span>
                                                <span class="FB-Rq" style="color: Red;">*</span>
                                                <span id="lblMobile">تلفن همراه </span>
                                                <div>
                                                    <asp:TextBox ID="TxtMobile" Style="direction: ltr; float: right;" placeholder="09xxxxxxxx مثال" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <asp:PlaceHolder ID="plcCountryCode" Visible="false" runat="server"></asp:PlaceHolder>
                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <span class="block"></span>
                                                <span id="lblNationalCode">کد ملی</span>
                                                <input id="txtNationalCode" maxlength="10" class="form-control" type="text" />
                                            </div>
                                        </div>--%>



                                    </div>
                                    <div id="divSingleInfo" style="display: none;">
                                    </div>
                                    <div class="row mb-3">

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
                                                    <label for="rdPayment" class="form-label">انتخاب درگاه بانکی</label>
                                                    <asp:DropDownList ID="rdPayment" DataTextField="Text" DataValueField="Id" ClientIDMode="Static" CssClass="form-control form-select" runat="server"></asp:DropDownList>

                                                </div>
                                            </div>



                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-sm-6">
                                            <label for="Inputcaptcha" class="form-label">لطفا متن تصویر زیر را وارد کنید</label>
                                            <span class="FB-Rq" style="color: Red">*</span>
                                            <input type="text" class="form-control" id="txtCaptcha" placeholder="لطفا متن تصویر را وارد کنید">
                                        </div>
                                        <div class="captcha col-sm-6 d-flex justify-content-center align-items-end">
                                            <div id="Imgc">
                                                <img runat="server" alt="" onclick="CaptchaClick(this);" id="Img_Captcha" class="chapta" />

                                            </div>

                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-sm-9">
                                            <asp:PlaceHolder ID="PlcDiscount" runat="server">

                                                <div class="col-sm-5" style="display: inline-block;">
                                                    <span class="form-label" id="lblDiscount">کد تخفیف </span>
                                                    <input id="txtDiscount" class="form-control" type="text" style="width: 100% !important" />
                                                </div>
                                                <div class="col-sm-3" style="display: inline-block;">
                                                    <input id="BtnShowDiscount" class="btn btn-success" type="button" value="بررسی کد تخفیف" />

                                                </div>
                                                <div class="col-sm-1" style="display: inline-block;">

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



                                    <div class="select-info__description">
                                        <br />
                                        <h6 class="select-info__description--heading mb-3">قوانین و توضیحات:</h6>
                                        <p>
                                            <Info:Info runat="server" ID="Info2" PublicId="56" CssClass="select-info__description--text" />
                                        </p>
                                    </div>
                                </div>
                                <!------------------ select-info__part start ------------------>
                                <div id="BasketTicket" class="col-lg-6">
                                    <div class="select-info__part mb-3">
                                        <div class="select-info__title d-flex flex-wrap justify-content-between align-items-center mt-lg-0 mb-1 mt-3">
                                            <h3 class="select-info__title--heading mb-3 px-2">
                                                <asp:Label ID="LblEventName" runat="server" ClientIDMode="Static" Text=""></asp:Label></h3>
                                            <ul class="select-info__title--list">
                                                <li class="select-info__title--item d-flex justify-content-start align-items-center mb-2">
                                                    <img src="/themes/temp228/assets/images/ticket-location.svg" alt="" class="me-1" width="14.9px" height="17.9px">
                                                    <asp:Label ID="LbLHallInfo" ClientIDMode="Static" runat="server" Text=""></asp:Label>

                                                </li>
                                                <li class="select-info__title--item d-flex justify-content-start align-items-center mb-2">
                                                    <img src="/themes/temp228/assets/images/ticket-calendar.svg" alt="" class="me-1" width="18.4px" height="19.9px">
                                                    <asp:Label ID="LblEventDayName" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                                </li>
                                                <li class="select-info__title--item d-flex justify-content-start align-items-center mb-2">
                                                    <img src="/themes/temp228/assets/images/ticket-time.svg" alt="" class="me-1" width="19px" height="19px">
                                                    <asp:Label ID="lblEventDayTime" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                                </li>
                                            </ul>
                                        </div>
                                        <div class="select-info__checkout pb-3">
                                            <table id="basket" style="width: 100%">
                                                <tbody>
                                                    <tr class="gridHeader" class="select-info__checkout--item col text-center">
                                                        <td class="select-info__checkout--th col text-center">کنسرت</td>
                                                        <td class="select-info__checkout--th col text-center">سانس</td>
                                                        <td class="select-info__checkout--th col text-center">جایگاه</td>
                                                        <td class="select-info__checkout--th col text-center">نوع صندلی</td>
                                                        <td class="select-info__checkout--th col text-center">ردیف</td>
                                                        <td class="select-info__checkout--th col text-center">صندلی</td>
                                                        <td class="select-info__checkout--th col text-center">قیمت </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="7">
                                                            <ul class="select-info__checkout--total nav justify-content-evenly align-items-center py-1 px-5">
                                                                <svg xmlns="http://www.w3.org/2000/svg" class="mb-3" width="100%" height="3" viewBox="0 0 435 3" fill="none">
                                                                    <path d="M0.205078 1.40454L434.351 2.29138" stroke="#BAC6D3"></path>
                                                                </svg>
                                                                <li id="totalPriceCaption" class="select-info__checkout--total-item col text-start"></li>
                                                                <li id="totalPrice" class="select-info__checkout--total-item col text-end"></li>
                                                            </ul>
                                                        </td>

                                                    </tr>
                                                    <tr id="trdiscount" style="display: none;">
                                                        <td colspan="7">
                                                            <ul class="select-info__checkout--total nav justify-content-evenly align-items-center py-1 px-5">
                                                                <svg xmlns="http://www.w3.org/2000/svg" class="mb-3" width="100%" height="3" viewBox="0 0 435 3" fill="none">
                                                                    <path d="M0.205078 1.40454L434.351 2.29138" stroke="#BAC6D3"></path>
                                                                </svg>
                                                                <li id="totalPriceWithdiscountCaption" class="select-info__checkout--total-item col text-start"></li>
                                                                <li id="totalPriceWithdiscount" class="select-info__checkout--total-item col text-end"></li>
                                                            </ul>
                                                        </td>


                                                    </tr>
                                                    <tr id="trTax" style="display: none">
                                                        <td colspan="7">
                                                            <ul class="select-info__checkout--total nav justify-content-evenly align-items-center py-1 px-5">
                                                                <svg xmlns="http://www.w3.org/2000/svg" class="mb-3" width="100%" height="3" viewBox="0 0 435 3" fill="none">
                                                                    <path d="M0.205078 1.40454L434.351 2.29138" stroke="#BAC6D3"></path>
                                                                </svg>
                                                                <li id="TaxCaption" class="select-info__checkout--total-item col text-start"></li>
                                                                <li id="TaxAmount" class="select-info__checkout--total-item col text-end"></li>
                                                            </ul>
                                                        </td>


                                                    </tr>
                                                    <tr id="trPricewithTax" style="display: none">
                                                        <td colspan="7">
                                                            <ul class="select-info__checkout--total nav justify-content-evenly align-items-center py-1 px-5">
                                                                <svg xmlns="http://www.w3.org/2000/svg" class="mb-3" width="100%" height="3" viewBox="0 0 435 3" fill="none">
                                                                    <path d="M0.205078 1.40454L434.351 2.29138" stroke="#BAC6D3"></path>
                                                                </svg>
                                                                <li id="totalPriceCaptionWithTax" class="select-info__checkout--total-tax-item col text-start"></li>
                                                                <li id="totalPriceWithTax" class="select-info__checkout--total-tax-item col text-end"></li>
                                                            </ul>
                                                        </td>

                                                    </tr>
                                                </tbody>
                                            </table>
                                            <ul id="LessChairBasket" style="display: none;" class=" select-info__checkout--total nav justify-content-evenly align-items-center py-1 px-5">
                                                <svg xmlns="http://www.w3.org/2000/svg" class="mb-3" width="100%" height="3" viewBox="0 0 435 3" fill="none">
                                                    <path d="M0.205078 1.40454L434.351 2.29138" stroke="#BAC6D3"></path>
                                                </svg>
                                                <li class="select-info__checkout--total-item col text-start">مبلغ کل:</li>
                                                <li class="select-info__checkout--total-item col text-end">
                                                    <div id="divDiscount"></div>
                                                </li>
                                            </ul>
                                            <%--<ul class="select-info__checkout--titles nav justify-content-around align-items-center py-2 px-4">
                                                <li class="select-info__checkout--th col text-center">جایگاه</li>
                                                <li class="select-info__checkout--th col text-center">ردیف</li>
                                                <li class="select-info__checkout--th col text-center">صندلی</li>
                                                <li class="select-info__checkout--th col text-center">قیمت</li>
                                            </ul>
                                            <ul class="select-info__checkout--list nav justify-content-around align-items-center py-1 px-4">
                                                <li class="select-info__checkout--item col text-center">همکف I</li>
                                                <li class="select-info__checkout--item col text-center">28</li>
                                                <li class="select-info__checkout--item col text-center">29</li>
                                                <li class="select-info__checkout--item col text-center">3,000,000 ریال</li>
                                            </ul>
                                            <ul class="select-info__checkout--list nav justify-content-around align-items-center py-1 px-4">
                                                <li class="select-info__checkout--item col text-center">همکف I</li>
                                                <li class="select-info__checkout--item col text-center">28</li>
                                                <li class="select-info__checkout--item col text-center">29</li>
                                                <li class="select-info__checkout--item col text-center">3,000,000 ریال</li>
                                            </ul>
                                            <ul class="select-info__checkout--total nav justify-content-evenly align-items-center py-1 px-5">
                                                <svg xmlns="http://www.w3.org/2000/svg" class="mb-3" width="100%" height="3" viewBox="0 0 435 3" fill="none">
                                                    <path d="M0.205078 1.40454L434.351 2.29138" stroke="#BAC6D3" />
                                                </svg>
                                                <li class="select-info__checkout--total-item col text-start">مبلغ کل:</li>
                                                <li class="select-info__checkout--total-item col text-end">6,000,000 ریال </li>
                                            </ul>
                                            <ul class="select-info__checkout--total-tax nav justify-content-evenly align-items-center py-1 px-5">
                                                <li class="select-info__checkout--total-tax-item col text-start">مبلغ کل با احتساب ۹٪ ارزش افزوده:</li>
                                                <li class="select-info__checkout--total-tax-item col text-end">6,540,000 ریال</li>
                                            </ul>--%>
                                        </div>
                                    </div>
                                    <br />
                                    <input id="BtnSubmit" class="select-info__part--submit btn d-block w-100 border-0 p-2" type="button" value="قوانین را پذیرفته ام، پرداخت" />
                                    <%--<button type="submit" class="select-info__part--submit btn d-block w-100 border-0 p-2">قوانین را پذیرفته ام، پرداخت</button>--%>
                                </div>
                                <!------------------ select-info__part end ------------------>
                            </div>
                        </form>
                    </div>
                </div>
                <%--</asp:Panel>--%>
                <!------------------ select-info end ------------------>
            </div>
        </section>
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
            
            <div class="panel panel-default" id="SubmitForm2">
                <div class="panel-body">
                    <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                    </div>
                </div>
            </div>




        </asp:PlaceHolder>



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
                        <%--<button type="button" id="SubmitBasket" class="btn btn-success">ثبت و ادامه</button>--%>
                    </div>
                    <div class="modal-body">


                        <div class="FitContent">
                            <%--<div id="divshowChair" class="showChair"></div>--%>
                        </div>

                    </div>

                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>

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
