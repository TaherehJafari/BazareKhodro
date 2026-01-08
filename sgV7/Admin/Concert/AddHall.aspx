<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddHall.aspx.cs" Inherits="Admin_Concert_AddHall" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="~/Themes/Admin/Js/jquery.min.js"></script>
    <script src="~/Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <%--<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>--%>
    <%-- <script src="~/Themes/Public/Paging/js/jquery-1.2.3.min.js"></script>--%>
    <script type="text/javascript">
        function SuccessSubmit() {

            window.top.window.RefreshPage();

        }
        function SuccessRedirect(ConsultId, HallId) {
            //alert(' ConsultId' + ConsultId +'  HallId'+ HallId)
            window.top.window.RedirectPage(ConsultId, HallId);

        }

        function fail(Msg) {
            success(Msg);


        }

    </script>
    <%--<script type="text/javascript">
         $("[id*=rblselectTypeHall] input").live("click", function () {
             var selectedValue = $(this).val();
             var selectedText = $(this).next().html();
             alert("Selected Text: " + selectedText + " Selected Value: " + selectedValue);
             ValidatorEnable($get(‘<%=DateValidator1.ClientID %>’), true);

         });
    </script>--%>
    <style>
        .raTransp2 {
            opacity: 0.6;
            background-color: #FFFFFF;
            color: #FFFFFF;
            background-image: none;
            left: 0;
            position: absolute;
            top: 0;
            z-index: 1;
            height: 100%;
            margin: 0;
            padding: 0;
            width: 100%;
        }

        .raDiv2 {
            background-color: transparent;
            background-position: center center;
            background-repeat: no-repeat;
            position: absolute;
            z-index: 2;
            height: 50%;
            margin: 0;
            padding: 0;
            width: 50%;
            background-image: url('/Themes/Admin/Image/ajax-loader.gif');
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <%-- <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="rblselectTypeHall" EventName="SelectedIndexChanged" />
                    <asp:PostBackTrigger ControlID="btnSubmit"></asp:PostBackTrigger>
                  
                </Triggers>--%>
                <ContentTemplate>

                    <div class="DivFieldsContainerSection">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:RadioButtonList ID="rblType" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="rblType_SelectedIndexChanged">
                                                    <asp:ListItem Value="1">مکان</asp:ListItem>
                                                    <asp:ListItem Value="2" Selected="True">سالن</asp:ListItem>
                                                </asp:RadioButtonList></td>

                                        </tr>
                                    </table>

                                </div>

                                <div id="divName" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">نام :</div>
                                    <asp:TextBox runat="server" ID="txtName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtName" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>

                                <div id="divTel" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">تلفن :</div>
                                    <asp:TextBox runat="server" ID="txtTel" Width="400px" onkeypress="return IsNumber(event);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtTel" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>

                                <div id="divAddress" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">آدرس :</div>
                                    <asp:TextBox runat="server" TextMode="MultiLine" ID="txtAddress" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtAddress" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>


                                <div id="divkoroki" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">کروکی  :</div>
                                    <asp:TextBox runat="server" ID="txtkoroki" TextMode="MultiLine" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtkoroki" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>


                                <div id="divDes" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">توضیحات :</div>

                                    <dx:ASPxHtmlEditor ID="txtDescription" ClientInstanceName="HtmlEditor"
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
                                                    <CommonSettings RootFolder="~/Upload/News" ThumbnailFolder="~/Upload/News" />
                                                    <PermissionSettings>
                                                        <AccessRules>
                                                            <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                                            <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                                        </AccessRules>
                                                    </PermissionSettings>
                                                </SettingsImageSelector>
                                                <SettingsImageUpload UploadFolder="~/Upload/News">
                                                    <ValidationSettings AllowedFileExtensions=".jpe,.jpeg,.jpg,.gif,.png" MaxFileSize="500000">
                                                    </ValidationSettings>
                                                </SettingsImageUpload>

                                            </InsertImageDialog>

                                        </SettingsDialogs>

                                        <Toolbars>
                                            <dx:HtmlEditorToolbar>
                                                <Items>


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
                                                        <Image Url="../../Themes/Template/Image/Template.png">
                                                        </Image>
                                                    </dx:ToolbarCustomDialogButton>

                                                </Items>


                                            </dx:HtmlEditorToolbar>
                                        </Toolbars>
                                        <SettingsDialogs>
                                            <InsertFlashDialog>
                                                <SettingsFlashUpload UploadFolder="~/Upload/News">
                                                    <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                                    </ValidationSettings>
                                                </SettingsFlashUpload>
                                                <SettingsFlashSelector Enabled="True">
                                                    <CommonSettings RootFolder="~/Upload/News" ThumbnailFolder="~/Upload/News"
                                                        InitialFolder="" />
                                                </SettingsFlashSelector>
                                            </InsertFlashDialog>
                                            <InsertVideoDialog>
                                                <SettingsVideoUpload UploadFolder="~/Upload/News">
                                                    <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                                    </ValidationSettings>
                                                </SettingsVideoUpload>
                                                <SettingsVideoSelector Enabled="True">
                                                    <CommonSettings RootFolder="~/Upload/News" ThumbnailFolder="~/Upload/News"
                                                        InitialFolder="" />
                                                </SettingsVideoSelector>
                                            </InsertVideoDialog>
                                            <InsertAudioDialog>
                                                <SettingsAudioUpload UploadFolder="~/Upload/News">
                                                    <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                                    </ValidationSettings>
                                                </SettingsAudioUpload>
                                                <SettingsAudioSelector Enabled="True">
                                                    <CommonSettings RootFolder="~/Upload/News" ThumbnailFolder="~/Upload/News"
                                                        InitialFolder="" />
                                                </SettingsAudioSelector>
                                            </InsertAudioDialog>
                                        </SettingsDialogs>
                                        <Styles>
                                            <ViewArea Font-Names="Tahoma">
                                            </ViewArea>
                                        </Styles>
                                        <SettingsHtmlEditing EnablePasteOptions="true" AllowedDocumentType="Both" AllowHTML5MediaElements="true" AllowIFrames="true" AllowScripts="true" AllowStyleAttributes="true" PasteMode="PlainText"></SettingsHtmlEditing>


                                    </dx:ASPxHtmlEditor>

                                </div>

                                <asp:UpdateProgress ID="UpdateProgress2" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="UpdatePanel">

                                    <ProgressTemplate>

                                        <div>
                                            <div class="raDiv2">
                                            </div>
                                            <div class="raTransp2">
                                            </div>
                                        </div>
                                    </ProgressTemplate>
                                </asp:UpdateProgress>

                                <asp:Panel ID="pnlTypeHall" GroupingText="نوع سالن" runat="server">
                                    <table style="width: 100%">
                                        <tr>
                                            <td style="width: 100%">
                                                <asp:RadioButtonList ID="rblselectTypeHall" runat="server" AutoPostBack="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblselectTypeHall_SelectedIndexChanged">
                                                    <asp:ListItem Value="0" Selected="True">کنسرت  و تئاتر</asp:ListItem>
                                                    <asp:ListItem Value="1" style="display:none;">ورزشی</asp:ListItem>
                                                    <asp:ListItem Value="2" style="display:none;">استخر</asp:ListItem>
                                                    <asp:ListItem Value="3" style="display:none;">سالن اجتماعات</asp:ListItem>
                                                    <asp:ListItem Value="4" style="display:none;">جدول زمانبندی حضور مشاور</asp:ListItem>
                                                    <asp:ListItem Value="5" style="display:none;">مکان های گردشگری</asp:ListItem>
                                                    <asp:ListItem Value="6" style="display:none;">باغ های بانوان</asp:ListItem>
                                                    <asp:ListItem Value="7" style="display:none;">میعاد شبانه</asp:ListItem>
                                                     <asp:ListItem Value="8" style="display:none;">خانه خلاقیت</asp:ListItem>
                                                </asp:RadioButtonList>
                                                <br />
                                            </td>
                                            <td style="width: 50%"></td>
                                        </tr>
                                    </table>



                                    <div id="divDecor" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                        سالن بدون چیدمان صندلی :
                                        <asp:CheckBox ID="chHallType" Checked="false" runat="server"></asp:CheckBox>
                                    </div>
                                    <div id="divSport" visible="false" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                        سالن ویژه :
                                        <asp:RadioButtonList ID="rbGender" runat="server">
                                            <asp:ListItem Value="1">آقایان</asp:ListItem>
                                            <asp:ListItem Value="2">بانوان</asp:ListItem>
                                            <asp:ListItem Value="3" Selected="True">آقایان ، بانوان</asp:ListItem>
                                        </asp:RadioButtonList>
                                        <br />

                                    </div>
                                    <div id="divReserveByLogin" runat="server" visible="false">
                                        <asp:CheckBox ID="chBuyByLogin" runat="server" />
                                        <span>رزرو سالن با عضویت در سایت</span>
                                    </div>
                                    <div id="divIsInstallmentPayment" runat="server" visible="false">
                                        <asp:CheckBox ID="chIsInstallmentPayment" AutoPostBack="true" runat="server" />
                                        <span>فعال بودن امکان پرداخت اقساطی </span>

                                    </div>
                                    <div id="divPaymentByOrder" runat="server" visible="false">
                                        <asp:CheckBox ID="chPaymentByOrder" AutoPostBack="true" runat="server" />
                                        <span>فعال بودن پرداخت به صورت ثبت سفارش </span>

                                    </div>
                                    <div id="divGetInfo" runat="server" visible="false">
                                        <asp:CheckBox ID="chReceiveCustomerInfoSeparately" AutoPostBack="true" runat="server" />
                                        <span>دریافت مشخصات خریداران به صورت جداگانه </span>

                                    </div>
                                    <div id="divForEncouragingMembership" runat="server" visible="false">
                                        <asp:CheckBox ID="chForEncouragingMembership" AutoPostBack="true" runat="server" />
                                        <span>فعال بودن استفاده از تخفیف تشویق عضویت </span>

                                    </div>
                                    <div id="divPosIp" runat="server" visible="false">

                                        <span>آی پی دستگاه کارت خوان </span>
                                        <asp:TextBox runat="server" ID="txtIP" ToolTip="آدرس آی پی دستگاه کارت خوان" />
                                    </div>
                                     <div id="divPosTerminal" runat="server" visible="false">

                                        <span>شماره ترمینال دستگاه کارت خوان </span>
                                        <asp:TextBox runat="server" ID="txtTerminal" ToolTip="شماره ترمینال دستگاه کارت خوان" />
                                    </div>

                                </asp:Panel>

                                <br />


                                <div id="divCity" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">استان :</div>
                                    <asp:DropDownList ID="ddlCity" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCity_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="ddlCity" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>


                                <div id="divSubCity" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">شهرستان :</div>
                                    <asp:DropDownList ID="ddlSubCity" runat="server"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="ddlSubCity" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <br />
                                <div id="divIsCounselingCenters" runat="server" visible="false">
                                    <asp:CheckBox ID="chISCounselingCenters" runat="server" />
                                    <span>مرکز مشاوره </span>
                                </div>

                                </br>
                                <div id="divActive" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <asp:CheckBox ID="chActive"  runat="server" Checked="True" ></asp:CheckBox>
                                    <span>فعال </span>

                                </div>
                             <%--    <div id="divNotActiveDes" visible="false" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                     <span>علت غیرفعال شدن سانس </span>

                                     <asp:TextBox ID="txtDesNotActive" TextMode="MultiLine" Columns="80" Rows="10" runat="server"></asp:TextBox>

                                </div>--%>

                            </div>
                        </div>


                        <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </ContentTemplate>
                <%--    <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                    <asp:AsyncPostBackTrigger ControlID="rblType" EventName="SelectedIndexChanged" />
                </Triggers>--%>
            </asp:UpdatePanel>

        </div>
    </form>
</body>
</html>
