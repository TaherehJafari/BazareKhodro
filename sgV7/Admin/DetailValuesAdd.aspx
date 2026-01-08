<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DetailValuesAdd.aspx.cs" Inherits="Admin_DetailValuesAdd" %>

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
       <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
       <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
               
                <asp:HiddenField ID="hfId" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hfImagename" runat="server" />
                <asp:HiddenField ID="hfFileUploadImage" runat="server" />

                <div class="Clear" dir="rtl">
                    <div class="divRight" style="width: 600px">
                        <div class="Clear" runat="server" id="dvFields" visible="false">
                            <div class="divRight" style="width:600px">
                               
                                    <asp:Label runat="server" ID="lblTitle" Text="مقادیر فیلد"></asp:Label>
                                    <asp:CheckBoxList runat="server" Width="100%" ID="chbField" RepeatColumns="3"></asp:CheckBoxList>
                           
                            </div>
                        </div>
                        <div class="DivFieldSection">
                            <asp:Label Text="" ID="DetailValue" runat="server" Width="150px" >مقدار خصوصیت</asp:Label>
                            <asp:TextBox runat="server" ID="txtValues" Width="150px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ValidationGroup="a" ControlToValidate="txtValues" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>

                         <div class="DivFieldSection">
                            <asp:Label Text="" ID="Label1" runat="server"  Width="150px" >لینک</asp:Label>
                            <asp:TextBox runat="server" ID="txtLink" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ValidationGroup="a" ControlToValidate="txtValues" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>


                                            <fieldset>
                        <legend>عکس خصوصیت</legend>
                        <div class="divRight" style="width: 600px">
                            <div class="Label">عکس: </div>
                            <asp:FileUpload ID="FileUpload" runat="server" />
                            <div class="DivFieldSection">
                                <asp:Image ID="ProductImage" Visible="false" Width="50" Height="50" runat="server" />
                            </div>
                            <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                            <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                        </div>
                        <div class="divRight" style="width: 600px">
                            <div id="Div1" runat="server" class="Label">تغییر نمایش عکس </div>
                            <asp:CheckBox ID="ChekRsize" Checked="false" runat="server" />
                            (  با فعال کردن این گزینه  عکس شما متناسب با سایز داده شده تغیر می کند  در صورتی که عکس شما با فرمت png باشد  و ضمینه عکس شفاف (Transparent) این گزینه را غیر فعال کنید)
                        </div>
                    </fieldset>
                        <asp:Button ID="btnAddValue" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnAddValue_Click" ValidationGroup="a" />
                    </div>
                </div>

                <div class="Clear" dir="rtl">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <asp:GridView ID="grdValue" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                DataKeyNames="Id,ValueName" OnPageIndexChanging="grdValue_PageIndexChanging" OnRowCommand="grdValue_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="ترتیب نمایش">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnUp" CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" ToolTip="بالا بردن اولویت نمایش" CommandArgument='<%# Eval("Id")%>' runat="server" />

                                            <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("NumberValue")%>'></asp:Label>
                                            <asp:ImageButton ID="btnDown" CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" ToolTip="پائین بردن اولویت نمایش" CommandArgument='<%# Eval("Id")%>' runat="server" />
                                        </ItemTemplate>
                                        <ItemStyle></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="ValueName" HeaderText="مقدار" />
                                    <asp:BoundField DataField="Dependence" HeaderText="وابسته به مقدار" />
                                    <asp:BoundField DataField="Link" HeaderText="لینک" />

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
                              <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                                  </asp:PlaceHolder>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
                  <Triggers>
                <asp:PostBackTrigger ControlID="btnAddValue" />
               
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
