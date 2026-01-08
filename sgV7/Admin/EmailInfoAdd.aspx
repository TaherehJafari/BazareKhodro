<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmailInfoAdd.aspx.cs" Inherits="Admin_EmailInfoAdd" %>

<!DOCTYPE html>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>



<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>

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
            success(Msg);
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

                    <div class="Clear" id="DivType" runat="server">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">موضوع: </div>
                                <asp:DropDownList ID="drpType" runat="server" Font-Names="Tahoma" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="drpType_SelectedIndexChanged">
                                </asp:DropDownList>

                            </div>
                        </div>
                    </div>

                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="عنوان  را وارد نمایید"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                    </div>

                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">متن ایمیل ارسالی : </div>
                                <dx:ASPxHtmlEditor ID="txtContent" ClientInstanceName="HtmlEditor"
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
                                    <SettingsHtmlEditing EnablePasteOptions="true" AllowedDocumentType="Both" AllowHTML5MediaElements="true" AllowIFrames="true" AllowScripts="true" AllowStyleAttributes="true" PasteMode="PlainText"></SettingsHtmlEditing>


                                </dx:ASPxHtmlEditor>
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtContent" ErrorMessage="متن  را وارد نمایید"></asp:RequiredFieldValidator>
                                <div>درصورتیکه مایلید از مقادیر داینامیک زیر استفاده نمایید.  </div>
                                <%--<div>{0} به جای آدرس سایت</div> 
           <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
           <div>{2} به جای نام کاربری</div>
           <div>{3} به جای رمز عبور</div>
           <div>{4} به جای کد رهگیری خرید</div>   --%>
                                <div runat="server" id="dvSmsReplaceVal"></div>
                                <div>مثال: کاربر گرامی به سایت {0} مراجعه نمائید </div>
                            </div>

                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">فعال</div>
                                <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />

                    <br />
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" ValidationGroup="Save" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger EventName="click" ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

    </form>
</body>
</html>

