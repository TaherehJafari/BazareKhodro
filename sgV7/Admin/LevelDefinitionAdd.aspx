<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LevelDefinitionAdd.aspx.cs" Inherits="Admin_LevelDefinitionAdd" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script type="text/javascript" src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script type="text/javascript" src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Admintheme/Styles/style_admin.css" rel="stylesheet" />
    <script type="text/javascript" src="../Themes/Admintheme/Js/CustomJs.js"></script>
    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div>
                    <div class="registerField">عنوان :</div>
                    <div class="registerValue">
                        <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div style="width: 100%; float: right; margin-top: 6px">
                    <div class="registerField">شروع مبلغ عضویت :</div>
                    <div class="registerValue">
                        <asp:TextBox onkeypress="return isNumber(event)" ID="txtPrice" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div style="width: 100%; float: right; margin-top: 6px">
                    <div class="registerField">
                        <asp:CheckBox ID="chkDefault" runat="server" Text="پیش فرض" />
                    </div>
                </div>
                <div style="direction: rtl; float: right; margin-top: 6px">
                    <asp:Repeater runat="server" ID="rptPublic">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkProp" PublicID='<%#Eval("Id") %>' Text='<%#Eval("Name") %>' runat="server" /><br />
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div style="width: 100%; float: right;">
                    <asp:Button ID="btnSave" CssClass="Submit" runat="server" Text="ثبت" OnClick="btnSave_Click" />
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSave" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
