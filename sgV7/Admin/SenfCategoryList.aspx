<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfCategoryList.aspx.cs" Inherits="Admin_SenfCategoryList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function OpenMenu(Id, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=SenfSettingAdd.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdSenfList.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdSenfList.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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

        function ShowMsg(Msg) {
            alert(Msg);
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
        <table class="Search">
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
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
        <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
            <Triggers>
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
                <asp:Label ID="lblCode" runat="server" Text="کدزیرگروه موردنظر خود را وارید نمایید"></asp:Label>
                <asp:TextBox ID="txtSubGroupId" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvCode" ForeColor="Red" ControlToValidate="txtSubGroupId" ValidationGroup="vAddToList" runat="server"
                    ErrorMessage="*"></asp:RequiredFieldValidator>
                <asp:Button ID="btnAddToList" OnClick="btnAddToList_Click" runat="server" Text="افزودن به لیست" ValidationGroup="vAddToList" />
                <asp:GridView ID="grdSenfList" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                    DataKeyNames="Id" OnPageIndexChanging="grdSenfList_PageIndexChanging" OnRowCommand="grdSenfList_RowCommand" OnRowDataBound="grdSenfList_RowDataBound">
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
                        <asp:BoundField DataField="" HeaderText="ردیف" />
                        <asp:BoundField DataField="Title" HeaderText="نوع آگهی" />
                        <asp:BoundField DataField="CType" HeaderText="نوع" />
                        <asp:CheckBoxField DataField="Visible" ReadOnly="true" HeaderText="نمایش" />
                        <asp:TemplateField HeaderText="مسیر">
                            <ItemTemplate>
                                <asp:HyperLink ID="hfUrl" runat="server" CssClass="urll" Text=""></asp:HyperLink>
                                <asp:Button runat="server" ID="copylink" Text="کپی لینک" OnClientClick="copyToClipboard(this.id);" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                    Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
                                <asp:ImageButton ID="btnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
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

            // Remove it from the body
            document.body.removeChild(aux);
        }
    </script>
</asp:content>

