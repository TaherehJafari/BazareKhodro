<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ServiceAdd.aspx.cs" Inherits="Admin_ServiceAdd" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
     <link href="../Themes/Admintheme/Styles/style_admin.css" rel="stylesheet" />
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
  

                    <div class="register">

                        <div class="registerField">نام سرویس</div>
                        <div class="registerValue">

                            <asp:DropDownList ID="drpService" runat="server" CssClass="RegisterText" >
                            </asp:DropDownList>

                        </div>
                    </div>




                    <div class="register">

                        <div class="registerField">قیمت</div>
                        <div class="registerValue">
                            <asp:TextBox runat="server" ID="txtPrice" CssClass="RegisterText"  ToolTip="" />
                            <asp:Label ID="lblUnitPrice" runat="server"></asp:Label>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTell" Display="Dynamic" ControlToValidate="txtPrice" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                </div>

                 <div class="register">

                        <div class="registerField">مدت</div>
                       <div class="registerValue">
                        <asp:TextBox runat="server" ID="txtTime" CssClass="RegisterText"  ToolTip="" />
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtTime" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                </div>
                


                   <div style="width:100%;float:right;direction:rtl;">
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
