<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductDetailSubGroupAdd.aspx.cs" Inherits="Admin_ProductDetailSubGroupAdd" %>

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
                <asp:HiddenField ID="hfImagename" runat="server" />
                <asp:HiddenField ID="hfFileUploadImage" runat="server" />
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <asp:CheckBoxList runat="server" ID="ChbFormType" RepeatDirection="Horizontal" OnSelectedIndexChanged="ChbFormType_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Value="1" Text="فروشگاه" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="فرم سفارش"></asp:ListItem>
                                </asp:CheckBoxList>
                                <asp:Label runat="server" ID="lblFormTypeErr" ForeColor="Red"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <br />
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
                                <asp:DropDownList ID="DrpTextType" Width="135px" runat="server">
                                    <asp:ListItem Text="عددی" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="رشته ای" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="رشته ای چند خطی" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="موبایل" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="ایمیل" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px" runat="server" id="dvDependency" visible="false">
                            <div class="DivFieldSection">
                                <div class="Label">وابسته به فیلد دیگر</div>
                                **فیلد وابستگی تنها مختص فرم سفارش است**
                                <asp:CheckBox ID="chbIsDependence" Width="135px" runat="server" OnCheckedChanged="chbIsDependence_CheckedChanged" AutoPostBack="true" />
                                <div class="DivFieldSection" runat="server" id="dvFields" visible="false">
                                    <div class="Label">فیلدهای موجود</div>
                                    <asp:DropDownList ID="drpFileds" Width="135px" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <fieldset>
                            <legend>عکس خصوصیت</legend>
                            <div class="divRight" style="width: 600px">
                                <div class="Label">عکس: </div>
                                <asp:FileUpload ID="FileUpload" runat="server" />

                                <div class="DivFieldSection">
                                    <asp:Image ID="ProductImage" Visible="false" Width="50" Height="50" runat="server" />
                                
                                      <asp:Button ID="btnDelete" runat="server" Text="حذف عکس" CssClass="Submit" OnClick="btnDelete_Click" />



                                </div>
                                <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                                <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                            </div>

                            <div class="divRight" style="width: 600px">
                                <div id="Div1" runat="server" class="Label">تغییر نمایش عکس </div>
                                <asp:CheckBox ID="ChekRsize" Checked="false" runat="server" />
                                (  با فعال کردن این گزینه  عکس شما متناسب با سایز داده شده تغیر می کند  در صورتی که عکس شما با فرمت png باشد  و ضمینه عکس شفاف (Transparent) این گزینه را غیر فعال کنید)
                            </div>
                        </fieldset>
                    </div>
                </div>
                <br />
                <asp:Panel ID="pnlShop" GroupingText="اطلاعات تکمیلی فروشگاه" Style="direction: rtl" runat="server">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش در قسمت توضیحات مختصر</div>
                                <asp:CheckBox ID="ChbShowTopPage" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear" id="divShowSearch" runat="server">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش در لیست جستجو</div>
                                <asp:CheckBox ID="chShowSearch" runat="server" />
                            </div>
                        </div>
                    </div>

                    <br />
                     <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش در لیست محصولات</div>
                                <asp:CheckBox ID="chbShowListProduct" runat="server" />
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
                <asp:Panel ID="pnlOrder" GroupingText="اطلاعات تکمیلی سفارش" Style="direction: rtl" runat="server" Visible="false">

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

            $(document).ready(function () {
                //set initial state.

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
