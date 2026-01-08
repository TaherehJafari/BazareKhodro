<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="NewAdvertise.aspx.cs" Inherits="NewAdvertise" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script src="Themes/Public/PowerList/PowerListMenu.js"></script>
    <link href="Themes/Public/Paging/NewAdvertise.css" rel="stylesheet" />
    <!--[if lte IE 8]>
<script src="http://html5shiv.googlecode.com/svn/trunk/html5.js"></script>
<![endif]-->
    <script type="text/javascript">
        var powerinstance
        jQuery(function ($) { // on DOM load 
            powerinstance = new Powerlistmenu({
                menuid: $("#<%=powermenu1.ClientID %>") // id of main nav container
            })
        });

        function SetStyle(aStyle) {
            $(aStyle)[0].childNodes[1].attributes['style'].nodeValue = "display:inline;float:left;opacity:0.5;";
        }

        function RemoveStyle(aStyle) {
            $(aStyle)[0].childNodes[1].attributes['style'].nodeValue = "display:none";
        }

        function ShowDetail(CId) {
            $("#<%=hfCatId.ClientID %>").val(CId);
            $("#<%=btnHidden.ClientID %>").click();
        }

        function postRefId(refIdValue) {
            var form = document.createElement("form");
            form.setAttribute("method", "POST");
            form.setAttribute("action", "https://bpm.shaparak.ir/pgwchannel/startpay.mellat");
            form.setAttribute("target", "_self");
            var hiddenField = document.createElement("input");
            hiddenField.setAttribute("name", "RefId");
            hiddenField.setAttribute("value", refIdValue);
            form.appendChild(hiddenField);
            document.body.appendChild(form);
            form.submit();
            document.body.removeChild(form);
        }

        function postTejId(ordValue, paiceValue, merchantId, revertVale) {
            var form = document.createElement("form");
            form.setAttribute("method", "POST");
            form.setAttribute("action", "https://pg.tejaratbank.net/paymentGateway/page");
            form.setAttribute("target", "_self");
            var hiddenField = document.createElement("input");
            hiddenField.setAttribute("name", "amount");
            hiddenField.setAttribute("value", ordValue);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "paymentId");
            hiddenFieldUrl.setAttribute("value", paiceValue);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "merchantId");
            hiddenFieldUrl.setAttribute("value", merchantId);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "revertURL");
            hiddenFieldUrl.setAttribute("value", revertVale);

            form.appendChild(hiddenField);
            form.appendChild(hiddenFieldUrl);
            document.body.appendChild(form);
            form.submit();
            document.body.removeChild(form);
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="container NewAdvertise-pg fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <h3 class="title-NewAdvertise titr-pg">درج آگهی</h3>
        </div>
        <asp:UpdatePanel ID="UpTotal" UpdateMode="Conditional" runat="server">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnHidden" EventName="Click" />
            </Triggers>
            <ContentTemplate>
                <nav id="powermenu1" runat="server" class="powerlistmenu col-md-6 col-md-offset-3 col-sm-12 col-xs-12">
                    <ul>
                        <asp:Literal ID="LiteralItems" runat="server"></asp:Literal>
                    </ul>
                </nav>
                <div id="divControls" visible="false" runat="server" class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 div-main-adv">
                    <h4 style="background: #eceef1; padding: 10px; border-radius: 6px;">
                        <b>
                            <asp:Label ID="lblCatTree" runat="server" Text=""></asp:Label>
                        </b>
                    </h4>
                    <asp:UpdatePanel ID="UpProvince" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <div class="col-md-12 col-sm-12 col-xs-12">
                                <div id="divProvince" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                                    <asp:Label ID="lblRegProvince" runat="server" Text=""></asp:Label>
                                    <asp:DropDownList ID="drpProvince" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged"
                                        CssClass="form-control" runat="server" AutoPostBack="true">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvProvince" runat="server" InitialValue=""
                                        ControlToValidate="drpProvince" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgAdvertise"></asp:RequiredFieldValidator>
                                </div>
                                <div id="divCity" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                                    <asp:Label ID="lblRegCity" runat="server" Text=""></asp:Label>
                                    <asp:DropDownList ID="drpCity" CssClass="form-control" onchange="FillZoneList(null);"
                                        runat="server" DataTextField="Name" DataValueField="Id">
                                        <asp:ListItem Selected="True" Value="-1" Text="انتخاب کنید"></asp:ListItem>
                                    </asp:DropDownList><br />
                                    <asp:RequiredFieldValidator ID="rfvCity" runat="server" InitialValue="-1"
                                        ControlToValidate="drpCity" Display="Dynamic" ErrorMessage="*"
                                        ForeColor="Red" ValidationGroup="vgAdvertise"></asp:RequiredFieldValidator>
                                </div>
                                <div id="divZone" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                                    <asp:Label ID="lblZone" runat="server" Text="محدوده"></asp:Label>
                                    <select id="drpZone" onchange="GetZoneValue(this);" class="form-control">
                                        <option>انتخاب کنید</option>
                                    </select>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div class="form-group col-md-12 col-sm-12 col-xs-12" style="display: none">
                        <asp:Button runat="server" ID="btnChange" Text="تغییر بازه زمانی" OnClick="btnChange_Click" CssClass="btn btn-sm btn-primary" 
                            Style="margin-right: 15px;"></asp:Button>
                    </div>
                    <div class="form-group col-md-12 col-sm-12 col-xs-12" id="divDuration">
                        <div id="divType" runat="server" class="col-md-4 col-sm-4 col-xs-12">
                            <asp:Label ID="lblType" runat="server" Text="نوع آگهی"></asp:Label>
                            <asp:DropDownList ID="drpType" CssClass="form-group form-control" runat="server" onchange="SetPrice();" DataTextField="Name" DataValueField="Id"
                                OnSelectedIndexChanged="drpType_SelectedIndexChanged" AutoPostBack="True">
                            </asp:DropDownList>
                            <asp:Label runat="server" ID="txtType" Text=""></asp:Label>
                        </div>
                        <div id="divTimeSpan" runat="server" class="col-md-4 col-sm-4 col-xs-12">
                            <asp:Label ID="lblTimeSpan" runat="server" Text="بازه زمانی "></asp:Label>
                            <asp:DropDownList ID="drpTimeSpan" CssClass="form-group form-control" runat="server" onchange="SetPrice();" DataTextField="Name" DataValueField="Id">
                            </asp:DropDownList>
                            <asp:Label runat="server" ID="txtTimeSpan" Text=""></asp:Label>
                        </div>
                        <div id="divCost" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                            <div class="col-md-12 col-sm-12 col-xs-12 alert alert-info alert-pay">
                                <asp:Label ID="Label3" runat="server" Text="هزینه آگهی : "></asp:Label>
                                <asp:Label ID="lblPrice" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="form-group col-md-12 col-sm-12 col-xs-12">
                        <div id="divTitle" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12">
                            <asp:Label ID="Label1" runat="server" Text="عنوان آگهی"></asp:Label>
                            <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <asp:HiddenField ID="hfStatus" runat="server" />
                        <div id="divDescription" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12">
                            <asp:Label ID="Label2" runat="server" Text="توضیحات آگهی"></asp:Label>
                            <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server"
                                TextMode="MultiLine" Height="66px"></asp:TextBox>
                        </div>
                    </div>
                    <div runat="server" id="divFields" class="form-group col-md-12 col-sm-12 col-xs-12 div-inline">
                    </div>
                    <div id="divPrice" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12" style="padding: 0 30px;">
                        <asp:Label ID="Label4" runat="server" Text="قیمت"></asp:Label>
                        <asp:RadioButtonList ID="rdbPrice" runat="server" class="rdbPrice" OnSelectedIndexChanged="rdbPrice_SelectedIndexChanged" AutoPostBack="True">
                            <asp:ListItem Text="تنظیم قیمت" Value="0" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="تماس بگیرید" Value="1"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div runat="server" id="divFPrices" visible="true" class="form-group col-md-12 col-sm-12 col-xs-12 div-inline">
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <div id="divMobile" runat="server" class="form-group col-md-3 col-sm-3 col-xs-12">
                            <asp:Label ID="Label55" runat="server" Text="شماره تماس"></asp:Label>
                            <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control phone" placeholder="شماره تلفن" />
                            <div style="color: red; display: none;" id="divMobError">شماره  همراه را به طور صحيح وارد نمائيد</div>
                        </div>
                        <div class="form-group checkbox col-md-2 col-sm-2 col-xs-12" style="margin-top: 28px;">
                            <asp:CheckBox runat="server" ID="chbIsUrgent" Text="فوری"></asp:CheckBox>
                        </div>
                        <%--<div id="divBank" runat="server" style="display: none" class="DivFieldsContainerSection alrigt form-group col-md-3 col-sm-3 col-xs-12">
                            <div id="Div4" class="alrigt firstselect">
                                <span>انتخاب نوع درگاه</span>
                                <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" Font-Size="13px" class="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>--%>
                    </div>
                        <div id="divPayment" runat="server" style="display: none" class="DivFieldsContainerSection alrigt form-group col-md-12 col-sm-12 col-xs-12">
                            <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                    <asp:RadioButtonList ID="rblPayment" runat="server" AutoPostBack="True" CssClass="selectway" DataTextField="Name"
                                        DataValueField="Value" OnSelectedIndexChanged="rblPayment_SelectedIndexChanged" RepeatDirection="Horizontal"
                                        RepeatLayout="Table" Width="100%">
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="rblPayment" ErrorMessage="*" ForeColor="Red" InitialValue="" SetFocusOnError="True"> </asp:RequiredFieldValidator>
                                    <div class="alrigt" style="margin-top: 5px">
                                        <asp:Label ID="lblDescPayment" runat="server" Text=""></asp:Label>
                                    </div>
                                    <div class="DivFieldsContainerSection alrigt">
                                        <div id="Div4" class="alrigt firstselect">
                                            <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text" DataValueField="Id" Font-Size="13px" Visible="false">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <asp:PlaceHolder ID="plcPayment" runat="server" Visible="false">
                                        <div class="alrigt">
                                            <asp:Label ID="lblTextNumber" runat="server" CssClass="Label" Text=""></asp:Label>
                                            <asp:TextBox ID="txtPayNumber" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="alrigt">
                                            <asp:Label ID="lblDate" runat="server" CssClass="Label" Text=""></asp:Label>
                                            <asp:TextBox ID="txtDate" runat="server"></asp:TextBox>
                                        </div>
                                    </asp:PlaceHolder>
                                <%--</ContentTemplate>
                            </asp:UpdatePanel>--%>
                        </div>
                    <div class="uppic col-md-12 col-sm-12 col-xs-12">
                        <div class="col-md-12 col-sm-12 col-xs-12">
                            <div class="uploadlabla">عکس</div>
                            <input type="file" onchange="SetImg(this);" class="upload" id="f_UploadImage" />
                            <br />
                            <span style="color: #c70707">انتخاب عکس برای آگهی باعث بیشتر دیده شدن آن می‌شود. </span>
                            <br />
                            <div id="image_container" runat="server"></div>
                            <div class="first-image col-md-2 col-sm-3 col-xs-6" style="padding: 5px;">
                                <img width="100" height="100" src="Themes/Public/img/addPicture.png" alt="" onclick="OpenFileUpload();" style="max-width: 100%;border: 1px dashed #bdbdbd;padding: 15px;">
                            </div>
                        </div>
                    </div>
                    <asp:Label ID="lblError" runat="server" Text="" CssClass="errororder"></asp:Label>
                    <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center">
                        <asp:Button runat="server" ID="btnGeneratePass" ValidationGroup="vgAdvertise" class="btn btn-success" Text="ثبت آگهی" OnClick="btnGeneratePass_Click" />
                    </div>
                </div>
                <asp:HiddenField ID="hfCatId" runat="server" />
                <asp:HiddenField ID="hfOpenModal" runat="server" />
                <asp:Button ID="btnHidden" runat="server" Text="" Style="display: none;" OnClick="btnHidden_Click" />
            </ContentTemplate>
        </asp:UpdatePanel>
        <button type="button" id="btnOpenModal" data-toggle="modal" style="visibility: hidden" data-target="#gridSystemModal"></button>
        <asp:HiddenField ID="hfSelectedRegion" runat="server" />
        <asp:HiddenField ID="hfVerificationCode" runat="server" />
        <asp:HiddenField ID="hfPMethod" runat="server" />
        <asp:Button ID="btnOK" Style="display: none;" OnClick="btnOK_Click" runat="server" />
        <div class="modal fade logModal col-md-12 col-sm-12 col-xs-12" tabindex="-1" role="dialog" aria-labelledby="gridSystemModalLabel" id="gridSystemModal">
            <div class="modal-dialog" role="document">
                <div class="modal-content col-md-12 col-sm-12 col-xs-12">
                    <button id="btnModalLoginClose" type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                    <div class="modal-body col-md-12 col-sm-12 col-xs-12">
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
    </div>
    <script type="text/javascript"> 
        var mobileReg = /((09|\9)[0-9]{9})|((5|3|2|1)000[0-9]{2,14}$)/ig,
            junkReg = /[^\d]/ig,
            persinNum = [/۰/gi, /۱/gi, /۲/gi, /۳/gi, /۴/gi, /۵/gi, /۶/gi, /۷/gi, /۸/gi, /۹/gi],
            num2en = function (str) {
                for (var i = 0; i < 10; i++) {
                    str = str.replace(persinNum[i], i);
                }
                return str;
            }

        function OpenFileUpload() {
            document.getElementById("f_UploadImage").click();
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

        function CheckCode() {
            var verifyCode = $("#<%=hfVerificationCode.ClientID %>").val();
            var enterdText = $("#<%=txtVerification.ClientID %>").val();
            if (verifyCode == enterdText) {
                $("#<%=btnOK.ClientID %>").click();
            }
            else
                $("#<%=lb_error.ClientID %>").text("کد وارد شده صحیح نمیباشد");
        }

        function SetPrice() {
            var tyId = $("#<%=drpType.ClientID %>").val();
            var tsId = $("#<%=drpTimeSpan.ClientID %>").val();

            if (tyId != -1 && tsId != -1) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "NewAdvertise.aspx/GetAdvPrice",
                    data: '{"TypeId":"' + tyId + '","TimeSpanId":"' + tsId + '"}',
                    dataType: "json",
                    success: function (data) {
                        var price = data.d;
                        if (price != "-1") {
                            $("#<%=divPayment.ClientID %>").css("display", "inline");
                            $("#<%=lblPrice.ClientID %>").html(price);
                        }
                        else {
                            $("#<%=divPayment.ClientID %>").css("display", "none");
                            $("#<%=lblPrice.ClientID %>").html('---');
                        }
                    },
                    error: function (result) {
                        alert('عملیات تعیین قیمت آگهی با خطا مواجه شد');
                    }
                });
            }
            FillZoneList($("#<%=hfSelectedRegion.ClientID %>").val());
        }

        function getMobiles() {
            $("#divMobError").css("display", "none");
            <%-- $("#divCityError").css("display", "none");
           var cityId = $("#<%=drpCity.ClientID %>").val();
            if (cityId == null || cityId < 1) {
                $("#divCityError").css("display", "inline");
                return false;
            }--%>

            var str = $("#<%=txtNumber.ClientID %>").val();
            var mobiles = num2en(str + '').match(mobileReg) || [];
            mobiles.forEach(function (value, index, arr) {
                arr[index] = value.replace(junkReg, '');
                arr[index][0] === '0' || (arr[index] = '0' + arr[index]);
            });
            if (mobiles.length > 0) {
                $("#<%=txtNumber.ClientID %>").val(mobiles[0]);
                var isModal = $("#<%=hfOpenModal.ClientID %>").val();
                if (isModal == "0")
                    $("#<%=btnOK.ClientID %>").click();
                else {
                    var VCode = $("#<%=hfVerificationCode.ClientID %>").val();
                    $.ajax({
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: "NewAdvertise.aspx/SendSms",
                        data: '{"Mobile":"' + mobiles[0] + '", "VerificationCode":"' + VCode + '"}',
                        dataType: "json",
                        success: function (data) {
                            $('#<%=image_container.ClientID %>').empty();
                            $("#btnOpenModal").click();
                            setTimeout(
                                function () {
                                    $('#<%=image_container.ClientID %>').empty(); drpType
                                    $("#<%=image_container.ClientID %>").html(data.d);
                                    FillZoneList(null);
                                    var SelectedCity = $("#<%=hfSelectedRegion.ClientID %>").val();
                                    setTimeout(
                                        function () {
                                            $("#drpZone option[value='" + SelectedCity + "']").attr('selected', 'selected');
                                            $("#<%=hfSelectedRegion.ClientID %>").val(SelectedCity);
                                        }, 990);

                                }, 700);
                            return true;
                        },
                        error: function (result) {
                            alert('عملیات با خطا مواجه شد');
                            return false;
                        }
                    });
                }
            }
            else {
                $("#divMobError").css("display", "inline");
                return false;
            }
        };

        function SendMsg() {
            var str = $("#<%=txtNumber.ClientID %>").val();
            var VCode = $("#<%=hfVerificationCode.ClientID %>").val();
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "NewAdvertise.aspx/SendSms",
                data: '{"Mobile":"' + str + '", "VerificationCode":"' + VCode + '"}',
                dataType: "json",
                success: function (data) {
                },
                error: function (result) {
                    alert('عملیات با خطا مواجه شد');
                }
            });
        }

        function GetZoneValue(e) {
            var SelectedZone = $("#drpZone option:selected").val();
            $("#<%=hfSelectedRegion.ClientID %>").val(SelectedZone);
        }

        function FillZoneList(e) {
            var selectedCity = $('#<%=drpCity.ClientID %> option:selected').val();
            if (selectedCity == '') {
                $('#drpZone').find('option').remove().end().append('<option value="0"></option>');
            }
            else {
                var mURL = '<%: this.ResolveClientUrl("NewAdvertise.aspx") %>' + '/GetZoneList';
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: mURL,//"NewAdvertise.aspx/GetZoneList",
                    data: '{"CityID":"' + selectedCity + '"}',
                    dataType: "json",
                    success: function (data) {
                        var jsonostr = data.d;
                        var jsonobj = eval('(' + jsonostr + ')');
                        $('#drpZone').find('option').remove().end();
                        for (i in jsonobj) {
                            $('#drpZone').append('<option value="' + jsonobj[i]["Id"] + '">' + jsonobj[i]["Name"] + '</option>');
                        }
                        if (e == null)
                            GetZoneValue();
                        else {
                            setTimeout(
                                function () {
                                    $("#drpZone option[value='" + e + "']").attr('selected', 'selected');
                                    $("#<%=hfSelectedRegion.ClientID %>").val(e);
                                }, 990);
                        }
                    },
                    error: function (result) {
                        alert('بارگزاری لیست با خطا مواجه شد');
                    }
                });
            }
        }
        function SuccessSubmit(url) {
            alert('درخواست شما با موفقیت ثبت شد. لطفا منتظر تاییدیه مدیریت باشید');
            window.location.href = url;
        }

        function fail(Msg) {
            alert(Msg);
        }

        window.alert = function (al, $) {
            return function (msg) {
                al(msg);
                FillZoneList(null);
                var SelectedCity = $("#<%=hfSelectedRegion.ClientID %>").val();
                $("#drpCity option[value='" + SelectedCity + "']").attr('selected', 'selected');
                $("#<%=hfSelectedRegion.ClientID %>").val(SelectedCity);
            };
        }(window.alert, window.jQuery);

        function DeleteImage(Imagename) {
            $("#progressBar > .ui-progressbar-value").width(0)
            $("#WaitUpload").show();
            $.ajax({
                type: "POST",
                url: '<%: this.ResolveClientUrl("~/NewAdvertise.aspx/DeleteImage") %>',
                data: "{Name:'" + Imagename + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                cache: false,
                success: function (data) {
                    $("#" + Imagename).parent().hide();
                    stop();
                }
            });
        }

        function sendFile(file) {
            var formData = new FormData();
            formData.append('file', $('#f_UploadImage')[0].files[0]);
            formData.append('PublicId', 63);
            $.ajax({
                type: 'post',
                url: '<%: this.ResolveClientUrl("~/fileUploaderAdSite.ashx") %>',
                data: formData,
                success: function (status) {
                    if (status.split(',')[0] == 'Ok') {
                        var my_path = "Upload/Image/Small/" + status.split(',')[1];
                        $('#<%=image_container.ClientID %>').append(' <div   class="upload_thumbnail upload_thumbnail_temp first-image col-md-2 col-sm-3 col-xs-6" style="padding: 5px;">   <a style="cursor:pointer;position: absolute;"  id="' +
                            status.split(',')[1].split(".")[0] + '"  onclick="DeleteImage(this.id)"  ><img src="Themes/Admintheme/Image/Grid/deletet.png" class="btn-delete" title="حذف" style="padding: 2px;"></a> <img width="100" height="100" src=' +
                            my_path + ' alt="" style="max-width: 100%;border: 1px solid #bf1f1f;" ></div>')
                        chek = true;
                    }
                    else {
                        stop();
                        alert(status.split(',')[1])
                    }
                },
                processData: false,
                contentType: false,
                error: function () {
                    alert("ارتباط با سرور قطع می باشد دوباره تلاش کنید");
                }
            });
        }

        var _URL = window.URL || window.webkitURL;

        function SetImg(fUImg) {
            $("#progressBar > .ui-progressbar-value").width(0)
            $("#WaitUpload").show();
            var file, img;
            if ((file = fUImg.files[0])) {
                img = new Image();
                sendFile(file);
            }
        }
    </script>
</asp:content>
