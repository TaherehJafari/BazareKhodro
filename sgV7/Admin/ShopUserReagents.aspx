<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShopUserReagents.aspx.cs" Inherits="Admin_ShopUserReagents" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <style>
        table {
        direction:rtl;
        }
    </style>
      <link href="../Themes/Admintheme/Styles/styleshet.css" rel="stylesheet" type="text/css" />
    <form id="form1" runat="server">
    <div>
    <asp:GridView ID="grdReagents" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdReagents_PageIndexChanging" OnRowCommand="grdReagents_RowCommand">
                        <Columns>
                           <%-- <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Name" HeaderText="نام" />
<%--                            <asp:BoundField DataField="LastName" HeaderText="نام خانوادگی" />--%>
                            <asp:BoundField DataField="Email" HeaderText="کاربر" />
                             <asp:CheckBoxField DataField="Active" HeaderText="وضعیت کاربر در سیستم" />
                             <asp:CheckBoxField DataField="IsActive" HeaderText="وضعیت معرف" />
                             
                            <asp:TemplateField>
                                <ItemTemplate>
                                     <asp:ImageButton ID="btnDeactive" CommandName="Deactive" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="غیرفعال" ToolTip="غیرفعال"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%# Convert.ToBoolean(Eval("IsActive"))%>' />
                                     <asp:ImageButton ID="btnActive" CommandName="Active" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="فعال" ToolTip="فعال"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%# !Convert.ToBoolean(Eval("IsActive"))%>' />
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

         <div class="footer-data">
                    <asp:PlaceHolder ID="Pg" runat="server">
                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                    </div>
    </div>
    </form>
</body>
</html>
