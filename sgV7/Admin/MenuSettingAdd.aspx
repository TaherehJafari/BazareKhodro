<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="MenuSettingAdd.aspx.cs" Inherits="Admin_MenuSettingAdd" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>
    <script language="javascript" type="text/javascript">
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
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">زیرمجموعه منو : </div>
                                <asp:DropDownList ID="drpParentList" runat="server"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <br />
                            <div class="DivFieldSection">
                                <div class="Label">نمایش به صورت : </div>
                                <asp:RadioButtonList ID="rdbDirection" runat="server">
                                    <asp:ListItem Text="افقی" Value="2" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="عمودی" Value="1"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <br />
                            <div class="DivFieldSection">
                                <div class="Label">نمایش در صفحه اصلی پنل : </div>
                                <asp:RadioButtonList ID="rdbShowInMainPanel" runat="server">
                                    <asp:ListItem Text="نمایش داده شود" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="نمایش داده نشود" Value="0" Selected="True"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <br />
                            <div class="DivFieldSection">
                                <div class="Label">وضعیت : </div>
                                <asp:RadioButtonList ID="rdbVisibility" runat="server">
                                    <asp:ListItem Text="فعال" Value="1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="غیر فعال" Value="0"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <br />
                            <div class="DivFieldSection">
                                <div class="Label">ترتیب نمایش در منو: </div>
                                <asp:TextBox runat="server" ID="txtOrder"></asp:TextBox>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <br />
                            <div class="DivFieldSection">
                                <div class="Label">عنوان کلاس گرافیکی : </div>
                                <asp:TextBox runat="server" ID="txtCssClass"></asp:TextBox>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <br />
                            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
