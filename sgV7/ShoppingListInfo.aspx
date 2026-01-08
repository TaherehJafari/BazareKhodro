<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShoppingListInfo.aspx.cs" Inherits="Admin_ShoppingListInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/shoppinglistinfo.css")%>' rel="stylesheet" />
    <div class="ShoppingListInfo-pg container fullPage mtb-20">
        <asp:Panel ID="PnlSabadkala" runat="server" GroupingText="سبد خرید" CssClass="shopbasketl col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper">
            <asp:GridView ID="GridViewBasket" runat="server" AutoGenerateColumns="False"
                Width="100%" Style="margin: auto"
                ShowFooter="True" GridLines="None"
                BorderColor="#f0f1f2"
                BorderStyle="solid" BorderWidth="1px" CssClass="alldata" OnRowDataBound="GridViewBasket_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="عنوان">
                        <ItemStyle />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="فی محصول">
                        <ItemTemplate>
                            <asp:Label ID="lblPrice" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                ForeColor="red" Text='<%# SplitMoney(Eval("productPrice").ToString()) %>'></asp:Label>
                            <%#Eval("productPrice").ToString()!="" ? Eval("priceType"):"-" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Quantity" HeaderText="تعداد">
                        <ItemStyle />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="قیمت">
                        <ItemTemplate>
                            <asp:Label ID="LabelPriceRed" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                ForeColor="red" Text='<%# SplitMoney(Eval("Price").ToString()) %>'></asp:Label>
                            <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                        </ItemTemplate>
                        <ItemStyle VerticalAlign="Middle" />

                        <FooterTemplate>
                            قیمت کل:  
                                            <asp:Label ID="LblAllPrice" runat="server" Text="" ForeColor="Red"></asp:Label>
                            <%#Eval("priceType")%>
                        </FooterTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="OrderLineId" HeaderText="OrderLineId"
                        Visible="False" />
                    <asp:BoundField DataField="OrderTypeDesc" HeaderText="نوع">
                        <ItemStyle />
                    </asp:BoundField>
                </Columns>
                <HeaderStyle Font-Size="14px" />
                <RowStyle BorderColor="#f0f1f2" BorderStyle="solid" BorderWidth="1px" />
               <%-- <EmptyDataTemplate>
                    <img src="images/me1.gif" />
                </EmptyDataTemplate>--%>
            </asp:GridView>
        </asp:Panel>
        <asp:PlaceHolder ID="PlcDownload" runat="server" Visible="false">
            <asp:Panel ID="Panel2" runat="server" GroupingText="دانلود" CssClass="download col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper">
                <asp:Repeater ID="rpDownload"
                    OnItemCommand="rpDownload_ItemCommand" runat="server">
                    <ItemTemplate>
                        <div class="download-rp" style="position: relative; min-height: 44px; padding: 5px">
                            <div style="display: inline-block; width: 80%;">
                                <%#  Eval("Title") %>
                            </div>
                            <div style="display: inline-block; width: 18%; top: 8px; text-align: left">
                                <asp:Button ID="btnDownload" runat="server" CssClass="dnlink btn btn-success" CommandName="Download" CommandArgument=' <%# Eval("FileName") %>' Text="دانلود" />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>
        </asp:PlaceHolder>
        <asp:Panel ID="PnlCustomer" runat="server" GroupingText="مشخصات خریدار" CssClass="customerinfo col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper">
            <asp:HiddenField ID="hfId" Visible="false" runat="server" />
            <div class="DivFieldsContainerSection">
                <div class="DivFieldSection">
                    <div class="Label">نام کاربری : </div>

                    <asp:Label ID="txtuser" NavigateUrl="#" runat="server"></asp:Label>
                </div>
            </div>
            <div class="Clear DivFieldsContainerSection">
                <div class="divRight" <%--style="width:350px"--%>>
                    <div class="DivFieldSection">
                        <div class="Label">نام :</div>
                        <asp:Label runat="server" ID="txtName" />
                    </div>
                </div>
            </div>
            <div class="Clear DivFieldsContainerSection">
                <div class="divRight" <%--style="width:350px"--%>>
                    <div class="DivFieldSection">
                        <div class="Label">نام خانوادگی :</div>
                        <asp:Label runat="server" ID="txtLastName" />
                    </div>
                </div>
            </div>
            <div class="Clear DivFieldsContainerSection">
                <div class="divRight" <%--style="width:350px"--%>>
                    <div class="DivFieldSection">
                        <div class="Label">موبایل : </div>
                        <asp:Label runat="server" ID="txtMobile" />
                    </div>
                </div>
            </div>
            <div class="Clear DivFieldsContainerSection">
                <div class="divRight" <%--style="width:350px"--%>>
                    <div class="DivFieldSection">
                        <div class="Label">تلفن :</div>
                        <asp:Label runat="server" ID="txtTell" />
                    </div>
                </div>
            </div>
            <div class="Clear DivFieldsContainerSection">
                <div class="divRight" <%--style="width:350px"--%>>
                    <div class="DivFieldSection">
                        <div class="Label">کد پستی :</div>
                        <asp:Label runat="server" ID="txtPostalCode" />
                    </div>
                </div>
            </div>
            <div class="Clear DivFieldsContainerSection">
                <div class="divRight" <%--style="width:600px"--%>>
                    <div class="DivFieldSection">
                        <div class="Label">آدرس : </div>
                        <asp:Label runat="server" ID="txtAdress" />
                    </div>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel1" runat="server" GroupingText="روش ارسال" CssClass="wayofsend col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper">
            <div class="wayofsendinner">
                <asp:GridView ID="grdTransfer" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" BorderWidth="0"
                    CssClass="table-data">
                    <Columns>
                        <asp:BoundField DataField="Title" HeaderText="عنوان" />
                        <asp:BoundField DataField="Description" HeaderText="توضیحات" />
                        <asp:TemplateField HeaderText="قیمت">
                            <ItemTemplate>
                                <asp:Label ID="LabelPriceRed" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                    ForeColor="red" Text='<%# SplitMoney(Eval("Price").ToString()) %>'></asp:Label>
                                <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnl" runat="server" GroupingText="روش پرداخت" CssClass="wayofpay col-md-12 col-sm-12 col-xs-12 noPad scroll-wrapper">
            <asp:Button runat="server" ID="btnPayment" Text="پرداخت" OnClick="btnPayment_Click" CssClass="paymenttbt" />
            <asp:GridView ID="grdOrderPayment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="MethodPayment" HeaderText="روش پرداخت" />
                    <asp:BoundField DataField="BankName" HeaderText="نام بانک" />
                    <asp:BoundField DataField="Date" HeaderText="تاریخ" />
                    <asp:TemplateField HeaderText="قیمت">
                        <ItemTemplate>
                            <asp:Label ID="LabelPriceRed" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                ForeColor="red" Text='<%# Eval("Price").ToString() %>'></asp:Label>
                            <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="paystatus" HeaderText="وضعیت پرداخت" />
                    <asp:TemplateField HeaderText="توضیحات پرداخت">
                        <ItemTemplate>
                              <asp:Label ID="lbldes" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                ForeColor="red" Text='<%# Eval("Description").ToString() %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    پرداختی جهت این سفارش ثبت نشده است
                </EmptyDataTemplate>
                <HeaderStyle CssClass="HeadGrid" />
                <PagerSettings Position="TopAndBottom" />
            </asp:GridView>
        </asp:Panel>
    </div>
</asp:Content>
