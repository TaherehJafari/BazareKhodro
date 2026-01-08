<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AdvertiseDetail_Simple.ascx.cs" Inherits="Module_AdvertiseDetail_Simple" %>
<%--ماژول نمایش جزییات آگهی به صورت عادی است--%>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>
<%@ Register Src="~/Module/Favorites.ascx" TagPrefix="Info" TagName="Favorites" %>
<%@ Register Src="~/Module/Advertise.ascx" TagPrefix="Info" TagName="Advertise" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/css/nivo-slider.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/default/default.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/domtab-detail.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/productDetail.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.css")%>' rel="stylesheet" />
<link href='<%= ResolveUrl("~/Themes/Public/shop/css/als_demo.css")%>' rel="stylesheet" />
<style>
    #divsummery {
        white-space: pre-wrap;
    }

    div.calendar {
        z-index: 9999;
    }

    .lbl-right {
        padding-right: 5px;
        padding-top: 5px;
        font-size: 15px;
        display: inline-block;
    }

    .lbl-left {
        padding-right: 15px;
        font-size: 15px;
        color: #46A349;
        display: inline-block;
    }

    .modal:nth-of-type(even) {
        z-index: 1052 !important;
    }

    .modal-backdrop.show:nth-of-type(even) {
        z-index: 1051 !important;
    }

    .VisitModal .modal-body .form-inline .form-group {
        margin-bottom: 15px;
        width: 100%;
    }

    .VisitModal .modal-body label {
        width: 25%;
    }

    .VisitModal .modal-body .form-control {
        width: 73% !important
    }

    .VisitModal .has-feedback .form-control-feedback {
        left: 7px !important;
    }
    legend {
    font-size: 17px;
    padding-right: 7px;
    color: #c60000;
}
</style>
<div class="product-detaitp col-md-12 col-sm-12 col-xs-12 noPad">
    <div id="product_page" class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="sp" runat="server" id="dvSepecial" visible="false">
            <span class="spicial"><%=Resources.Resource.Special %></span>
        </div>
        <asp:HiddenField ID="ImageDetailSelect" Visible="true" runat="server"></asp:HiddenField>
        <div class="product-left col-md-7 col-xs-12">
            <div class="mtb col-md-12 col-xs-12">
                <div class="paginationn dark1">
                    <div class="Sitemap">
                        <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                        <asp:Repeater ID="rpSiteMap" runat="server">
                            <ItemTemplate>
                                <h2>
                                    <asp:HyperLink ID="hf" NavigateUrl='<%# GetRouteUrl("AdvertiseList", new {CId = Eval("Id")}) %>' runat="server"><%#Eval("Title") %></asp:HyperLink>
                                </h2>
                            </ItemTemplate>
                            <SeparatorTemplate>
                                <span class="Sp">»
                                </span>
                            </SeparatorTemplate>
                            <FooterTemplate>
                                <span class="Sp">»
                                </span>
                                <h1>
                                    <asp:HyperLink ID="hfAdvertise" runat="server"></asp:HyperLink>
                                </h1>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <div style="float: left">
                        <asp:PlaceHolder ID="plcFavorite" runat="server"></asp:PlaceHolder>
                    </div>
                </div>
            </div>
            <div class="product-lefttop col-md-12 col-sm-12 col-xs-12">
                <div id="divPrice" runat="server" class="PanelPrice">
                    <div class="dc-impactdiv col-md-12 col-xs-12 col-sm-12">
                        <div id="LeftSideProduct" class="col-md-12 col-xs-12 col-sm-12 noPad">
                            <div class="form-group col-md-12 col-sm-12 col-xs-12">
                                <div id="div8" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                    <h4>
                                        <asp:Label ID="lblTitle" ClientIDMode="Static" runat="server"></asp:Label>
                                    </h4>
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" id="LabelPrice">
                                    <span class="lbl-right"><%=Resources.Resource.Price %> :</span>
                                    <asp:Label ID="lblprice" ClientIDMode="Static" runat="server" CssClass="lbl-left"></asp:Label>
                                </div>
                                <div id="divProvince" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                    <div id="div2" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                        <span class="lbl-right">استان :</span>
                                        <span class="lbl-left">
                                            <asp:Label ID="lblProvinceName" runat="server" Text=""></asp:Label>,
                                            <asp:Label ID="lblCityName" runat="server"></asp:Label>,
                                            <asp:Label ID="lblRegion" runat="server"></asp:Label>
                                        </span>
                                    </div>
                                    <div id="div11" runat="server" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                        <span class="lbl-right">شماره تماس :</span>
                                        <span class="lbl-left">
                                            <asp:Label ID="lblPhoneNumber" runat="server" Text=""></asp:Label>
                                        </span>
                                    </div>
                                </div>
                                <asp:HiddenField ID="hfCatId" runat="server" />
                                <div runat="server" id="divFields" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                </div>
                                <div runat="server" id="divFPrice" class="col-md-12 col-sm-12 col-xs-12 noPad">
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:PlaceHolder ID="PlcError" runat="server" Visible="false">
                        <div class="error col-md-12 col-sm-12 col-xs-12 noPad">
                            <div class="alert alert-danger" role="alert">
                                <asp:Label ID="lblError" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                    </asp:PlaceHolder>
                </div>
            </div>
        </div>
        <div class="product-right col-md-5 col-xs-12" id="divImage" runat="server">
            <div id="RightSideProduct">
                <div class="zoom-wrapper">
                    <div class="zoom-left">
                        <div class="zoominner">
                            <img id="zoom_03f" src="ddd" data-zoom-image="" runat="server" />
                        </div>
                        <div id="lista1" class="als-container">
                            <span class="als-prev"></span>
                            <div class="als-viewport">
                                <div id="gallery_01f">
                                    <div class="gallery_01f">
                                        <asp:Repeater ID="repGallery" runat="server">
                                            <HeaderTemplate>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <a href="#" class="elevatezoom-gallery" data-update="" id="HyperLink1" data-image='<%#Eval("Image").ToString()==string.Empty?"../Themes/Public/img/melk-default.jpg":("../../Upload/Image/large/"+Eval("Image")) %>' data-zoom-image='<%#"../../Upload/Image/large/"+Eval("Image") %>' runat="server">
                                                    <asp:Image ID="Image1" runat="server" ImageUrl='<%# Eval("Image").ToString()==string.Empty?"../Themes/Public/img/melk-default.jpg":(Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/small/"+Eval("Image")) %>' Visible='<%#Eval("Image")!=string.Empty %>' AlternateText='<%#Eval("Title") %>' Width="55" Height="55px" />
                                                </a>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                            <span class="als-next"></span>
                        </div>
                        <a href="#" class="jTscrollerPrevButton"></a>
                        <a href="#" class="jTscrollerNextButton"></a>
                    </div>
                </div>
            </div>
            <div class="col-md-12 col-xs-12 noPad" style="background-color: #fff; border: 1px solid #E0E0E0; border-radius: 5px; padding: 5px 10px; margin: 6px 0;">
                <i class="fa fa-copy" style="cursor: pointer" onclick="CopyLink();"></i>
                <span>لینک کوتاه: </span>
                <asp:Label ID="lblShortLink" runat="server" Text=""></asp:Label>
            </div>
            <div class="col-md-12 col-xs-12 noPad">

                <a data-toggle="modal" href="#myReportModal" class="btn btn-danger col-md-6 col-sm-6 col-xs-6 center-block" style="width: 49%; margin-left: 1%;">گزارش مشکل آگهی</a>
                <a data-toggle="modal" href="#VisitModal" class="btn btn-primary col-md-6 col-sm-6 col-xs-6 center-block">درخواست بازدید</a>
                <%--<a data-toggle="modal" href="#myModal" class="btn btn-primary"></a>--%>
            </div>
        </div>

    </div>
    <div id="Progress" style="opacity: 0.05">
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 divsummery">
        <div class="summeryy" runat="server" id="divsummery">
        </div>
    </div>
