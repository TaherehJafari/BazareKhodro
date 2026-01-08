<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdvertiseCheck.aspx.cs" Inherits="Admin_AdvertiseCheck" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script src="../Themes/Public/PowerList/PowerListMenu.js"></script>
    <link href="../Themes/Public/Paging/NewAdvertise.css" rel="stylesheet" />
    <link href="../Themes/Public/fontawesome-free-5.5.0-web/css/all.css" rel="stylesheet" />
    <script src="/Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js" type="text/javascript"></script>
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <style>
        @font-face {
    font-family: iransans;
    src: url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.woff) format('woff'), url(/Themes/Public/Fonts/iranian-sans-fontface/IRANSansWeb.ttf) format('truetype')
}
body{
    font-family:iransans;
}
        input[type=radio] {
    margin: 4px 0 0 5px;
}
.checkbox {
    margin-top: 24px;
}
.rdbPrice tr {
    display: inline-block;
    padding-left: 15px;
    padding-top: 4px;
}
.rdbPrice tr td label{
    font-weight:normal;
}
label {
    font-weight: normal;
}
    </style>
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

        function SuccessSubmit() {
            try {
                window.top.window.RefreshPage();
            }
            catch (e) {
                alert('تغییرات انجام شد');
                open(location, '_self').close();
            }
        }

        function fail(Msg) {
            alert(Msg);
        }

        function GetZoneValue(e) {
            var SelectedZone = $("#drpZone option:selected").val();
            $("#<%=hfSelectedRegion.ClientID %>").val(SelectedZone);
        }

        function SetCityValue() {
            var SelectedCity = $("#<%=hfSelectedRegion.ClientID %>").val();
            $("#drpCity option[value='" + SelectedCity + "']").attr('selected', 'selected');
        }

        function FillZoneList(e) {
            var selectedCity = $('#<%=drpCity.ClientID %> option:selected').val();
            if (selectedCity == '') {
                $('#drpZone').find('option').remove().end().append('<option value="0"></option>');
            }
            else {
                var mURL = '<%: this.ResolveClientUrl("NewAdvertise.ascx") %>' + '/GetZoneList';
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "../NewAdvertise.aspx/GetZoneList",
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

        function SetPrice() {
            var tyId = $("#<%=drpType.ClientID %>").val();
            var tsId = $("#<%=drpTimeSpan.ClientID %>").val();

            if (tyId != -1 && tsId != -1) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "../NewAdvertise.aspx/GetAdvPrice",
                    data: '{"TypeId":"' + tyId + '","TimeSpanId":"' + tsId + '"}',
                    dataType: "json",
                    success: function (data) {
                        var price = data.d;
                        if (price != "-1") {
                            $("#<%=lblPrice.ClientID %>").html(price);
                        }
                        else
                            $("#<%=lblPrice.ClientID %>").html('---');
                    },
                    error: function (result) {
                        alert('عملیات تعیین قیمت آگهی با خطا مواجه شد');
                    }
                });
            }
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
                        var my_path = "../Upload/Image/Small/" + status.split(',')[1];
                        $('#<%=image_container.ClientID %>').append(' <div   class="upload_thumbnail upload_thumbnail_temp first-image col-md-2 col-sm-3 col-xs-6" style="padding: 5px;">   <a style="cursor:pointer;position: absolute;"  id="' + status.split(',')[1].split(".")[0] + '"  onclick="DeleteImage(this.id)"  ><img src="../Themes/Admintheme/Image/Grid/deletet.png" class="btn-delete" title="حذف" style="padding: 2px;"></a> <img width="100" height="100" src=' + my_path + ' alt="" style="max-width: 100%;border: 1px solid #bf1f1f;" ></div>')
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
    </script>
