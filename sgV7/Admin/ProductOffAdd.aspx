<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductOffAdd.aspx.cs" Inherits="Admin_ProductOffAdd" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function fail(Msg) {
            success(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <%--<asp:HiddenField ID="hfImagename" runat="server" />--%>
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" 
                                    ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="DivFieldSection">
                        <div class="Label">
                            اعمال به صورت 
                        </div>
                        <asp:DropDownList runat="server" ID="drpAutoApply">
                            <asp:ListItem Enabled="true" Text="اتوماتیک" Value="1"></asp:ListItem>
                            <asp:ListItem Text="کد تخفیف" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator4" Display="Dynamic" 
                            ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                    <br />
                    <div class="DivFieldSection">
                        <div class="Label">
                            نوع 
                        </div>
                        <asp:DropDownList runat="server" ID="drpType">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator3" Display="Dynamic" 
                            ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                    <br />
                    <div class="divRight">
                        <div class="DivFieldSection">
                            <div class="Label">مقدار: </div>
                            <asp:TextBox ID="txtvalue" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" 
                                ControlToValidate="txtvalue" ErrorMessage="*"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtvalue" Display="Dynamic"
                                ErrorMessage="لطفا عدد وارد نمایید" ForeColor="Red" ValidationExpression="^\d{1,100}"> </asp:RegularExpressionValidator>
                        </div>
                        <br />
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 200px">
                        <div class="DivFieldSection">
                            <div class="Label">فعال</div>
                            <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
                        </div>
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">تاریخ شروع</div>
                            <asp:TextBox ID="txtStartDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqComment" Display="Dynamic" 
                                ControlToValidate="txtStartDate" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">تاریخ پایان</div>
                            <asp:TextBox ID="txtEndDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" 
                                ControlToValidate="txtEndDate" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 200px">
                        <div class="DivFieldSection">
                            <div class="Label">نمایش در صفحه اصلی</div>
                            <asp:CheckBox ID="chShowIndex" Checked="true" runat="server" />
                        </div>
                    </div>
                </div>
                <br />
                <br />
                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    <asp:Label runat="server" ID="lblMsg" ForeColor="red"></asp:Label>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>
    <script type="text/javascript">
        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {
            $('#<%=txtEndDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',
            });
            $('#<%=txtStartDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',
            });
        });
    </script>
</body>
</html>



