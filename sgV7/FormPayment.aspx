<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FormPayment.aspx.cs" Inherits="FormPayment" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ShoppingList.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        function OpenPaymentForm(FormId, FormBuilderinfoId, PaymentId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:400px;padding: 10px; name="I1" src=FormPaymentDetail.aspx?FormId=' + FormId + '&FormBuilderinfoId=' + FormBuilderinfoId + '&PaymentId=' + PaymentId + '></iframe>');
            $("#Add").dialog('open');
        }
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false
            ,
                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    modal: true
                });
            }
        }
    </script>
    <style>
        .ui-dialog {
            width: 70% !important;
            right: 15%;
        }

        @media(max-width:768px) {
            .ui-dialog {
                width: 100% !important;
                right: 0% !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <div class="ShoppingList-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad shopping-list">
            <asp:Panel ID="Panel1" runat="server">
                <div class="scroll-wrapper col-md-12 col-sm-12 col-xs-12 noPad">

                    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
                    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                        <Triggers>
                        </Triggers>
                        <ContentTemplate>

                            <asp:GridView ID="grdForm" CssClass="GridStyle table table-bordered" runat="server" AllowPaging="True"
                                PagerSettings-Visible="false" Width="100%" AutoGenerateColumns="False"
                                DataKeyNames="Id,FBId,formbuilderId" CellPadding="4" GridLines="None" OnRowCommand="grdForm_RowCommand" OnPageIndexChanging="grdForm_PageIndexChanging">
                                <AlternatingRowStyle />
                                <Columns>
                                    <asp:BoundField DataField="Date" HeaderText="تاریخ" SortExpression="RowNumber" />
                                    <asp:BoundField DataField="PayStatusDes" HeaderText="وضعیت پرداخت" />
                                    <asp:BoundField DataField="Price" HeaderText="مبلغ واریز" />
                                    <asp:BoundField DataField="TrackingBank" HeaderText="کد پیگیری" />
                                    <asp:BoundField DataField="DescriptionPayment" HeaderText="توضیحات" />
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Repeater runat="server" ID="rpfield">
                                                <ItemTemplate>
                                                    <div>تاریخ: <%# Eval("Date")%></div>
                                                    <div>وضعیت پرداخت: <%# Eval("PayStatusDescription")%></div>
                                                    <div>مبلغ واریز :<%# Eval("Price")%></div>
                                                    <div>کد پیگیری : <%#Eval("TrackingBank") %></div>
                                                    <div>توضیحات :<%# Eval("DescriptionPayment")%></div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                            <asp:ImageButton ID="btnEdit" CommandName="FormRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Payment.png"
                                                Visible='<%# (Eval("PayStatus").ToString() != "1")?true:false%>' Width="15px" Height="15px" ToolTip=" پرداخت مجدد" AlternateText="پرداخت مجدد" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    تاکنون هیچ اطلاعاتی ثبت نشده است
                                </EmptyDataTemplate>
                                <FooterStyle />
                                <HeaderStyle CssClass="HeadGrid" BackColor="#1a68c4" ForeColor="#ffffff" />
                                <PagerSettings Position="TopAndBottom" />
                                <PagerStyle CssClass="FooterGrid"></PagerStyle>
                                <RowStyle />
                                <SelectedRowStyle />
                                <SortedAscendingCellStyle />
                                <SortedAscendingHeaderStyle />
                                <SortedDescendingCellStyle />
                                <SortedDescendingHeaderStyle />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <div class="footer-data">
                    <asp:PlaceHolder ID="Pg" runat="server">
                        <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>