<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RelatedProductsForCategory.aspx.cs" Inherits="Admin_RelatedProductsForCategory" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register TagPrefix="dx" Namespace="DevExpress.Web" Assembly="DevExpress.Web.v15.2" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            try {
                window.top.window.RefreshPage();
            }
            catch (exp) {
                window.top.top.window.RefreshPage();
            }
        }

        function fail(Msg) {
            alert(Msg);
        }

        function copyToClipboard() {
            var aux = document.createElement("input");
            aux.setAttribute("value", $(".urll").text());
            document.body.appendChild(aux);
            aux.select();
            document.execCommand("copy");
            // Remove it from the body
            document.body.removeChild(aux);
        }

        function CkeckBoxPage() {
            if (document.getElementById('ChbPage').checked) {
                $("#ShowPagingSetting").show();

            } else {
                $("#ShowPagingSetting").hide();
            }
        }

        function ShowPrDiv() {
            $("#divPeriority").addClass("DisplayOn");
            $("#divPeriority").removeClass("DisplayOff");
        }
    </script>
    <style>
        .DisplayOff {
            display: none;
        }

        .DisplayOn {
            display: inline;
        }
    </style>
</head>
<body dir="rtl">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Label ID="lblCatTree" Font-Bold="true" runat="server" Text="Label"></asp:Label>
                <hr />
                <div class="Clear" runat="server" id="Div2">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">تعداد کالا</div>
                            <asp:TextBox runat="server" ID="txtCount"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCount" ValidationGroup="vgRelated" ControlToValidate="txtCount" ForeColor="Red" Display="Dynamic" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div class="Clear" runat="server" id="TypeModule">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">نمایش به صورت</div>
                            <asp:RadioButtonList ID="rdTypeModule" AutoPostBack="true" OnSelectedIndexChanged="rdTypeModule_SelectedIndexChanged" RepeatColumns="5" RepeatLayout="Table"
                                Width="700" runat="server">
                            </asp:RadioButtonList>
                            <asp:RequiredFieldValidator ID="RFVTypeModule" ValidationGroup="vgRelated" ControlToValidate="rdTypeModule" ForeColor="Red" Display="Dynamic" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div class="Clear" runat="server" id="Display">
                    <div class="divRight view-concert" style="width: 100%">
                        <div class="DivFieldSection">
                            <div class="Label">نحوه ی نمایش</div>
                            <asp:RadioButtonList ID="rdDisplayId" RepeatColumns="5" RepeatLayout="Table" Width="700" runat="server">
                            </asp:RadioButtonList>
                            <asp:RequiredFieldValidator ID="RFVDisplayId" ValidationGroup="vgRelated" ControlToValidate="rdDisplayId" ForeColor="Red" Display="Dynamic" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div runat="server" visible="false" id="CountModule">
                    <div class="divRight">
                        <div class="DivFieldSection">
                            <div class="Label">از شماره</div>
                            <asp:TextBox runat="server" ID="txtFromCountModule" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                    <div class="divRight">
                        <div class="DivFieldSection">
                            <div class="Label">به تعداد</div>
                            <asp:TextBox runat="server" ID="txtCountModule" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                </div>
                <br />
                <asp:PlaceHolder ID="PlcPaging" runat="server">
                    <div runat="server" id="ShowPaging" class="Clear">
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <div class="Label">نمایش صفحه بندی</div>
                                <asp:CheckBox ID="ChbPage" runat="server" ClientIDMode="Static" onclick="CkeckBoxPage();" />
                            </div>
                        </div>
                    </div>
                    <div style="display: none" id="ShowPagingSetting" class="Clear">
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <div class="Label">تعداد در هر صفحه</div>
                                <asp:TextBox ID="txtPageCount" Text="10" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="divRight">
                            <div class="DivFieldSection">
                                <div class="Label">تعداد نمایش اعداد صفحه بندی</div>
                                <asp:TextBox ID="txtNumberPage" Text="10" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </asp:PlaceHolder>
                <br />
                <br />
                <div class="Clear" runat="server" id="Div1">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">تعداد در هر ستون</div>
                        </div>
                        <asp:DropDownList ID="drpCount" runat="server">
                            <asp:ListItem Text="انتخاب کنید" Value="" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="3" Value="3"></asp:ListItem>
                            <asp:ListItem Text="4" Value="4"></asp:ListItem>
                            <asp:ListItem Text="6" Value="6"></asp:ListItem>
                            <asp:ListItem Text="8" Value="8"></asp:ListItem>
                            <asp:ListItem Text="12" Value="12"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <asp:Panel ID="PlcCustom" runat="server" Style="display: none">
                    <div class="Clear" id="Category" runat="server" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان </div>
                                <dx:ASPxDropDownEdit ID="ddNodes" runat="server" ClientInstanceName="ddNodes" RightToLeft="True" incrementalfilteringmode="Contains" CssClass="combodevex" Width="200px">
                                    <ClientSideEvents KeyDown="OnKeyDownCmb" />
                                    <DropDownWindowTemplate>
                                        <dx:ASPxTreeView ID="tvNodes" runat="server" ClientInstanceName="tvNodes" RightToLeft="True" KeyFieldName="Id" ParentFieldName="ParentId"
                                            AllowSelectNode="true">
                                            <ClientSideEvents NodeClick="OnNodesTreeViewNodeClick" />
                                        </dx:ASPxTreeView>
                                    </DropDownWindowTemplate>
                                </dx:ASPxDropDownEdit>
                                <div class="DivFieldSection">
                                    <asp:Button ID="btnSearch" runat="server" Text="جست و جو" CssClass="Submit" OnClick="btnSearch_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%"
                        KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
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

                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListTextColumn Caption=" " FieldName="Description" VisibleIndex="2"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListTextColumn Caption=" " FieldName="ProductId" VisibleIndex="3" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <%-- دکمه های موجود در درخت --%>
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
                <div class="col-sm-12 col-md-12 col-lg-12">
                    <div class="col-sm-12 col-md-12 col-lg-12">
                        لیست اولویت ها
                    <input id="btnNew" type="button" onclick="ShowPrDiv()" value="افزودن اولویت جدید" />
                    </div>
                    <div id="divPeriority" class="DisplayOff col-sm-12 col-md-12 col-lg-12">
                        <asp:PlaceHolder ID="plcSearch" runat="server">
                            <asp:Repeater ID="repProductDetail" runat="server" OnItemDataBound="repProductDetail_ItemDataBound">
                                <HeaderTemplate>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div class="col-md-6 col-sm-6" style="text-align: right; direction: rtl;">
                                        <div class="product_titlesearch">
                                            <asp:CheckBox runat="server" ID="chbOneValue" Visible="false" />
                                            <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
                                        </div>
                                        <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                        <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                        <asp:CheckBoxList CssClass="CategoryTypeLiteralDiv_ch" runat="server" RepeatDirection="Horizontal" RepeatColumns="5" ID="chboxValueList" Visible="false"></asp:CheckBoxList>
                                        <asp:DropDownList CssClass="form-control" runat="server" ID="drpValueList" Visible="false"></asp:DropDownList>
                                        <div class="details">
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Button runat="server" CssClass="divsearch" ID="btnAddConditions" Text="ثبت" OnClick="btnAddConditions_Click" CommandName="Search" />
                        </asp:PlaceHolder>
                        <div>
                        </div>
                    </div>
                    <asp:GridView ID="grdPeriorityList" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="RowNum" OnRowCommand="grdPeriorityList_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNum" HeaderText="اولویت" />
                            <asp:BoundField DataField="URL" HeaderText="مسیر" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField runat="server" ID="hfRowNum" Value='<%# Eval("RowNum")%>' />
                                    <asp:ImageButton ID="btnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("RowNum")%>' Width="15px" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>
                </div>
                <asp:Button ID="btnInsert" runat="server" OnClick="btnInsert_Click" ValidationGroup="vgRelated" Text="ذخیره اطلاعات" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