</div>
<div class="categorysliders col-xs-12 col-md-12" style="margin-top: 10px">
    <asp:Panel runat="server" ID="pnlRelatedAdv">
    </asp:Panel>
</div>
<div class="modal" id="myReportModal">
    <div class="modal-dialog modal-md">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">گزارش مشکل آگهی</h4>
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">×</button>
            </div>
            <div class="container"></div>
            <div class="modal-body form-inline">
                <div class="col-xs-12 noPad" style="margin-bottom: 15px;">
                    <asp:Label runat="server" ID="lblPhone" Text="شماره تماس" Style="width: 18%; display: inline-block;"></asp:Label>
                    <asp:TextBox ID="txtPhone" runat="server" MaxLength="11" CssClass="form-control form-group" Style="width: 80%;"></asp:TextBox>
                </div>
                <div class="col-xs-12 noPad" style="margin-bottom: 15px;">
                    <asp:Label runat="server" ID="Label1" Text="علت گزارش" Style="width: 18%; display: inline-block;"></asp:Label>
                    <asp:TextBox ID="txtProTitle" runat="server" CssClass="form-control form-group" Style="width: 80%;"></asp:TextBox>
                </div>
                <div class="col-xs-12 noPad" style="margin-bottom: 15px;">
                    <asp:Label runat="server" ID="Label2" Text="توضیحات" Style="width: 18%; display: inline-block;"></asp:Label>
                    <asp:TextBox ID="txtProDesc" TextMode="MultiLine" runat="server" CssClass="form-control " Style="width: 80%;"></asp:TextBox>
                </div>
                <input id="btnGeneratePass" type="button" value="ثبت" onclick="getMobiles();" title="ثبت" class="btn btn-success center-block" />
                <a data-toggle="modal" id="aInnerMo" style="display: none" href="#myModal2" class="btn btn-primary">Launch modal</a>
            </div>
            <div class="modal-footer">
            </div>
        </div>
    </div>
