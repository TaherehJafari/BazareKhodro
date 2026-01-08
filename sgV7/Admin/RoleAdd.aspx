<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RoleAdd.aspx.cs" Inherits="Admin_RoleAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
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
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div class="divRight" style="width: 600px;margin-bottom: 20px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان نقش کاربری :</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                          <div class="divRight" id="divLevelAccess" runat="server" style="width: 600px;margin-bottom: 20px">
                            <div class="DivFieldSection">
                                <div class="Label">سطوح دسترسی :</div>
                                 <asp:DropDownList ID="drpLevel"  runat="server">
                                     <asp:ListItem Value="-1">همه سطوح</asp:ListItem>
                                     <asp:ListItem Value="0">کنسرت، تئاتر ،همایش و سینما</asp:ListItem>
                                     <asp:ListItem Value="1">سالن های ورزشی</asp:ListItem>
                                     <asp:ListItem Value="2">سالن های استخر</asp:ListItem>
                                     <asp:ListItem Value="3">سالن های اجتماعات</asp:ListItem>
                                     <asp:ListItem Value="4">مراکز مشاوره</asp:ListItem>
                                     <asp:ListItem Value="5">مکان های تفریحی</asp:ListItem>
                                     <asp:ListItem Value="6">باغ های بانوان</asp:ListItem>
                                       <asp:ListItem Value="7">میعاد شبانه</asp:ListItem>
                                       <asp:ListItem Value="8">خانه خلاقیت</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px;margin-bottom: 20px">
                        <br />
                            <div class="DivFieldSection">
                                <div class="Label">ظاهر گرافیکی سایت :</div>
                                <asp:DropDownList ID="ddlTheme" DataValueField="Id" DataTextField="Desc" runat="server"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
