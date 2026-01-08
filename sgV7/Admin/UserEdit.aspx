<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserEdit.aspx.cs" Inherits="Admin_UserEdit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <script type="text/javascript" src="../Themes/Admin/Js/jquery.min.js"></script>
    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
</head>
<body style="">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" ScriptMode="Release">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
            <ContentTemplate>
                <asp:HiddenField ID="hfImagename" runat="server" />
                <div class="DivFieldsContainerSection">
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    <asp:Panel ID="Panel1" GroupingText="ویرایش مشخصات" Direction="RightToLeft" runat="server">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        نام
                                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator1"
                                            Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                    <asp:TextBox runat="server" ID="txtName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        نام خانوادگی
                                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator2"
                                            Display="Dynamic" ControlToValidate="txtLastName" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                    <asp:TextBox runat="server" ID="txtLastName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        جنسیت
                                     <asp:RadioButtonList ID="rbMan" RepeatDirection="Horizontal" runat="server">
                                         <asp:ListItem Value="0">مرد</asp:ListItem>
                                         <asp:ListItem Value="1">زن</asp:ListItem>
                                     </asp:RadioButtonList>

                                    </div>

                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        نام کاربری
                                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="vldRqTitle"
                                            Display="Dynamic" ControlToValidate="txtUser" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                    <asp:TextBox runat="server" ID="txtUser" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        تلفن
                                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator5"
                                            Display="Dynamic" ControlToValidate="txtTell" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                    <asp:TextBox runat="server" ID="txtTell" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        عنوان شرکت 
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="RequiredFieldValidator6" Display="Dynamic" ControlToValidate="txtCompanyName" ErrorMessage="*"></asp:RequiredFieldValidator>

                                    </div>
                                    <asp:TextBox runat="server" ID="txtCompanyName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div id="divTypeUser" runat="server" class="divRight" style="width: 300px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        نوع کاربر 
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static"
                                        ID="rfvUserType" Display="Dynamic" ControlToValidate="ddlUserType"
                                        ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                    <asp:DropDownList ID="ddlUserType" runat="server" onchange="GenerateCode();"></asp:DropDownList>
                                </div>
                            </div>
                            <div id="divMarketer" runat="server" class="divRight" style="width: 300px; display: none">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        کد بازاریابی
                                    </div>
                                    <asp:TextBox ID="txtMarketerCode" runat="server" Text=""></asp:TextBox>
                                </div>
                            </div>
                            <div id="divLink" runat="server" class="divRight" style="width: 600px; display: none">
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        لینک اختصاصی 
                                    </div>
                                    <asp:Label ID="lblLink" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">لگوی شرکت</div>
                                    <asp:FileUpload ID="FileUploadLogo" runat="server" />
                                    <asp:Image ID="LogoImage" Visible="false" runat="server" Width="50px" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection" style="direction: rtl" runat="server" id="SizeImage">
                                    سایز عکس 
                         عرض:
                                    <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl"></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl"></asp:Label>px باشد    
                               <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        توضیحات : 
                                    </div>
                                    <dx:ASPxHtmlEditor ID="txtDescription" OnHtmlCorrecting="txtDescription_HtmlCorrecting" ClientInstanceName="HtmlEditor"
                                        Width="600px" RightToLeft="True" runat="server">
                                        <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
                                        <CustomDialogs>
                                            <dx:HtmlEditorCustomDialog Caption="نمونه قالب" Name="InsertTemplate" FormPath="InsertTemplateForm.ascx"
                                                OkButtonText="تبت" CancelButtonText="لغو"></dx:HtmlEditorCustomDialog>
                                        </CustomDialogs>
                                        <ClientSideEvents CustomDialogOpened="OnCustomDialogOpened" CustomDialogClosed="OnCustomDialogClosed"
                                            CustomDialogClosing="OnCustomDialogClosing" />
                                        <SettingsDialogs>
                                            <InsertImageDialog ShowStyleSettingsSection="true">
                                                <SettingsImageSelector Enabled="True">
                                                    <CommonSettings RootFolder="~/Upload/FileUpload" ThumbnailFolder="~/Upload/FileUpload" />
                                                    <PermissionSettings>
                                                        <AccessRules>
                                                            <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                                            <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                                        </AccessRules>
                                                    </PermissionSettings>
                                                </SettingsImageSelector>
                                                <SettingsImageUpload UploadFolder="~/Upload/FileUpload">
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
                                                <SettingsFlashUpload UploadFolder="~/Upload/FileUpload">
                                                    <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                                    </ValidationSettings>
                                                </SettingsFlashUpload>
                                                <SettingsFlashSelector Enabled="True">
                                                    <CommonSettings RootFolder="~/Upload/FileUpload" ThumbnailFolder="~/Upload/FileUpload"
                                                        InitialFolder="" />
                                                </SettingsFlashSelector>
                                            </InsertFlashDialog>
                                            <InsertVideoDialog>
                                                <SettingsVideoUpload UploadFolder="~/Upload/FileUpload">
                                                    <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                                    </ValidationSettings>
                                                </SettingsVideoUpload>
                                                <SettingsVideoSelector Enabled="True">
                                                    <CommonSettings RootFolder="~/Upload/FileUpload" ThumbnailFolder="~/Upload/FileUpload"
                                                        InitialFolder="" />
                                                </SettingsVideoSelector>
                                            </InsertVideoDialog>
                                            <InsertAudioDialog>
                                                <SettingsAudioUpload UploadFolder="~/Upload/FileUpload">
                                                    <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                                    </ValidationSettings>
                                                </SettingsAudioUpload>
                                                <SettingsAudioSelector Enabled="True">
                                                    <CommonSettings RootFolder="~/Upload/FileUpload" ThumbnailFolder="~/Upload/FileUpload"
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
                        <div class="Clear">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    فعال
                                </div>
                                <asp:CheckBox ID="ChbActive" Checked="true" runat="server" />
                            </div>
                        </div>
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="Save" OnClick="btnSubmit_Click" />
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="Panel2" GroupingText="ویرایش پسورد" Direction="RightToLeft" runat="server">
                        <%--    <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        رمزعبور
        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="SavePass" ClientIDMode="Static" ID="RequiredFieldValidator4" Display="Dynamic" ControlToValidate="txtPassword" ErrorMessage="*"></asp:RequiredFieldValidator>

                                    </div>
                                    <asp:TextBox runat="server" ID="txtPassword" TextMode="Password" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />--%>
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        رمزعبور جدید
        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="SavePass" ClientIDMode="Static" ID="RequiredFieldValidator3" Display="Dynamic" ControlToValidate="txtNPassword" ErrorMessage="*"></asp:RequiredFieldValidator>

                                    </div>
                                    <asp:TextBox runat="server" ID="txtNPassword" TextMode="Password" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">
                                        تکرار رمزعبور جدید
        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="SavePass" ClientIDMode="Static" ID="vdpass" Display="Dynamic" ControlToValidate="txtRPassword" ErrorMessage="*"></asp:RequiredFieldValidator>

                                    </div>
                                    <asp:TextBox runat="server" ID="txtRPassword" TextMode="Password" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                </div>
                            </div>
                        </div>
                        <br />
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ValidationGroup="SavePass" ControlToCompare="txtNPassword" ForeColor="Red" ControlToValidate="txtRPassword" ErrorMessage="پسورد یکسان نمی باشد"></asp:CompareValidator>
                        <div id="Div1" class="DivFieldSection">
                            <asp:Button ID="btnChangePssword" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="SavePass" OnClick="btnChangePssword_Click" />
                        </div>
                    </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        });
        function GenerateCode() {
            var Id = $("#<%=ddlUserType.ClientID %>").val();
            $.ajax({
                dataType: "json",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: '{UserTypeId: ' + Id + '}',
                url: "../WebMethods.aspx/GenerateCode",
                success: function (data) {
                    if (data.d == "-1") {
                        $("#divMarketer").css("display", "none");
                        $("#divLink").css("display", "none");
                    }
                    else {
                        $("#divMarketer").css("display", "inline");
                        $("#divLink").css("display", "inline");
                        if ($("#<%=txtMarketerCode.ClientID %>").val() == '') {
                            $("#<%=txtMarketerCode.ClientID %>").val(data.d);
                            $("#<%=lblLink.ClientID %>").text(document.location.host + "/Register.aspx?mc=" + data.d);
                        }
                    }
                },
                error: function (error) {
                    console.log(error);
                }
            });
        }
    </script>
</body>
</html>
