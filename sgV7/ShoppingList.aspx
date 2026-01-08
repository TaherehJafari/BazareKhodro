<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ShoppingList.aspx.cs" Inherits="ShoppingList" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ShoppingList.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        function OpenFactor(Idb) {
            var Id = $("#" + Idb.toString().replace("btbOrderLine", "hdOrderLine")).val();
            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:300px;padding: 10px; name="I1" src=Factor.aspx?Id=' + Id + '></iframe>');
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
        .ui-dialog{
            width:70% !important;
            right:15%;
        }
        @media(max-width:768px){
            .ui-dialog{
            width:100% !important;
            right:0% !important;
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
                <div class="search col-md-12 col-sm-12 col-xs-12 noPad">
                    <div class="searchinput">
                        <span>کد پیگیری:</span>
                        <asp:TextBox ID="txtTrackingCode" Style="width: 200px" runat="server" CssClass="searchinnput"></asp:TextBox>
                    </div>
                    <div class="serachbtn">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </div>
                </div>
                <div class="scroll-wrapper col-md-12 col-sm-12 col-xs-12 noPad">
                    <asp:GridView ID="grdProductOrder" CssClass="GridStyle table table-bordered" runat="server" AllowPaging="True"
                        PagerSettings-Visible="false" Width="100%" AutoGenerateColumns="False"
                        DataKeyNames="Id,IsRead" CellPadding="4" GridLines="None" OnRowCommand="grdProductOrder_RowCommand" OnPageIndexChanging="grdProductOrder_PageIndexChanging">
                        <AlternatingRowStyle />
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="TrackingCode" HeaderText="کد پیگیری" />
                            <asp:BoundField DataField="SendDate" HeaderText="تاریخ سفارش" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ ثبت" />
                            <asp:TemplateField HeaderText="لیست سفارش">
                                <ItemTemplate>
                                    <%-- <input id="btbOrderLine" type="button" class="detail" style="background-image:url(Themes/Public/shop/images/factor.png);text-align:center;width:24px;height:24px;" runat="server"  onclick="OpenFactor(this.id);"  value="" />
                                    --%>
                                    <a class="detail" title="لیست سفارش" style="background-image: url(Themes/Public/Paging/images/list.png); text-align: center; width: 24px; height: 24px; padding: 12px; background-repeat: no-repeat; background-position: center center;float: right;margin-bottom:5px"
                                        href='<%# "ShoppingListInfo.aspx?&Id="+ SettingSite.Encrypt(Eval("Id").ToString()) %>'></a>

                                    <asp:HiddenField ID="hdOrderLine" runat="server" Value='<%#  SettingSite.Encrypt(Eval("Id").ToString()) %>' />

                                    <input id="btbOrderLine" type="button" title="فاکتور خرید" visible='<%# Convert.ToInt16(Eval("IsPayment")) >= 1 %>'
                                        class="detail" style="background-image: url(Themes/Public/Paging/images/factor.png); text-align: center; width: 24px; height: 24px; border: none;" runat="server" onclick="OpenFactor(this.id);" value="" />
                                </ItemTemplate>
                            </asp:TemplateField>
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
                <div class="footer-data">
                    <asp:PlaceHolder ID="Pg" runat="server">
                        <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>


