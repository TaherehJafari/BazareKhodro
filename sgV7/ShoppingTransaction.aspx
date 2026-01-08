<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShoppingTransaction.aspx.cs" Inherits="ShoppingTransaction" %>


<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <style>
        .shopping-list {
            margin-top: 20px;
            margin-bottom: 20px;
            background: #f7f7f7;
            padding: 20px;
            border: 1px solid #e2e2e2;
            border-radius: 8px;
        }
        .HeadGrid{
                background: #42a7ce;
                color: #fff;
        }
        .HeadGrid th{
            padding:5px;
        }
        .ShoppingList-pg table tr td{
            padding:5px;
            text-align:center;
            font-size: 13px;
        }
        .ShoppingList-pg table{
            border: 1px solid #c1c1c1;
        }
    </style>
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
                            <asp:GridView ID="grdShopUser" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                DataKeyNames="Id" OnPageIndexChanging="grdShopUser_PageIndexChanging">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                    <asp:TemplateField>
                                        <HeaderTemplate>قیمت</HeaderTemplate>
                                        <ItemTemplate>
                                            <%# SplitMoney(Eval("Price").ToString())%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DescriptionPayment" HeaderText="توضیحات پرداخت" />
                                    <asp:TemplateField>
                                        <HeaderTemplate>افزایش/کاهش</HeaderTemplate>
                                        <ItemTemplate>
                                            <i runat="server" class="fas fa-minus" visible='<%# Convert.ToBoolean(Eval("TypeOfIncrease"))==false%>'></i>
                                            <i runat="server" class="fas fa-plus" visible='<%# Convert.ToBoolean(Eval("TypeOfIncrease"))==true%>'></i>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="PayStatus" HeaderText="وضعیت پرداخت" />
                                    <asp:BoundField DataField="Description" HeaderText="توضیحات" />
                                </Columns>
                                <EmptyDataTemplate>
                                    تاکنون هیچ اطلاعاتی ثبت نشده است                       
                                </EmptyDataTemplate>
                                <HeaderStyle CssClass="HeadGrid" />
                                <PagerSettings Position="TopAndBottom" />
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
