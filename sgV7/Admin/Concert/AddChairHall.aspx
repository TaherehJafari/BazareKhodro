<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddChairHall.aspx.cs" Inherits="Admin_Concert_AddChairHall" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />

    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <%--<link href="../../Themes/Admintheme/Styles/bootstrap.min.css" rel="stylesheet" />--%>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {

            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
    <style type="text/css">
        .auto-style1 {
            height: 42px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div dir="rtl" style="padding-right: 12px;">
            <h2>
                <asp:Label ID="lblBlockName" runat="server" Text=""></asp:Label></h2>


            <div id="divStep0" runat="server">
                <table>
                 
                    <tr>
                        <td>شروع شماره گذاری ردیف :
                        </td>
                        <td>
                            <asp:TextBox ID="tbRowCaption" runat="server" onkeypress="return AllowAlphabet(event);"
                                Text="1"></asp:TextBox>



                            <asp:Label ID="Label39" runat="server" Font-Bold="True" Font-Size="Smaller" ForeColor="#CC0000"
                                Text="عدد یا حروف انگلیسی"></asp:Label>

                        </td>

                    </tr>
                    <tr>
                        <td>شروع شماره گذاری ستون :
                        </td>
                        <td>
                            <asp:TextBox ID="tbcolumna" runat="server" onkeypress="return AllowAlphabet(event);" Text="1"></asp:TextBox>
                            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="Smaller" ForeColor="#CC0000"
                                Text="عدد یا حروف انگلیسی"></asp:Label>
                        </td>
                    </tr>

                    <tr>
                        <td>تعداد ردیف  :
                        </td>
                        <td>
                            <asp:TextBox ID="tbRow" runat="server" onkeypress="return IsNumber(event);"
                                Text="0"></asp:TextBox>

                        </td>
                    </tr>
                    <tr>
                        <td>تعداد ستون در هر دریف :
                        </td>
                        <td>
                            <asp:TextBox ID="txtColumna" runat="server" onkeypress="return IsNumber(event);"
                                Text="0"></asp:TextBox>
                            &#160;<asp:LinkButton ID="btnInsertRow" runat="server" CssClass="btn btn-primary" OnClick="btnInsertRow_Click">ثبت </asp:LinkButton>

                        </td>
                    </tr>


                </table>
                <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                    MessageType="Submit" Visible="False" />
                <br />
                <asp:GridView ID="gvChair" runat="server" AutoGenerateColumns="False" Width="50%" CellPadding="4" ForeColor="#333333" GridLines="None">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField DataField="RowNumber" HeaderText=" شماره ردیف " ReadOnly="True">
                            <HeaderStyle CssClass="gridHeader" />

                            <ItemStyle CssClass="gridCell" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="تعداد صندلی در ردیف">
                            <ItemTemplate>
                                <asp:TextBox ID="TextBoxChairInRow" runat="server" CssClass="textboxx" onkeypress="return is(event);"
                                    ReadOnly="false" Style="text-align: center;" Text='<%#Eval("ChairCountInRow") %>'></asp:TextBox>

                            </ItemTemplate>

                            <HeaderStyle CssClass="gridHeader" />

                            <ItemStyle CssClass="gridCell" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="شماره اولین صندلی در ردیف (عدد یا حروف انگلیسی)">
                            <ItemTemplate>
                                <asp:TextBox ID="TextBoxFirst" runat="server" CssClass="textboxx" onkeypress="return AllowAlphabet(event);"
                                    ReadOnly="false" Style="text-align: center;" Text='<%#Eval("FirstChairNumber") %>'></asp:TextBox>

                            </ItemTemplate>

                            <HeaderStyle CssClass="gridHeader" />

                            <ItemStyle CssClass="gridCell" />
                        </asp:TemplateField>
                    </Columns>
                    <EditRowStyle BackColor="#999999" />
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                    <SortedAscendingCellStyle BackColor="#E9E7E2" />
                    <SortedAscendingHeaderStyle BackColor="#506C8C" />
                    <SortedDescendingCellStyle BackColor="#FFFDF8" />
                    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                </asp:GridView>
                <br />

                <asp:Button ID="btnchair" Visible="False" runat="server" ValidationGroup="btnsubmit" Text="ثبت چیدمان بلوک" CssClass="btn btn-info" OnClick="btnchair_Click" />

            </div>

            <asp:Repeater ID="rpChair" runat="server">
                <ItemTemplate>
                    <table>
                        <tr id="trStage" runat="server" Visible='<%#Container.ItemIndex==0?true:false %>'>
                            <td colspan="4" style="text-align: center;background-color:#eae7e1;">
                                <asp:Label ID="Label2" Style="text-align: center" runat="server" BackColor="#EAE7E1" Font-Bold="True" Font-Size="Larger"
                                    ForeColor="Black" Text="سن" ></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align: top; width: 20%; text-align: right">
                                <asp:Label ID="lblRightCaption" runat="server" Text='<%#Eval("RowCaption") %>'></asp:Label>
                            </td>
                            <td style="width: 60%">
                                <asp:DataList ID="dtinr" runat="server" RepeatColumns="0" RepeatDirection="Horizontal">
                                    <ItemTemplate>
                                         <asp:Label ID="lblNoExist" runat="server" Visible="false" Text='<%#Eval("NoExist").ToString() %>'></asp:Label>
                                                    <asp:Label ID="lblcolNumber" Style="text-align: center" runat="server" Text='<%#Eval("Col").ToString() %>'
                                                        Visible='<%# ((bool.Parse(Eval("NoExist").ToString())?false:true)&&((((Container as DataListItem).NamingContainer as DataList).NamingContainer as RepeaterItem).ItemIndex==0)) %>'></asp:Label>
                                                    <br />
                                        <asp:LinkButton ID="btnChair" runat="server" CommandArgument='<%#Eval("ChairHallID").ToString()+"~"+Eval("ChairID").ToString() %>'
                                            CommandName="Press" CssClass='<%# bool.Parse(Eval("NoExist").ToString())?"ChairNoExist":"chairGreen" %>'><%# bool.Parse(Eval("NoExist").ToString())?"":Eval("ChairInRadif") %></asp:LinkButton>
                                        <br />

                                    </ItemTemplate>
                                </asp:DataList>
                            </td>
                            <td style="vertical-align: top; width: 20%; text-align: left">
                                <asp:Label ID="lblLeftCaption" runat="server" Text='<%#Eval("RowCaption") %>'></asp:Label>
                            </td>
                        </tr>
                    </table>

                </ItemTemplate>
            </asp:Repeater>
            <br />
            <div id="divChangeOrder" runat="server" visible="false">
                <table>
                    <tr>
                        <td style="width: 50%">
                            <table class="gridHeader">
                                <tr>
                                    <td colspan="2">
                                        <h3>اعمال تغییرات چیدمان</h3>
                                        <hr />
                                    </td>
                                </tr>
                                <tr>
                                    <td>شماره ردیف
                                    </td>
                                    <td>شماره ستون
                                    </td>

                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxListRowCaption" runat="server">
                                        </asp:CheckBoxList>
                                    </td>
                                    <td>از
                                                            <asp:TextBox ID="TextBoxFrom" CssClass="textboxx" runat="server"></asp:TextBox>
                                        <br />
                                        تا
                                                            <asp:TextBox ID="TextBoxEnd" CssClass="textboxx" runat="server"></asp:TextBox>
                                    </td>

                                </tr>
                                <tr>
                                    <td colspan="3" style="text-align: left;">
                                        <asp:LinkButton ID="btnChangeOrder" runat="server" CssClass="btn b3" OnClick="btnChangeOrder_Click">اعمال تغییرات</asp:LinkButton>
                                        &nbsp; <asp:LinkButton ID="btnCancel" runat="server" CssClass="btn b3" OnClick="btnCancel_Click" >انصراف</asp:LinkButton>
                                          &nbsp; <asp:LinkButton ID="btnClear" runat="server" CssClass="btn b2" OnClick="btnClear_Click" >پاک کردن</asp:LinkButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3"></td>
                                </tr>
                            </table>
                        </td>
                        <td style="width: 50%; vertical-align: top">
                            <table class="gridHeader">
                                <tr>
                                    <td colspan="2">
                                        <h3>تغییر عنوان صندلی ها</h3>
                                        <hr />
                                    </td>
                                </tr>
                                <tr>
                                    <td>شماره ردیف
                                    </td>
                                    <td></td>

                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBoxList ID="CheckBoxListCaption" runat="server">
                                        </asp:CheckBoxList>
                                    </td>
                                    <td>ستون:
                                                            <asp:TextBox ID="txtChair" CssClass="textboxx" runat="server"></asp:TextBox>
                                        <br />
                                        عنوان:
                                                            <asp:TextBox ID="TextBoxCaption" CssClass="textboxx" runat="server"></asp:TextBox>
                                        <br />
                                        <asp:CheckBox ID="chAllowToRow" Text="اعمال افزایشی روی  سطر" runat="server" />


                                    </td>

                                </tr>

                                <tr>
                                    <td colspan="3" style="text-align: left;">
                                        <asp:LinkButton ID="btnChangeCaption" runat="server" CssClass="btn b3" OnClick="btnChangeCaption_Click">اعمال تغییرات</asp:LinkButton>
                                           &nbsp;<asp:LinkButton ID="btnCancelCaption" runat="server" CssClass="btn b3" OnClick="btnCancelCaption_Click"  >انصراف</asp:LinkButton>
                                        &nbsp; <asp:LinkButton ID="btnClearCaption" runat="server" CssClass="btn b2" OnClick="btnClearCaption_Click" >پاک کردن</asp:LinkButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>


                <br />
                <asp:LinkButton ID="btnok" runat="server" CssClass="btn b2" OnClick="btnok_Click">ثبت نهایی چیدمان بلوک</asp:LinkButton>
            </div>
        </div>

    </form>
</body>
</html>
