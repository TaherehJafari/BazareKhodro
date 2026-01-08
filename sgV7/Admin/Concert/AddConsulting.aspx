<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddConsulting.aspx.cs" Inherits="Admin_Concert_AddConsulting" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<link href="~/Themes/Admin/Styles/Grid.css" rel="stylesheet" />--%>
    <script src="../../Themes/Admin/Js/jquery.js"></script>
    <script src="~/Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }


        function fail(Msg) {
            alert(Msg);


        }
        function SelectAllCheckboxes(chk) {
            $('.grvExistConslting').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function OnChkSelClick(s, e) {
            if (s.GetChecked())
                chkSelOpt.SelectAll();
            else
                chkSelOpt.UnselectAll();

        }

        function selectedRowInGridViewGroup() {
            return confirm(' آیا برای حذف مطمئن هستید ؟');
        }

    </script>


    <style>
        th {
         text-align: center !important;
}
        .raTransp2 {
            opacity: 0.6;
            background-color: #FFFFFF;
            color: #FFFFFF;
            background-image: none;
            left: 0;
            position: absolute;
            top: 0;
            z-index: 1;
            height: 100%;
            margin: 0;
            padding: 0;
            width: 100%;
        }

        .raDiv2 {
            background-color: transparent;
            background-position: center center;
            background-repeat: no-repeat;
            position: absolute;
            z-index: 2;
            height: 50%;
            margin: 0;
            padding: 0;
            width: 50%;
            background-image: url('/Themes/Admin/Image/ajax-loader.gif');
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl;padding-right: 20px;"">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />

                </Triggers>
                <ContentTemplate>

                    <h2>
                        <asp:Label ID="lblTitlepage" runat="server" Text="Label"></asp:Label></h2>
                    <hr />
                    <asp:RadioButtonList ID="rpSelect" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" OnSelectedIndexChanged="rpSelect_SelectedIndexChanged">
                        <asp:ListItem Value="0" Selected="True">مشاور جدید</asp:ListItem>
                        <asp:ListItem Value=" 1">انتخاب از مشاورین موجود در سامانه</asp:ListItem>
                    </asp:RadioButtonList>
                    <hr />
                    <div id="divNew" runat="server" visible="true" class="DivFieldsContainerSection">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">

                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">نام :</div>
                                    <asp:TextBox runat="server" ID="txtName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtName" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">نام خانوادگی :</div>
                                    <asp:TextBox runat="server" ID="txtFamily" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtFamily" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>

                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">تخصص :</div>
                                    <%--<dx:ASPxComboBox ID="drpSpecialty" Style="margin-bottom: 7px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>--%>

                                    <dx:ASPxCheckBox ID="chkSel" runat="server" ClientInstanceName="chkSelAll" Text="همه تخصص ها" Font-Bold="true">
                                        <ClientSideEvents CheckedChanged="OnChkSelClick" />
                                    </dx:ASPxCheckBox>
                                    <dx:ASPxCheckBoxList ID="chSpecialty" AutoPostBack="true" OnSelectedIndexChanged="chSpecialty_SelectedIndexChanged" ClientInstanceName="chkSelOpt" name="chHallSans" runat="server" ValueType="System.String"></dx:ASPxCheckBoxList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="chSpecialty" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <asp:CheckBox ID="chSeparateAdvice" Text="تخصیص سانس جداگانه برای هر تخصص" Checked="true" runat="server" />
                                </div>

                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">کد ملی :</div>
                                    <asp:TextBox runat="server" ID="txtCodeMeli" Width="400px" onkeypress="return IsNumber(event);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtCodeMeli" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>--%>
                                </div>
                                 <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">شماره موبایل :</div>
                                    <asp:TextBox runat="server" ID="txtMobile" Width="400px" onkeypress="return IsNumber(event);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtCodeMeli" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>--%>
                                </div>

                                <div id="divAddress" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">مدرک تحصیلی :</div>
                                    <dx:ASPxComboBox ID="drpDegree" Style="margin-bottom: 7px;" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="drpDegree" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                 <div id="divAccountNumber" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">شماره حساب :</div>
                                     <asp:TextBox runat="server" ID="txtAccountNumber" Width="400px"  Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    
                                </div>
                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">رزومه :</div>
                                    <asp:TextBox runat="server" TextMode="MultiLine" ID="txtResume" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtResume" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">نظر دهی  :</div>
                                    <asp:DropDownList ID="drpComment" runat="server" Font-Names="Tahoma" Width="400px">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqComentId" Display="Dynamic" ControlToValidate="drpComment" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>


                                <div id="divDes" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">سوابق کاری :</div>

                                    <dx:ASPxHtmlEditor ID="txtHistory" ClientInstanceName="HtmlEditor"
                                        Width="600px" RightToLeft="True" runat="server">
                                        <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />
                                        <CustomDialogs>
                                            <dx:HtmlEditorCustomDialog Caption="نمونه قالب" Name="InsertTemplate" FormPath="InsertTemplateForm.ascx" OkButtonText="تبت" CancelButtonText="لغو"></dx:HtmlEditorCustomDialog>
                                        </CustomDialogs>
                                        <ClientSideEvents CustomDialogOpened="OnCustomDialogOpened" CustomDialogClosed="OnCustomDialogClosed"
                                            CustomDialogClosing="OnCustomDialogClosing" />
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
                                                        <Image Url="../../Themes/Template/Image/Template.png">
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

                                <asp:UpdateProgress ID="UpdateProgress2" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="UpdatePanel">

                                    <ProgressTemplate>

                                        <div>
                                            <div class="raDiv2">
                                            </div>
                                            <div class="raTransp2">
                                            </div>
                                        </div>
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">ارزش مربی :</div>
                                    <asp:TextBox runat="server" ID="txtTeacherPercent" Width="400px" Text="0" onkeypress="return IsNumber(event);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />

                                </div>
                                <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">دوری مسیر :</div>
                                    <asp:TextBox runat="server" ID="txtPathPercent" Width="400px" Text="0" onkeypress="return IsNumber(event);" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />

                                </div>
                                  <div style="margin-bottom: 10px;" class="DivFieldSection">
                                    <div class="Label">سطح مشاور  :</div>
                                    <asp:DropDownList ID="drpLevel" runat="server" Font-Names="Tahoma" Width="400px">
                                        <asp:ListItem Value="-1">انتخاب کنید</asp:ListItem>
                                        <asp:ListItem>1</asp:ListItem>
                                        <asp:ListItem>2</asp:ListItem>
                                        <asp:ListItem>3</asp:ListItem>
                                        <asp:ListItem>4</asp:ListItem>
                                    </asp:DropDownList>
                                    
                                </div>

                                <div id="divActive" runat="server" style="margin-bottom: 10px;" class="DivFieldSection">
                                    <asp:CheckBox ID="chActive" runat="server" Checked="True"></asp:CheckBox>
                                    <span>فعال </span>

                                </div>


                            </div>
                        </div>


                        <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                    <div id="divExist" runat="server" visible="false">
                        <asp:GridView ID="grvExistConslting" CssClass="grvExistConslting" runat="server" OnDataBound="grvExistConslting_DataBound" EmptyDataText="هیچ رکوردی برای نمایش وجود ندارد" OnRowDataBound="OnRowDataBound" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                <asp:TemplateField ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                </td>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:Label ID="lblconcultingId" runat="server" Visible="false" Text='<%# Eval("Id").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Width="6%" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />

                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="نام" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%#Eval("Name").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="نام خانوادگی" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%#Eval("Family").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تخصص" ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>

                                        <asp:CheckBoxList ID="chSpecial" runat="server"></asp:CheckBoxList>
                                        <hr />

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText=" تخصیص تک سانس برای تخصص ها " ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chIsSeparateAdvice" runat="server" />
                                    
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText=" نظر سنجی " ItemStyle-CssClass="gridCell">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="drpComment" runat="server">
                                         </asp:DropDownList>
                                    
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>

                            </Columns>
                            <EmptyDataTemplate>اطلاعاتی موجود نیست</EmptyDataTemplate>
                            <EditRowStyle BackColor="#999999" />
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" HorizontalAlign="Center" VerticalAlign="Middle" />
                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#E9E7E2" />
                            <SortedAscendingHeaderStyle BackColor="#506C8C" />
                            <SortedDescendingCellStyle BackColor="#FFFDF8" />
                            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                        </asp:GridView>
                        <div class="footer-data">
                            <asp:PlaceHolder ID="Pg" runat="server">
                                <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                            </asp:PlaceHolder>
                        </div> 
                        <br />
                        <div id="divmessage" runat="server" visible="false"  class="alert alert-danger" role="alert">
                          
                        </div>
                        <br />
                        <asp:Button ID="btnInsertExist" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnInsertExist_Click" />
                    </div>
                </ContentTemplate>

            </asp:UpdatePanel>

        </div>
    </form>
</body>
</html>
