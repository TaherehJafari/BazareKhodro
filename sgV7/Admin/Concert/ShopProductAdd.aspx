<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShopProductAdd.aspx.cs" Inherits="Admin_Concert_ShopProductAdd" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2" Namespace="DevExpress.Web" TagPrefix="dx" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <title></title>
    <style>
        #wizHeader li .prevStep {
            background-color: #669966;
        }

            #wizHeader li .prevStep:after {
                border-left-color: #669966 !important;
            }

        #wizHeader li .currentStep {
            background-color: #50849C;
        }

            #wizHeader li .currentStep:after {
                border-left-color: #50849C !important;
            }

        #wizHeader li .nextStep {
            background-color: #C2C2C2;
        }

            #wizHeader li .nextStep:after {
                border-left-color: #C2C2C2 !important;
            }

        #wizHeader {
            list-style: none;
            overflow: hidden;
            font: 18px Helvetica, Arial, Sans-Serif;
            margin: 0px;
            padding: 0px;
        }

            #wizHeader li {
                float: left;
            }

                #wizHeader li a {
                    color: white;
                    text-decoration: none;
                    padding: 10px 0 10px 55px;
                    background: brown; /* fallback color */
                    background: hsla(34,85%,35%,1);
                    position: relative;
                    display: block;
                    float: left;
                }

                    #wizHeader li a:after {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent; /* Go big on the size, and let overflow hide */
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid hsla(34,85%,35%,1);
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        left: 100%;
                        z-index: 2;
                    }

                    #wizHeader li a:before {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent;
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid white;
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        margin-left: 1px;
                        left: 100%;
                        z-index: 1;
                    }

                #wizHeader li:first-child a {
                    padding-left: 10px;
                }

                #wizHeader li:last-child {
                    padding-right: 50px;
                }

                #wizHeader li a:hover {
                    background: #FE9400;
                }

                    #wizHeader li a:hover:after {
                        border-left-color: #FE9400 !important;
                    }

        .content {
            height: 150px;
            padding-top: 75px;
            text-align: center;
            background-color: #F9F9F9;
            font-size: 48px;
        }


        .prlable {
            background-color: pink !important;
        }
    </style>
    <script type="text/javascript">
        function SuccessSubmit() {
            var cId = document.getElementById("hfCat").value;
            window.top.window.RefreshPage(cId);
        }

        function fail(Msg) {
            alert(Msg);
        }

        function OpenValue(Id, PositionId, FieldId) {

            var p = $("#" + PositionId);
            var position = p.offset();

            $('#AddProduct').dialog({
                position: ['top', position.top]
            });

            $("#AddProduct").empty();
            $("#AddProduct").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=DetailValuesAdd.aspx?Id=' + Id + '&FieldId=' + FieldId + '></iframe>');
            $("#AddProduct").dialog('open');
        }

        function isNumber(e) {
            if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                //display error message
                return false;
            }
        }




    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
      
        <asp:UpdatePanel ID="uplHiddens" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <asp:HiddenField ID="hfCat" runat="server" />
                <asp:HiddenField ID="drpSelectValue" runat="server" />
                <asp:HiddenField ID="chbSelectValue" runat="server" />
            </ContentTemplate>
        </asp:UpdatePanel>
        <div style="direction: rtl; padding-right: 12px;">
            <div class="DivFieldsContainerSection" style="margin-top: 20px">

                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">گروه کالا </div>
                            <asp:Label ID="lblGroup" runat="server" Text=""></asp:Label>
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
                        </div>
                    </div>
                </div>
                <br />
                <div class="DivFieldSection">
                    <div class="Label">توضیحات</div>
                    <dx:ASPxHtmlEditor ID="txtDescriptin" ClientInstanceName="HtmlEditor"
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
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small" />
                                    <PermissionSettings>
                                        <AccessRules>
                                            <dx:FileManagerFolderAccessRule Role="" Upload="Deny" />
                                            <dx:FileManagerFolderAccessRule Role="" Path="Upload" Upload="Allow" />
                                        </AccessRules>
                                    </PermissionSettings>
                                </SettingsImageSelector>
                                <SettingsImageUpload UploadFolder="~/Upload/Image/small">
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
                                <SettingsFlashUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".swf" MaxFileSize="500000">
                                    </ValidationSettings>
                                </SettingsFlashUpload>
                                <SettingsFlashSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsFlashSelector>
                            </InsertFlashDialog>
                            <InsertVideoDialog>
                                <SettingsVideoUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp4, .ogg">
                                    </ValidationSettings>
                                </SettingsVideoUpload>
                                <SettingsVideoSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
                                        InitialFolder="" />
                                </SettingsVideoSelector>
                            </InsertVideoDialog>
                            <InsertAudioDialog>
                                <SettingsAudioUpload UploadFolder="~/Upload/Image/small">
                                    <ValidationSettings AllowedFileExtensions=".mp3, .ogg">
                                    </ValidationSettings>
                                </SettingsAudioUpload>
                                <SettingsAudioSelector Enabled="True">
                                    <CommonSettings RootFolder="~/Upload/Image/small" ThumbnailFolder="~/Upload/Image/small"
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
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">فعال/غیرفعال : </div>
                            <asp:CheckBox ID="chActive" runat="server" />
                        </div>
                    </div>
                </div>
                <br />
                 <asp:Button runat="server" ID="btnConfirm" Text="ثبت " OnClick="btnConfirm_Click"  CssClass="Submit" />
            </div>
        </div>
        <br />
       


        <div id="AddProduct" style="overflow: none; display: none">
        </div>
    </form>
    <script type="text/javascript">

        $(document).ready(function () {
            $("#AddProduct").dialog({
                autoOpen: false,
                close: function (event, ui) {
                    RefreshPage();
                },
                width: 800,
                modal: true
            });
        });

        function ShowMsg(Msg) {
            alert("safd");
            alert(Msg);
        }


        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#AddProduct").dialog({
                    autoOpen: false,
                    close: function (event, ui) {
                        RefreshPage();
                    },
                    width: 800,
                    modal: true
                });
            }
        }




    </script>
</body>
</html>
