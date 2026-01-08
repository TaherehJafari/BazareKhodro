<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PageSettingAdd.aspx.cs" Inherits="Admin_PageSetting" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <title></title>

    <script type="text/javascript">
        $(document).ready(function () {
            $.blockUI({ message: null });


        });
        function disable() {
            $.unblockUI();
        }

        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>



                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">تنظیمات صفحه</div>

                                <asp:DropDownList ID="drpPageType" Style="width: 200px" runat="server">
                                    <asp:ListItem Text="بلاگ پست" Value="7">
                                    </asp:ListItem>
                                    <asp:ListItem Text="منو" Value="16">
                                    </asp:ListItem>
                                    <asp:ListItem Text="اخبار" Value="5">
                                    </asp:ListItem>
                                    <asp:ListItem Text="فیلم" Value="17">
                                    </asp:ListItem>

                                </asp:DropDownList>


                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqPageType" Display="Dynamic" ControlToValidate="drpPageType" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>

                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">کد اسکریپت: </div>
                                <dx:ASPxHtmlEditor ID="txtScript" ClientInstanceName="HtmlEditor" OnHtmlCorrecting="txtScript_HtmlCorrecting"
                                    Width="600px" RightToLeft="True" runat="server">
                                    <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" 
                                        AllowScripts="true" />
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
                                                <CommonSettings RootFolder="~/Upload/Image" ThumbnailFolder="~/Upload/Image" />
                                                <PermissionSettings>
                                                    <AccessRules>
                                                        <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                                        <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                                    </AccessRules>
                                                </PermissionSettings>
                                            </SettingsImageSelector>
                                            <SettingsImageUpload UploadFolder="~/Upload/Image">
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
                                            <SettingsFlashUpload UploadFolder="~/Upload/Image">
                                                <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                                </ValidationSettings>
                                            </SettingsFlashUpload>
                                            <SettingsFlashSelector Enabled="True">
                                                <CommonSettings RootFolder="~/Upload/Image" ThumbnailFolder="~/Upload/Image"
                                                    InitialFolder="" />
                                            </SettingsFlashSelector>
                                        </InsertFlashDialog>
                                        <InsertVideoDialog>
                                            <SettingsVideoUpload UploadFolder="~/Upload/Image">
                                                <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                                </ValidationSettings>
                                            </SettingsVideoUpload>
                                            <SettingsVideoSelector Enabled="True">
                                                <CommonSettings RootFolder="~/Upload/Image" ThumbnailFolder="~/Upload/Image"
                                                    InitialFolder="" />
                                            </SettingsVideoSelector>
                                        </InsertVideoDialog>
                                        <InsertAudioDialog>
                                            <SettingsAudioUpload UploadFolder="~/Upload/Image">
                                                <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                                </ValidationSettings>
                                            </SettingsAudioUpload>
                                            <SettingsAudioSelector Enabled="True">
                                                <CommonSettings RootFolder="~/Upload/Image" ThumbnailFolder="~/Upload/Image"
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
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">جایگاه نمایش</div>

                                <asp:DropDownList ID="drpPosition" Width="150px" runat="server"></asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" InitialValue="" ClientIDMode="Static" ID="vldRqPosition" Display="Dynamic" ControlToValidate="drpPosition" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">فعال</div>
                                <asp:CheckBox ID="ChbEnable" Checked="true" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />

                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label"></div>
                                <asp:DropDownList ID="drpCss" Width="150px" runat="server">
                                    <asp:ListItem Text="یک ستون" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="دو ستون" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="سه ستون" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="چهار ستون" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="شش ستون" Value="6"></asp:ListItem>
                                    <asp:ListItem Text="تمام ردیف" Value="12"></asp:ListItem>

                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
