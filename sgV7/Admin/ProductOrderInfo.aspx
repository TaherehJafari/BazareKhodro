<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductOrderInfo.aspx.cs" Inherits="Admin_ProductOrderInfo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <style>
            .divRight {
                direction: rtl;
                float: right;
                width: 50% !important;
                margin-bottom: 10px !important;
            }

            .HeadGrid th {
                background-color: #297395 !important;
                background-image: none !important;
                color: #fff !important;
                border: 1px solid #1e688a !important;
            }

            * {
                border-color: #ddd !important;
            }

            #grdOrderPayment textarea {
                border: solid 1px #ddd;
            }

            .st {
                background: #0078ae url("../Module/images/ui-bg_glass_45_0078ae_1x400.png") repeat-x scroll 50% 50%;
                border: 1px solid #77d5f7;
                border-radius: 5px;
                color: #ffffff;
                cursor: pointer;
                font-family: yekan;
                font-size: 13px;
                font-weight: normal;
                line-height: 1.9;
                margin: 0.5em 0.4em 0.5em 0;
                padding: 1px 10px;
                width: 100px;
            }
        </style>
        <%--<asp:RadioButtonList ID="rdList" runat="server">
         <asp:ListItem Text="سبد کالا" Value="1"></asp:ListItem>
         <asp:ListItem Text="روش پرداخت" Value="2"></asp:ListItem>
         <asp:ListItem Text="مشخصات خریدار" Value="3"></asp:ListItem>
         <asp:ListItem Text="نمایش فاکتور" Value="4"></asp:ListItem>
        </asp:RadioButtonList>--%>
        <asp:Panel ID="PnlSabadkala" runat="server" Direction="RightToLeft" GroupingText="سبد خرید">
            <asp:GridView ID="GridViewBasket" runat="server" AutoGenerateColumns="False"
                Width="100%" Style="margin: auto" OnRowDataBound="GridViewBasket_RowDataBound"
                ShowFooter="True" GridLines="None"
                BorderColor="#f0f1f2"
                BorderStyle="solid" BorderWidth="1px" CssClass="alldata">
                <Columns>
                    <asp:TemplateField HeaderText="عنوان" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblTitle" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                Text='<%# Eval("Title") %>'></asp:Label>
                            <br />
                            <span style='display: <%#Eval("ShowProducer") %>'>فروشنده : <%#Eval("CompanyName")%></span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="فی محصول" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblPrice" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                ForeColor="red" Text='<%# SplitMoney(Eval("productPrice").ToString()) %>'></asp:Label>
                            <%#Eval("productPrice").ToString()!="" ? Eval("priceType"):"-" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Quantity" HeaderText="تعداد">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="قیمت کل">
                        <ItemTemplate>
                            <asp:Label ID="LabelPriceRed" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                ForeColor="red" Text='<%# SplitMoney(Eval("Price").ToString()) %>'></asp:Label>
                            <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <FooterTemplate>
                            قیمت کل خرید:  
                            <asp:Label ID="LblAllPriceRed" runat="server" Text=""></asp:Label>
                            <%#Eval("priceType")%>
                        </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="مبلغ قابل پرداخت">
                        <ItemTemplate>
                            <asp:Label ID="LabelPrice" runat="server" ViewStateMode="Enabled" EnableViewState="true"
                                ForeColor="red" Text='<%# SplitMoney(Convert.ToInt64(Eval("OrderPrice")).ToString()) %>'></asp:Label>
                            <%#Eval("OrderPrice").ToString()!="" ? Eval("priceType"):"-" %>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <FooterTemplate>
                            حداقل مبلغ قابل پرداخت:  
                            <asp:Label ID="LblAllPrice" runat="server" Text="" CssClass="footerprice"></asp:Label>
                            <%#Eval("priceType")%>
                        </FooterTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="OrderTypeDesc" HeaderText="نوع">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="OrderLineId" HeaderText="OrderLineId"
                        Visible="False" />
                </Columns>
                <HeaderStyle Font-Size="14px" />
                <RowStyle BorderColor="#f0f1f2" BorderStyle="solid" BorderWidth="1px" />
                <EmptyDataTemplate>
                    <img src="images/me1.gif" />
                </EmptyDataTemplate>
            </asp:GridView>
        </asp:Panel>
        <asp:Panel ID="pnlCusDescription" runat="server" Direction="RightToLeft" GroupingText="توضیحات خریدار">
            <asp:Label ID="lblCuDesc" runat="server"></asp:Label>
        </asp:Panel>
        <asp:Panel ID="PnlCustomer" runat="server" Direction="RightToLeft" GroupingText="مشخصات خریدار">
            <asp:HiddenField ID="hfId" Visible="false" runat="server" />
            <div class="DivFieldsContainerSection">
                <div class="DivFieldSection">
                    <div class="Label">نام کاربری </div>
                    <asp:HyperLink ID="btnuser" NavigateUrl="#" runat="server"></asp:HyperLink>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">نام</div>
                        <asp:TextBox runat="server" ID="txtName" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ValidationGroup="vgEditInfo" ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">نام خانوادگی</div>
                        <asp:TextBox runat="server" ID="txtLastName" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ValidationGroup="vgEditInfo" ID="vldRqLastName" Display="Dynamic" ControlToValidate="txtLastName" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">استان: </div>
                        <asp:DropDownList ID="drpProvince" runat="server"
                            Font-Names="Tahoma"
                            Width="200px">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">شهر: </div>
                        <asp:DropDownList ID="drpCity" runat="server"
                            Font-Names="Tahoma"
                            Width="200px">
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">ایمیل</div>
                        <asp:TextBox runat="server" ID="txtEmail" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                    </div>
                </div>

                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">موبایل</div>
                        <asp:TextBox runat="server" ID="txtMobile" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                    </div>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">تلفن</div>
                        <asp:TextBox runat="server" ID="txtTell" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTell" Display="Dynamic" ValidationGroup="vgEditInfo" ControlToValidate="txtTell" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">کد پستی</div>
                        <asp:TextBox runat="server" ID="txtPostalCode" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                    </div>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight">
                    <div class="DivFieldSection">
                        <div class="Label">آدرس</div>
                        <asp:TextBox runat="server" ID="txtAdress" Width="200px" TextMode="MultiLine" Rows="2" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqAdress" Display="Dynamic" ValidationGroup="vgEditInfo" ControlToValidate="txtAdress" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="divRight">
                    <div class="DivFieldSection">
                        <div class="Label">توضیحات</div>
                        <asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine" Rows="2" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                    </div>
                </div>
            </div>
            <div class="Clear">
                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">فعال</div>
                        <asp:CheckBox ID="ChbActive" Checked="true" runat="server" />
                    </div>
                </div>
            </div>
            <asp:Button ID="btnEditCustomer" OnClick="btnEditCustomer_Click" runat="server" Text="ویرایش اطلاعات" ValidationGroup="vgEditInfo" CssClass="submit st" />
        </asp:Panel>
        <asp:Panel ID="Panel1" runat="server" Direction="RightToLeft" GroupingText="روش ارسال">
            <asp:GridView ID="grdTransfer" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                CssClass="table-data">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="عنوان" />
                    <asp:BoundField DataField="Description" HeaderText="توضیحات" />
                    <asp:BoundField DataField="Price" HeaderText="فیمت" />
                </Columns>
            </asp:GridView>
        </asp:Panel>
        <asp:Panel ID="pnl" Direction="RightToLeft" runat="server" GroupingText="روش پرداخت">
            <div>**توجه**</div>
            <div>کاربر گرامی شما تنها یکبار قادر به تائید  پرداخت های هر سفارش هستید.</div>
            <div>در صورتیکه پرداختی را تائید نمائید دیگر قادر به تغییر وضعیت پرداختهای دیگر این سفارش نخواهید بود.</div>
            <asp:GridView ID="grdOrderPayment" DataKeyNames="Id" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" OnRowDataBound="grdOrderPayment_RowDataBound" OnRowCommand="grdOrderPayment_RowCommand"
                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="MethodPayment" HeaderText="روش پرداخت" />
                    <asp:BoundField DataField="BankName" HeaderText="نام بانک" />
                    <asp:BoundField DataField="Date" HeaderText="تاریخ" />
                    <asp:BoundField DataField="Price" HeaderText="قیمت" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:DropDownList ID="drpStatus" runat="server">
                                <asp:ListItem Text="تائید" Value="1"></asp:ListItem>
                                <asp:ListItem Text="در انتظار تائید " Value="2"></asp:ListItem>
                                <asp:ListItem Text="عدم تائید" Value="3"></asp:ListItem>
                                <asp:ListItem Text="پرداخت کمتر از مبلغ" Value="4"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtDescription" Text='<%# Eval("Description")%>' TextMode="MultiLine" Rows="2" runat="server"></asp:TextBox>
                        </ItemTemplate>
                        <ItemStyle></ItemStyle>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/submit.png"
                                Width="46px" Height="19px" ToolTip="ثبت" CommandArgument='<%# Eval("Id")%>' />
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

        </asp:Panel>



    </form>
</body>
</html>
