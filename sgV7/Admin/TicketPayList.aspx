<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="TicketPayList.aspx.cs" Inherits="Admin_TicketPayList" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>تیکت ها</title>
    <script src="../Themes/Admin/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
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

        function OnlyRefresh() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdPayList.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdPayList.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
        runat="server">
        <table class="Search">
            <tr>
                <td>عنوان
                </td>
                <td>
                    <asp:TextBox ID="txtTitle" Style="width: 220px" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>دسته بندی
                </td>
                <td>
                    <asp:DropDownList ID="drpCategory" runat="server"
                        Font-Names="Tahoma"
                        Style="width: 200px">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>وضعیت : 
                </td>
                <td>
                    <asp:DropDownList ID="drpStatus" runat="server" Font-Names="Tahoma" Style="width: 200px">
                        <asp:ListItem Selected="True" Value="-1">همه تیکت ها</asp:ListItem>
                        <asp:ListItem Value="1">بررسی شده</asp:ListItem>
                        <asp:ListItem Value="0">بررسی نشده</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="Panel3" GroupingText="تیکت ها" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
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
                    <asp:GridView ID="grdPayList" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id"
                        OnPageIndexChanging="grdPayList_PageIndexChanging" OnRowCommand="grdPayList_RowCommand" OnRowDataBound="grdPayList_RowDataBound">
                        <Columns>
                            <asp:TemplateField Visible="false" ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" Visible='<%#(bool)Check(1) %>' CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="UserName" HeaderText="نام کاربری" />
                            <asp:BoundField DataField="FullName" HeaderText="نام و نام خانوادگی" />
                            <asp:BoundField DataField="Price" HeaderText="مبلغ پرداختی" />
                            <asp:TemplateField HeaderText="تاریخ پرداخت" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPayDate" runat="server" Font-Names="Tahoma" ViewStateMode="Enabled" EnableViewState="true"
                                        Text='<%# Function.ConvertToShamsi(Convert.ToDateTime(Eval("PayDateTime").ToString()))%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ساعت پرداخت" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPayDate" runat="server" Font-Names="Tahoma" ViewStateMode="Enabled" EnableViewState="true"
                                        Text='<%# Convert.ToDateTime(Eval("PayDateTime").ToString()).ToString("HH:mm:ss")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="BankName" HeaderText="بانک" />
                            <asp:BoundField DataField="Subject" HeaderText="موضوع" />
                            <asp:TemplateField HeaderText="ایجاد کننده" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblUser" runat="server" Font-Names="Tahoma" ViewStateMode="Enabled" EnableViewState="true"
                                        Text='<%#Eval("Name")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:BoundField DataField="CreateDate" HeaderText="تاریخ" />--%>
                            <asp:TemplateField Visible="false">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdId" runat="server" Value='<%# Eval("Id")%>' />
                                    <asp:HiddenField ID="hdvisible" runat="server" Value='<%#Eval("TickStatus")%>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" Visible='<%#(bool)Check(1) %>' />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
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
                autoOpen: false
                , width: 800,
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