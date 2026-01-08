<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Factor.aspx.cs" Inherits="Factor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Admin/Styles/Style_Factor.css" rel="stylesheet" type="text/css" />
    <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script>
        function printfunction() {
            window.print();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="Factor-pg container fullPage">
                <div class="headerFactor col-md-12 col-sm-12 col-xs-12 noPad">
                    <div id="divHeaderTitle" class=" col-md-8 col-sm-12 col-xs-12">
                        <asp:Label ID="Label11" runat="server" CssClass="TitleFactor"> صورتحساب فروش </asp:Label>
                    </div>
                    <div id="divFactorDate " class="col-md-4 col-sm-12 col-xs-12">
                        <div class="divHeaderDetail">
                            <asp:Label ID="Label7" runat="server" CssClass="FactorDetailTitle">شماره فاکتور : </asp:Label>
                            <asp:Label ID="lblFactorNumber" runat="server" CssClass="FactorDetail"> </asp:Label>
                        </div>
                        <div class="divHeaderDetail">
                            <asp:Label ID="Label13" runat="server" CssClass="FactorDetailTitle">تاریخ : </asp:Label>
                            <asp:Label ID="lblDate" runat="server" CssClass="FactorDetail"> </asp:Label>
                        </div>
                    </div>
                    <div>
                    </div>
                </div>
                <div id="divSellBuyer" class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <asp:Panel ID="Panel2" runat="server" Direction="RightToLeft" GroupingText=" فروشنده" CssClass="customerinfo col-md-12 col-sm-12 col-xs-12 block-fac">
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">نام فروشگاه :</div>
                                    <asp:Label runat="server" ID="lblSeller" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">نام فروشنده :</div>
                                    <asp:Label runat="server" ID="lblSellName" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">تلفن :</div>
                                    <asp:Label runat="server" ID="lblSellTell" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">کد پستی : </div>
                                    <asp:Label runat="server" ID="lblSellPostcode" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">آدرس : </div>
                                    <asp:Label runat="server" ID="lblSellAddress" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="PnlCustomer" runat="server" Direction="RightToLeft" GroupingText=" خریدار" CssClass="customerinfo col-md-12 col-sm-12 col-xs-12 block-fac">
                        <asp:HiddenField ID="hfId" Visible="false" runat="server" />
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">نام :</div>
                                    <asp:Label runat="server" ID="txtName" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">نام خانوادگی :</div>
                                    <asp:Label runat="server" ID="txtLastName" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">موبایل : </div>
                                    <asp:Label runat="server" ID="txtMobile" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">تلفن :</div>
                                    <asp:Label runat="server" ID="txtTell" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight">
                                <div class="DivFieldSection">
                                    <div class="Label">کد پستی :</div>
                                    <asp:Label runat="server" ID="txtPostalCode" />
                                </div>
                            </div>
                        </div>
                        <div class="Clear DivFieldsContainerSection">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">آدرس : </div>
                                    <asp:Label runat="server" ID="txtAdress" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="PnlSabadkala" runat="server" Direction="RightToLeft" GroupingText="سبد خرید" CssClass="shopbasketl col-md-12 col-sm-12 col-xs-12 block-fac">
                        <div class="scroll-wrapper">
                            <asp:GridView ID="GridViewBasket" runat="server" AutoGenerateColumns="False"
                                Width="100%" Style="margin: auto"
                                GridLines="None"
                                BorderColor="#f0f1f2"
                                BorderStyle="solid" BorderWidth="1px" CssClass="alldata">
                                <Columns>
                                    <asp:BoundField DataField="Title" HeaderText="عنوان">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="فی محصول" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPrice" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                                Text='<%# SplitMoney(Eval("Price").ToString()) %>'></asp:Label>
                                            <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="Quantity" HeaderText="تعداد">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="قیمت">
                                        <ItemTemplate>

                                            <asp:Label ID="LabelPriceRed" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                                Text='<%# SplitMoney(Eval("Price").ToString()) %>'></asp:Label>
                                            <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="OrderLineId" HeaderText="OrderLineId"
                                        Visible="False" />
                                </Columns>
                                <HeaderStyle Font-Size="14px" />
                                <RowStyle BorderColor="#f0f1f2" BorderStyle="solid" BorderWidth="1px" />
                                <EmptyDataTemplate>
                                    <img src="images/me1.gif" />
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </asp:Panel>
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <h4>
                            <span>مبلغ کل خرید:</span>
                            <asp:Label ID="LblAllPrice" runat="server" Text=""></asp:Label>
                        </h4>
                    </div>
                    <asp:Panel ID="Panel1" runat="server" Direction="RightToLeft" GroupingText="روش ارسال" CssClass="wayofsend col-md-12 col-sm-12 block-fac col-xs-12">
                        <div class="wayofsendinner scroll-wrapper">
                            <asp:GridView ID="grdTransfer" runat="server" AutoGenerateColumns="False"
                                Width="100%" Style="margin: auto"
                                GridLines="None"
                                BorderColor="#f0f1f2"
                                BorderStyle="solid" BorderWidth="1px" CssClass="alldata">
                                <Columns>
                                    <asp:BoundField DataField="Title" HeaderText="عنوان">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Description" HeaderText="توضیحات">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="قیمت">
                                        <ItemTemplate>
                                            <asp:Label ID="LabelPriceRed" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                                Text='<%# SplitMoney(Eval("Price").ToString()) %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />

                                    </asp:TemplateField>
                                    <%-- <asp:BoundField DataField="Price" HeaderText="قیمت" >
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>--%>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>
                </div>
                <div class="divprint col-md-12 col-sm-12 col-xs-12">
                    <button class="btn btn-success center-block" onclick="printfunction()">چاپ</button>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
