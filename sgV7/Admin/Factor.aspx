<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Factor.aspx.cs" Inherits="Admin_Factor" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Admin/Styles/Style_Factor.css" rel="stylesheet" type="text/css" />
    <script>
        function printfunction() {
            window.print();
        }
        function price(p) {
            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                p = '' + p
                var p2 = ''
                p = p.substr(0, 14)
                var j = 0
                for (var i = p.length - 1; i >= 0; i--) {
                    j++
                    p2 = p.charAt(i) + p2
                    if (j == 3 && i != 0) {
                        p2 = ',' + p2
                        j = 0
                    }
                }
            }
            return p2
        }
    </script>
    <style>
        #divHeaderTitle {
            margin-top: 8px;
            float: right;
            width: 60%;
            height: 50px;
            margin-top: 8px;
            text-align: center;
        }

        .tableSellBuyer td, .tableSellBuyer th {
            text-align: right !important;
            border: 0px solid #ccc;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="headerFactor">

                <div id="divHeaderTitle">
                    <asp:Label ID="Label11" runat="server" CssClass="TitleFactor"> صورتحساب فروش </asp:Label>
                </div>
                <div id="divFactorDate">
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
            <div id="divSellBuyer">
                <table class="tableSellBuyer">
                    <tr>
                        <td style="border: 1px solid #000;">
                            <asp:Label ID="Label9" runat="server" CssClass="FactorSellBuyerTitle">فروشنده </asp:Label></td>
                        <td style="border: 1px solid #000;">
                            <table dir="rtl" style="width: 100%">
                                <tr>
                                    <td>
                                        <asp:Label ID="lable1" runat="server">نام فروشگاه : </asp:Label>
                                        <asp:Label ID="lblSeller" runat="server"> </asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label6" runat="server">نام فروشنده : </asp:Label>
                                        <asp:Label ID="lblSellName" runat="server"> </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label8" runat="server">تلفن : </asp:Label>
                                        <asp:Label ID="lblSellTell" runat="server"> </asp:Label></td>
                                    <td>
                                        <asp:Label ID="Label10" runat="server">کد پستی : </asp:Label>
                                        <asp:Label ID="lblSellPostcode" runat="server"> </asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label12" runat="server">آدرس : </asp:Label>
                                        <asp:Label ID="lblSellAddress" runat="server"> </asp:Label></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="border: 1px solid #000;">
                            <asp:Label ID="Label15" runat="server" CssClass="FactorSellBuyerTitle">خریدار </asp:Label></td>
                        <td style="border: 1px solid #000;">
                            <table dir="rtl" style="width: 100%">
                                <tr>
                                    <td>
                                        <asp:Label ID="Label1" runat="server">نام و نام خانوادگی : </asp:Label>
                                        <asp:Label ID="lblName" runat="server"> </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label2" runat="server">تلفن : </asp:Label>
                                        <asp:Label ID="lblTell" runat="server"> </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label29" runat="server">استان : </asp:Label>
                                        <asp:Label ID="lblProvience" runat="server"> </asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label21" runat="server">شهرستان : </asp:Label>
                                        <asp:Label ID="lblCity" runat="server"> </asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label4" runat="server">آدرس : </asp:Label>
                                        <asp:Label ID="lblAddress" runat="server"> </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label333" runat="server">کدپستی : </asp:Label>
                                        <asp:Label ID="lblPostalCode" runat="server"> </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label4563" runat="server">توضیحات خریدار : </asp:Label>
                                        <asp:Label ID="lblCusDesc" runat="server"> </asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
            <div id="divproductDetail">
                <asp:GridView ID="grdOrderDetail" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                    DataKeyNames="Id">
                    <Columns>
                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                        <asp:BoundField DataField="Title" HeaderText="شرح کالا" />
                        <asp:BoundField DataField="Quantity" HeaderText="تعداد" />

                        <asp:TemplateField HeaderText="قیمت واحد" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblPrice" runat="server" Font-Names="Tahoma" ViewStateMode="Enabled" EnableViewState="true"
                                    Text='<%# SplitMoney(Eval("productPrice").ToString()) %>'></asp:Label>
                                <%#Eval("productPrice").ToString()!="" ? Eval("pricetype"):"-" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="قیمت کل" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblPrice" runat="server" Font-Names="Tahoma" ViewStateMode="Enabled" EnableViewState="true"
                                    Text='<%# SplitMoney(Convert.ToInt32(Eval("OrderPrice")).ToString()) %>'></asp:Label>
                                <%# Convert.ToInt32(Eval("OrderPrice")) != 0 ? Eval("pricetype"):"-" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        تاکنون هیچ اطلاعاتی ثبت نشده است
                    </EmptyDataTemplate>
                    <HeaderStyle CssClass="HeadGrid" />
                    <PagerSettings Position="TopAndBottom" />
                    <PagerStyle CssClass="FooterGrid" />
                </asp:GridView>
            </div>
            <div class="sumFactor">
                <asp:Label ID="Label3" runat="server" CssClass="FactorSellBuyerTitle">جمع کل : </asp:Label>
                <asp:Label ID="lblsumPrice" runat="server" CssClass="FactorSellBuyerTitle"> </asp:Label>
            </div>
            <div class="divprint">
                <button style="background-color: #53adf1" onclick="printfunction()">چاپ</button>
            </div>
        </div>
    </form>
</body>
</html>