</head>
<body dir="rtl">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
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
                            <div class="form-group col-md-12 col-sm-12 col-xs-12" style="padding:0">
                                <div id="divProvince" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                                    <asp:Label ID="lblRegProvince" runat="server" Text=""></asp:Label>
                                    <asp:DropDownList ID="drpProvince" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged"
                                        CssClass="form-control" runat="server" AutoPostBack="true">
                                        <asp:ListItem Selected="True" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvProvince" runat="server" InitialValue=" "
                                        ControlToValidate="drpProvince" Display="Dynamic"
                                        ForeColor="Red" ValidationGroup="vgAdvertise"></asp:RequiredFieldValidator>
                                </div>
                                <div id="divCity" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                                    <asp:Label ID="lblRegCity" runat="server" Text=""></asp:Label>
                                    <asp:DropDownList ID="drpCity" CssClass="form-control" onchange="FillZoneList(null);"
                                        runat="server" DataTextField="Name" DataValueField="Id">
                                        <asp:ListItem Selected="True" Value="-1" Text="انتخاب کنید"></asp:ListItem>
                                    </asp:DropDownList><br />
                                    <div style="color: red; display: none;" id="divCityError">شهر/استان آگهی را انتخاب نمایید</div>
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
                    <div class="form-group col-md-12 col-sm-12 col-xs-12" style="padding:0">
                        <div id="divType" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12">
                            <asp:Label ID="lblType" runat="server" Text="نوع آگهی"></asp:Label>
                            <asp:DropDownList ID="drpType" CssClass="form-control" runat="server" onchange="SetPrice();" DataTextField="Name" DataValueField="Id"
                                AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                        <div id="divTimeSpan" runat="server" class="form-group col-md-4 col-sm-4 col-xs-212">
                            <asp:Label ID="lblTimeSpan" runat="server" Text="بازه زمانی"></asp:Label>
                            <asp:DropDownList ID="drpTimeSpan" CssClass="form-control" runat="server" onchange="SetPrice();" DataTextField="Name" DataValueField="Id">
                            </asp:DropDownList>
                        </div>
                        <div id="divCost" runat="server" class="form-group col-md-4 col-sm-4 col-xs-12 alert alert-info">
                            <asp:Label ID="Label3" runat="server" Text="هزینه آگهی : "></asp:Label>
                            <asp:Label ID="lblPrice" runat="server" Text="0"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group col-md-12 col-sm-12 col-xs-12" style="padding:0">
                        <div id="divTitle" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12">
                            <asp:Label ID="Label1" runat="server" Text="عنوان آگهی"></asp:Label>
                            <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div id="divDescription" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12">
                            <asp:Label ID="Label2" runat="server" Text="توضیحات آگهی"></asp:Label>
                            <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server"
                                TextMode="MultiLine" Height="66px"></asp:TextBox>
                        </div>
                    </div>
                    <div runat="server" id="divFields" class="form-group col-md-12 col-sm-12 col-xs-12" style="padding:0">
                    </div>
                    <div id="divPrice" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12">
                        <asp:Label ID="Label4" runat="server" Text="قیمت"></asp:Label>
                        <asp:RadioButtonList ID="rdbPrice" runat="server" OnSelectedIndexChanged="rdbPrice_SelectedIndexChanged" AutoPostBack="True">
                            <asp:ListItem Text="تنظیم قیمت" Value="0" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="تماس بگیرید" Value="1"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div runat="server" id="divFPrices" visible="true" class="form-group col-md-12 col-sm-12 col-xs-12 div-inline" style="padding:0">
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12" style="padding:0">
                        <div id="divMobile" runat="server" class="form-group col-md-4 col-sm-4 col-xs-4">
                            <asp:Label ID="Label55" runat="server" Text="شماره تماس"></asp:Label>
                            <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control phone" placeholder="شماره تلفن" />
                            <div style="color: red; display: none;" id="divMobError">شماره  همراه را به طور صحيح وارد نمائيد</div>
                        </div>
                        <div class="form-group checkbox col-md-2 col-sm-2 col-xs-2">
                            <asp:CheckBox runat="server" ID="chbIsUrgent" Text="فوری"></asp:CheckBox>
                            <asp:HiddenField ID="hfStatus" runat="server" />
                        </div>
                    </div>
                     
                    <div class="uppic col-md-12 col-sm-12 col-xs-12">
                        <div class="uploadlabla">عکس</div>
                        <input type="file" onchange="SetImg(this);" class="upload" id="f_UploadImage" />
                        <br />
                        <p style="color: #c70707">انتخاب عکس برای آگهی باعث بیشتر دیده شدن آن میشود. </p>
                        <br />
                        <div id="image_container" runat="server"></div>
                    </div> 
                    <div id="div1" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12">
                        <asp:Label ID="Label6" runat="server" Text="توضیحات مدیریت"></asp:Label>
                        <asp:TextBox ID="txtAdminDesc" runat="server" CssClass="form-control" TextMode="MultiLine" />
                    </div>
                    <div id="divStatus" runat="server" class="form-group col-md-12 col-sm-12 col-xs-12">
                        <h4 style="color:red;border-bottom: 1px solid;padding-bottom: 5px;"><asp:Label ID="Label5" runat="server" Text="وضعیت آگهی"></asp:Label></h4>                       
                        <asp:RadioButtonList ID="rdbState" runat="server">
                            <asp:ListItem Text="تایید آگهی" Value="1"></asp:ListItem>
                            <asp:ListItem Text="رد آگهی" Value="0"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <asp:Panel ID="pnlPay" Direction="RightToLeft" runat="server" GroupingText="روش پرداخت" class="col-md-12 col-sm-12 col-xs-12 form-group text-center">
                        <div>**توجه**</div>
                        <div>کاربر گرامی شما تنها یکبار قادر به تائید  پرداخت های هر سفارش هستید.</div>
                        <div>در صورتیکه پرداختی را تائید نمائید دیگر قادر به تغییر وضعیت پرداختهای دیگر این سفارش نخواهید بود.</div>
                        <asp:GridView ID="grdAdvPayment" DataKeyNames="Id" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" OnRowDataBound="grdAdvPayment_RowDataBound" 
                            OnRowCommand="grdAdvPayment_RowCommand"
                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False">
                            <Columns>
                                <asp:BoundField DataField="MethodPayment" HeaderText="روش پرداخت" />
                                <asp:BoundField DataField="BankName" HeaderText="نام بانک" />
                                <asp:BoundField DataField="Date" HeaderText="تاریخ" />
                                <asp:BoundField DataField="Price" HeaderText="قیمت" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="drpStatus" runat="server">
                                            <asp:ListItem Text="تائید" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="در انتظار تائید " Value="2"></asp:ListItem>
                                            <asp:ListItem Text="عدم تائید" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="پرداخت کمتر از مبلغ" Value="4"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label runat="server" ID="lblStatus" ></asp:Label>
                                        <asp:TextBox ID="txtDescription" Text='<%# Eval("Description")%>' TextMode="MultiLine" Rows="2" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/submit.png"
                                            Width="46px" Height="19px" ToolTip="ثبت" CommandArgument='<%# Eval("Id")%>' />
                                    </ItemTemplate>
                                    <ItemStyle></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <HeaderStyle CssClass="HeadGrid" />
                            <PagerSettings Position="TopAndBottom" />
                        </asp:GridView>
                    </asp:Panel>
                    <asp:Label ID="lblError" runat="server" Text="" CssClass="errororder"></asp:Label>
                    <div class="col-md-12 col-sm-12 col-xs-12 form-group text-center">
                        <asp:Button runat="server" ID="btnOK" class="btn btn-success" Text="ثبت آگهی" ValidationGroup="vgAdvertise" OnClick="btnOK_Click" />
                    </div>
                </div>
                <asp:HiddenField ID="hfCatId" runat="server" />
                <asp:HiddenField ID="hfOpenModal" runat="server" />
                <asp:HiddenField ID="hfSelectedRegion" runat="server" />
                <asp:Button ID="btnHidden" runat="server" Text="" Style="display: none;" OnClick="btnHidden_Click" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>

