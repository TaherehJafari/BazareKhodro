<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InfoAdd.aspx.cs" ValidateRequest="false" Inherits="Admin_Info" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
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
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">موضوع: </div>
                                <asp:DropDownList ID="drpPublic" runat="server" OnSelectedIndexChanged="drpPublic_SelectedIndexChanged" AutoPostBack="true"
                                    Font-Names="Tahoma"
                                    Width="150px">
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
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <br />
                                <asp:CheckBox ID="chbTitle" Text="نمایش عنوان در سایت" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />

                    <div class="Clear">
                        <div class="divRight" style="margin-top: 20px; width: 800px;">
                            **در صورت وارد کردن کد اسکریپت از سایت دیگر کد خود را در تب html کپی کنید
      <div class="DivFieldSection">
          <div class="Label">متن: </div>
          <dx:ASPxHtmlEditor ID="txtDescroption" ClientInstanceName="HtmlEditor"  OnHtmlCorrecting="txtDescriprion_HtmlCorrecting"
              Width="600px" RightToLeft="True" runat="server">
              <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
              <%--  Dialog Template--%>

              <CustomDialogs>
                  <dx:HtmlEditorCustomDialog Caption="نمونه قالب" Name="InsertTemplate" FormPath="InsertTemplateForm.ascx" OkButtonText="تبت" CancelButtonText="لغو"></dx:HtmlEditorCustomDialog>
                  <dx:HtmlEditorCustomDialog Caption="راهنمای پارامترها" Name="HelperTemplate" FormPath="HelperPopupForm.ascx" OkButtonVisible="false" CancelButtonVisible="false"></dx:HtmlEditorCustomDialog>
              </CustomDialogs>
              <ClientSideEvents CustomDialogOpened="OnCustomDialogOpened" CustomDialogClosed="OnCustomDialogClosed"
                  CustomDialogClosing="OnCustomDialogClosing" />
              <%--  Dialog Template--%>


              <SettingsDialogs>


                  <InsertImageDialog ShowStyleSettingsSection="true">
                      <SettingsImageSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Info" ThumbnailFolder="~/Upload/Info" />
                          <PermissionSettings>
                              <AccessRules>
                                  <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                  <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                              </AccessRules>
                          </PermissionSettings>
                      </SettingsImageSelector>
                      <SettingsImageUpload UploadFolder="~/Upload/Info">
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
                          <dx:ToolbarCustomDialogButton Name="HelperTemplate" BeginGroup="True" ToolTip="راهنمای پارامتر ">
                              <Image Url="../Themes/Template/Image/Helper.png">
                              </Image>
                          </dx:ToolbarCustomDialogButton>
                      </Items>


                  </dx:HtmlEditorToolbar>
              </Toolbars>
              <SettingsDialogs>
                  <InsertFlashDialog>
                      <SettingsFlashUpload UploadFolder="~/Upload/Info">
                          <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                          </ValidationSettings>
                      </SettingsFlashUpload>
                      <SettingsFlashSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Info" ThumbnailFolder="~/Upload/Info"
                              InitialFolder="" />
                      </SettingsFlashSelector>
                  </InsertFlashDialog>
                  <InsertVideoDialog>
                      <SettingsVideoUpload UploadFolder="~/Upload/Info">
                          <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                          </ValidationSettings>
                      </SettingsVideoUpload>
                      <SettingsVideoSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Info" ThumbnailFolder="~/Upload/Info"
                              InitialFolder="" />
                      </SettingsVideoSelector>
                  </InsertVideoDialog>
                  <InsertAudioDialog>
                      <SettingsAudioUpload UploadFolder="~/Upload/Info">
                          <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                          </ValidationSettings>
                      </SettingsAudioUpload>
                      <SettingsAudioSelector Enabled="True">
                          <CommonSettings RootFolder="~/Upload/Info" ThumbnailFolder="~/Upload/Info"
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
                    </div>
                    <br />
                    <div class="Clear" runat="server" id="divscript" style="display: none">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">کد: </div>
                                <asp:TextBox runat="server" CausesValidation="false" ID="txtScript" TextMode="MultiLine" Rows="7" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000" ToolTip="" />


                            </div>

                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش</div>
                                <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />

                    <br />
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger EventName="click" ControlID="btnSubmit" />

            </Triggers>
        </asp:UpdatePanel>

    </form>
</body>
</html>
