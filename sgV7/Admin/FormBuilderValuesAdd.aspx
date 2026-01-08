<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderValuesAdd.aspx.cs" Inherits="Admin_FormBuilderValuesAdd" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Admintheme/Js/jquery.min.js" type="text/javascript"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js" type="text/javascript"></script>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager" runat="server" ScriptMode="Release">
            <CompositeScript>
                <Scripts>
                    <asp:ScriptReference Path="~/Themes/Admintheme/Module/jquery-1.8.2.min.js" />
                    <asp:ScriptReference Path="~/Themes/Admintheme/Js/jquery.blockUI.js" />
                    <asp:ScriptReference Path="~/Themes/Admintheme/Module/jquery-ui-1.8.24.custom.min.js" />
                </Scripts>
            </CompositeScript>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:HiddenField ID="hfId" runat="server"></asp:HiddenField>
                <div class="Clear" dir="rtl">
                    <div class="divRight" style="width: 600px">
                        <div class="Clear" runat="server" id="Div1" visible="false">
                            <div class="divRight" style="width: 200px">
                                <div class="DivFieldSection">
                                    <asp:Label runat="server" ID="Label1" Text="مقادیر فیلد"></asp:Label>
                                    <asp:RadioButtonList runat="server" ID="rblDataType">
                                        <asp:ListItem Text="مقادیر دستی" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="مقادیر پیش فرض" Value="2"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="dvDataValue" runat="server">
                    <div class="Clear" dir="rtl">
                        <div class="divRight" style="width: 600px">
                            <div class="Clear" runat="server" id="dvFields" visible="false">
                                <div class="divRight" style="width: 200px">
                                    <div class="DivFieldSection">
                                        <asp:Label runat="server" ID="lblTitle" Text="مقادیر فیلد"></asp:Label>
                                        <asp:DropDownList runat="server" ID="drpFileds"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="DivFieldSection">
                                <asp:Label Text="" ID="DetailValue" runat="server">متن</asp:Label>
                                <asp:TextBox runat="server" ID="txtValues" Width="150px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ValidationGroup="a" ControlToValidate="txtValues" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                            <div class="DivFieldSection">
                                <asp:Label Text="" ID="Label2" runat="server">مقدار خصوصیت</asp:Label>
                                <asp:TextBox runat="server" ID="txtHideValue" Width="150px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                این مقدار یاید عددی باشد و فقط در فیلد  قیمت تاثیر دارد
                            </div>
                            <asp:Button ID="btnAddValue" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnAddValue_Click" ValidationGroup="a" />
                        </div>
                    </div>

                    <div class="Clear" dir="rtl">
                        <div class="divRight" style="width: 400px">
                            <div class="DivFieldSection">
                                <asp:GridView ID="grdValue" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                    DataKeyNames="Id,ValueName" OnPageIndexChanging="grdValue_PageIndexChanging" OnRowCommand="grdValue_RowCommand" OnRowDataBound="grdValue_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="ترتیب نمایش">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnUp" CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" ToolTip="بالا بردن اولویت نمایش" CommandArgument='<%# Eval("Id")%>' runat="server" />

                                                <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("NumberValue")%>'></asp:Label>
                                                <asp:ImageButton ID="btnDown" CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" ToolTip="پائین بردن اولویت نمایش" CommandArgument='<%# Eval("Id")%>' runat="server" />
                                            </ItemTemplate>
                                            <ItemStyle></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ValueName" HeaderText="مقدار" />
                                        <asp:BoundField DataField="Dependence" HeaderText="متن" />
                                        <asp:BoundField DataField="HideValue" HeaderText="مقدار خصوصیت" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                    CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                    CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                            </ItemTemplate>
                                            <ItemStyle></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnEdit"
                                                    CommandName="EditRow" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                                    CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                            </ItemTemplate>
                                            <ItemStyle></ItemStyle>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                    تاکنون هیچ اطلاعاتی ثبت نشده است
                                </EmptyDataTemplate>
                                <FooterStyle />
                                <HeaderStyle CssClass="HeadGrid" BackColor="#1a68c4" />
                                <PagerSettings Position="TopAndBottom" />
                                <PagerStyle CssClass="FooterGrid"></PagerStyle>
                                <RowStyle />
                                <SelectedRowStyle />
                                <SortedAscendingCellStyle />
                                <SortedAscendingHeaderStyle />
                                <SortedDescendingCellStyle />
                                <SortedDescendingHeaderStyle />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
