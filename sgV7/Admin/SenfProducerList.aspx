<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfProducerList.aspx.cs" Inherits="Admin_SenfProducerList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <title>تامین کنندگان کالا</title>
    <script type="text/javascript">
        function OpenMenu(Id, Type, IsImage) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload="setIframeHeight(this.id)" style="border:1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=SenfProducerAdd.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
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
            $('#<%=grdProducerList.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdProducerList.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel3" GroupingText="تامین کنندگان کالا" Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td>وضعیت
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Value="" Text="همه موارد"></asp:ListItem>
                            <asp:ListItem Value="1" Text="تایید شده"></asp:ListItem>
                            <asp:ListItem Value="0" Text="تایید نشده"></asp:ListItem>
                            <asp:ListItem Value="2" Selected="True" Text="درحال بررسی"></asp:ListItem>
                            <asp:ListItem Value="3" Text="ویرایش شده"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>نام فروشگاه
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                    </td>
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
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value="" data-toggle="tooltip"
                    data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
        <div id="Add" style="overflow: none; display: none">
        </div>
        <asp:Panel ID="Panel2" GroupingText="" Style="direction: rtl; background-color: white" runat="server">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    <asp:GridView ID="grdProducerList" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdProducerList_PageIndexChanging" OnRowCommand="grdProducerList_RowCommand">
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
                            <asp:BoundField DataField="UserName" HeaderText="نام کاربری" />
                            <asp:BoundField DataField="Title" HeaderText="نام فروشگاه" />
                            <asp:BoundField DataField="Manager" HeaderText="مدیر فروشگاه" />
                            <asp:BoundField DataField="ProvienceName" HeaderText="استان" />
                            <asp:BoundField DataField="CityName" HeaderText="شهر" />
                            <asp:BoundField DataField="CatTitle" HeaderText="گروه" />
                            <asp:TemplateField HeaderText="وضعیت">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblStatus" Text='<%# GetStatus(Convert.ToInt32(Eval("Status"))) %>' ></asp:Label>
                                    <asp:HiddenField Id="hfMobile" Value='<%# Eval("Mobile")%>' runat="server" ></asp:HiddenField>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgAccept" OnClientClick="javascript:return ConfirmMessageOfGrid(this)"
                                        CommandName="AcceptRow" ImageUrl="~/Themes/Public/img/true.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تایید تامین کننده" ToolTip="تایید تامین کننده"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="imgDeny" OnClientClick="javascript:return DenyMessageOfGrid(this)"
                                        CommandName="DenyRow" ImageUrl="~/Themes/Public/img/no.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="رد تامین کننده" ToolTip="رد تامین کننده"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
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

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
    </script>
</asp:Content>

