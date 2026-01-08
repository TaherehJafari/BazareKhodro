<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReserveBelit_V3.ascx.cs" Inherits="Module_ReserveBelit_V3" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="LoginUser" TagName="CheckLoginUser" %>
<%@ Register Src="~/Module/CountryPhoneNumberPrefix.ascx" TagPrefix="uc1" TagName="CountryPhoneNumberPrefix" %>


<link href='<%=ResolveUrl("../Themes/Concert/css/Chair-V3.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="/Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="/Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
<style>
    img[usemap] {
        height: auto;
        max-width: 100%;
        display: block;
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
      0% { -webkit-transform: rotate(0deg); }
      100% { -webkit-transform: rotate(360deg); }
    }

    @keyframes spin {
      0% { transform: rotate(0deg); }
      100% { transform: rotate(360deg); }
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
<script type="text/javascript" typeof="javascript">
    function HideCountCol() {
        $(".th-third").hide();
    }
</script>



<div class="Reserv-pg container fullPage">
    <div id="LoadingSave" style="display: none" class="loading">
        <img src="/Themes/Concert/images/loading.gif" />
        <p>در حال اتصال به بانک</p>
    </div>
    <div id="divbaner" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad mb-10 baner-concert">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <asp:PlaceHolder ID="PlcBannerImage" runat="server">
                    <Image:Image runat="server" ID="ImageBanerConcert" PublicId="51" />
                </asp:PlaceHolder>
            </div>

        </div>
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
        <asp:HiddenField ID="hfShowCodeMeli" runat="server" Value="0" ClientIDMode="Static" />  <%--برای دی جی تیکت کد ملی برداشته شد این جا پیش فرض بودن کد ملی هست--%>
        <asp:HiddenField ID="hfInternationalNumber" Value="0" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfSingleOrGroupInfo" runat="server" ClientIDMode="Static"  />  <%--1 for get info for any customer 0 for get info for all customer--%>
         <asp:HiddenField ID="hfHasTax" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfTax" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfculture" runat="server" Value="false" ClientIDMode="Static" />
         <asp:HiddenField ID="hfHasDicountByCountTicket" runat="server" Value="false" ClientIDMode="Static" />
        <input id="inpSpilitterMoney" value="<%#ConfigurationManager.AppSettings["SpiliterMoney"].ToString() %>" style="display:none" />
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <h1 class="concert-title">
                <asp:HyperLink ID="hrfEvent" runat="server">
                </asp:HyperLink>
                <span visible="false" runat="server" id="Salon" class="Salon">
                    <asp:Label ID="lblHallName" runat="server" Text=""></asp:Label>
                    <span>
                        <asp:HyperLink ID="hrfEventday" runat="server">
                        </asp:HyperLink>
                    </span>
                </span>
            </h1>
        </div>
        <h4 class="h4-Title col-md-10 col-sm-10 col-xs-7"><span>لیست برنامه ها</span></h4>
        <div class="col-md-2 col-sm-2 col-xs-5 text-left noPad">
            <asp:HyperLink ID="hylinkback" Style="padding: 4px 7px 3px 7px;" CssClass="btn btn-back" runat="server"></asp:HyperLink>
        </div>
        <asp:PlaceHolder ID="PlcError" runat="server" Visible="true">
            <div class="col-md-6 col-md-offset-3 col-sm-6 col-xs-12  alert alert-danger text-center">
                <asp:Label ID="LbLError" runat="server" Text=""></asp:Label>
            </div>
        </asp:PlaceHolder>



        <div class="col-md-12 col-sm-12 col-xs-12 text-left">
            <asp:Button ID="btnAdmin" Visible="false" runat="server" Text="بازگشت به مدیریت" CssClass="btn btn-success" />
        </div>
        <asp:PlaceHolder ID="PlcData" runat="server" Visible="false">
            <asp:Panel runat="server" ID="Eventday" ClientIDMode="Static" clientId="Eventday" class="col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:Repeater ID="RpCategory" runat="server">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfValueValue" Value='<%#Eval("Id")%>' runat="server"></asp:HiddenField>
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        </div>
                       
                            <asp:Repeater ID="RpEventDay" OnItemDataBound="RpEventDay_ItemDataBound" OnItemCommand="RpEventDay_ItemCommand" runat="server">
                                <ItemTemplate>
                                     <div class="col-md-2 col-sm-2 col-xs-6 listSans">
                                    <div class="list-group-width">
                                        <p class="DayName">
                                            <asp:Label ID="lblDayName" runat="server" Text=""></asp:Label>
                                        </p>
                                        <p class="day">
                                            <asp:Label ID="lblday" runat="server" Text=""></asp:Label>
                                        </p>
                                        <p class="MounthName">
                                            <asp:Label ID="lblMounthName" runat="server" Text=""></asp:Label>
                                        </p>
                                        <p class="Time">
                                            <asp:Label ID="lblTime" runat="server" Text=""></asp:Label>
                                        </p>

                                        <div class="div-off text-center" style="display: inline-block;" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                            <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ "تخفیف "%></asp:Label>
                                        </div>
                                    </div>
                                    <asp:Button ID="Btn" CssClass="btn btn-success pull-left" runat="server" Text="خرید بلیت" CommandName="Ebuy" CommandArgument='<%#Eval("EventDayId")%> ' />
                                          </div>
                                </ItemTemplate>
                            </asp:Repeater>
                       
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>
            <div id="divDescription" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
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
                <div class="table-responsive col-md-6 col-sm-12 col-xs-12 noPad listPrice">
                    <asp:Repeater ID="RpPrice"  runat="server" OnItemDataBound="RpPrice_ItemDataBound">
                        <HeaderTemplate>
                             <thead>
                                <table class="table">
                                    <tr class="info">

                                        <asp:Label ID="LblEventDayId" Visible="false" runat="server"> </asp:Label>

                                        <th class="th-second">
                                            <asp:Label ID="lblPriceHeader" runat="server" Text='<%#Convert.ToBoolean(hfShowPrice.Value)==true?"قیمت بلیت("+ HfPrice.Value+")":"نوع بلیت" %> '></asp:Label>

                                        </th>
                                        <th class="th-third">تعداد بلیت های موجود
                                        </th>
                                    </tr>
                                    <tr style="height: 20px;">
                                    </tr>
                            </thead>
                           
                        </HeaderTemplate>
                        <ItemTemplate>

                            <asp:HiddenField ID="hfId" Value='<%#Eval("ChairTypeId")%> ' runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hfChairTypePrice" Value='<%#Eval("ChairTypePrice")%> ' runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hfChairTypeName" Value='<%#Eval("ChairTypeName")%> ' runat="server"></asp:HiddenField>


                            <asp:Label ID="LblDescription" runat="server"></asp:Label>

                            <%--  <td style="min-width: 140px; display: flex;">
                                        <asp:Label ID="lbl" runat="server" Text='<%# string.IsNullOrEmpty(Eval("ChairTypeName").ToString())==true?"":Eval("ChairTypeName")+":"  %> ' Style="float: right"></asp:Label>


                                        <asp:Label ID="lblPrice" runat="server" Visible='<%# Convert.ToBoolean(hfShowPrice.Value)==true?true:false %>' Text='<%# Encrypt.SplitMoney(Eval("ChairTypePrice").ToString())%> '></asp:Label>

                                        <asp:Label ID="lblDiscountPrice" Style="color: black; border-radius: 5pc; text-align: center; font-size: 14px;" runat="server" Visible='<%# Convert.ToBoolean(hfShowPrice.Value)==true?true:false %>'></asp:Label>


                                    </td>
                                   </tr>
                                      

                                </tr>
                            </tbody>--%>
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
                     <div id="divReserveTime" runat="server"><p>در خرید به صورت آنلاین ،  شما 15 دقیقه پس از انتخاب صندلی برای تایید خرید فرصت دارید  .</p></div>
                     <div id="divReserveByFish" runat="server"><p> در پرداخت از طریق فیش بانکی ، پس از ثبت شماره فیش  و تائید توسط مدیریت ، خرید شما نهایی می شود .</p></div>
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
            <div id="BasketTicket" style="display: none;"  class="panel panel-default">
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
                                <tr id="trdiscount" style="display:none;">
                                    <td id="totalPriceWithdiscountCaption" style="text-align: left;" colspan="6"></td>
                                    <td class="gridRow" id="totalPriceWithdiscount" style="text-align: left; color: red;" colspan="8"></td>

                                </tr>
                                 <tr id="trTax" style="display:none">
                                    <td id="TaxCaption" style="text-align: left" colspan="6"></td>
                                    <td class="gridRow" id="TaxAmount" style="text-align: left; color: red;" colspan="8"></td>

                                </tr>
                                <tr id="trPricewithTax" style="display:none">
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

            <div class="panel panel-default" id="SubmitForm">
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
                            <%--<div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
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
                                 <div>
                                    <asp:TextBox ID="TxtMobile" Style="direction: ltr;  float: right;" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:PlaceHolder ID="plcCountryCode" Visible="false" runat="server"></asp:PlaceHolder>
                                </div>
                              
                            </div>
                             



                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblNationalCode">کد ملی</span>
                                <input id="txtNationalCode" maxlength="10" class="form-control" type="text" />
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                                <span class="block"></span>
                                 <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblEmail">ایمیل </span>
                                <input id="txtEmail" class="form-control" type="text" />
                            </div>--%>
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

                        <asp:PlaceHolder ID="PlcDiscount" runat="server">
                            <div class="col-md-8 col-sm-12 col-xs-12 form-wrapper form-group ">
                                <div class="col-md-3">
                                    <span id="lblDiscount">کد تخفیف </span>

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
                        <div class="col-md-4 col-sm-12 col-xs-12">
                            <div id="divDiscount" style="margin-top: 25px; color: #ea1c1c; font-size: 14px;"></div>



                        </div>
                       <%-- <asp:PlaceHolder ID="PlcPayment" runat="server">--%>
                        <div id="PlcPayment" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                                <span class="block"></span><span id="lblPaymentType" class=" w-label">روش پرداخت </span>
                                <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;" ID="rdPeymentType" runat="server" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                    DataValueField="Id">
                                </asp:RadioButtonList>
                            </div>
                            </div>
                      <%--  </asp:PlaceHolder>--%>
                            <div id="divDecscriptionforCreditpayment" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-wrapper">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>

                                <span id="spanDecscriptionforCreditpayment">لطفا توضیحاتی برای خرید اعتباری  ، در کادر زیر وارد کنید </span>

                                <textarea name="txtDesCreditpayment" id="txtDesCreditpayment" style="background-color: #e6e7e9" class="form-control" cols="40" rows="5"></textarea>
                            </div>
                        </div>
                        <div id="divBank" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                                <span class="block"></span><span id="lblBank" class=" w-label">بانک </span>
                                <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;" ID="rdPayment" runat="server" DataTextField="Text" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                    DataValueField="Id">
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center">
                            <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger mb-10" Text="" OnClick="btnDelete_Click" />
                            <input id="BtnSubmit" class="btn btn-success mb-10" type="button" value="" />
                            
                        </div>
                        <div class="loader" style="display:none;"></div>
                    </div>
                </div>
            </div>

            <div class="panel panel-default alert alert-danger" style="display:none;" id="LessChairUserGroupAccess">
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
                    <div class="h-35">
                    <div class="modal-header">
                        <div class="row">
                            <h4 class="modal-title" id="myModalLabel">نمایش جایگاه صندلی</h4>
                            <div class="col-md-2 col-sm-2 col-xs-2">
                                <img alt="تصویر جایگاه" id="blockImage" width="170" height="115" title="تصویر جایگاه" class="img-responsive" />

                            </div> 
                            <div class="col-md-2 col-sm-2 col-xs-2 noPad" style="font-size: 12px;line-height: 1.6em;">

                                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                    <div class="chairBuy infoChair"></div>
                                    فروخته شده
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                    <div class="chairReserve infoChair"></div>
                                    رزرو
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12 noPad" >
                                    <div class="chairSelect infoChair"></div>
                                    انتخاب شما
                                </div>

                                <div id="TypeChair">
                                </div>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4">
                                <div class="col-md-12 col-sm-12 col-xs-12 noPad text-center">
                                    <asp:Label ID="LblEventDayName" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                    <%-- <i class="glyphicon glyphicon-chevron-left icon-color1"></i>--%>
                                        <p style="border-bottom: 1px solid #ee2f5a;padding-bottom: 5px;">
                                            <asp:Label ID="lblDate" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                            <span style="color: #ee2f5a;">/</span>
                                            <asp:Label ID="lblTime" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                        </p>
                                        <p style="color: #ee2f5a;border-bottom: 1px solid #ee2f5a;padding-bottom: 5px; ">
                                            <asp:Label ID="LblEventName" runat="server" ClientIDMode="Static" Text="" CssClass=" EventName"></asp:Label>
                                        </p>
                                        <p>
                                            <asp:Label ID="LbLBlock" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                        </p>            
                                    <%--<i class="glyphicon glyphicon-chevron-right icon-color1"></i>--%>
                                </div>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 noPad">
                                <div class="row">
                                    <p class="circle-style">برای دیدن مشخصات صندلی، ماوس را بر روی آن نگه دارید.</p>
                                    <p class="circle-style">برای خرید بر روی آن کلیک کنید.</p>
                                    <p class="circle-style">برای حذف آن از سبد خرید، میتوانید دوباره بر روی آن کلیک نمایید.</p>
                                </div>
                            </div>

                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="col-md-12 col-sm-12 col-xs-12">
                            <div class="col-md-2 col-sm-2 col-xs-2">
                                
                                <button type="button" class="btn btn-danger btn-danger-modal" id="Cancel" data-dismiss="modal">بازگشت</button>
                            </div>
                            <div class="col-md-2 col-sm-2 col-xs-2 pull-left">
                                <button type="button" id="SubmitBasket"  class="btn btn-success btn-success-modal">ادامه</button>
                                
                            </div>
                        </div>
                    </div>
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
        <div class="col-md-12 col-sm-12 col-xs-12 noPad google-img" runat="server"   clientidmode="static" visible="false" id="Framegoogle">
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
</script>

<script src='<%= ResolveUrl("../Themes/Concert/script/jquery.jmap.min.js")%>' type="text/javascript"></script>
<script>
    $(window).load(function () {
        $("img[usemap]").jMap();
    });
</script>

<script src='<%= ResolveUrl("../Themes/Concert/script/jquery-data.js?v=1")%>' type="text/javascript"></script>

