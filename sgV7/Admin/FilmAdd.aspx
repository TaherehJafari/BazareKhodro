<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FilmAdd.aspx.cs" Inherits="Admin_Film" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <title></title>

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
                <div class="DivFieldsContainerSection">
                    <asp:HiddenField ID="hfImagename" runat="server" />
                    <asp:HiddenField ID="hfNameVido" runat="server" />
                    <br/>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <br/>
                    <div id="divSummery" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">خلاصه توضیحات</div>
                                <asp:TextBox runat="server" ID="txtSummery" Rows="2" TextMode="MultiLine" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                         <br/>
                    </div>
                   
                    <div id="divDes" runat="server"  class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">توضیحات</div>
                                <dx:ASPxHtmlEditor ID="txtDescriprion" ClientInstanceName="HtmlEditor"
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
                        </div>
                         <br/>
                           <br/>
                    </div>
                   
                    <div  class="Clear" runat="server" id="Password">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">پسورد</div>
                                <asp:TextBox runat="server" ID="txtPass" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                         <br/>
                    </div>
                   
                    <div id="divComment" runat="server"  class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نظر دهی</div>
                                <asp:DropDownList ID="drpComment" Width="400px" runat="server"></asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqComment" Display="Dynamic" ControlToValidate="drpComment" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <br/>
                    </div>
                   
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نوع اطلاعات</div>
                                <asp:RadioButtonList ID="rbType" runat="server" OnSelectedIndexChanged="rbType_SelectedIndexChanged" AutoPostBack="True"></asp:RadioButtonList>
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="rbType" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="Clear" runat="server" id="divFilm" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">آپلود فایل</div>
                                <asp:FileUpload ID="ftpFilm" runat="server" />
                                فیلم فقط با پسوند (.flv), (.mp4) آپلود کنید
                            </div>
                        </div>
                    </div>
                    <div class="Clear" runat="server" id="divGetAddress" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">آدرس فیلم</div>
                                <asp:TextBox ID="txtGetAddress" TextMode="MultiLine" Columns="50" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="Clear" runat="server" id="divGetScript" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">کد اسکریپت</div>
                                <asp:TextBox ID="txtGetScript" TextMode="MultiLine" Columns="50" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                    </div>
                    <div class="Clear" runat="server" id="divTypeFilm" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نوع ویدئو</div>
                                <asp:RadioButtonList ID="rbtypeFilm" runat="server" >
                                    <asp:ListItem Value="1">فیلم </asp:ListItem>
                                    <asp:ListItem Value="2">تیزر</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <br />
                    </div>
                    <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                    <div class="DivFieldSection" style="direction: rtl">
                        سایز عکس 
                         عرض:
                        <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl" Text="600"></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl" Text="600"></asp:Label>px باشد    
                         <asp:HiddenField ID="lblSizeImageSmall" Value="50*50" runat="server" />
                    </div>

                    <div class="Clear">
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <div class="Label">عکس: </div>
                                <asp:FileUpload ID="ftpImage" runat="server" />

                            </div>
                        </div>
                        <div class="DivFieldSection">
                            <asp:Image ID="ProductImage" Visible="false" Width="50" Height="50" runat="server" />
                        </div>
                        <br />
                    </div>
                    
                    <div id="Show" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div id="Div8" runat="server" class="Label">تغییر نمایش عکس </div>
                                <asp:CheckBox ID="ChekRsize" Checked="false" runat="server" />
                                (  با فعال کردن این گزینه  عکس شما متناسب با سایز داده شده تغیر می کند  در صورتی که عکس شما با فرمت png باشد  و ضمینه عکس شفاف (Transparent) این گزینه را غیر فعال کنید)
                            </div>

                        </div>
                         <br />
                    </div>
                   
                    <div id="divKeyword" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">کلمات کلیدی</div>
                                <asp:TextBox runat="server" ID="txtKeyword" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                        <br />
                         <p>کلمات کلیدی با کاما از هم جداکنید مثال(شرکت،دانلود) </p>
                        <br />
                    </div>
                   
                    
                    <div id="divmeta" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">توضیحات در متاتگ</div>
                                <asp:TextBox runat="server" ID="txtDescriptionMeta" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <p>توضیحات در متاتگ با کاما از هم جداکنید مثال(شرکت،دانلود) </p>
                            </div>
                        </div>
                         <br />
                    </div>
                   
                    <div id="divlike" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">Like کردن فیلم</div>
                                <asp:CheckBox ID="chLike" runat="server" />
                            </div>
                        </div>
                          <br />
                    </div>
                  
                    <div id="divCountVisit" runat="server" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">تعداد بازید</div>
                                <asp:CheckBox ID="chCountVisit" runat="server" />
                            </div>
                        </div> 
                        <br />
                    </div>

                   
                    <div  class="Clear" id="divAutoPlay" runat="server">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">شروع خودکار فیلم</div>
                                <asp:CheckBox ID="ChAutoPlay" runat="server" />
                            </div>
                        </div>
                         <br />
                    </div>
                   
                    <div class="Clear" id="divAutoRePlay" runat="server">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">تکرار مجدد فیلم </div>
                                <asp:CheckBox ID="ChAutoReplay" runat="server" />
                            </div>
                        </div>
                         <br />
                    </div>
                   
                    <div class="Clear" id="divshowwithvideo" runat="server">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش فیلم با تگ Video </div>
                                <asp:CheckBox ID="chVideoTag" runat="server" />
                            </div>
                        </div>
                        <br />
                    <br />
                    </div>
                    


                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false"
                            OnClick="btnDeleteImage_Click1" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
