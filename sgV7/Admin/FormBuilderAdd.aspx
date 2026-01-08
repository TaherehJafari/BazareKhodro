<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderAdd.aspx.cs" Inherits="Admin_FormBuilderAdd" %>

<!DOCTYPE html>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />

    <title></title>
    <link href="../Themes/Public/shop/css/domtab-Tab.css" rel="stylesheet" />

    <script src="../Themes/Public/shop/js/domtab.js"></script>
    <link href="../Themes/scr/css/StylSheet.css" rel="stylesheet" />

    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Admintheme/Module/admintheme.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <style>
        .DivFieldsContainerSection .DivFieldSection input {
            width: auto;
            height: auto;
            min-height: 20px;
        }
    </style>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:HiddenField ID="hfImagename" runat="server" />
                <div class="domtab">
                    <ul class="domtabs" style="float: right !important">
                        <li class="tab1 active" runat="server" id="LiDet"><a href="#Detail">مشخصات اصلی</a></li>
                        <li class="tab3" runat="server" id="Licom"><a href="#command">مشخصات ظاهری</a></li>
                    </ul>

                    <div style="display: block;" class="domtabDesc shopping">

                        <br class="domtabDesc" id="TabDet">
                            <a id="Detail" name="Detail"></a>


                            <div class="DivFieldsContainerSection">
                                <div class="Clear">
                                    <div class="divRight" style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div class="Label">عنوان</div>
                                            <asp:TextBox runat="server" ID="txtTitle" Width="400px" ToolTip="" />
                                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <br />
                            </div>




                            <div class="DivFieldsContainerSection">
                                <div class="Clear">
                                    <div class="divRight" style="width: 900px">
                                        <div class="DivFieldSection">
                                            <div class="Label">نوع فرم</div>
                                            <asp:RadioButtonList ID="rdType" RepeatColumns="3" RepeatLayout="Flow" Width="100%" runat="server">
                                                <asp:ListItem Text="فرم ساده" Value="1" Selected="True" style="display: block"></asp:ListItem>
                                                <asp:ListItem Text="فرم های شامل هزینه" Value="2" style="display: block"></asp:ListItem>
                                                <asp:ListItem Text="فرم های شامل هزینه سفارشی(در این فرم ها مبلغ بعد ازسفارش کاربر مشخص می شود)" Value="3" style="display: block"></asp:ListItem>


                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                </div>
                                <br />
                            </div>


                            <br />
                            <div class="DivFieldSection">
                                <div class="Label">توضیحات فرم: </div>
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
                                                <CommonSettings RootFolder="~/Upload/FormBuilder" ThumbnailFolder="~/Upload/FormBuilder" />
                                                <PermissionSettings>
                                                    <AccessRules>
                                                        <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                                        <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                                    </AccessRules>
                                                </PermissionSettings>
                                            </SettingsImageSelector>
                                            <SettingsImageUpload UploadFolder="~/Upload/FormBuilder">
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
                                                    <Image Url="../Themes/Template/Image/Template.png">
                                                    </Image>
                                                </dx:ToolbarCustomDialogButton>

                                            </Items>


                                        </dx:HtmlEditorToolbar>
                                    </Toolbars>
                                    <SettingsDialogs>
                                        <InsertFlashDialog>
                                            <SettingsFlashUpload UploadFolder="~/Upload/FormBuilder">
                                                <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                                </ValidationSettings>
                                            </SettingsFlashUpload>
                                            <SettingsFlashSelector Enabled="True">
                                                <CommonSettings RootFolder="~/Upload/FormBuilder" ThumbnailFolder="~/Upload/FormBuilder"
                                                    InitialFolder="" />
                                            </SettingsFlashSelector>
                                        </InsertFlashDialog>
                                        <InsertVideoDialog>
                                            <SettingsVideoUpload UploadFolder="~/Upload/FormBuilder">
                                                <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                                </ValidationSettings>
                                            </SettingsVideoUpload>
                                            <SettingsVideoSelector Enabled="True">
                                                <CommonSettings RootFolder="~/Upload/FormBuilder" ThumbnailFolder="~/Upload/FormBuilder"
                                                    InitialFolder="" />
                                            </SettingsVideoSelector>
                                        </InsertVideoDialog>
                                        <InsertAudioDialog>
                                            <SettingsAudioUpload UploadFolder="~/Upload/FormBuilder">
                                                <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                                </ValidationSettings>
                                            </SettingsAudioUpload>
                                            <SettingsAudioSelector Enabled="True">
                                                <CommonSettings RootFolder="~/Upload/FormBuilder" ThumbnailFolder="~/Upload/FormBuilder"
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

                            <div class="Clear">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">

                                        <div class="timediv">
                                            <div class="Label labl1">نمایش از تاریخ</div>
                                            <asp:TextBox ID="txtStartDate" Lang="fa" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="timediv">
                                            <span class="labl1">ساعت</span>
                                            <asp:TextBox ID="txtStartTime" runat="server" PlaceHolder="hh:mm:ss"></asp:TextBox>
                                        </div>

                                        <div class="timediv">
                                            <span class="labl1">تا تاریخ</span>
                                            <asp:TextBox ID="txtEndDate" Lang="fa" runat="server"></asp:TextBox>
                                        </div>

                                        <div class="timediv">
                                            <span class="labl1">ساعت</span>
                                            <asp:TextBox ID="txtEndTime" runat="server" PlaceHolder="hh:mm:ss"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <br />

                        </br>
                        <div class="Clear">
                            <div class="divRight" style="width: 200px">
                                <div class="DivFieldSection">
                                    <div class="Label">نمایش در صفحه اصلی</div>
                                    <asp:CheckBox ID="chbIsShowIndex" runat="server" />
                                </div>
                            </div>

                            <div class="divRight" style="width: 200px">
                                <div class="DivFieldSection">
                                    <div class="Label">نمایش در لیست فرم کار بر</div>
                                    <asp:CheckBox ID="ChbShowClient" Checked="true" runat="server" />
                                </div>
                            </div>
                            <div class="divRight" style="width: 200px">
                                <div class="DivFieldSection">
                                    <div class="Label">نمایش</div>
                                    <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
                                </div>
                            </div>
                            <div class="divRight" style="width: 200px">
                                <div class="DivFieldSection">
                                    <div class="Label">نمایش برای کاربران عضو</div>
                                    <asp:CheckBox ID="chbIsAccess" runat="server" />
                                </div>
                            </div>
                              <div class="divRight" style="width: 200px">
                                <div class="DivFieldSection">
                                    <div class="Label">فرم از نوع پرسش و پاسخ</div>
                                    <asp:CheckBox ID="chquestion" runat="server" />
                                </div>
                            </div>
                            <div class="divRight" style="width: 200px; display: none;">
                                <div class="DivFieldSection">
                                    <div class="Label">قابل ویرایش</div>
                                    <asp:CheckBox ID="chIsEditable" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="domtabDesc" style="display: none;" runat="server" id="Tabcom">
                        <a id="command" name="command"></a>
                        <br />

                        <div class="divRight advance" style="width: 100%;">
                            <div class="DivFieldSection">
                                <div class="Label">محل نمایش برچسب فیلدها</div>
                                <asp:DropDownList ID="drpLabelPlace" runat="server">
                                </asp:DropDownList>

                            </div>
                        </div>

                        <div class="divRight advance" style="width: 100%;">
                            <div class="DivFieldSection">
                                <div class="Label">محل نمایش توضیحات فیلدها</div>
                                <asp:DropDownList ID="drpDescPlace" runat="server" />
                            </div>
                        </div>

                        <div class="divRight advance" style="width: 100%; display: none">
                            <div class="DivFieldSection">
                                <div class="Label">نام کلاس css</div>
                                <asp:TextBox ID="txtClassNam" runat="server" CssClass="txtClassNam" />
                                <span>در صورتیکه مایلید بیش از یک کلاس به فرم اختصاص دهید ، بین کلاس ها فاصله قرار دهید </span>
                            </div>
                        </div>
                        <div class="divRight advance" style="width: 100%;">
                            <div class="DivFieldSection">
                                <div class="Label">استایل</div>
                                <asp:TextBox ID="txtStyle" runat="server" TextMode="MultiLine" CssClass="txtStyle" />
                                <span>برای مثال :background-color: #ffff00;font-size:smaller; </span>
                            </div>
                        </div>
                        <div class="divRight advance" style="width: 100%;">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش فرم</div>

                                <asp:RadioButtonList ID="ChbRepeatColumn" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Vertical" runat="server"></asp:RadioButtonList>
                            </div>
                        </div>

                    </div>
                </div>
                <br />
                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                </div>

            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

    </form>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">

        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {

            $('#<%=txtEndDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
            $('#<%=txtStartDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
        });
    </script>
</body>
</html>

