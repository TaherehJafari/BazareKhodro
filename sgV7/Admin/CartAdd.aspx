<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CartAdd.aspx.cs" Inherits="Admin_CartAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
        <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Admintheme/Styles/style_admin.css" rel="stylesheet" />

    <title></title>
     <script type="text/javascript" >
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
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional"  >
        <contenttemplate>
    <div class="DivFieldsContainerSection">


                    <div class="register">

                        <div class="registerField">نام کارت یا فرم : </div>
                        <div class="registerValue">
                            <asp:TextBox runat="server" ID="txtcartName" CssClass="RegisterText"  ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtcartName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>

                    </div>
        
                 <div style="width:100%;float:right;">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    </div>

    </div>
            </contenttemplate>
          <Triggers>
        <asp:AsyncPostBackTrigger ControlID = "btnSubmit"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>
