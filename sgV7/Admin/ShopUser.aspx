<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="ShopUser.aspx.cs" Inherits="Admin_ShopUserAdd" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <title>مشتریان</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function OpenOrder(Id, Type, IdForm) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderInfoDetail.aspx?Id=' + Id + '&Type=' + Type + '&IdParent=' + IdForm + ' ></iframe>');
            $("#Add").dialog('open');
        }
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdShopUser.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdShopUser.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="مشتریان" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>نام
                    </td>
                    <td>
                        <asp:TextBox ID="txtName" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>نام خانوادگی
                    </td>
                    <td>
                        <asp:TextBox ID="txtLastName" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>کاربر
                    </td>
                    <td>
                        <asp:TextBox ID="txtUserName" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>تلفن
                    </td>
                    <td>
                        <asp:TextBox ID="txtTell" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                 <tr>
                    <td>نحوه آشنایی
                    </td>
                    <td>
                            <asp:DropDownList ID="drpIntroductionMehthod" runat="server">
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
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','ShopUserAdd.aspx');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    <asp:GridView ID="grdShopUser" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,formBuilderInfoId,FormType,FormId" OnPageIndexChanging="grdShopUser_PageIndexChanging" OnRowCommand="grdShopUser_RowCommand">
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
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Visible='<%#(bool)Check(1) %>'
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
                            <asp:BoundField DataField="Name" HeaderText="نام" />
                            <asp:BoundField DataField="LastName" HeaderText="نام خانوادگی" />
                            <asp:BoundField DataField="UserName" HeaderText="کاربر" />
                            <asp:BoundField DataField="Tell" HeaderText="تلفن" />
                            <asp:BoundField DataField="CereatDate1" HeaderText="تاریخ ایجاد کاربر" />
                           <%--   <asp:BoundField DataField="credit" HeaderText="اعتبار کاربر" />--%>
                                <asp:TemplateField>
                                        <HeaderTemplate>اعتبار کاربر</HeaderTemplate>
                                        <ItemTemplate>
                                               <%# SplitMoney(Eval("credit").ToString())%>
                                        </ItemTemplate>
                                    </asp:TemplateField>     

                            <asp:CheckBoxField DataField="Active" HeaderText="فعال" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnSendTick" CommandName="sendTicket" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/mail_reply_all.png"
                                        Width="21px" Height="21px" CommandArgument='<%# Eval("Id")%>' Visible='<%#(bool)Check(30) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ارسال تیکت" ToolTip="ارسال تیکت" />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%#(bool)Check(2) %>' />
                                     <asp:ImageButton ID="btnshowForm" CommandName="ShowForm" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش فرم اطلاعات" ToolTip="ویرایش فرم اطلاعات"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%#(bool)Check(2) %>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="BtnReagentPercent" CommandName="ReagentPercent" runat="server" ImageUrl="~/Themes/Admintheme/Image/percent.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تعریف درصد معرف" ToolTip="تعریف درصد معرف"
                                        Visible='<%# (Convert.ToBoolean(Eval("IsReagent"))) &&((bool)Check(28))%>'  Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
                                    <asp:ImageButton ID="btnReagents" CommandName="Reagents" runat="server" ImageUrl="~/Themes/Admintheme/Image/listuser.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="لیست معرف ها" ToolTip="لیست معرف ها"
                                         Visible='<%# (Convert.ToBoolean(Eval("IsReagent")))&&((bool)Check(57)) %>' Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
                                    <asp:ImageButton ID="btnTransactionRow" CommandName="TransactionRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/transaction.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تراکنش ها" ToolTip="تراکنش ها"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>'  Visible='<%#(bool)Check(29) %>' />
                                    <asp:ImageButton ID="btnAdvertise" CommandName="UserAdvertises" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Advertise.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="آگهی های پیشنهادی" ToolTip="آگهی های پیشنهادی"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>'  Visible='<%#(bool)Check(102) %>' />
                                    <asp:ImageButton ID="btnLogin" CommandName="loginUserPanel" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Login2.png"  Visible='<%#(bool)Check(120) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ورود به پنل کابر" ToolTip="ورود به پنل کابر"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>'  />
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
        function OpenPage(url)
        {
            window.open(url); 
        }
</script>
</asp:content>
