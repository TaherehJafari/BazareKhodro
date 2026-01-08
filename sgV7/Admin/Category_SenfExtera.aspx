<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Category_SenfExtera.aspx.cs" Inherits="Admin_Category_SenfExtera" %>

<!DOCTYPE html>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <script type="text/javascript">
        function SuccessSubmit() {
            try {
                window.top.window.RefreshPage();
            }
            catch (exp) {
                window.top.top.window.RefreshPage();
            }
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="divRight" style="width: 690px">
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblShowCity" runat="server" class="Label" Text="نمایش شهر/استان :"></asp:Label>
                    <asp:CheckBox ID="chkShowCity" runat="server" />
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
                <div class="DivFieldSection">
                    <asp:Label ID="lblText1" runat="server" class="Label" Text="توضیحات اصلی :"></asp:Label>
                    <dx:ASPxHtmlEditor ID="txtMainDesc" ClientInstanceName="HtmlEditor"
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
                    <asp:Label ID="lblTxt" runat="server" class="Label" Text="توضیحات ثانویه :"></asp:Label>
                    <dx:ASPxHtmlEditor ID="txtSecondDesc" ClientInstanceName="HtmlEditor"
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
                    <asp:Label ID="lblText2" runat="server" class="Label" Text="توضیحات پویا اصلی :"></asp:Label>
                    <dx:ASPxHtmlEditor ID="txtDynamicText" ClientInstanceName="HtmlEditor"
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
                    <asp:Label ID="lblText3" runat="server" class="Label" Text="توضیحات پویا 2 :"></asp:Label>
                    <dx:ASPxHtmlEditor ID="txtDynamicText2" ClientInstanceName="HtmlEditor"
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
                    <asp:Label ID="lblGroup" runat="server" class="Label" Text="انتخاب صنف :"></asp:Label>
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%"
                        KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
                        RightToLeft="True" DataCacheMode="Enabled"
                        CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                        Theme="Aqua" SettingsPager-AlwaysShowPager="True"
                        SettingsPager-NumericButtonCount="50">
                        <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                            <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <SettingsLoadingPanel ImagePosition="Top" />
                        <Settings GridLines="Both" />
                        <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
                        <ClientSideEvents />
                        <Columns>
                            <dx:TreeListTextColumn Caption="Check " FieldName="Check" Visible="false" VisibleIndex="0"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListTextColumn Caption=" " FieldName="Description" VisibleIndex="2"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListTextColumn Caption=" " FieldName="ProductId" VisibleIndex="3" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <%-- دکمه های موجود در درخت --%>
                        </Columns>
                        <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
                            <Node Font-Size="9pt">
                            </Node>
                            <CustomizationWindowContent VerticalAlign="Top">
                            </CustomizationWindowContent>
                        </Styles>
                        <ImagesEditors>
                            <DropDownEditDropDown>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                            </DropDownEditDropDown>
                            <SpinEditIncrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditIncrementImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditIncrementImagePressed_Aqua" />
                            </SpinEditIncrement>
                            <SpinEditDecrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditDecrementImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditDecrementImagePressed_Aqua" />
                            </SpinEditDecrement>
                            <SpinEditLargeIncrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeIncImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditLargeIncImagePressed_Aqua" />
                            </SpinEditLargeIncrement>
                            <SpinEditLargeDecrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeDecImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditLargeDecImagePressed_Aqua" />
                            </SpinEditLargeDecrement>
                        </ImagesEditors>
                        <SettingsPager AlwaysShowPager="True" NumericButtonCount="50">
                        </SettingsPager>
                        <SettingsCustomizationWindow Enabled="True" />
                        <SettingsSelection Enabled="True" Recursive="true" />
                    </dx:ASPxTreeList>
                </div>
            </div>
            <div class="divRight" style="width: 690px">
                <div class="DivFieldSection">
                    <asp:Label ID="lblKeyword" runat="server" class="Label" Text="کلمه کلیدی :"></asp:Label>
                    <asp:TextBox ID="txtKeyword" runat="server"></asp:TextBox>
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