</div>
<div class="modal" id="myModal2" data-backdrop="static">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">کدتایید</h4>
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">×</button>
            </div>
            <div class="container"></div>
            <div class="modal-body" style="height: 150px">
                <div runat="server" id="divPassword" class="col-md-10 col-md-offset-1 col-sm-8 col-sm-offset-2 col-xs-12 col-xs-offset-0 form-inlinee form-group" style="padding: 0;">
                    <asp:TextBox ID="txtVerification" runat="server" CssClass="form-control input-pass" Style="width: 90%; display: inline-block;" TextMode="Password" placeholder="لطفا کد تایید ارسال شده را وارد نمایید" />
                    <button type="button" id="btnResend" title="ارسال مجدد کد تایید"
                        style="height: 40px; vertical-align: top; padding-right: 9px; background-image: url(/Themes/Public/img/refresh.png); background-size: 100% 100%; width: 40px; border: 0;" onclick="SendMsg();">
                    </button>
                </div>
                <div class="col-md-10 col-md-offset-1 col-sm-8 col-sm-offset-2 col-xs-12 col-xs-offset-0 text-center form-group">
                    <button type="button" id="btnCheckCode" onclick="CheckCode()" class="btn btn-danger">تایید</button>
                    <br />
                    <asp:Label ID="lb_error" runat="server" ForeColor="red"></asp:Label>
                </div>
            </div>
        </div>
    </div>
</div>

<div class="modal fade VisitModal" tabindex="-1" role="dialog" aria-labelledby="VisitModalLabel" id="VisitModal">
    <div class="modal-dialog" role="document">
        <div class="modal-content">
            <div class="modal-header">
                <button id="btnVisitModal" type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                <h4 class="modal-title" id="VisitModalLabel"><%=Resources.Resource.VisitRequest %></h4>
            </div>
            <div class="modal-body">
                <asp:UpdatePanel ID="upNewInf" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <div class="form-inline">
                            <div class="form-group">
                                <label>نام و نام خانوادگی:</label>
                                <asp:TextBox ID="txtFullName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label>کد ملی:</label>
                                <asp:TextBox ID="txtNCode" runat="server" MaxLength="10" class="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label>موبایل :</label>
                                <asp:TextBox ID="txtMobile" runat="server" MaxLength="11" class="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvMob" runat="server" ErrorMessage="*" ForeColor="Red" ControlToValidate="txtMobile" ValidationGroup="vgVisit"></asp:RequiredFieldValidator>
                            </div>
                            <div class="form-group">
                                <label>تلفن ثابت :</label>
                                <asp:TextBox ID="txtPhoneNum" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label>آدرس محل سکونت :</label>
                                <asp:TextBox ID="txtAddress" TextMode="MultiLine" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group has-feedback">
                                <label>تاریخ پیشنهادی بازدید:</label>
                                <rhp:DatePicker ID="dpVisitDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </div>
                            <div class="form-group">
                                <label>توضیحات:</label>
                                <asp:TextBox ID="txtDesc" TextMode="MultiLine" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div style="display: flex;">
                            <asp:PlaceHolder ID="plcConditions" runat="server">
                                <asp:CheckBox ID="chbConditions" AutoPostBack="true" Style="float: right" runat="server"></asp:CheckBox>
                                <asp:Panel ID="Panel2" GroupingText="شرایط و ضوابط" Direction="RightToLeft" Style="color: #c60000; float: right; height: 150px; overflow-y: scroll;" runat="server">
                                    <asp:Label ID="lblConditions" runat="server" Style="font-size: 10pt; color: black" Text="">
