<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventMessage.aspx.cs" Inherits="Admin_Concert_EventMessage" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    
    
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
      <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">

    <asp:UpdatePanel ID="UpdatePanel" runat="server" ChildrenAsTriggers="false"  UpdateMode="Conditional" RenderMode="Inline">
       <ContentTemplate>
   
    <div dir="rtl" style="background-color: white; padding: 10px">
        <div align="left">
            <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/EventManage.aspx"
                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                runat="server" />
        </div>
         
        <asp:Panel ID="Panel1" runat="server" style="text-align:right;">
            <div class="main">
                  <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12  alert alert-warning" Style="display: block;color:black !important;padding:5px;" ID="rdPeymentType" runat="server" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal" 
                                     DataValueField="Id" AutoPostback="true" OnSelectedIndexChanged="rdPeymentType_SelectedIndexChanged1">
                                </asp:RadioButtonList>

                        <div class="Title">متن نمایشی  :</div>
                        <div class="content">
                            <dx:ASPxHtmlEditor ID="txtEventDes" ClientInstanceName="HtmlEditor" OnHtmlCorrecting="txtEventDes_HtmlCorrecting"
                                Width="100%" RightToLeft="True" runat="server">
                                <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
                         
                                <CustomDialogs>
                                    <dx:HtmlEditorCustomDialog Caption="نمونه قالب" Name="InsertTemplate" FormPath="../InsertTemplateForm.ascx" OkButtonText="تبت" CancelButtonText="لغو"></dx:HtmlEditorCustomDialog>
                                </CustomDialogs>
                                <ClientSideEvents CustomDialogOpened="OnCustomDialogOpened" CustomDialogClosed="OnCustomDialogClosed"
                                    CustomDialogClosing="OnCustomDialogClosing" />
                            


                                <SettingsDialogs>


                                    <InsertImageDialog ShowStyleSettingsSection="true">
                                        <SettingsImageSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event" />
                                            <PermissionSettings>
                                                <AccessRules>
                                                    <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                                    <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                                </AccessRules>
                                            </PermissionSettings>
                                        </SettingsImageSelector>
                                        <SettingsImageUpload UploadFolder="~/Upload/Concert/Event">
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
                                        <SettingsFlashUpload UploadFolder="~/Upload/Concert/Event">
                                            <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                            </ValidationSettings>
                                        </SettingsFlashUpload>
                                        <SettingsFlashSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event"
                                                InitialFolder="" />
                                        </SettingsFlashSelector>
                                    </InsertFlashDialog>
                                    <InsertVideoDialog>
                                        <SettingsVideoUpload UploadFolder="~/Upload/Concert/Event">
                                            <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                            </ValidationSettings>
                                        </SettingsVideoUpload>
                                        <SettingsVideoSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event"
                                                InitialFolder="" />
                                        </SettingsVideoSelector>
                                    </InsertVideoDialog>
                                    <InsertAudioDialog>
                                        <SettingsAudioUpload UploadFolder="~/Upload/Concert/Event">
                                            <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                            </ValidationSettings>
                                        </SettingsAudioUpload>
                                        <SettingsAudioSelector Enabled="True">
                                            <CommonSettings RootFolder="~/Upload/Concert/Event" ThumbnailFolder="~/Upload/Concert/Event"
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
                <div style="direction:rtl;text-align:right">
                     <div>درصورتیکه مایلید از مقادیر داینامیک زیر استفاده نمایید.  </div>
                     <div runat="server" id="dvSmsReplaceVal"></div>
                     <div>{1} به جای نام سایت(نام سایت در منوی تنظیمات سایت تعیین میشود)</div>   
                     <div>{2} به جای نام </div>
                     <div>{3} به جای نام خانوادگی </div>
                     <div>{4} به جای مدت زمان رزرو</div>
                     <div>{5} به جای قیمت</div>
                     <div>{6}به جای واحد پول</div>
                     <div>{7}به جای لیست حساب های بانکی</div>
                    <br />
                    <br />
                  
                    <%--<asp:LinkButton ID="btnInsertMessage" CssClass="btn btn-primary" runat="server" OnClick="btnInsertMessage_Click" CausesValidation="False" >ذخیره تغییرات</asp:LinkButton>--%>
                     <asp:Button ID="btnInsertMessage2" CssClass="btn  btn-info" runat="server"  Text="ثبت متن پیام" OnClick="btnInsertMessage2_Click"   ></asp:Button>
                    <asp:Label ID="Label1" style="color:red;" runat="server" Text=""></asp:Label>

                </div>
            </div>
            <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                MessageType="Submit" Visible="False" />
        </asp:Panel>
    </div>
 </ContentTemplate>
           <Triggers>
        <asp:AsyncPostBackTrigger ControlID="rdPeymentType" EventName="SelectedIndexChanged" />
        <asp:AsyncPostBackTrigger ControlID="btnInsertMessage2" EventName="Click" />
    </Triggers>
            </asp:UpdatePanel>
 
</asp:content>

