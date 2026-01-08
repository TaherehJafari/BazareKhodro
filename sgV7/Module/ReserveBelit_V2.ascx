<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReserveBelit_V2.ascx.cs" Inherits="Module_ReserveBelit_V2" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/CheckLoginUser.ascx" TagPrefix="LoginUser" TagName="CheckLoginUser" %>
<%@ Register Src="~/Module/CountryPhoneNumberPrefix.ascx" TagPrefix="uc1" TagName="CountryPhoneNumberPrefix" %>


<link href='<%=ResolveUrl("../Themes/Concert/css/Chair-V2.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="/Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="/Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

<link href='<%=ResolveUrl("../Themes/ModuleCss/ConcertEventShareItem.css")%>' rel="stylesheet" />
<style>
/*    .container div {
    width: 100px;
    height: 50px;
    display: inline-block;
}*/
    @media screen and (max-width: 531px) {
    .container { display: flex; flex-flow: column-reverse; }
}
</style>

<%--<link href='<%=ResolveUrl("../Themes/Public/bootstrap/css/bootstrap-select.min.css")%>' rel="stylesheet" />
<link href='<%=ResolveUrl("../Themes/Public/bootstrap/css/bootstrap-select-country.min.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("../Themes/Public/bootstrap/scripts/bootstrap-select.min.js")%>' type="text/javascript"></script>--%>


<%--<style>
    img[usemap] {
        height: auto;
        max-width: 100%;
        display: block;
    }
    .bootstrap-select:not([class*=col-]):not([class*=form-control]):not(.input-group-btn){
        width:60px;
        margin-right: 2px;
        height: 34px;
    }
    .bootstrap-select.btn-group .dropdown-menu{
        direction:ltr;
    }
