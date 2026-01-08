<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SpecialFieldSubGroupAdd.aspx.cs" Inherits="Admin_SpecialFieldSubGroupAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:HiddenField ID="hfFileUploadImage" runat="server" />
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان خصوصیت</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">فیلد اجباری</div>
                                <asp:CheckBox runat="server" ID="chIsRequired" Width="400px" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش</div>
                                <asp:CheckBox ID="chbIsShow" Checked="true" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نوع</div>
                                <asp:DropDownList ID="drpType" Width="135px" runat="server" OnSelectedIndexChanged="drpType_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px" runat="server" id="dvTextType" visible="false">
                            <div class="DivFieldSection">
                                <div class="Label">نوع متن</div>
                                <asp:DropDownList ID="DrpTextType" Width="135px" runat="server" onchange="SetRangeVisibility();">
                                    <asp:ListItem Text="عددی" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="رشته ای" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="رشته ای چند خطی" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="موبایل" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="ایمیل" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                                &nbsp;
                                <asp:CheckBox ID="chbHasRange" runat="server" />
                                <asp:Label ID="lblHasRange" runat="server" Text="امکان جستجو با محدوده"></asp:Label>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px" runat="server" id="dvDependency" visible="false">
                            <div class="DivFieldSection">
                                <div class="Label">وابسته به فیلد دیگر</div>
                                <asp:CheckBox ID="chbIsDependence" Width="135px" runat="server" OnCheckedChanged="chbIsDependence_CheckedChanged" AutoPostBack="true" />
                                <div class="DivFieldSection" runat="server" id="dvFields" visible="false">
                                    <div class="Label">فیلدهای موجود</div>
                                    <asp:DropDownList ID="drpFileds" Width="135px" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <br />
                <asp:Panel ID="pnlShop" GroupingText="اطلاعات تکمیلی تبلیغات" Style="direction: rtl" runat="server">
                    <div runat="server" visible="false" id="divType">
                        <div class="Label" style="width: 250px">نمایش در آگهی های</div>
                        <asp:CheckBoxList ID="lstChkAdvType" runat="server"></asp:CheckBoxList>
                    </div>
                    <div class="Clear" style="display: none;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="ChbShowTopPage" runat="server" />
                                <div class="Label" style="width: 250px">نمایش در قسمت توضیحات مختصر</div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear" id="divShowSearch" runat="server">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="chShowSearch" runat="server" />
                                <div class="Label">نمایش در لیست جستجو</div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <asp:CheckBox ID="chbShowListAdvertise" runat="server" />
                                <div class="Label">نمایش در لیست تبلیغات</div>
                            </div>
                        </div>
                    </div>
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%"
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
                <br />
                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

        <script type="text/javascript">
            function SuccessSubmit() {
                window.top.window.RefreshPage();
            }

            function fail(Msg) {
                success(Msg);
            }

            function SetRangeVisibility() {
                var tType = $('#<%= DrpTextType.ClientID %>').val();
                if (tType == "1") {
                    $("#<%= chbHasRange.ClientID %>").css("visibility", "visible");
                    $("#<%= lblHasRange.ClientID %>").css("visibility", "visible");
                }
                else {
                    $("#<%= chbHasRange.ClientID %>").css("visibility", "hidden");
                    $("#<%= lblHasRange.ClientID %>").css("visibility", "hidden");
                }
            }

            $(document).ready(function () {
                $('#<%= drpType.ClientID %>').change(function () {
                    var Type = $('#<%= drpType.ClientID %>').val();
                    if (Type != "1") {
                        $("#<%= divShowSearch.ClientID %>").hide();
                        $("#<%= chShowSearch.ClientID %>").attr('checked', false);

                    }
                    else {
                        $("#<%= divShowSearch.ClientID %>").show();
                        $("#<%= chShowSearch.ClientID %>").attr('checked', false);
                    }
                });
            });
        </script>
    </form>
</body>
</html>

