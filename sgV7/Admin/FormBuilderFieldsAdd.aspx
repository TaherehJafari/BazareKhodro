<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FormBuilderFieldsAdd.aspx.cs" Inherits="Admin_FormBuilderFieldsAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Public/shop/css/domtab-Tab.css" rel="stylesheet" />

    <script src="../Themes/Public/shop/js/domtab.js"></script>
    <link href="../Themes/scr/css/StylSheet.css" rel="stylesheet" />
    <link href="../Themes/Admintheme/Module/adminthem.css" rel="stylesheet" type="text/css" />
    <style>
        .aspNetDisabled {
            color: #000 !important;
        }
    </style>


    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function showmsg(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>--%>
        <div class="DivFieldsContainerSection">



            <div class="domtab" style="float: right !important">
                <ul class="domtabs">
                    <li class="tab1 active" runat="server" id="LiDet"><a href="#Detail">مشخصات اصلی</a></li>
                    <li class="tab3" runat="server" id="Licom"><a href="#command">مشخصات ظاهری</a></li>
                </ul>

                <div style="display: block;" class="domtabDesc shopping">
                    <br />
                    <div class="domtabDesc" id="TabDet">
                        <a id="Detail" name="Detail"></a>

                        <div class="Clear">
                            <div class="divRight" style="width: 100%; border-bottom: 1px solid #eee;">
                                <div class="DivFieldSection">
                                    <div class="Label">نوع فیلد</div>
                                    <asp:RadioButtonList ID="rblType" Width="100%" runat="server" OnSelectedIndexChanged="rblType_SelectedIndexChanged" RepeatDirection="Horizontal" AutoPostBack="true"></asp:RadioButtonList>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="divRight" style="width: 100%" runat="server" id="dvTextType" visible="false">
                                <div class="DivFieldSection">
                                    <%-- <div class="Label">نوع متن</div>--%>
                                    <asp:RadioButtonList ID="rblFields" Width="100%" runat="server" RepeatDirection="Horizontal" RepeatLayout="Table" RepeatColumns="4" AutoPostBack="true" OnSelectedIndexChanged="rblFields_SelectedIndexChanged">
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                        <asp:Panel runat="server" ID="pnlProperties" GroupingText="مشخصات">
                            <div class="Clear">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label">برچسب</div>
                                        <asp:TextBox runat="server" ID="txtTitle" Width="250px" Style="font-family: Tahoma; border: 1px solid #ddd;" ToolTip="" />
                                        <%-- <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                                        --%>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear" runat="server" id="dvDesc">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label">توضیحات</div>
                                        <asp:TextBox runat="server" ID="txtDesc" Width="250px" Style="font-family: Tahoma; border: 1px solid #ddd;" ToolTip="" />
                                        <%-- <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtDesc" ErrorMessage="*"></asp:RequiredFieldValidator>
                                        --%>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear" runat="server" id="dvHtmlDes" visible="false">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label">توضیحات</div>
                                        <dx:ASPxHtmlEditor ID="txtHtmlDes" Width="600px" RightToLeft="True" runat="server">
                                            <SettingsHtmlEditing AllowFormElements="True" AllowHTML5MediaElements="true" AllowScripts="true" />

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

                                                    </Items>


                                                </dx:HtmlEditorToolbar>
                                            </Toolbars>
                                            <Styles>
                                                <ViewArea Font-Names="Tahoma">
                                                </ViewArea>
                                            </Styles>
                                            <SettingsHtmlEditing EnablePasteOptions="true" AllowedDocumentType="Both" AllowHTML5MediaElements="true" AllowIFrames="true" AllowScripts="true" AllowStyleAttributes="true" PasteMode="PlainText"></SettingsHtmlEditing>


                                        </dx:ASPxHtmlEditor>
                                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtHtmlDes" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear" runat="server" id="dvPlaceHolder">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label">نکهدارنده متن</div>
                                        <asp:TextBox runat="server" ID="txtPlaceHolder" Width="250px" Style="font-family: Tahoma; border: 1px solid #ddd;" ToolTip="" />
                                        <%-- <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                                        --%>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                        <br />
                        <asp:Panel runat="server" ID="pnlSetting" GroupingText="تنظیمات اصلی">
                            <div class="Clear">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <asp:CheckBox ID="chbIsShow" runat="server" Checked="true" />
                                        <div class="Label">فعال</div>

                                    </div>
                                </div>

                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <asp:CheckBox ID="ChbShowAdminSearch" runat="server" />
                                        <div class="Label">نمایش در قسمت  جست جو  مدیر</div>

                                    </div>
                                </div>

                                <div class="divRight" style="width: 600px" runat="server" >
                                    <div class="DivFieldSection">
                                        <asp:CheckBox runat="server" ID="chShowInBrief" />
                                        <div class="Label">نمایش به صورت مختصر </div>

                                    </div>
                                </div>

                                <div class="divRight" style="width: 600px" runat="server" id="dvShowmod">
                                    <div class="DivFieldSection">
                                        <asp:CheckBox runat="server" ID="ChShowmod" />
                                        <div class="Label">نمایش فقط برای مدیر </div>

                                    </div>
                                </div>
                                 
                                <div class="divRight" style="width: 600px" runat="server" id="dvIsHidden">
                                    <div class="DivFieldSection">

                                        <asp:CheckBox ID="ChIsHidden" runat="server" />
                                        <div class="Label" runat="server" id="dvIsHidenDesc">مخفی</div>
                                    </div>
                                </div>
                                <div class="divRight" style="width: 600px" runat="server" id="dvIsRequired">
                                    <div class="DivFieldSection">

                                        <asp:CheckBox runat="server" ID="chIsRequired" />
                                        <div class="Label">فیلد اجباری</div>
                                    </div>
                                </div>
                                <div class="divRight" style="width: 600px" runat="server" id="dvIsUniq">
                                    <div class="DivFieldSection">

                                        <asp:CheckBox runat="server" ID="chIsUniq" />
                                        <div class="Label">بدون تکرار</div>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear">
                                <div class="divRight" style="width: 600px" runat="server" id="dvLevels" visible="false">
                                    <div class="DivFieldSection">
                                        <div class="DivFieldSection" runat="server" id="Div4">
                                            <div class="Label">سطوح قابل نمایش</div>
                                            <asp:CheckBoxList ID="chbLevels" Width="170px" runat="server" RepeatDirection="Horizontal">
                                            </asp:CheckBoxList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear">
                                <div class="divRight" style="width: 600px" runat="server" id="dvDependency" visible="false">
                                    <div class="DivFieldSection">

                                        <asp:CheckBox ID="chbIsDependence" runat="server" OnCheckedChanged="chbIsDependence_CheckedChanged" AutoPostBack="true" />
                                        <div class="Label" runat="server" id="lblDependensDesc">مقدار وابسته به فیلد دیگر</div>
                                        <div class="DivFieldSection" runat="server" id="dvFields" visible="false">
                                            <div class="Label">فیلدهای موجود</div>
                                            <asp:DropDownList ID="drpFileds" Width="135px" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div runat="server" id="dvFileUpload">
                                <div class="Clear">
                                    <div class="divRight" style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div class="Label">پسوند های مجاز</div>
                                            <asp:TextBox runat="server" ID="txtFileExtention" Width="400px" />مثال:jpg,gif,png
                                        </div>
                                    </div>
                                    <div class="divRight" style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div class="Label">حداکثر حجم فایل</div>
                                            <asp:TextBox runat="server" ID="txtFileLengh" Width="400px" />
                                            کیلوبایت
                                                
         <div class="Clear">
             <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer"
                 ControlToValidate="txtFileLengh" ErrorMessage="فقط عدد وارد کنید" ForeColor="Red" />
         </div>
                                        </div>
                                    </div>

                                </div>
                            </div>
                            <div runat="server" id="dvNumber">
                                <div class="Clear">
                                    <div class="divRight" style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div class="Label">حداقل مقدار</div>
                                            <asp:TextBox runat="server" ID="txtMinValue" Width="400px" />
                                            <div class="Clear">
                                                <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer"
                                                    ControlToValidate="txtMinValue" ErrorMessage="فقط عدد وارد کنید" ForeColor="Red" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="divRight" style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div class="Label">حداکثر مقدار</div>

                                            <asp:TextBox runat="server" ID="txtMaxValue" Width="400px" />
                                            <p></p>
                                            <div class="Clear">
                                                <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" ForeColor="Red"
                                                    ControlToValidate="txtMaxValue" ErrorMessage="فقط عدد وارد کنید" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div runat="server" id="dvTextChar">
                                <div class="Clear">
                                    <div class="divRight" style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div class="Label">حداکثر تعداد کاراکتر</div>
                                            <asp:TextBox runat="server" ID="txtMaxChar" Width="400px" />
                                            <div class="Clear">
                                                <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" ForeColor="Red"
                                                    ControlToValidate="txtMaxChar" ErrorMessage="فقط عدد وارد کنید" />

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />

                            <div runat="server" id="dvNumbercolum">
                                <div class="Clear">
                                    <div class="divRight" style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div class="Label">تعداد تکرار در هر ردیف</div>
                                            <asp:TextBox runat="server" ID="txtcount" Width="400px" />
                                            <div class="Clear">
                                                <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" ForeColor="Red"
                                                    ControlToValidate="txtcount" ErrorMessage="فقط عدد وارد کنید" />

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%-- <div class="Clear" runat="server" id="dvGroup">
                                    <div class="divRight" style="width: 600px" >
                                        <div class="DivFieldSection">
                                            <div class="DivFieldSection" >
                                                <div class="Label">گروه</div>
                                                <asp:DropDownList ID="drpGroup" Width="135px" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                        </asp:Panel>

                        <asp:Panel ID="pnlOrder" GroupingText="فرم های ثبت شده در سیستم" Style="direction: rtl" runat="server">

                            <dx:ASPxTreeList ID="treeListForm" runat="server" AutoGenerateColumns="False" Width="50%"
                                KeyFieldName="Id" ParentFieldName="IdParent" AutoGenerateServiceColumns="True"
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

                                    <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="2"
                                        HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dx:TreeListTextColumn>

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

                        </asp:Panel>

                    </div>
                <div class="domtabDesc" style="display: none;" runat="server" id="Tabcom">
                    <a id="command" name="command"></a>
                    <br />
                    <div class="divRight tabb2">
                        <div class="DivFieldSection">
                            <div class="Label">محل نمایش برچسب فیلدها</div>
                            <asp:DropDownList ID="drpLabelPlace" runat="server">
                            </asp:DropDownList>

                        </div>
                    </div>
                    <br />
                    <div class="divRight tabb2">
                        <div class="DivFieldSection">
                            <div class="Label">محل نمایش توضیحات فیلدها</div>
                            <asp:DropDownList ID="drpDescPlace" runat="server" />
                        </div>
                    </div>
                    <br />
                    <div class="divRight advance" style="width: 100%;">
                        <div class="DivFieldSection">
                            <div class="Label">نمایش فیلد</div>

                            <asp:RadioButtonList ID="ChbRepeatColumn" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Vertical" runat="server"></asp:RadioButtonList>
                            این فیلد زمانی کاربرد دارد که فرم شما دو یا سه ستون باشد اگر فرم به صورت سه ستون یاشد با انتخاب  یک ستون تمامی سه ستون شما را ادغام می کند و رکورد مورد نظر را در یک ردیف نمایش می دهد
                        </div>
                    </div>


                    <div class="divRight tabb2" style="display: none">
                        <div class="DivFieldSection">
                            <div class="Label">نام کلاس css</div>
                            <asp:TextBox ID="txtClassNam" runat="server" Width="185" />
                            <span>در صورتیکه مایلید بیش از یک کلاس به فیلد اختصاص دهید ، بین کلاس ها فاصله قرار دهید </span>
                        </div>
                    </div>
                    <div class="divRight tabb2">
                        <div class="DivFieldSection">
                            <div class="Label">استایل</div>
                            <asp:TextBox ID="txtStyle" runat="server" TextMode="MultiLine" Rows="5" CssClass="sty" />
                            <span>برای مثال :background-color: #ffff00;font-size:smaller; </span>
                        </div>
                    </div>
                </div>
                <br />
                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                </div>
                <%-- </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>--%>

                <script type="text/javascript">
                    function SuccessSubmit() {
                        window.top.window.RefreshPage();
                    }

                    function fail(Msg) {
                        success(Msg);
                    }

                    $(document).ready(function () {
                //set initial state.

                <%-- $('#<%= drpType.ClientID %>').change(function () {
                    var Type = $('#<%= drpType.ClientID %>').val();
                    if (Type != "1") {
                        $("#<%= divShowSearch.ClientID %>").hide();
                        $("#<%= chShowSearch.ClientID %>").attr('checked', false);

                    }
                    else {
                        $("#<%= divShowSearch.ClientID %>").show();
                        $("#<%= chShowSearch.ClientID %>").attr('checked', false);
                    }
                });--%>
                    });

                </script>
    </form>
</body>
</html>

