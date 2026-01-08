<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BlockLessChair.aspx.cs" Inherits="Admin_Concert_BlockLessChair" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
       <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
     <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script>
        function SelectAllCheckboxesLessChair(chk) {
            // alert($('.grd').length);
            $('.GridViewChairType').find("input:checkbox[Id*=chbSelect]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function SelectAllCheckboxes2(chk) {
            // alert($('.grd').length);
            $('.grdblock').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function SelectAllCheckboxes(chk) {
            // alert($('.grd').length);
            $('.grd').find("input:checkbox[Id*=chbSelect]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div dir="rtl">
    <div id="divLessChair" runat="server">
                  <div>
                      <h4><asp:Label ID="lblSansName" runat="server" Text="Label"></asp:Label> </h4>
                      <hr />
                      <span>برای افزودن صندلی به سالن ، ابتدا از سمت راست جایگاه موردنظر را انتخاب و سپس از سمت چپ نوع صندلی را انتخاب کرده و تعداد صندلی مورد نیاز خود را وارد کنید</span>
                  </div>
                    <table style="width: 100%">
                        <tr>
                            <td style="width: 40%; vertical-align: top; text-align: center">
                                <h5><b>جایگاه های موجود</b></h5>
                                <div>
                                    <div style="display: inline-block;">موقعیت جایگاه :</div>
                                    <div style="display: inline-block;">
                                        <asp:DropDownList ID="drpPositionLessChair" Width="80px" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpPositionLessChair_SelectedIndexChanged"></asp:DropDownList>

                                    </div>
                                </div>
                                <asp:GridView ID="grvBlockLessChair" CssClass="grd" runat="server" EmptyDataText="جایگاهی برای نمایش وجود ندارد" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="90%" OnRowCommand="grvBlockLessChair_RowCommand">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ID="imgBtnDelete" CommandName="SelectAllRow"
                                                                ImageUrl="../../Themes/Admintheme/Image/Grid/listicon.png"
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="انتخاب" ToolTip="انتخاب"
                                                                OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbSelect" runat="server" />
                                                <asp:Label ID="lblBlockId" runat="server" Visible="false" Text='<%# Eval("BlockID").ToString() %>'></asp:Label>
                                                <asp:Label ID="lblBlockName" runat="server" Visible="false" Text='<%# Eval("BlockName").ToString() %>'></asp:Label>
                                                <asp:Label ID="lblDirection" runat="server" Visible="false" Text='<%# Eval("Direction").ToString() %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="BlockName" HeaderText="عنوان جایگاه" SortExpression="BlockName">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>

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
                            </td>
                            <td style="width: 60%; vertical-align: top; text-align: center">
                                <h5><b>جایگاه های انتخابی</b></h5>
                                <br />
                                <asp:GridView ID="grvSelectBlockLessChair" CssClass="grdblock" runat="server" EmptyDataText="جایگاهی برای نمایش وجود ندارد" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="90%" OnRowCommand="grvSelectBlock_RowCommand" OnRowDataBound="OnRowDataBound">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes2(this);" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                                OnClientClick="javascript:return DeleteAll2(this)" runat="server"  />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbDelete" runat="server" />
                                                <asp:Label ID="lblBlockId" runat="server" Visible="false" Text='<%# Eval("BlockID").ToString() %>'></asp:Label>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BlockName" HeaderText=" عنوان  " SortExpression="BlockName">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PositionName" ItemStyle-Width="10%" HeaderText=" جایگاه " SortExpression="PositionName">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>

                                        <asp:TemplateField ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center" HeaderText="نوع بلیت&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;تعداد">
                                            <ItemTemplate>
                                                <asp:GridView ID="GridViewChairType" GridLines="None" CssClass="GridViewChairType" AutoGenerateColumns="false" runat="server">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                           
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chbSelect" runat="server" />
                                                               
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                         <asp:TemplateField>
                                                            <ItemTemplate>
                                                                 <asp:Label ID="lblChairTypeId" Visible="false" runat ="server" Text=<%# Eval("ChairTypeId").ToString() %>></asp:Label>
                                                                <asp:Label ID="lblChairTypeName" runat="server" Text=<%#Eval("ChairTypeName").ToString() %>></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtCount" runat="server"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:CheckBoxList ID="chChairType" runat="server"></asp:CheckBoxList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="وضعیت جایگاه">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBlockEnable" Visible="false" runat="server" Text='<%# Eval("IsEnable").ToString() %>'></asp:Label>
                                                <asp:DropDownList ID="ddlEnableStatus" Width="100px" CssClass="textboxx" runat="server">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <EmptyDataTemplate>هیچ جایگاهی انتخاب نشده است</EmptyDataTemplate>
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
                            </td>
                        </tr>
                    </table>
                     <br />
                    <asp:LinkButton ID="btnInsert" runat="server" ValidationGroup="validationGroup1" CssClass="btn btn-success" OnClick="btnInsert_Click"> ثبت اطلاعات </asp:LinkButton>
                    <br />
                   <br />
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
                </div>
    </div>
    </form>
</body>
</html>