<strong>متن توافق نامه املاک متین</strong>
<p style="margin-bottom:0">خریدار گرامی لطفاً مشخصات و شرایط درخواستی خود را به صورت کامل درج نمایید.</p>
<p style="margin-bottom:0">ملک مد نظر شما پس از پرداخت بیعانه برای بازدید هماهنگ خواهد شد و بیعانه پرداختی شما بصورت امانت نزد املاک متین محفوظ می ماند که در صورت پسندیدن ملک از حق کمیسیون معامله کسر والباقی عودت داده می شود</p>
<p style="margin-bottom:0">نکته : اولین بازدید رایگان، و از دومین بازدید شامل هزینه ۱۰هزارتومان می باشد.که از مبلغ بیعانه که ۲۰۰هزارتومان می‌باشد کسر می گردد</p>
<p style="margin-bottom:0">نکته : از زمان پرداخت ودیعه شما کاربر ویژه سایت می شوید و موارد ویژه سایت را می توانید بازدید نمایید</p>
<p style="margin-bottom:0">نکته : فقط مواردی که مورد بازدید قرار می گیرد شامل هزینه می شود</p>
</asp:Label>
                                </asp:Panel>
                            </asp:PlaceHolder>
                        </div>
                        <div style="text-align:center">
                            <button type="button" id="btnCallOk" onclick="CallOk()" class="btn btn-success">ثبت درخواست</button>
                            <%--<asp:Button ID="btnSaveVisit" Enabled="false" runat="server" Text="ثبت درخواست" CssClass="btn btn-success" 
                                ValidationGroup="vgVisit" OnClick="btnSaveVisit_Click" />--%>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <div class="modal-footer">
            </div>
        </div>
    </div>
</div>

