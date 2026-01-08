<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShopUserTransaction.aspx.cs" Inherits="Admin_ShopUserTransaction" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Template/Js/InsertTemplateForm.js"></script>
    <link href="../Themes/Admintheme/Styles/bootstrap.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Public/font-awesome-4.7.0/css/font-awesome.css" rel="stylesheet" />
    <style>
        .fa-plus,.fa-minus{
            display:block;
            text-align:center;
        }
        #grdShopUser{
            font-size:12px;
        }
    </style>
</head>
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

              $("#Add").dialog('close');
          }
</script>
<html xmlns="http://www.w3.org/1999/xhtml">
    
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager2" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>نوع تراکنش
                    </td>
                    <td>
                        <asp:DropDownList ID="drpTypeOfTransaction" runat="server">
                            <asp:ListItem Text="انتخاب کنید" Value="null"></asp:ListItem>
                            <asp:ListItem Text="کاهش موجودی بابت خرید محصول" Value="1"></asp:ListItem>
                            <asp:ListItem Text="افزایش موجودی بابت سود طراح" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>افزایش/کاهش
                    </td>
                    <td>
                        <asp:DropDownList ID="drpTypeOfIncrease" runat="server">
                            <asp:ListItem Text="انتخاب کنید" Value="null"></asp:ListItem>
                            <asp:ListItem Text="کاهش" Value="1"></asp:ListItem>
                            <asp:ListItem Text="افزایش" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>وضعیت پرداخت
                    </td>
                    <td>
                        <asp:DropDownList ID="drpPayStatus" runat="server">
                            <asp:ListItem Text="انتخاب کنید" Value="null"></asp:ListItem>
                            <asp:ListItem Text="تائید" Value="1"></asp:ListItem>
                            <asp:ListItem Text="در انتظار تائید " Value="2"></asp:ListItem>
                            <asp:ListItem Text="عدم تائید" Value="3"></asp:ListItem>
                            <asp:ListItem Text="پرداخت کمتر از مبلغ" Value="4"></asp:ListItem>
                            <asp:ListItem Text="واریز شد" Value="5"></asp:ListItem>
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
                <%--                <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','ShopUserAdd.aspx');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />--%>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <%--                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />--%>
                    <%--                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />--%>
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
                        DataKeyNames="Id" OnPageIndexChanging="grdShopUser_PageIndexChanging" OnRowCommand="grdShopUser_RowCommand" OnRowDataBound="grdShopUser_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                          <asp:TemplateField>
                                        <HeaderTemplate>قیمت</HeaderTemplate>
                                        <ItemTemplate>
                                               <%# SplitMoney(Eval("Price").ToString())%>
                                        </ItemTemplate>
                                    </asp:TemplateField>     
                            <asp:BoundField DataField="DescriptionPayment" HeaderText="توضیحات" />
                            <asp:TemplateField>
                                <HeaderTemplate>افزایش/کاهش</HeaderTemplate>
                                <ItemTemplate>                                   
                                    <i runat="server" class="fa fa-minus" Visible='<%# Convert.ToBoolean(Eval("TypeOfIncrease"))==false%>' ></i>
                                   <i runat="server" class="fa fa-plus" Visible='<%# Convert.ToBoolean(Eval("TypeOfIncrease"))==true%>'></i>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                  <HeaderTemplate>وضعیت پرداخت</HeaderTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="drpStatus" runat="server">
                                        <asp:ListItem Text="تائید" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="در انتظار تائید " Value="2"></asp:ListItem>
                                        <asp:ListItem Text="عدم تائید" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="پرداخت کمتر از مبلغ" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="واریز شد" Value="5"></asp:ListItem>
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
                    <div class="sumFactor">
                        <asp:Label ID="Label3" runat="server" CssClass="FactorSellBuyerTitle">جمع کل : </asp:Label>
                        <asp:Label ID="lblsumPrice" runat="server" CssClass="FactorSellBuyerTitle"> </asp:Label>
                    </div>
                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </form>
</body>
</html>
