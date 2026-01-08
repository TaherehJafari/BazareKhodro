<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ProductOrder.aspx.cs" Inherits="Admin_ProductOrder" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <title>سفارشات</title>

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <%--    <link href="../Themes/Public/Paging/datepicker/css/jquery-ui-1.8.14.css" rel="stylesheet" />--%>


    <style>
        .selectt > select {
            width: 200px !important;
        }
    </style>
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
        }
        function OpenFactor(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=Factor.aspx?Fac=2&Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenOrder(Id) {
            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=ProductOrderInfo.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }


        function OpenCustomer(Id) {



            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=Customer.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenPayment(Id) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=OrderPayment.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenFactor(Id) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=Factor.aspx?Fac=2&Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdProductOrder.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdProductOrder.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    <asp:Panel ID="Panel3" GroupingText="سفارشات" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>وضعیت پرداخت
                    </td>
                    <td colspan="5" dir="rtl" align="right" class="selectt">

                        <asp:DropDownList ID="drpStatus" runat="server"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>نام کاربر
                    </td>
                    <td>
                        <asp:TextBox ID="txtUserName" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>تاریخ سفارش
                    </td>
                    <td>
                        <asp:TextBox ID="txtSendDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>کد پیگیری
                    </td>
                    <td>
                        <asp:TextBox ID="txtTrackingCode" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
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
                    <asp:GridView ID="grdProductOrder" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" OnRowDataBound="grdProductOrder_RowDataBound"
                        DataKeyNames="Id,IsRead" OnPageIndexChanging="grdProductOrder_PageIndexChanging" OnRowCommand="grdProductOrder_RowCommand">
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
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ردیف">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="TrackingCode" HeaderText="کد پیگیری" />
                            <asp:BoundField DataField="Payment" HeaderText="وضعیت پرداخت" />
                            <asp:TemplateField HeaderText="قیمت کل">
                                <ItemTemplate>
                                    <%# SplitMoney(Eval("Price").ToString())%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="کاربر">
                                <ItemTemplate>
                                    <%# Eval("UserName")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SendDate" HeaderText="تاریخ سفارش" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ ثبت" />
                            <asp:TemplateField HeaderText="مشخصات خرید">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btbOrderLine" CommandName="Order" CommandArgument='<%# Eval("Id")%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/basket.png" Visible='<%#(bool)Check(41) %>'
                                        Width="17px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="سفارشات" ToolTip="سفارشات" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="فاکتور خرید">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnFactor" CommandName="Factor" runat="server" ImageUrl="~/Themes/Public/img/factor.png"
                                        Width="15px" Height="15px" ToolTip="فاکتور خرید" CommandArgument='<%# Eval("Id")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                        <PagerStyle CssClass="FooterGrid" />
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
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">
        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {
            // حالت پیشفرض
            $('#<%=txtSendDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',
            });
        });
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false
                , width: 800,
                close: function (event, ui) {
                    RefreshPage();

                },
                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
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
</asp:content>
