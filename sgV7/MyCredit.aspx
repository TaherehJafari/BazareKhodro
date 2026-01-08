<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="MyCredit.aspx.cs" Inherits="MyCredit" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/MyCredit.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div id="Add" style="display: none">
    </div>
    <div class="MyCredit-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad MyCredit">
            <asp:Label ID="lblalert" runat="server" Font-Size="9pt" ForeColor="red"></asp:Label>
            <asp:Panel ID="Panel1" runat="server" CssClass="col-md-12 col-sm-12 col-xs-12 noPad">
                <div class="search col-md-12 col-sm-12 col-xs-12 noPad">
                    <div class="form-group form-inline col-md-4 col-sm-4 col-xs-12">
                        <span>واریز از تاریخ:
                    </span>
                        <asp:TextBox ID="txtStartDateCredit" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group form-inline col-md-3 col-sm-4 col-xs-12">
                        <span>تا تاریخ:
                    </span>
                        <asp:TextBox ID="txtEndDateCredit" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group col-md-3 col-sm-4 col-xs-12">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </div>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper">
                    <asp:GridView ID="grdCredit" CssClass="GridStyle" runat="server" AllowPaging="True"
                        PagerSettings-Visible="false" Width="100%" AutoGenerateColumns="False"
                        DataKeyNames="Id" CellPadding="4" GridLines="None" Style="background: #fff">
                        <AlternatingRowStyle />
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Price" HeaderText="مبلغ" />
                            <asp:BoundField DataField="PaymntDate" HeaderText="تاریخ واریز" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ ثبت" />
                            <asp:BoundField DataField="TypeDesc" HeaderText="نوع اعتبار" />
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <FooterStyle />
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />

                        <PagerStyle CssClass="FooterGrid"></PagerStyle>
                        <RowStyle />
                        <SelectedRowStyle />
                        <SortedAscendingCellStyle />
                        <SortedAscendingHeaderStyle />
                        <SortedDescendingCellStyle />
                        <SortedDescendingHeaderStyle />
                    </asp:GridView>
                </div>
                <div class="footer-data col-md-12 col-sm-12 col-xs-12 noPad">
                    <asp:PlaceHolder ID="Pg" runat="server">
                        <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                </div>
            </asp:Panel>
            <asp:Panel runat="server" ID="pnlCreditDetail" GroupingText="خلاصه حساب کاربر" CssClass="usershop col-md-12 col-sm-12 col-xs-12 noPad">
                <div class="usershopdiv col-md-12 col-sm-12 col-xs-12 noPad">
                    <span class="usershoptt">مجموع اعتبار در سیستم
                    </span>
                    <asp:Label runat="server" ID="lblAllCredit"></asp:Label>
                </div>
                <div class="usershopdiv col-md-12 col-sm-12 col-xs-12 noPad">
                    <span class="usershoptt">مجموع واریز
                    </span>
                    <asp:Label runat="server" ID="lblAllPayment"></asp:Label>
                </div>
                <div class="usershopdiv col-md-12 col-sm-12 col-xs-12 noPad">
                    <span class="usershoptt">مانده واریز نشده
                    </span>
                    <asp:Label runat="server" ID="LblNoPaymnt"></asp:Label>
                </div>
            </asp:Panel>
        </div>
    </div>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">

        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {

            $('#<%=txtStartDateCredit.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });

            $('#<%=txtEndDateCredit.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
        });
    </script>
</asp:Content>


