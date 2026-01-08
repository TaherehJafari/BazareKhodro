<%@ Page Language="C#" Culture="en-US" UICulture="en-US" AutoEventWireup="true" CodeFile="AddEvent.aspx.cs" Inherits="Admin_Concert_AddEvent" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <link href="../../Themes/Public/bootsnav-master/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../../Themes/Admin/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit(Msg) {
            alert(Msg);
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script type="text/javascript">

        function onUpdating() {
            // get the divImage

            var panelProg = $('#divImage');
            var foo = document.getElementById('divImage');

            if (foo.style.display == '' || foo.style.display == 'none') {
                foo.style.display = 'block';
            }
            else {
                foo.style.display = 'none';
            }

            var x = document.getElementById('lblText');
            lbl.innerHTML = '';

        }

        function onUpdated() {
            // get the divImage
            var panelProg = $('divImage');
            // set it to invisible
            panelProg.style.display = 'none';
        }


    </script>

    <script type="text/javascript">

        function OnNodesTreeViewNodeClick(s, e) {

            $.ajax({
                dataType: "json",
                type: "POST",
                url: "AddEvent.aspx/CheckType",
                data: '{HallId: ' + e.node.name + '}',
                contentType: "application/json; charset=utf-8",

                success: function (response) {
                    if (response.d) {

                        ddNodes.SetKeyValue(e.node.name);
                        ddNodes.SetText(e.node.GetText());
                        ddNodes.HideDropDown();
                    }
                    else {
                        alert('کاربر گرامی ، شما فقط قادر به انتخاب سالن می باشید');
                    }

                },
                error: function (err) {
                    alert('دوباره تلاش کنید')

                    return;
                }
            });

        }

        function OnKeyDownCmb(s, e) {

            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);

            }
        }

    </script>
    <style>
        legend {
            margin-bottom: 0px !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <asp:UpdatePanel ID="update" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnAdd" />
                <%--<asp:PostBackTrigger ControlID="imgbtnSearch" />--%>
            </Triggers>
            <ContentTemplate>

                <asp:HiddenField ID="hfImagename" runat="server" />
                <div style="direction: rtl; padding-right: 12px;">

                    <h2>
                        <asp:Label ID="lblBlockName" runat="server" Text="ثبت برنامه جدید"></asp:Label></h2>

                    <div class="main">
                        <div class="Title">
                            عنوان برنامه :
                            <asp:TextBox ID="tbEventTitle" runat="server" Text=""></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="EventSubmit" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="tbEventTitle"></asp:RequiredFieldValidator>
                        </div>

                    </div>
                    <br />
                    <div class="main">
                        <div class="Title">
                            نوع برنامه :
                             <asp:DropDownList ID="drpEventCat" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpEventCat_SelectedIndexChanged"></asp:DropDownList>
                            <asp:DropDownList ID="drpSubCat" runat="server" Visible="False"></asp:DropDownList>
                        </div>

                    </div>
                    <br />
                    <div class="main">
                        <div class="Title">
                            نحوه نمایش برنامه :
                             <asp:DropDownList ID="drpHowToDisplay" AutoPostBack="true" OnSelectedIndexChanged="drpHowToDisplay_SelectedIndexChanged" runat="server">
                             </asp:DropDownList>

                        </div>

                    </div>
                    <br />

                    <div>

                        <div class="col-md-2" style="display: table-cell;">
                            <span style="display: table-cell; margin-right: 10px; vertical-align: top;">سالن :</span>
                        </div>
                        <div class="col-md-4" style="display: table-cell">
                            <dx:ASPxDropDownEdit ID="ddNodes" Style="display: table-cell; margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" Width="200px" PopupVerticalAlign="BottomSides">
                                <ClientSideEvents KeyDown="OnKeyDownCmb" />

                                <DropDownWindowTemplate>
                                    <div style="max-height: 400px; overflow: scroll;">

                                        <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="Id" ParentFieldName="ParentId"
                                            AllowSelectNode="False">
                                            <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />

                                        </dx:ASPxTreeView>
                                    </div>
                                </DropDownWindowTemplate>
                            </dx:ASPxDropDownEdit>
                        </div>
                        <div class="col-md-6" style="display: table-cell; vertical-align: top;">
                            <asp:Panel ID="Panel1" runat="server">
                                <div class="col-md-2 form-control ">
                                    <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" AutoPostBack="true" Width="240px" RightToLeft="True" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String" Caption="جستجوی سالن"></dx:ASPxComboBox>

                                </div>
                            </asp:Panel>
                        </div>
                        <div>
                            <asp:Label ID="lblText" runat="server" Text=""></asp:Label>
                            <div id="divImage" style="display: none">

                                <asp:Image ID="img1" runat="server" ImageUrl="~/Themes/Public/img/ajax-loader.gif" />
                                <asp:Label ID="Label1" runat="server" Style="font-weight: bold; color: lightseagreen" Text=" "></asp:Label>
                            </div>
                        </div>





                        <p style="color: #d52828; font-size: 12px;">در صورتی که تمام سانس های برنامه در یک سالن می باشد،سالن مربوطه را مشخص کنید.</p>



                    </div>
                    <br />
                    <div class="main">
                        <div class="Title">

                            <div id="divStartDate" runat="server">
                                تاریخ شروع بلیت فروشی : 
                                <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </div>
                            <div id="divEditStartDate" runat="server" visible="false">
                                تاریخ شروع بلیت فروشی : 
                                <asp:Label ID="lblStartDate" runat="server" Text=""></asp:Label>
                                <br />
                                <br />
                            </div>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="StartDate" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="EventSubmit"></asp:RequiredFieldValidator>
                        </div>

                    </div>

                    <div class="main">
                        <div class="Title">
                            <div style="display: inline-block;">زمان شروع بلیت فروشی :</div>
                            <div style="display: inline-block;" dir="ltr">
                                <div>
                                </div>
                                <div style="width: 100%">
                                    <cc1:TimeSelector ID="TimeSelectorStart" runat="server" Hour="12" AllowSecondEditing="true"
                                        AmPm="AM" Minute="00" Second="00">
                                    </cc1:TimeSelector>
                                    <asp:Label ID="lblTimeStart" runat="server" Visible="false" Text=""></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TimeSelectorStart" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="EventSubmit"></asp:RequiredFieldValidator>
                                </div>


                            </div>
                        </div>

                    </div>
                    <br />
                    <div class="main">
                        <div class="Title">
                            تاریخ پایان بلیت فروشی :
                              <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText=""
                                  lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                  ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="EndDate" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="EventSubmit"></asp:RequiredFieldValidator>
                        </div>

                    </div>

                    <div class="main">
                        <div class="Title">
                            <div style="display: inline-block;">زمان پایان بلیت فروشی :</div>
                            <div style="display: inline-block;" dir="ltr">
                                <div>
                                </div>
                                <div style="width: 100%">
                                    <cc1:TimeSelector ID="TimeSelectorEnd" runat="server" Hour="12" AllowSecondEditing="true"
                                        AmPm="AM" Minute="00" Second="00">
                                    </cc1:TimeSelector>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="TimeSelectorEnd" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="EventSubmit"></asp:RequiredFieldValidator>
                                </div>


                            </div>
                        </div>

                    </div>
                    <br />
                    <div id="divlink" runat="server" class="main">
                        <div class="Title">
                            آدرس لینک صفحه اصلی :
                             <asp:TextBox ID="txtlink" runat="server"></asp:TextBox>
                        </div>

                    </div>
                    <br />

                    <div id="divCustomMoney" runat="server" class="main" style="text-align: right;">
                        <span>سفارشی کردن واحد پول برای برنامه</span>
                        <asp:DropDownList ID="drpPrice" runat="server"></asp:DropDownList>
                        <br />
                    </div>

                    <div class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            فعال :
                               <asp:CheckBox ID="chIsEnable" runat="server"></asp:CheckBox>
                        </div>

                    </div>
                    <div class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش  :
                               <asp:CheckBox ID="chbShow" Checked="true" runat="server"></asp:CheckBox>
                        </div>

                    </div>

                    <div class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش در صفحه اصلی :
                               <asp:CheckBox ID="chShowInMainPage" runat="server"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divshowSans" runat="server" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش سانس :
                               <asp:CheckBox ID="ChbShowExpireEventDay" Checked="true" runat="server"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divShowPrice" runat="server" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش قیمت بلیت :
                               <asp:CheckBox ID="chShowPrice" runat="server" Checked="True"></asp:CheckBox>
                            <p style="color: #d52828; font-size: 12px; display: inline-block;">(در صورت عدم انتخاب ، عنوان قیمت به جای قیمت بلیت نمایش داده می شود.)</p>

                        </div>

                    </div>
                    <div id="divshowTitlePrice" runat="server" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش عنوان "قابل خرید" به جای قیمت بلیت در قسمت راهنمای بلیت ها :
                               <asp:CheckBox ID="chShowpriceInHelp" runat="server"></asp:CheckBox>
                            <p style="color: #d52828; font-size: 12px; display: inline-block;">(در صورت انتخاب ، عنوان قیمت به جای قیمت بلیت  در قسمت راهنمای بلیت ها نمایش داده می شود.)</p>
                        </div>

                    </div>
                    <div id="divShowRemaining" runat="server" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش تعداد بلیت های باقی مانده:
                               <asp:CheckBox ID="chShowRemainderTicket" runat="server"></asp:CheckBox>

                        </div>

                    </div>
                    <div id="divShowFooter" runat="server" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش اطلاعات تماس در فوتر بلیت :
                               <asp:CheckBox ID="chShowInfo" runat="server" Checked="True"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divShowMap" runat="server" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش نقشه سالن در بلیت :
                               <asp:CheckBox ID="ChbShowMapImage" runat="server" Checked="True"></asp:CheckBox>
                        </div>

                    </div>
                    <div class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش تهیه کننده در بلیت :
                               <asp:CheckBox ID="ChManager" runat="server" Checked="True"></asp:CheckBox>
                        </div>

                    </div>

                    <div id="divBlock" runat="server" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            عدم نمایش تک بلاک :
                               <asp:CheckBox ID="ChbShowSingleBlock" runat="server" Checked="True"></asp:CheckBox>
                        </div>

                    </div>

                    <div style="display: none;" class="main" style="padding-bottom: 5px">
                        <div class="Title">
                            نمایش به صورت popup :
                               <asp:CheckBox ID="ChShowModal" runat="server" Checked="True"></asp:CheckBox>
                        </div>

                    </div>
                    <div class="main" style="padding-bottom: 7px">
                        <div class="Title">
                            خرید فقط برای کاربران عضو :
                               <asp:CheckBox ID="chBuyForMembers" runat="server" Checked="false"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divOrderBy" runat="server" class="main" style="padding-bottom: 7px">
                        <div class="Title">
                            خرید به صورت ثبت سفارش :
                               <asp:CheckBox ID="chIsBuyWithOrder" runat="server" Checked="false"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divOtherPayment" runat="server" class="main" style="padding-bottom: 7px">
                        <div class="Title">
                            فعال بودن سایر روش های پرداخت :
                               <asp:CheckBox ID="ChOtherPayment" runat="server" Checked="true"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divGetInfo" runat="server" class="main" style="padding-bottom: 7px">
                        <asp:Panel ID="Panel2" Style="width: 80%; border: 1px solid #8080803b;" GroupingText="نحوه دریافت مشخصات خریداران" runat="server">
                            <span style="color: purple; font-weight: bold;">دریافت مشخصات کاربران به 2 صورت امکان پذیر است(برای هر برنامه فقط موقع تعریف می توان تنظیم کرد) :</span>
                            <span style="display: inherit"><span>1-</span>دربافت مشخصات به ازای تک تک بلیت ها </span>
                            <span style="display: inherit"><span>2-</span>دریافت مشخصات یک نفر، برای کلیه بلیت ها</span>

                        </asp:Panel>

                        <div class="Title">
                            دربافت مشخصات به ازای تک تک بلیت ها :
                               <asp:CheckBox ID="chReceiveCustomerInfoSeparately" runat="server" Checked="false"></asp:CheckBox>

                        </div>
                    </div>
                    <div id="divTax" runat="server" class="main" style="padding-bottom: 7px">
                        <div class="Title">
                            فعال بودن محاسبه مالیات :
                               <asp:CheckBox ID="chTax" runat="server" Checked="false"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divTimeForFilm" runat="server" class="main" style="padding-bottom: 7px">
                        <div class="Title">
                            مدت زمان دسترسی به فیلم پس از خرید(بر حسب ساعت) :
                              <asp:TextBox ID="txtFileTime" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                        </div>

                    </div>
                    <div id="divShowCountChildren" runat="server" class="main" style="padding-bottom: 7px" visible="false">
                        <div class="Title">
                            دریافت تعداد کودکان زیر 5 سال
                             <asp:CheckBox ID="chGetChildrenCount" runat="server" Checked="false"></asp:CheckBox>
                        </div>

                    </div>
                    <div id="divPosIp" runat="server" visible="true">

                        <span>آی پی دستگاه کارت خوان </span>
                        <asp:TextBox runat="server" ID="txtIP" ToolTip="آدرس آی پی دستگاه کارت خوان" />
                    </div>
                    <div id="divPosTerminal" runat="server" visible="true">

                        <span>شماره ترمینال دستگاه کارت خوان </span>
                        <asp:TextBox runat="server" ID="txtTerminal" ToolTip="شماره ترمینال دستگاه کارت خوان" />
                    </div>
                    <div class="main">
                        <div class="Title">توضیحات برنامه :</div>
                        <div class="content">

                            <dx:ASPxHtmlEditor ID="txtEventDes" ClientInstanceName="HtmlEditor" OnHtmlCorrecting="txtEventDes_HtmlCorrecting"
                                Width="600px" RightToLeft="True" runat="server">
                                <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
                                <%--  Dialog Template--%>

                                <CustomDialogs>
                                    <dx:HtmlEditorCustomDialog Caption="نمونه قالب" Name="InsertTemplate" FormPath="InsertTemplateForm.ascx" OkButtonText="تبت" CancelButtonText="لغو"></dx:HtmlEditorCustomDialog>
                                </CustomDialogs>
                                <ClientSideEvents CustomDialogOpened="OnCustomDialogOpened" CustomDialogClosed="OnCustomDialogClosed"
                                    CustomDialogClosing="OnCustomDialogClosing" />
                                <%--  Dialog Template--%>


                                <SettingsDialogs>


                                    <InsertImageDialog ShowStyleSettingsSection="true">
                                        <SettingsImageSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event" />
                                            <PermissionSettings>
                                                <AccessRules>
                                                    <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                                    <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                                </AccessRules>
                                            </PermissionSettings>
                                        </SettingsImageSelector>
                                        <SettingsImageUpload UploadFolder="~/Upload/Concert/Event">
                                            <ValidationSettings AllowedFileExtensions=".jpe,.jpeg,.jpg,.gif,.png" MaxFileSize="500000">
                                            </ValidationSettings>
                                        </SettingsImageUpload>

                                    </InsertImageDialog>

                                </SettingsDialogs>

                                <Toolbars>
                                    <dx:HtmlEditorToolbar>
                                        <Items>

                                            <dx:ToolbarPasteFromWordButton>
                                            </dx:ToolbarPasteFromWordButton>
                                            <dx:ToolbarInsertFlashDialogButton BeginGroup="true">
                                            </dx:ToolbarInsertFlashDialogButton>
                                            <dx:ToolbarInsertVideoDialogButton>
                                            </dx:ToolbarInsertVideoDialogButton>
                                            <dx:ToolbarInsertAudioDialogButton>
                                            </dx:ToolbarInsertAudioDialogButton>
                                            <dx:ToolbarInsertYouTubeVideoDialogButton>
                                            </dx:ToolbarInsertYouTubeVideoDialogButton>

                                            <dx:ToolbarCutButton />
                                            <dx:ToolbarCopyButton />
                                            <dx:ToolbarPasteButton />
                                            <dx:ToolbarUndoButton BeginGroup="True" />
                                            <dx:ToolbarRedoButton />
                                            <dx:ToolbarRemoveFormatButton BeginGroup="True" />
                                            <dx:ToolbarSuperscriptButton BeginGroup="True" />
                                            <dx:ToolbarSubscriptButton />
                                            <dx:ToolbarInsertOrderedListButton BeginGroup="True" />
                                            <dx:ToolbarInsertUnorderedListButton />
                                            <dx:ToolbarIndentButton BeginGroup="True" />
                                            <dx:ToolbarOutdentButton />
                                            <dx:ToolbarInsertLinkDialogButton BeginGroup="True" />
                                            <dx:ToolbarUnlinkButton />
                                            <dx:ToolbarInsertImageDialogButton />
                                            <dx:ToolbarTableOperationsDropDownButton BeginGroup="True">
                                                <Items>
                                                    <dx:ToolbarInsertTableDialogButton BeginGroup="True" ViewStyle="ImageAndText">
                                                    </dx:ToolbarInsertTableDialogButton>
                                                    <dx:ToolbarTablePropertiesDialogButton BeginGroup="True">
                                                    </dx:ToolbarTablePropertiesDialogButton>
                                                    <dx:ToolbarTableRowPropertiesDialogButton>
                                                    </dx:ToolbarTableRowPropertiesDialogButton>
                                                    <dx:ToolbarTableColumnPropertiesDialogButton>
                                                    </dx:ToolbarTableColumnPropertiesDialogButton>
                                                    <dx:ToolbarTableCellPropertiesDialogButton>
                                                    </dx:ToolbarTableCellPropertiesDialogButton>
                                                    <dx:ToolbarInsertTableRowAboveButton BeginGroup="True">
                                                    </dx:ToolbarInsertTableRowAboveButton>
                                                    <dx:ToolbarInsertTableRowBelowButton>
                                                    </dx:ToolbarInsertTableRowBelowButton>
                                                    <dx:ToolbarInsertTableColumnToLeftButton>
                                                    </dx:ToolbarInsertTableColumnToLeftButton>
                                                    <dx:ToolbarInsertTableColumnToRightButton>
                                                    </dx:ToolbarInsertTableColumnToRightButton>
                                                    <dx:ToolbarSplitTableCellHorizontallyButton BeginGroup="True">
                                                    </dx:ToolbarSplitTableCellHorizontallyButton>
                                                    <dx:ToolbarSplitTableCellVerticallyButton>
                                                    </dx:ToolbarSplitTableCellVerticallyButton>
                                                    <dx:ToolbarMergeTableCellRightButton>
                                                    </dx:ToolbarMergeTableCellRightButton>
                                                    <dx:ToolbarMergeTableCellDownButton>
                                                    </dx:ToolbarMergeTableCellDownButton>
                                                    <dx:ToolbarDeleteTableButton BeginGroup="True">
                                                    </dx:ToolbarDeleteTableButton>
                                                    <dx:ToolbarDeleteTableRowButton>
                                                    </dx:ToolbarDeleteTableRowButton>
                                                    <dx:ToolbarDeleteTableColumnButton>
                                                    </dx:ToolbarDeleteTableColumnButton>
                                                </Items>
                                            </dx:ToolbarTableOperationsDropDownButton>

                                        </Items>
                                    </dx:HtmlEditorToolbar>
                                    <dx:HtmlEditorToolbar>
                                        <Items>

                                            <dx:ToolbarFontNameEdit>
                                                <Items>
                                                    <dx:ToolbarListEditItem Value="Times New Roman" Text="Times New Roman"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="Tahoma" Text="Tahoma"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="Verdana" Text="Verdana"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="Arial" Text="Arial"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="MS Sans Serif" Text="MS Sans Serif"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="Courier" Text="Courier"></dx:ToolbarListEditItem>
                                                </Items>
                                            </dx:ToolbarFontNameEdit>
                                            <dx:ToolbarFontSizeEdit>
                                                <Items>
                                                    <dx:ToolbarListEditItem Value="1" Text="1 (8pt)"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="2" Text="2 (10pt)"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="3" Text="3 (12pt)"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="4" Text="4 (14pt)"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="5" Text="5 (18pt)"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="6" Text="6 (24pt)"></dx:ToolbarListEditItem>
                                                    <dx:ToolbarListEditItem Value="7" Text="7 (36pt)"></dx:ToolbarListEditItem>
                                                </Items>
                                            </dx:ToolbarFontSizeEdit>
                                            <dx:ToolbarBoldButton BeginGroup="True" />
                                            <dx:ToolbarItalicButton />
                                            <dx:ToolbarUnderlineButton />
                                            <dx:ToolbarStrikethroughButton />
                                            <dx:ToolbarJustifyLeftButton BeginGroup="True" />
                                            <dx:ToolbarJustifyCenterButton />
                                            <dx:ToolbarJustifyRightButton />
                                            <dx:ToolbarJustifyFullButton />
                                            <dx:ToolbarBackColorButton BeginGroup="True" />
                                            <dx:ToolbarFontColorButton />

                                            <dx:ToolbarCustomDialogButton Name="InsertTemplate" BeginGroup="True" ToolTip="نمونه قالب (Ctrl+Shift+I)">
                                                <Image Url="../Themes/Template/Image/Template.png">
                                                </Image>
                                            </dx:ToolbarCustomDialogButton>

                                        </Items>


                                    </dx:HtmlEditorToolbar>
                                </Toolbars>
                                <SettingsDialogs>
                                    <InsertFlashDialog>
                                        <SettingsFlashUpload UploadFolder="~/Upload/Concert/Event">
                                            <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                            </ValidationSettings>
                                        </SettingsFlashUpload>
                                        <SettingsFlashSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event"
                                                InitialFolder="" />
                                        </SettingsFlashSelector>
                                    </InsertFlashDialog>
                                    <InsertVideoDialog>
                                        <SettingsVideoUpload UploadFolder="~/Upload/Concert/Event">
                                            <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                            </ValidationSettings>
                                        </SettingsVideoUpload>
                                        <SettingsVideoSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event"
                                                InitialFolder="" />
                                        </SettingsVideoSelector>
                                    </InsertVideoDialog>
                                    <InsertAudioDialog>
                                        <SettingsAudioUpload UploadFolder="~/Upload/Concert/Event">
                                            <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                            </ValidationSettings>
                                        </SettingsAudioUpload>
                                        <SettingsAudioSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event"
                                                InitialFolder="" />
                                        </SettingsAudioSelector>
                                    </InsertAudioDialog>
                                </SettingsDialogs>
                                <Styles>
                                    <ViewArea Font-Names="Tahoma">
                                    </ViewArea>
                                </Styles>
                                <SettingsHtmlEditing AllowFormElements="false" AllowEditFullDocument="false" UpdateDeprecatedElements="false" EnablePasteOptions="true" AllowedDocumentType="Both" AllowHTML5MediaElements="true" AllowIFrames="true" AllowScripts="true" AllowStyleAttributes="true" PasteMode="PlainText"></SettingsHtmlEditing>


                            </dx:ASPxHtmlEditor>
                        </div>
                    </div>

                    <div class="main">
                        <div class="Title">هدر بلیت :</div>
                        <div class="content">

                            <asp:TextBox ID="txtHeader" TextMode="MultiLine" Width="500px" runat="server"></asp:TextBox>


                        </div>
                    </div>

                    <div class="main">
                        <div class="Title">فوتر بلیت :</div>
                        <div class="content">
                            <asp:TextBox ID="txtFooter" TextMode="MultiLine" Rows="15" Width="500px" runat="server"></asp:TextBox>


                        </div>
                    </div>

                    <div class="main">
                        <div class="Title">متن آلارم برنامه  :</div>
                        <div class="content">

                            <asp:TextBox ID="txtMessage" TextMode="MultiLine" Width="500px" runat="server"></asp:TextBox>


                        </div>
                    </div>
                    <div class="main">

                        <div class="main">
                            <div class="Title"></div>
                            <div class="content">
                                <asp:Button ID="btnAdd" CssClass="btn" runat="server" ValidationGroup="EventSubmit" Text="ثبت برنامه" OnClick="btnAdd_Click"></asp:Button>
                                <br />
                                <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                                    MessageType="Submit" Visible="False" />
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <cc1:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1"
            TargetControlID="update" runat="server">
            <Animations>
            <OnUpdating>
               <Parallel duration="0">
                    <ScriptAction Script="onUpdating();" />
                 <%--   <EnableAction AnimationTarget="btnInvoke" Enabled="false" />                   --%>
                </Parallel>
            </OnUpdating>
            <OnUpdated>
                <Parallel duration="0">
                    <ScriptAction Script="onUpdated();" />
                <%--    <EnableAction AnimationTarget="btnInvoke" Enabled="true" />--%>
                </Parallel>
            </OnUpdated>
            </Animations>
        </cc1:UpdatePanelAnimationExtender>

    </form>
</body>
</html>
