<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ProductOffDetailAdd.aspx.cs" Inherits="Admin_ProductOffDetailAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .showinindex label {
            color: #333;
            float: right;
        }

        .showinindex input {
            float: right;
            margin-left: 5px;
        }
    </style>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <%--<script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    
      $('<%=input:checkbox %>').find("input:hidden[Id*=hfProductCnt]").each(function ()
             $('#<%=treeList.ClientID %>').find("input:hidden[Id*=hfProductCnt]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <%--<script src="../Themes/Admintheme/Js/jquery.min.js"></script>
<script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>--%>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>

    <title></title>


    <script type="text/javascript">

        function OpenProductOff(OId, CId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=ProductOffCustomAdd.aspx?offId=' + OId + '&IdCategories=' + CId + '></iframe>');
            $("#Add").dialog('open');
        }

        function SuccessSubmit() {
            alert(Msg);
            // window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdProduct.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>

    <div id="Add" style="overflow: none; display: none"></div>

    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">

        <ContentTemplate>

            <div class="Clear">
                <div class="divRight" style="width: 100%;">
                    <div class="DivFieldSection">


                        <asp:RadioButtonList runat="server" ID="rblType" OnSelectedIndexChanged="rblType_SelectedIndexChanged" AutoPostBack="true" RepeatDirection="Horizontal" Width="40%" CssClass="productoffdt">
                            <asp:ListItem Text="افزودن محصول" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="نمایش محصولات دارای تخفیف" Value="2"></asp:ListItem>
                        </asp:RadioButtonList>
                        <%--            OnCommandColumnButtonInitialize="treeList_CommandColumnButtonInitialize"--%>
                        <asp:Panel ID="pnlGroup" runat="server" GroupingText=" " Style="direction: rtl">
                            <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" AutoGenerateServiceColumns="True" CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" DataCacheMode="Enabled" KeyFieldName="Id" ParentFieldName="IdParent" RightToLeft="True"
                                OnHtmlRowPrepared="treeList_HtmlRowPrepared"
                                SettingsPager-AlwaysShowPager="True" SettingsPager-NumericButtonCount="50" Theme="Aqua" Width="100%">
                                <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                                    <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                                    </LoadingPanel>
                                </Images>
                                <SettingsLoadingPanel ImagePosition="Top" />
                                <Settings GridLines="Both" />
                                <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
                                <ClientSideEvents />
                                <Columns>

                                    <%--<dx:TreeListTextColumn Caption="Check "  CellStyle-HorizontalAlign="Right" FieldName="Check" HeaderStyle-HorizontalAlign="Center" Visible="false" VisibleIndex="0">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <cellstyle horizontalalign="Right">
                                    </cellstyle>
                                </dx:TreeListTextColumn>--%>

                                    <dx:TreeListTextColumn Caption="عنوان " CellStyle-HorizontalAlign="Right" FieldName="Title" HeaderStyle-HorizontalAlign="Center" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dx:TreeListTextColumn>
                                    <dx:TreeListDataColumn VisibleIndex="5" FieldName="Add" Caption=" ">
                                        <DataCellTemplate>
                                            <asp:ImageButton ID="btnSelectProduct" CommandName="EditRow" OnClientClick='<%# "OpenProductOff("+Request["Id"].ToString()+","+Eval("Id")+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                                Width="15px" Height="15px"
                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ثبت تخفیف" ToolTip="ثبت تخفیف" />
                                            <%-- <input id="btnSelectProduct" type="button" class="detail" style="background-image:url(Themes/Admintheme/Image/Grid/plus.png);text-align:center;width:24px;height:24px;" runat="server"  onclick='<%# "OpenProductOff("+Request["Id"].ToString()+","+Eval("Id")+")" %>'  value="" />  --%>
                                        </DataCellTemplate>
                                    </dx:TreeListDataColumn>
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
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditIncrementImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditIncrementImagePressed_Aqua" />
                                    </SpinEditIncrement>
                                    <SpinEditDecrement>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditDecrementImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditDecrementImagePressed_Aqua" />
                                    </SpinEditDecrement>
                                    <SpinEditLargeIncrement>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeIncImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditLargeIncImagePressed_Aqua" />
                                    </SpinEditLargeIncrement>
                                    <SpinEditLargeDecrement>
                                        <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeDecImageHover_Aqua" PressedCssClass="dxEditors_edtSpinEditLargeDecImagePressed_Aqua" />
                                    </SpinEditLargeDecrement>
                                </ImagesEditors>
                                <SettingsPager AlwaysShowPager="True" NumericButtonCount="50">
                                </SettingsPager>
                                <SettingsCustomizationWindow Enabled="True" />
                                <SettingsSelection Enabled="True" Recursive="true" />
                            </dx:ASPxTreeList>
                        </asp:Panel>


                        <asp:Panel ID="PnlProduct" GroupingText="محصولات" Style="direction: rtl; font-family: Tahoma" Visible="false" runat="server">
                            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                                <table class="Search">
                                    <tr>
                                        <td>عنوان
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTitle" Style="width: 220px" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr runat="server" id="trShowIndex">
                                        <td>نمایش در صفحه اصلی
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chShowIndex" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
                                <div class="DivFieldSection">

                                    <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                                        data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                                        ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="Panel3" GroupingText=" " Style="direction: rtl; text-align: center !important;" runat="server" CssClass="table-data">

                                <asp:GridView ID="grdProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                    DataKeyNames="Id,CategoryId" OnPageIndexChanging="grdProduct_PageIndexChanging">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="15%" ItemStyle-CssClass="showinindex">
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                        </td>
                                                        <%-- <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>--%>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbDelete" CssClass="showinindex" Text="نمایش در صفحه اصلی" runat="server" Checked='<%# Eval("IsChecked").ToString()=="1" %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                        <asp:BoundField DataField="CategoryTitle" HeaderText="گروه محصول" />
                                        <asp:BoundField DataField="Title" HeaderText="عنوان" />
                                        <asp:TemplateField HeaderText="قیمت">
                                            <ItemTemplate>
                                                <%-- <input type="checkbox" name="chbDelete" id="chbDelete"  value = '<%# Eval("Id") %>' />--%>
                                                <asp:Label ID="lbl" runat="server" Text='<%# Eval("Price") + "" + Eval("priceType")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />--%>
                                        <%--  <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />--%>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        تاکنون هیچ اطلاعاتی ثبت نشده است
                                    </EmptyDataTemplate>
                                    <HeaderStyle CssClass="HeadGrid" />
                                    <PagerSettings Position="TopAndBottom" />
                                </asp:GridView>

                                <asp:HiddenField runat="server" ID="hfPageIndex" />

                                <div class="footer-data">
                                    <asp:PlaceHolder ID="Pg" runat="server">
                                        <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                                    </asp:PlaceHolder>
                                </div>


                                <div>
                                    <asp:Button ID="BtnConfirm" CssClass="Submit" runat="server" Text="ثبت" OnClick="BtnConfirm_Click" />
                                    <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
                                </div>

                            </asp:Panel>

                        </asp:Panel>

                    </div>
                </div>
            </div>
            <br />

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnsubmit" />
            <asp:PostBackTrigger ControlID="btnRefresh" />
            <asp:PostBackTrigger ControlID="BtnConfirm" />
        </Triggers>
    </asp:UpdatePanel>


    <script type="text/javascript">
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                width: 800,
                modal: true

            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 800,
                    modal: true


                });
            }
        }
    </script>


</asp:Content>



