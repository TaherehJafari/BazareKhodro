<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfSettingAdd.aspx.cs" Inherits="Admin_SenfSettingAdd" %>

<!DOCTYPE html>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2" Namespace="DevExpress.Web" TagPrefix="dx" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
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
    <form id="form1" runat="server" dir="rtl">
        <div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblTitle" class="Label" runat="server" Text="عنوان :"></asp:Label>
                    <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblVisible" runat="server" class="Label" Text="نمایش :"></asp:Label>
                    <asp:CheckBox ID="chkVisible" runat="server" />
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblShowCity" runat="server" class="Label" Text="نمایش شهر/استان :"></asp:Label>
                    <asp:CheckBox ID="chkShowCity" runat="server" />
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblKeyword" runat="server" class="Label" Text="کلمات کلیدی :"></asp:Label>
                    <asp:TextBox ID="txtKeyword" runat="server"></asp:TextBox>
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblDescription" runat="server" class="Label" Text="توضیحات :"></asp:Label>
                    <asp:TextBox ID="txtDescription" runat="server"></asp:TextBox>
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblKeyword1" runat="server" class="Label" Text="کلمات کلیدی پویا :"></asp:Label>
                    <asp:TextBox ID="txtKeyword1" runat="server"></asp:TextBox>
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblDescription1" runat="server" class="Label" Text="توضیحات کلیدی پویا :"></asp:Label>
                    <asp:TextBox ID="txtDescription1" runat="server"></asp:TextBox>
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblText1" runat="server" class="Label" Text="توضیحات اصلی :"></asp:Label>
                    <dx:ASPxHtmlEditor ID="txtText1" ClientInstanceName="HtmlEditor"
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
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small" />
                                    <PermissionSettings>
                                        <AccessRules>
                                            <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                            <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                        </AccessRules>
                                    </PermissionSettings>
                                </SettingsImageSelector>
                                <SettingsImageUpload UploadFolder="~/Upload/Image/small">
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
                                <SettingsFlashUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                    </ValidationSettings>
                                </SettingsFlashUpload>
                                <SettingsFlashSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsFlashSelector>
                            </InsertFlashDialog>
                            <InsertVideoDialog>
                                <SettingsVideoUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                    </ValidationSettings>
                                </SettingsVideoUpload>
                                <SettingsVideoSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsVideoSelector>
                            </InsertVideoDialog>
                            <InsertAudioDialog>
                                <SettingsAudioUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                    </ValidationSettings>
                                </SettingsAudioUpload>
                                <SettingsAudioSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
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
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblText2" runat="server" class="Label" Text="توضیحات پویا :"></asp:Label>
                    <dx:ASPxHtmlEditor ID="txtText2" ClientInstanceName="HtmlEditor"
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
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small" />
                                    <PermissionSettings>
                                        <AccessRules>
                                            <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                            <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                        </AccessRules>
                                    </PermissionSettings>
                                </SettingsImageSelector>
                                <SettingsImageUpload UploadFolder="~/Upload/Image/small">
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
                                <SettingsFlashUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                    </ValidationSettings>
                                </SettingsFlashUpload>
                                <SettingsFlashSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsFlashSelector>
                            </InsertFlashDialog>
                            <InsertVideoDialog>
                                <SettingsVideoUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                    </ValidationSettings>
                                </SettingsVideoUpload>
                                <SettingsVideoSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsVideoSelector>
                            </InsertVideoDialog>
                            <InsertAudioDialog>
                                <SettingsAudioUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                    </ValidationSettings>
                                </SettingsAudioUpload>
                                <SettingsAudioSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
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
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblText3" runat="server" class="Label" Text="توضیحات صفحه نمایش واحد صنفی :"></asp:Label>
                    <dx:ASPxHtmlEditor ID="txtText3" ClientInstanceName="HtmlEditor"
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
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small" />
                                    <PermissionSettings>
                                        <AccessRules>
                                            <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                            <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                        </AccessRules>
                                    </PermissionSettings>
                                </SettingsImageSelector>
                                <SettingsImageUpload UploadFolder="~/Upload/Image/small">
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
                                <SettingsFlashUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                    </ValidationSettings>
                                </SettingsFlashUpload>
                                <SettingsFlashSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsFlashSelector>
                            </InsertFlashDialog>
                            <InsertVideoDialog>
                                <SettingsVideoUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                    </ValidationSettings>
                                </SettingsVideoUpload>
                                <SettingsVideoSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsVideoSelector>
                            </InsertVideoDialog>
                            <InsertAudioDialog>
                                <SettingsAudioUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                    </ValidationSettings>
                                </SettingsAudioUpload>
                                <SettingsAudioSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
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
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Button ID="btnSave" runat="server" Text="ثبت" OnClick="btnSave_Click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
