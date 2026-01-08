<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderGroupShow.aspx.cs" Inherits="Admin_FormBuilderGroupShow" %>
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
                        <div class="Clear" runat="server" id="dvFields" visible="false">
                            <div class="divRight" style="width: 200px">
                                <div class="DivFieldSection">
                                    <asp:Label runat="server" ID="lblTitle" Text="مقادیر فیلد"></asp:Label>
                                    <asp:DropDownList runat="server" ID="drpFileds"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="DivFieldSection">
                            <asp:Label Text="" ID="DetailValue" runat="server">نمایش</asp:Label>
                            <asp:CheckBox  runat="server" ID="chShowStatus" Width="150px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        

                        <!--    <div id="Div1" class="DivFieldSection"> 
           <div id="Div3" class="DivFieldSection">-->
                        <asp:Button ID="btnAddValue" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnAddValue_Click" ValidationGroup="a" />
                        <!--  </div> -->

                    </div>
                </div>
                <div class="Clear" dir="rtl">
                    <div class="divRight" style="width: 400px">
                        <div class="DivFieldSection">
                            <!--  <asp:Repeater ID="repValue" runat="server">
                    <HeaderTemplate>
                        <table>
<tr>
    <th>مقدار</th>
    <th>حذف</th>
   
</tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                             <asp:Label runat="server" ID="Label1" 
                 Text='<%# Eval("ValueName") %>' />
                            </td>
                            <td>
                               

                                 <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server"  OnClick="imgBtnDelete_Click"/>
                            </td>
                        </tr>
                        
                    </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater> -->

                            <asp:GridView ID="grdValue" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                DataKeyNames="Id,ValueName" OnPageIndexChanging="grdValue_PageIndexChanging" OnRowCommand="grdValue_RowCommand">
                                <Columns>
                                   <%-- <asp:TemplateField HeaderText="ترتیب نمایش">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnUp" CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" ToolTip="بالا بردن اولویت نمایش" CommandArgument='<%# Eval("Id")%>' runat="server" />

                                            <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("NumberValue")%>'></asp:Label>
                                            <asp:ImageButton ID="btnDown" CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" ToolTip="پائین بردن اولویت نمایش" CommandArgument='<%# Eval("Id")%>' runat="server" />
                                         </ItemTemplate>
                                        <ItemStyle></ItemStyle>
                                    </asp:TemplateField>--%>

                                    <asp:CheckBoxField DataField="ValueName" HeaderText="مقدار" />
                                    <asp:BoundField DataField="Dependence" HeaderText="وابسته به مقدار" />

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
                                <HeaderStyle CssClass="HeadGrid" />
                                <PagerSettings Position="TopAndBottom" />

                                <PagerStyle CssClass="FooterGrid"></PagerStyle>
                            </asp:GridView>

                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
            </ContentTemplate>
        </asp:UpdatePanel>

    </form>

</body>
</html>

