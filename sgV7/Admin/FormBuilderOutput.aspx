<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderOutput.aspx.cs" Inherits="Admin_FormBuilderOutput" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>خروجی</title>
    <link href="../Themes/Admintheme/Styles/style_admin.css" rel="stylesheet" type="text/css" />


    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Admintheme/Module/output.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('input[type=checkbox]').each(function () {
                if (!this.checked) {
                    $(this).nextAll(".pnl").hide();
                }
                else if (this.checked) {
                    $(this).nextAll(".pnl").show();
                }
            });
        });
        function showmsg(msg) {
            alert(msg);
        }
        function CheckChange(el) {
            if (!$(el).is(':checked')) {
                var el1 = $(el).nextAll(".pnl");
                el1.hide();

                for (var i = 0; i < el1.children.length; i++) {
                    // alert(i);
                    try {
                        var e = el1.children('input')[i];
                        e.value = '';
                    } catch (err) { }
                    try {
                        var e1 = el1.children('textarea')[i];
                        e1.value = '';
                    } catch (err) { }
                }
            }
            else if ($(el).is(':checked')) {
                $(el).nextAll(".pnl").show();
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:Button ID="btnback" Style="float: left" Text="بازگشت به لیست فرمها"
        runat="server" CssClass="goback" />
    <asp:Button ID="btnFields" Style="float: left" Text="تعریف فیلدهای فرم"
        runat="server" CssClass="gonext" />
    <div class="topdiv">
        <fieldset>
            <legend>تنظیمات خروجی فرم</legend>
            <div class="DivFieldsContainerSection">
                <div class="Clear">
                    <div class="divRight">
                        <div class="DivFieldSection binp">
                            <div class="Label">متن دکمه: </div>
                            <asp:TextBox runat="server" ID="txtText" CssClass="txtinp"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <br />

                <div class="Clear" runat="server" id="ShowPrice" visible="false">
                    <div class="divRight">
                        <div class="DivFieldSection binp" style="text-align: right">

                            <asp:RadioButtonList ID="rdPrice" RepeatColumns="1" Width="100%" RepeatLayout="Table" RepeatDirection="Vertical" runat="server"></asp:RadioButtonList>

                        </div>
                    </div>

                    <div class="Clear">


                        <div class="Label">متن نمایش بالای فیلد های پرداخت: </div>




                        <dx:ASPxHtmlEditor ID="txtDescroption" ClientInstanceName="HtmlEditor"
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

            <div class="Clear">
                <div class="divRight" style="width: 600px">
                    <div class="DivFieldSection">
                        <div class="Label">تصویر زمینه: </div>
                        <asp:FileUpload runat="server" ID="flpBackground" CssClass="bgpic"></asp:FileUpload>
                        <asp:Image ID="Image" Visible="false" runat="server" CssClass="bgpic" Width="40px" Height="30px" />
                    </div>

                </div>
            </div>
            <br />
    </div>
    <div class="DivFieldsContainerSection">
        <div>
            <div>درصورتیکه مایلید از مقادیر داینامیک زیر در متون استفاده نمایید.  </div>
            <div>{0} به جای آدرس سایت</div>
            <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>
            <div>{2} به جای کد رهگیری ثبت</div>
            <div>مثال: کاربر گرامی به سایت {0} خوش آمدید </div>
        </div>
        <fieldset>
            <legend>تنظیمات ثبت با موفقیت</legend>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="ChMsgShow" Text="نمایش به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="Panel5" CssClass="pnl">
                    <div>متن پیام </div>
                    <asp:TextBox runat="server" ID="txtMsgText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chSendSms" Text="ارسال پیامک به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlSendSms" CssClass="pnl">
                    <div>فیلدهای موبایل فرم</div>
                    <asp:DropDownList runat="server" ID="drpSendMob"></asp:DropDownList>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtSendSmsText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chSendEmail" Text="ارسال ایمیل به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlSendEmail" CssClass="pnl">
                    <div>فیلدهای ایمیل فرم</div>
                    <asp:DropDownList runat="server" ID="drpSendEmail"></asp:DropDownList>
                    <br />
                    <div>عنوان پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtSendEmailSubject" CssClass="txtinp"></asp:TextBox>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtSendEmailText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chSendEmailAdmin" Text="ارسال ایمیل به مدیر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlSendEmailAdmin" CssClass="pnl">
                    <div>آدرس ایمیل</div>
                    <asp:TextBox runat="server" ID="txtEmailAdmin" TextMode="MultiLine" PlaceHolder="ایمیلها با ، جدا شوند"></asp:TextBox>
                    <br />
                    <div>عنوان پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtSendEmailSubjectAmin" CssClass="txtinp"></asp:TextBox>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtSendEmailTextAmin" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chSendSmsAdmin" Text="ارسال پیامک به مدیر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlSendSmsAdmin" CssClass="pnl">
                    <div>موبایل</div>
                    <asp:TextBox runat="server" ID="txtMobilesAdmin" TextMode="MultiLine" PlaceHolder="شماره ها با ، جدا شوند"></asp:TextBox>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtSendSmsTextAmin" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chSendUrl" Text="ارسال به صفحه" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="Panel1" CssClass="pnl">
                    <div>آدرس صفحه</div>
                    <asp:TextBox runat="server" ID="txtUrl" CssClass="txtinp"></asp:TextBox>
                    <br />
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="ChTrackingCod" Text="کد رهگیری" onclick="CheckChange(this);" />
                <asp:Panel ID="plcDynamic" runat="server" CssClass="pnl">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">متن ثابت قبل کد</div>
                                <asp:TextBox runat="server" ID="txtPrefix" CssClass="txtinp"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label"></div>
                                <asp:RadioButtonList ID="rbType" RepeatDirection="Horizontal" RepeatLayout="Table" runat="server">
                                    <asp:ListItem Value="1" Text="به صورت اعداد" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="ترکیب اعداد و حروف"></asp:ListItem>
                                </asp:RadioButtonList>

                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">تعداد ارقام</div>
                                <asp:TextBox runat="server" ID="txtCountChar" Text="6" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" CssClass="txtinp" />

                            </div>
                        </div>
                    </div>
                    <br />
                </asp:Panel>
            </div>
        </fieldset>
        <fieldset>
            <legend>تنظیمات ثبت ناموفق</legend>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chErrMsgShow" Text="نمایش به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="Panel6" CssClass="pnl">
                    <div>متن پیام </div>
                    <asp:TextBox runat="server" ID="txtErrMsgShow" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chErrEmail" Text="ارسال ایمیل به مدیر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="Panel2" CssClass="pnl">
                    <div>آدرس ایمیل</div>
                    <asp:TextBox runat="server" ID="txtErrEmail" TextMode="MultiLine" PlaceHolder="ایمیلها با ، جدا شوند"></asp:TextBox>
                    <br />
                    <div class="ttl">عنوان پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtErrEmailTitle" CssClass="txtinp"></asp:TextBox>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtErrEmailText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chErrSmsAdmin" Text="ارسال پیامک به مدیر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="Panel3" CssClass="pnl">
                    <div>موبایل</div>
                    <asp:TextBox runat="server" ID="txtErrSmsMob" TextMode="MultiLine" PlaceHolder="شماره ها با ، جدا شوند"></asp:TextBox>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtErrSmsText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chErrUrl" Text="ارسال به صفحه" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="Panel4" CssClass="pnl binp">
                    <div>آدرس صفحه</div>
                    <asp:TextBox runat="server" ID="txtErrUrl" CssClass="txtinp"></asp:TextBox>
                    <br />
                </asp:Panel>
            </div>
        </fieldset>

        <fieldset>
            <legend>تنظیمات تغییر مراحل انجام کار</legend>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chStepStatusSendSms" Text="ارسال پیامک به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlStepStatusSendSms" CssClass="pnl">
                    <div>فیلدهای موبایل فرم</div>
                    <asp:DropDownList runat="server" ID="drpStepStatusSendMob"></asp:DropDownList>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtStepStatusSendSmsText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chStepStatusSendEmail" Text="ارسال ایمیل به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlStepStatusSendEmail" CssClass="pnl">
                    <div>فیلدهای ایمیل فرم</div>
                    <asp:DropDownList runat="server" ID="drpStepStatusSendEmail"></asp:DropDownList>
                    <br />
                    <div>عنوان پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtStepStatusSendEmailSubject" CssClass="txtinp"></asp:TextBox>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtStepStatusSendEmailText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
        </fieldset>

        <fieldset>
            <legend>تنظیمات ارسال فاکتور</legend>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chFactorSendSms" Text="ارسال پیامک به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlFactorSendSms" CssClass="pnl">
                    <div>فیلدهای موبایل فرم</div>
                    <asp:DropDownList runat="server" ID="drpFactorSendMob"></asp:DropDownList>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtFactorSendSmsText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
            <div class="settingsub">
                <asp:CheckBox runat="server" ID="chFactorSendEmail" Text="ارسال ایمیل به کاربر" onclick="CheckChange(this);" />
                <asp:Panel runat="server" ID="pnlFactorSendEmail" CssClass="pnl">
                    <div>فیلدهای ایمیل فرم</div>
                    <asp:DropDownList runat="server" ID="drpFactorSendEmail"></asp:DropDownList>
                    <br />
                    <div>عنوان پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtFactorSendEmailSubject" CssClass="txtinp"></asp:TextBox>
                    <br />
                    <div class="sendarti">متن پیام ارسالی</div>
                    <asp:TextBox runat="server" ID="txtFactorSendEmailText" TextMode="MultiLine"></asp:TextBox>
                </asp:Panel>
            </div>
        </fieldset>
        <br />
    </div>
    </fieldset>
        <asp:HiddenField ID="hfImagename" runat="server" />
    <div>
        <asp:Button runat="server" ID="btnConfirm" OnClick="btnConfirm_Click" Text="ثبت" CssClass="Submit" />
        <asp:Button ID="btnDeleteImage" runat="server" Text="حذف تصویر زمینه" CssClass="Submit" Visible="false" OnClick="btnDeleteImage_Click1" />
    </div>
    </div>
</asp:Content>
