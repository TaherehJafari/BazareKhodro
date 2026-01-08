<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderQuestion.aspx.cs" Inherits="Admin_FormBuilderQuestion" %>

<%@ Register Src="~/Module/FBRender.ascx" TagPrefix="uc2" TagName="FBRender" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <link href="../Themes/ModuleCss/Form.css" rel="stylesheet" />
    <link href="../Themes/Public/Paging/datepicker/Js/css/jquery-ui-1.8.14.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Public/css/Ticket.css" rel="stylesheet" />
    <link href="../Themes/Admintheme/Styles/grd_details.css" rel="stylesheet" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <title></title>
    <style>
        @font-face {
            font-family: BYekan;
            src: url(/Themes/Public/Fonts/BYekan.eot?#iefix) format('embedded-opentype'), url(/Themes/Public/Fonts/BYekan.woff) format('woff'), url(/Themes/Public/Fonts/BYekan.ttf) format('truetype')
        }

        .font {
            font-family: BYekan;
        }

        .col-md-12 {
            width: 100%;
            float: right;
        }

        .col-md-4 {
            width: 33.33333333%;
            float: right;
        }

        table {
            width: 100% !important;
        }
    </style>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
         <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div dir="rtl" class="font" style="padding: 12px">
            <%--<h2>پرسش و پاسخ </h2>--%>
            <asp:PlaceHolder ID="plcinfo" runat="server"></asp:PlaceHolder>
            <div class="col-md-12 noPad">
                <asp:Repeater ID="rpQuestion" runat="server" OnItemDataBound="rpQuestion_ItemDataBound">
                    <HeaderTemplate>
                    </HeaderTemplate>
                    <ItemTemplate>
                         <asp:Label ID="lblUserId" runat="server" Visible="false" Text=<%#Eval("UserId") %>></asp:Label>
                         <div id="divRoot" runat="server">
                       
                            <div class="panel-heading col-md-12">
                                <div class="col-md-4 noPad">
                                    <span>ایجاد کننده :</span>
                                    <span><%#Eval("AdminName")%> </span>
                                </div>

                                <div class="col-md-4 noPad">
                                    <span>تاریخ ایجاد: </span>
                                    <span><%# Helper.GetFarsiDate(Eval("Date"),false) %> </span>
                                </div>
                                <div class="col-md-4  noPad">
                                    <span>ساعت  ایجاد :</span>
                                    <span><%# DateTime.Parse(Eval("Date").ToString()).ToString("hh:mm tt") %></span>
                                </div>
                            </div>

                            <div class="panel-body col-md-12">
                                <span><%#Eval("UserId").ToString()==Session["Admin"].ToString()?"پاسخ شما :":"پرسش  :" %> </span>
                                <span><%#Eval("Text")%>  </span>
                            </div>
                           

                        </div>
                    </ItemTemplate>

                </asp:Repeater>
            </div>

            <div class="col-md-12">
                <h4>پاسخ شما :</h4>
                <dx:ASPxHtmlEditor ID="txtDescriprion" OnHtmlCorrecting="txtDescriprion_HtmlCorrecting" ClientInstanceName="HtmlEditor"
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
                                <CommonSettings RootFolder="~/Upload/FormBuilderQuestion" ThumbnailFolder="~/Upload/FormBuilderQuestion" />
                                <PermissionSettings>
                                    <AccessRules>
                                        <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                        <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                    </AccessRules>
                                </PermissionSettings>
                            </SettingsImageSelector>
                            <SettingsImageUpload UploadFolder="~/Upload/FormBuilderQuestion">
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
                            <SettingsFlashUpload UploadFolder="~/Upload/FormBuilderQuestion">
                                <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                </ValidationSettings>
                            </SettingsFlashUpload>
                            <SettingsFlashSelector Enabled="True">
                                <CommonSettings RootFolder="~/Upload/FormBuilderQuestion" ThumbnailFolder="~/Upload/FormBuilderQuestion"
                                    InitialFolder="" />
                            </SettingsFlashSelector>
                        </InsertFlashDialog>
                        <InsertVideoDialog>
                            <SettingsVideoUpload UploadFolder="~/Upload/FormBuilderQuestion">
                                <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                </ValidationSettings>
                            </SettingsVideoUpload>
                            <SettingsVideoSelector Enabled="True">
                                <CommonSettings RootFolder="~/Upload/FormBuilderQuestion" ThumbnailFolder="~/Upload/FormBuilderQuestion"
                                    InitialFolder="" />
                            </SettingsVideoSelector>
                        </InsertVideoDialog>
                        <InsertAudioDialog>
                            <SettingsAudioUpload UploadFolder="~/Upload/FormBuilderQuestion">
                                <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                </ValidationSettings>
                            </SettingsAudioUpload>
                            <SettingsAudioSelector Enabled="True">
                                <CommonSettings RootFolder="~/Upload/FormBuilderQuestion" ThumbnailFolder="~/Upload/FormBuilderQuestion"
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
                <div>
                    <br />
                    وضعیت انجام کار:<asp:DropDownList ID="drpTypeSend" runat="server"></asp:DropDownList>
                </div>
                <asp:Button CssClass="btn btn-success center-block" Style="margin-top: 15px; margin-bottom: 15px;" runat="server" ID="Confirm" Text=" ثبت پاسخ " ValidationGroup="confirmFB" OnClick="Confirm_Click" />
            </div>
        </div>
    </form>
</body>
</html>