<!-- /.modal -->
<!-- /.modal -->
<asp:HiddenField ID="hfVerificationCode" runat="server" />
<asp:Button ID="btnOK" Style="display: none;" OnClick="btnOK_Click" runat="server" />
<asp:Button ID="btnOK2" Style="display: none;" OnClick="btnOK2_Click" runat="server" />
<script src='<%=ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.elevatezoom.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.pack.js")%>' type="text/javascript"></script>
<%--<script src='<%=  ResolveUrl("~/Themes/Public/scripts-main/lightslider.js")%>' type="text/javascript"></script>--%>
<script src='<%=  ResolveUrl("~/Themes/Public/shop/js/domtab.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<script type="text/javascript">

    function CallOk() {
        var strErr = ''
        var str = $("#<%=txtMobile.ClientID %>").val();
        var mobiles = num2en(str + '').match(mobileReg) || [];
        mobiles.forEach(function (value, index, arr) {
            arr[index] = value.replace(junkReg, '');
            arr[index][0] === '0' || (arr[index] = '0' + arr[index]);
        });
        if (mobiles.length <= 0)
            alert("شماره موبایل وارد شده معتبر نمیباشد");
        if($("#<%=txtFullName.ClientID %>").val() == '')
            strErr += "نام و نام خانوادگی خود را وارد کنید\n\r";
        if($("#<%=txtNCode.ClientID %>").val() == '')
            strErr += "کدملی خود را وارد کنید\n\r";
        if($("#<%=txtMobile.ClientID %>").val() == '')
            strErr += "موبایل خود را وارد کنید\n\r";
        if($("#<%=txtPhoneNum.ClientID %>").val() == '')
            strErr += "تلفن ثابت را وارد کنید\n\r";
        if($("#<%=txtAddress.ClientID %>").val() == '')
            strErr += "آدرس محل سکونت خود را وارد کنید\n\r";
        if($("#<%=dpVisitDate.ClientID %>").val() == '')
            strErr += "تاریخ پیشنهادی بازدید را وارد کنید\n\r";
        if (!$("#<%=chbConditions.ClientID %>").is(":checked"))
            strErr += "برای ثبت درخواست بازدید باید شرایط و ضوابط پذیرفته شود\n\r";

        if (strErr == '' && $("#<%=chbConditions.ClientID %>").is(":checked"))
            $("#<%=btnOK2.ClientID %>").click();
        else
            alert(strErr);
    }

    $(window).load(function () {
        if ($('#slider img').length > 0) {
            $('#slider').nivoSlider();
        }
    });

    function CopyLink() {
        var copyText = document.getElementById("<%=lblShortLink.ClientID %>");
        var $temp = $("<input>");
        $("body").append($temp);
        $temp.val(copyText.innerText).select();
        document.execCommand("copy");
        $temp.remove();
    }

    function CheckCode() {
        var verifyCode = $("#<%=hfVerificationCode.ClientID %>").val();
        var enterdText = $("#<%=txtVerification.ClientID %>").val();
        if (verifyCode == enterdText) {
            $("#<%=btnOK.ClientID %>").click();
        }
        else
            $("#<%=lb_error.ClientID %>").text("کد وارد شده صحیح نمیباشد");
    }

    function getMobiles() {
        var strErr = ''

        var title = $("#<%=txtProTitle.ClientID %>").val();
        if (title == '')
            strErr = 'علت گزارش را وارد نمایید.\n\r';
        var str = $("#<%=txtPhone.ClientID %>").val();
        var mobiles = num2en(str + '').match(mobileReg) || [];
        mobiles.forEach(function (value, index, arr) {
            arr[index] = value.replace(junkReg, '');
            arr[index][0] === '0' || (arr[index] = '0' + arr[index]);
        });
        if (mobiles.length <= 0)
            strErr += "شماره موبایل وارد شده معتبر نمیباشد";
        if (strErr == '') {
            $("#<%=txtPhone.ClientID %>").val(mobiles[0]);
            var VCode = $("#<%=hfVerificationCode.ClientID %>").val();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: location.origin + "/WebMethods.aspx/SendVerificationSms",
                data: '{"Mobile":"' + mobiles[0] + '", "VerificationCode":"' + VCode + '", "TypeId":"47"}',
                dataType: "json",
                success: function (data) {
                    $("#aInnerMo").click();
                    return true;
                },
                error: function (xhr, status, error) {
                    var err = eval("(" + xhr.responseText + ")");
                    alert(err.Message);
                }
            });
        }
        else {
            alert(strErr)
            return false;
        }
    }

    function price(p) {
        var re = new RegExp("[^\\d]", "g");
        p = p.replace(re, "");
        if (p == '')
            p2 = ''
        else {
            p = parseInt(p);
            p = '' + p
            var p2 = ''
            p = p.substr(0, 14)
            var j = 0
            for (var i = p.length - 1; i >= 0; i--) {
                j++
                p2 = p.charAt(i) + p2
                if (j == 3 && i != 0) {
                    p2 = ',' + p2
                    j = 0
                }
            }
        }
        return p2
    }

    var mobileReg = /((09|\9)[0-9]{9})|((5|3|2|1)000[0-9]{2,14}$)/ig,
        junkReg = /[^\d]/ig,
        persinNum = [/۰/gi, /۱/gi, /۲/gi, /۳/gi, /۴/gi, /۵/gi, /۶/gi, /۷/gi, /۸/gi, /۹/gi],
        num2en = function (str) {
            for (var i = 0; i < 10; i++) {
                str = str.replace(persinNum[i], i);
            }
            return str;
        }

    function CloseProblemReport() {
        alert("گزارش شما ثبت شد");
        btnCloseReport.click();
    }

    function CloseRequestModal() {
        btnVisitModal.click();
        alert("درخواست بازدید شما ثبت شد");
    }

    $(function () {
        $('#contactFrame').css('width', '100%');
    });

    function SuccessSubmit(Msg) {
        alert(Msg);
    }

    function SendToList() {
        alert("سقف مشاهده آگهی های ویژه شما پر شده است. در صورت تمایل به مشاهده آگهی های ویژه بیشتر با مدیریت تماس بگیرید");
        window.location.href = '<%: this.ResolveClientUrl("~/AdvertiseList.aspx")%>';
    }

    function SendToLogin() {
        alert("مشاهده آگهی های ویژه فقط برای کاربران سایت امکان پذیر است");
        window.location.href = '<%: this.ResolveClientUrl("~/Login.aspx") %>';
    }

    function NoAccessAlert(Msg, ProductId) {
        if (Msg == 'ACCESS')
            window.location.href = "../../LevelUpgrade/" + ProductId;
        else if (Msg == 'LOGIN') {
            if (window.confirm('این صفحه فقط برای اعضای سایت قابل مشاهده است. آیا مایل هستید به صفحه ورود در سایت ارسال شوید؟  ')) {
                window.location.href = '<%: this.ResolveClientUrl("~/Login.aspx") %>';
            }
            else
                window.location.href = '<%: this.ResolveClientUrl("~/Login.aspx") %>';
        }
    }

    $(document).ready(function () {
        $('#<%=zoom_03f.ClientID%>').elevateZoom({
            constrainType: "height", constrainSize: 274,
            zoomType: "lens", containLensZoom: true,
            gallery: 'gallery_01f',
            cursor: 'pointer', galleryActiveClass: "active"
        });

        $('#<%=zoom_03f.ClientID%>').bind("click", function (e) {
            var ez = $('#<%=zoom_03f.ClientID%>').data('elevateZoom');
            ez.closeAll(); //NEW: This function force hides the lens, tint and window	
            $.fancybox(ez.getGalleryList());
            return false;
        });
    });
</script>