.countrypicker .btn-default{
background-color: #eee !important;
}
</style>--%>
<%--<script>
    var cleave = null;
    var  CallingCode = "";

    $(document).ready(function () {
        cleave = new Cleave('#TxtMobile', {
            phone: true,
            phoneRegionCode: 'US'
        });


        $('#select-country').change(function () {
            var country = this.value;
            var $option = $(this).find('option:selected');
            var value = $option.val();
            var text = $option.text();
            var inputF = document.getElementById("TxtMobile");
            cleave.setPhoneRegionCode(country);
            inputF.value = value;
            inputF.focus();

        });

        $.get("https://api.ipdata.co?api-key=test", function (response) {
            var CountrtyCode = "";
            var iCountrtyCode = 0;
           
            CountrtyCode = JSON.stringify(response.calling_code, null, 4);
            CountrtyCode = "+" + CountrtyCode.replace(/['"]+/g, '')

            
            if (CountrtyCode.length>1)
                $("#select-country").val(CountrtyCode);
          
        }, "jsonp");
        });
</script>--%>

<div class="Reserv-pg container fullPage">
    <div id="LoadingSave" style="display: none" class="loading">
        <img src="/Themes/Concert/images/loading.gif" />
        <p>در حال اتصال به بانک</p>
    </div>
    <asp:HiddenField ID="hfUserId" runat="server" ClientIDMode="Static" />

    <span style="background-color: red" id="CountryCallingCode"></span>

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
        <asp:HiddenField ID="hfShowCodeMeli" runat="server" Value="0" ClientIDMode="Static" />
        <asp:HiddenField ID="hfShowEmail" runat="server" Value="1" ClientIDMode="Static" />
        <asp:HiddenField ID="hfInternationalNumber" Value="0" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfRerserveVersion" Value="2" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfSingleOrGroupInfo" runat="server" ClientIDMode="Static" />
         <asp:HiddenField ID="hfHasTax" runat="server" Value="false" ClientIDMode="Static" />
        <asp:HiddenField ID="hfTax" runat="server" Value="false" ClientIDMode="Static" />
          <asp:HiddenField ID="hfculture" runat="server" Value="false" ClientIDMode="Static" />
        <input id="inpSpilitterMoney" value="<%#ConfigurationManager.AppSettings["SpiliterMoney"].ToString() %>" style="display:none" />
        <%--1 for get info for any customer 0 for get info for all customer--%>
        <h1 class="concert-title">
            <asp:HyperLink ID="hrfEvent" runat="server">
            </asp:HyperLink>
        </h1>
       
        <asp:PlaceHolder ID="plcLogin" runat="server" Visible="false">

            <div class="panel panel-default col-md-12 col-sm-12 col-xs-12">
                <div class="dvFields col-md-12 col-sm-12 col-xs-12 panel-body">
                    <LoginUser:CheckLoginUser runat="server" ID="CheckLoginUser" />


                </div>
            </div>

        </asp:PlaceHolder>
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
        <div class="col-md-12 col-sm-12 col-xs-12 text-left">
            <asp:Button ID="btnAdmin" Visible="false" runat="server" Text="بازگشت به مدیریت" CssClass="btn btn-success" />
        </div>
        <asp:PlaceHolder ID="PlcData" runat="server" Visible="false">
            <asp:Panel runat="server" ID="Eventday" clientId="Eventday" class="col-md-7 col-sm-7 col-xs-12 pd-0">
                <asp:Repeater ID="RpCategory" runat="server">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfValueValue" Value='<%#Eval("Id")%>' runat="server"></asp:HiddenField>
                        <div class="list-group col-md-12 col-sm-12 col-xs-12 listSans">
                            <div class="list-group-item active"><%#Eval("Title")%></div>
                            <div style="max-height: 400px; overflow-y: scroll;">
                                <asp:Repeater ID="RpEventDay" OnItemDataBound="RpEventDay_ItemDataBound" OnItemCommand="RpEventDay_ItemCommand" runat="server">
                                    <ItemTemplate>
                                        <div class="list-group-item list-group-width">
                                            <div class="border-dash">
                                                <asp:Label ID="lblDesc" runat="server" Text=""></asp:Label>
                                                <div class="div-off text-center" style="display: inline-block;" runat="server" visible='<%#Eval("Discount").ToString().Length>0?true:false%>'>
                                                    <asp:Label ID="Label2" runat="server" class="sale-off"><%#"%"+ Eval("Discount")+ Resources.Resource.Discount%></asp:Label>
                                                </div>
                                                <asp:Button ID="Btn" CssClass="btn btn-success pull-left" runat="server" Text='<%=Resources.Resource.BuyTicketsOnline %>' CommandName="Ebuy" CommandArgument='<%#Eval("EventDayId")%> ' />
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>

            <div class="container col-md-12 col-sm-12 col-xs-12 noPad">
                <asp:PlaceHolder ID="plcPrice" Visible="false" runat="server">
                    <div class="col-md-4 col-sm-4 col-xs-12 pdl-7">
                        <div class="listPrice table-responsive div-hgh">
                            <div style="color: #333; border-bottom: 2px solid #d2d2d2; margin-bottom: 15px; padding: 5px;">
                                <i class="fas fa-dollar-sign fa-2x"></i>
                                <span style="font-size: 22px; color: #333"><%=Resources.Resource.TicketPrices %> </span>
                            </div>
                            <table class="table table-striped" style="width: 100%">
                                <asp:Repeater ID="RpPrice" runat="server">
                                    <HeaderTemplate>
                                        <thead>
                                            <tr class="info">
                                                <th>
                                                    <asp:Label ID="lblPriceHeader" runat="server" Text='<%#Convert.ToBoolean(hfShowPrice.Value)==true?Resources.Resource.Price +"("+ HfPrice.Value+")":Resources.Resource.TicketType %> '></asp:Label></th>
                                                <asp:Label ID="LblEventDayId" Visible="false" runat="server"> </asp:Label>
                                            </tr>
                                        </thead>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfId" Value='<%#Eval("ChairTypeId")%> ' runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hfChairTypePrice" Value='<%#Eval("ChairTypePrice")%> ' runat="server"></asp:HiddenField>
                                        <%--  style='<%# Container.ItemIndex%2==0?"background-color=gray":"background-color=black" %>'--%>

                                        <tr runat="server">
                                            <td style="min-width: 140px; display: flex;">
                                                <asp:Label ID="lbl" runat="server" Text='<%# string.IsNullOrEmpty(Eval("ChairTypeName").ToString())==true?"":Eval("ChairTypeName")+":"  %> ' Style="float: right"></asp:Label>


                                                <asp:Label ID="lblPrice" runat="server" Visible='<%#Convert.ToBoolean(hfShowPrice.Value)==true?true:false %>' Text='<%#  Encrypt.SplitMoney(Eval("ChairTypePrice").ToString())%> '></asp:Label>

                                                <asp:Label ID="lblDiscountPrice" Style="color: black; border-radius: 5pc; text-align: center; font-size: 14px;" runat="server" Visible='<%# Convert.ToBoolean(hfShowPrice.Value)==true?true:false %>'></asp:Label>

                                                <asp:Label ID="LblDescription" runat="server"></asp:Label>
                                            </td>
                                        </tr>

                                    </ItemTemplate>

                                    <FooterTemplate>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </table>
                              <asp:Literal ID="ltBlockPrice" runat="server"></asp:Literal>
                        </div>
                      
                    </div>
                </asp:PlaceHolder>
                <div visible="false" runat="server" id="Salon">
                    <div class="col-md-4 col-sm-4 col-xs-12 pdrl-7">
                        <div class="col-md-12 col-sm-12 col-xs-12 listPrice mb-15 div-hgh">
                            <h2 class="reserv-h2">
                                <asp:Literal ID="lblEventName" runat="server"></asp:Literal>
                            </h2>
                            <h3 class="reserv-h3">
                                <asp:Literal ID="lblCategory" runat="server"></asp:Literal>
                                <asp:Literal ID="LblProvince" runat="server"></asp:Literal>
                            </h3>
                            <div class="detail-concert-Share">
                                <div class="reserv-div-day">
                                    <i class="far fa-calendar fa-2x bg-icon"></i>
                                    <asp:Label ID="lblDate" runat="server" class="reserv-day"></asp:Label>

                                    <%--جمعه 25 آذر--%>
                                </div>
                                <div class="reserv-location">
                                    <i class="fas fa-map-marker-alt fa-2x bg-icon"></i>
                                    <span style="vertical-align: top;">
                                        <asp:Literal ID="lblHallName" runat="server"></asp:Literal>
                                        - </span>
                                    <span style="vertical-align: top;">
                                        <asp:Literal ID="lblAddress" runat="server"></asp:Literal>
                                    </span>
                                </div>
                                <div class="reserv-time">
                                    <i class="far fa-clock"></i>
                                    <span><%=Resources.Resource.Entry %> :</span>
                                    <span>
                                        <asp:Literal ID="lblTimeEnter" runat="server"></asp:Literal>
                                    </span>
                                </div>
                                <div class="reserv-time">
                                    <i class="far fa-clock bg-icon"></i>
                                    <span><%=Resources.Resource.Display %>  : </span>
                                    <span>
                                        <asp:Literal ID="lblTime" runat="server"></asp:Literal>
                                    </span>
                                </div>
                            </div>

                        </div>
                    </div>
                    <div class="col-md-4 col-sm-4 col-xs-12 mb-15 pdr-7">
                        <div class="listPrice div-hgh">
                            <asp:Image ID="ImageConcert" class="img-responsive" runat="server" Style="width: 100%" />
                        </div>
                    </div>
                </div>
            </div>




            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                <p>
                    <asp:Literal ID="lblDescription" runat="server"></asp:Literal>
                </p>
            </div>

        </asp:PlaceHolder>
        
        <div  class="col-md-12 col-sm-12 col-xs-12 noPad" id="divBlock" runat="server">

            <div id="BasketTicket" class="col-md-6 col-sm-6 col-xs-12 pdl-7" runat="server">
                <asp:PlaceHolder ID="PlcBlock" runat="server" Visible="false">
                    <div id="block" class="col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper listPrice div-hgh2">
                        <div class="m-imagemap">
                            <asp:Image ID="imgHallMapImage" class="imagemap__img" usemap="#imagemap1" Style="border-width: 0px;" runat="server" Visible="false" />
                            <asp:Literal ID="literalArea" Mode="PassThrough" runat="server"></asp:Literal>
                        </div>
                    </div>
                </asp:PlaceHolder>
                
                <div class="listPrice col-md-12 col-sm-12 col-xs-12 noPad" id="SubmitForm">
                   
                    <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">
                        <div id="divSelectUser" runat="server">

                            <input type="radio" name="rbSelectUserForBuy" value="1" checked><%=Resources.Resource.BuyTicketForMyself %> 
                            <br>
                            <input type="radio" name="rbSelectUserForBuy" value="0"><%=Resources.Resource.BuyTicketForSomeOne %> 
                            <br>
                        </div>

                        <p><%=Resources.Resource.BuyTicketDes %></p>

                        <%--<p>اگر بلیت را برای فرد دیگری تهیه مینمایید، مشخصات ایشان را وارد کنید.</p>--%>

                        <div id="divSelectLessChair" visible="false" runat="server" clientidmode="static">

                            <div class="dvFields col-md-12 col-sm-12 col-xs-12 noPad">



                                <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                    <span class="block"></span>
                                    <span class="FB-Rq" style="color: Red">*</span>
                                    <span id="lblCountTicket"><%=Resources.Resource.CountTicket %>  </span>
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
                             
                            <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red">*</span>
                                <span id="TxtName"><%=Resources.Resource.Name %></span>
                                <input id="txtName" class="form-control"  type="text" />
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblFamil"><%=Resources.Resource.LastName %></span>
                                <input id="txtLastName" class="form-control" type="text" />
                            </div>
                          
                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblMobile"><%=Resources.Resource.Mobile %> </span>
                                   
                             
                                <div>
                                    <asp:TextBox ID="TxtMobile" placeholder="009689121234562" Style="direction: ltr; width: 65%; float: right;" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:PlaceHolder ID="plcCountryCode" Visible="false" runat="server"></asp:PlaceHolder>
                                </div>
                                
                            </div>

                            <div  id="divNationCode" runat="server"  class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblNationalCode"><%=Resources.Resource.NationalCode %></span>
                                <input id="txtNationalCode" maxlength="10" class="form-control" type="text" />
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                                <span class="block"></span>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblEmail"><%=Resources.Resource.Email %> </span>
                                <input id="txtEmail" class="form-control" type="text" />
                            </div>
                        </div>
                        <%---------------------------------------------------%>
                        <div id="divSingleInfo" style="display: none;">
                        </div>
                        <%---------------------------------------------------%>

                    <%--    <div class="col-md-6 col-sm-6 col-xs-12 form-group form-wrapper">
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
                            <div>
                                <asp:TextBox ID="TxtMobile" Style="direction: ltr; width: 65%; float: right;" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:TextBox>
                                <asp:PlaceHolder ID="plcCountryCode" Visible="false" runat="server"></asp:PlaceHolder>
                            </div>
                            
                        </div>
                        <div id="divNationCode" runat="server" class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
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




                        <div style="" class="col-md-6 col-sm-6 col-xs-12 form-wrapper form-group ">
                            <span class="block"></span>
                            <div>
                                <span class="FB-Rq" style="color: Red;">*</span>
                                <span id="lblImage"><%=Resources.Resource.Captcha %> </span>
                            </div>
                            <div id="Imgc" style="display: inline-block">
                                <img runat="server" alt="" onclick="CaptchaClick(this);" id="Img_Captcha" class="chapta" />
                            </div>
                            <p><%=Resources.Resource.CaptchaDes %> </p>
                            <input id="txtCaptcha" class="form-control" type="text" />
                        </div>
                        <div id="divPrintWay" runat="server" class="col-md-8 col-sm-12 col-xs-12 form-wrapper form-group ">
                            <div>
                                <span class="block"></span>
                                <span id="lblTypePrint"><%=Resources.Resource.TicketPrintingMethod %>  </span>
                                <br />
                                <input name="PrintType" value="1" type="radio" checked />
                                <%=Resources.Resource.Group %> <br />
                                <input name="PrintType" value="0" type="radio" />
                                <%=Resources.Resource.Single %> 
                               
                            </div>

                        </div>
                        <asp:PlaceHolder ID="PlcDiscount" runat="server">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-wrapper form-group ">
                                <div class="col-md-4">
                                    <span id="lblDiscount"><%=Resources.Resource.DiscountCode%>  </span>

                                    <input id="txtDiscount" class="form-control" type="text" style="width: 100% !important" />
                                </div>
                                <div class="col-md-3">
                                    <input id="BtnShowDiscount" class="btn btn-success" type="button" value='<%=Resources.Resource.CheckDiscountCode%> ' style="margin-top: 20px;" />
                                </div>
                                <div class="col-md-1">
                                    <img alt="" src="/Themes/Public/img/tick-icon.png" style="margin-top: 22px; display: none" id="imgCheck" />
                                </div>
                            </div>
                        </asp:PlaceHolder>
                        <div class="col-md-4 col-sm-12 col-xs-12">
                            <div id="divDiscount" style="margin-top: 25px; color: #ea1c1c; font-size: 14px;"></div>



                        </div>
                        <%--  <asp:PlaceHolder ID="PlcPayment" runat="server">--%>
                        <div id="PlcPayment" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">
                                <span class="block"></span><span id="lblPaymentType" class="w-label"><%=Resources.Resource.PaymentMethod%>  </span>
                                <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;" ID="rdPeymentType" runat="server" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                    DataValueField="Id">
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <%--   </asp:PlaceHolder>--%>

                        <div id="divBank" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group" style="margin-bottom: 5px;">
                                <span class="block"></span>
                                <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block; padding: 5px; margin-bottom: 0;" ID="rdPayment" runat="server" DataTextField="Text" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                    DataValueField="Id">
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <%--  <div id="divFishPayment" runat="server" clientidmode="static">
                            <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group " style="margin-bottom: 5px;">
                                پرداخت با بانک :<asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" style="font-size: 13px;margin-right: 12px;margin-bottom: 12px;"></asp:DropDownList>
                                <div class="alrigt">
                                       <span class="block"></span><span class="FB-Rq" style="color: Red;">*</span><asp:Label ID="lblTextNumber" runat="server" CssClass="Label" Text=" شماره فیش :"></asp:Label>
                                       <input id="txtFishNumber" name="txtFishNumber"  type="text" style="margin-right: 28px;margin-bottom: 12px;""  />
                                </div>
                                <div class="alrigt">
                                     <span class="block"></span> <span class="FB-Rq" style="color: Red;">*</span> <asp:Label ID="Label1" runat="server" CssClass="Label" Text="تاریخ پرداخت :"></asp:Label>
                                  
                                    <input id="txtPaymentDate" name="txtPaymentDate"  type="date" style="margin-right: 17px;" />
                                </div>
                               
                            </div>
                        </div>--%>

                        <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center" style="margin-bottom: 0px;">
                            <input id="BtnSubmit" class="btn btn-success mb-10" type="button" value='<%=Resources.Resource.ConfirmAndPay%>' />
                            <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-danger mb-10" Text="<%$Resources:Resource, Return %>" OnClick="btnDelete_Click" />
                        </div>
                    </div>

                </div>
            </div>
            <asp:PlaceHolder ID="plcTicket" runat="server">
                <div class="col-md-6 col-sm-6 col-xs-12 pdr-7">
                    <div class="listPrice table-responsive col-md-12 col-sm-12 col-xs-12 div-hgh2">
                        <div class="col-md-12 col-sm-12 col-xs-12" style="border-bottom: 2px solid #7b7b7b; margin-bottom: 15px; padding: 5px 0; font-size: 18px;">
                            <div class="col-md-3 col-sm-3 col-xs-3 fs-11 noPad">
                                <i class="fas fa-ticket-alt bg-icon"></i>
                                <span><%=Resources.Resource.YourTicket %> </span>
                            </div>
                            <div class="col-md-5 col-sm-5 col-xs-5 fs-11 noPad text-center">
                                <i class="far fa-calendar bg-icon"></i>
                                <asp:Label ID="lbldate1" runat="server"></asp:Label>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 fs-11 noPad text-left">
                                <i class="far fa-clock bg-icon"></i>
                                <span><%=Resources.Resource.Display %>  :         
                                    <asp:Literal ID="lblTime1" runat="server"></asp:Literal></span>
                            </div>
                        </div>

                        <table class="table table-striped" id="basket" style="width: 100%">
                            <tbody>
                                <tr class="info">
                                    <%--   <td>کنسرت</td>
                                    <td>سانس</td>--%>
                                    <td><%=Resources.Resource.Place %></td>
                                    <td><%=Resources.Resource.ChairType %></td>
                                    <td><%=Resources.Resource.Row %></td>
                                    <td><%=Resources.Resource.ChairNumber %></td>
                                    <td><%=Resources.Resource.Price %></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                <tr class="tr-empty">
                                    <td colspan="5"></td>
                                </tr>
                                
                                 <tr id="trMainRow">
                                    <td id="totalPriceCaption" style="text-align: left" colspan="4"></td>
                                    <td class="gridRow" id="totalPrice" style="text-align: left; color: red;" ></td>

                                </tr>
                                <tr id="trdiscount" style="display:none;">
                                    <td id="totalPriceWithdiscountCaption" style="text-align: left;" colspan="4"></td>
                                    <td class="gridRow" id="totalPriceWithdiscount" style="text-align: left; color: red;" ></td>

                                </tr>
                                 <tr id="trTax" style="display:none">
                                    <td id="TaxCaption" style="text-align: left" colspan="4"></td>
                                    <td class="gridRow" id="TaxAmount" style="text-align: left; color: red;" ></td>

                                </tr>
                                <tr id="trPricewithTax" style="display:none">
                                    <td id="totalPriceCaptionWithTax" style="text-align: left" colspan="4"></td>
                                    <td class="gridRow" id="totalPriceWithTax" style="text-align: left; color: red;" ></td>
                                </tr>


                            </tbody>
                        </table>
                        <p class=" mt-10">*<asp:Label ID="lblMaxCountTicket" ClientIDMode="Static" runat="server" Text=""></asp:Label> </p>
                        <div id="divReserveTime" runat="server">*<%= Resources.Resource.OnlineDescription  %></div>
                        <div id="divReserveByFish" runat="server">* <%= Resources.Resource.FishDescription  %></div>
                        <input id="btnedit" type="button" class="btn primary-wrapper" value='<%=Resources.Resource.Edit%>' style="display: none" data-toggle="modal" data-target="#myModal" onclick="GetRecords(null, null, null)" />
                    </div>
                </div>
            </asp:PlaceHolder>

        </div>
            
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
            <div class="modal-dialog ">
                <div id="LoadingChair" style="display: none" class="loading">
                    <img src="/Themes/Concert/images/loading.gif" />
                    <p><%=Resources.Resource.Loading %></p>
                </div>
                <div class="modal-content">

                    <div class="modal-header">
                        <div class="row">
                            <h4 class="modal-title" id="myModalLabel"><%=Resources.Resource.ShowSeatPosition %> </h4>
                            <div class="col-md-2 col-sm-2 col-xs-2">
                                <img alt='<%=Resources.Resource.ShowSeatPosition %>' id="blockImage" width="170" height="115" title='<%=Resources.Resource.ShowSeatPosition %>' class="img-responsive" />

                            </div>
                            <div class="col-md-3 col-sm-3 col-xs-3">

                                <div class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairBuy infoChair"></div>
                                   <%=Resources.Resource.Sold %>
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairReserve infoChair"></div>
                                    <%=Resources.Resource.Reserve %>
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12">
                                    <div class="chairSelect infoChair"></div>
                                  <%=Resources.Resource.YourChoice %>
                                </div>

                                <div id="TypeChair">
                                </div>
                            </div>



                            <div class="col-md-7 col-sm-7 col-xs-7" style="text-align: justify">
                                <div class="col-md-12 col-sm-12 col-xs-12">

                                    <asp:Label ID="LblEventDayTitle" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                    <asp:Label ID="LbLBlock" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                                    <div class="row" id="DescriptionChair">
                                        <%=Resources.Resource.SelectChairDes %>
                                    </div>

                                </div>



                            </div>


                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-danger" id="Cancel" data-dismiss="modal"><%=Resources.Resource.Cancel %> </button>
                       
                        <button type="button" id="SubmitBasket" class="btn btn-success"><%=Resources.Resource.Continue %> </button>
                           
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
        <div class="col-md-12 col-sm-12 col-xs-12 noPad google-img listPrice" visible="false" runat="server" id="Framegoogle">
            <asp:Literal ID="ltGoogle" runat="server"></asp:Literal>
        </div>
            
    </div>
</div>
<%--<script src='<%= ResolveUrl("../Themes/Public/scripts-main/cleave.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("../Themes/Public/scripts-main/cleave-phone.i18n.js")%>' type="text/javascript"></script>--%>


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

<script src='<%= ResolveUrl("../Themes/Concert/script/jquery-data.js?v=2")%>' type="text/javascript"></script>

<script src='<%= ResolveUrl("../Themes/Concert/script/grids.js")%>' type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () { $(".div-hgh").responsiveEqualHeightGrid() });
</script>

