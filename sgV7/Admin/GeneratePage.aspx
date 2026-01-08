<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="GeneratePage.aspx.cs"  Inherits="Admin_GeneratePage" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script language="javascript">
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
        function OpenMenu(Id, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=GeneratePageEdit.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdGenerated.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdGenerated.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                    return true;
                else
                    return false;
            }
        }
        function success(msg) {
            alert(msg)
        }
    </script>
    <style>
        label {
            color: #000 !important;
        }

        .dxeButtonEdit.combodevex {
            float: right !important;
        }

        body {
            font-family: B Yekan,Yekan !important;
            font-size: 13px;
            font-weight: normal;
        }

        .product_titlesearch {
            background: #297395;
            margin-top: 10px;
            padding: 0 5px;
            font-size: 18px;
        }

        .CategoryTypeLiteralDiv_ch {
            background: white;
            color: #000;
        }

        .divsearch {
            float: right;
        }

        .urll {
            color: #fff;
            float: right;
            font-size: 13px;
            padding: 10px;
            border: solid 1px;
            border-radius: 5px;
            box-shadow: 0 0 2px 0px #fff;
            background: #C0282F;
            margin-right: 10px;
        }

        .CategoryTypeLiteralDiv_ch tr {
            float: right;
            width: auto;
            min-width: 25%;
        }

        .CategoryTypeLiteralDiv_ch {
            width: 100%;
        }

        .divsearch {
            background: #0078ae url("../Module/images/ui-bg_glass_45_0078ae_1x400.png") repeat-x scroll 50% 50%;
            border: 1px solid #77d5f7;
            border-radius: 5px;
            color: #ffffff;
            cursor: pointer;
            font-family: B Yekan,Yekan !important;
            font-size: 13px;
            font-weight: normal;
            line-height: 1.9;
            margin: 0.5em 0.4em 0.5em 0;
            padding: 1px 10px;
            width: 75px;
        }

        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }

        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border: solid 0 !important;
        }

        .dx {
            float: right;
            width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }

        .dxeButtonEdit td.dxic {
            padding: 5px 2px 5px 1px !important;
        }

        .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
            border: none !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <div>
            <div style="float: right; width: 100%;">
                <span style="float: right; margin-left: 10px; color: #fff; font-family: B Yekan,Yekan !important; font-weight: normal; font-size: 18px;">دسته</span>
                <dx:ASPxComboBox ID="drpCategory" Width="320px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" AutoPostBack="true"></dx:ASPxComboBox>
            </div>
             <div style="float: right; width: 100%;padding-top: 11px">
                  <asp:CheckBox ID="chShowInSiteMap" runat="server" style="float:right"/>
                  <span style="float: right; margin-left: 10px; color: #fff; font-family: B Yekan,Yekan !important; font-weight: normal; font-size: 18px;padding-right: 10px">نمایش فید داینامیک در سایت مپ</span>
                
              </div>
            <div>
                <asp:PlaceHolder ID="plcSearch" runat="server" Visible="false">
                    <div runat="server" id="dvUrl" style="padding: 40px;">
                        <asp:Label runat="server" ID="lblUrl" CssClass="urll"></asp:Label>
                        <br />
                        <br />
                        <span style="color: #FCDA31; float: right; direction: rtl; margin: 10px;">کاربر گرامی لینک فوق را کپی و در مکان موردنظر استفاده نمائید.</span>
                        <input type="button" class="divsearch" value="کپی لینک" onclick="copyToClipboard(this.id);" />
                    </div>
                    <asp:Repeater ID="repProductDetail" runat="server" OnItemDataBound="repProductDetail_ItemDataBound" >
                        <HeaderTemplate>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="CategoryTypeLiteralDiv" style="float: right; width: 100%; color: #fff; text-align: right; direction: rtl;">
                                
                                <div class="product_titlesearch">
                                    <asp:CheckBox runat="server" ID="chbOneValue" Visible="false" />
                                      <asp:RadioButton runat="server" ID="chSelectForDynamic"  />
                                    <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title").ToString() %>'></asp:Label>
                                </div>
                                <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                <asp:CheckBoxList CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chboxValueList" Visible="false"></asp:CheckBoxList>
                                <asp:DropDownList CssClass="form-control" runat="server" ID="drpValueList" Visible="false"></asp:DropDownList>
                              
                                <div class="details">
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Button runat="server" CssClass="divsearch" ID="btnsearch" Text="ثبت" OnClick="btnsearch_Click" CommandName="Search" />
                </asp:PlaceHolder>
                <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
                    <div class="DivFieldSection">
                        <asp:ImageButton ID="btnAdd" OnClientClick="OpenMenu(0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                            data-toggle="tooltip" data-original-title="Default tooltip" Visible="false" AlternateText="جدید" ToolTip="جدید"
                            runat="server" />
                        <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                            ImageUrl="~/Themes/Admintheme/Image/Refresh.png" AlternateText="به روز رسانی"
                            data-toggle="tooltip" data-original-title="Default tooltip" ToolTip="به روز رسانی" runat="server" />
                        <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=""
                            data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                    </div>
                </asp:Panel>
                <div id="Add" style="overflow: none; display: none">
                </div>
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; background-color: white" runat="server">
                    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                        </Triggers>
                        <ContentTemplate>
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
                            <asp:GridView ID="grdGenerated" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                DataKeyNames="Id" OnPageIndexChanging="grdGenerated_PageIndexChanging" OnRowCommand="grdGenerated_RowCommand" OnRowDataBound="grdGenerated_RowDataBound">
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
                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" />
                                    <asp:BoundField DataField="PageTitle" HeaderText="عنوان صفحه" />
                                    <asp:TemplateField HeaderText="مسیر">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hfUrl" Value='<%# Eval("GeneratedUrl")%>' runat="server" />
                                            <asp:HyperLink ID="hpUrl" runat="server" CssClass="urll" Text=""></asp:HyperLink>
                                            <asp:Button runat="server" ID="copylink" Text="کپی لینک" OnClientClick="copyToClipboard(this.id);" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                                Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
                                            <asp:ImageButton ID="ImageButton1" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    تاکنون هیچ اطلاعاتی ثبت نشده است
                                </EmptyDataTemplate>
                                <HeaderStyle CssClass="HeadGrid" />
                                <PagerSettings Position="TopAndBottom" />
                            </asp:GridView>
                            <div class="footer-data">
                                <asp:PlaceHolder ID="Pg" runat="server">
                                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                                </asp:PlaceHolder>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </div>
        </div>
    </div>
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
        function copyToClipboard(Id) {
            var aux = document.createElement("input");
            aux.setAttribute("value", $("#" + Id).prev(".urll").attr('href'));
            document.body.appendChild(aux);
            aux.select();
            document.execCommand("copy");

            document.body.removeChild(aux);
        }
    </script>
</asp:Content>

