<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShopUserReagentPercent.aspx.cs" Inherits="Admin_ShopUserReagentPercent" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <link href="../Themes/Admintheme/Styles/styleshet.css" rel="stylesheet" type="text/css" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function Showalert(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="Clear">
                <div class="divRight" style="width:100%;text-align:right;direction:rtl;">
                    <div class="DivFieldSection">

                        <div class="precentdiv">
                        <div class="Label" style="float:right;margin-left:5px;padding-right:3px;">درصد متعلق به معرف(تا دو رقم اعشار)</div>
                        <asp:TextBox runat="server" ID="txtReagentPercent" Width="200px" Style="font-family: Tahoma; border: 1px solid #333;float:right;" ToolTip="" Text="0" />%
                        </div>

                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtReagentPercent" ErrorMessage="*"></asp:RequiredFieldValidator>
                        <br />
                        <asp:Label runat="server" ID="lblMSG" ForeColor="Green"></asp:Label>
                    </div>
                </div>

            </div>

            <div id="Div3" class="DivFieldSection">
                <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit precentbtn" OnClick="btnSubmit_Click" />
            </div>
        </div>
    </form>
</body>
</html>
