<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserCreditStatus.aspx.cs" Inherits="Admin_UserCreditStatus" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <link href="../Themes/Admin/Styles/style_admin.css" rel="stylesheet" />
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
    <div class="register">
        <div class="registerField">   <asp:Label ID="Label1" runat="server">شماره فیش: </asp:Label></div>
          <div class="registerValue">  <asp:Label ID="lblFish" runat="server"></asp:Label></div>
        </div>
         <div class="register">
       <div class="registerField">    <asp:Label ID="Label2" runat="server">مبلغ اعتبار :</asp:Label></div>
          <div class="registerValue">  <asp:Label ID="lblPrice" runat="server"></asp:Label></div>
        </div>
        
        <div class="register">
   <div class="registerField">  <asp:Label ID="lblstatus" runat="server">وضعیت</asp:Label></div>
       <div class="registerValue">   <asp:DropDownList ID="drpStatus" runat="server" Width="180px"></asp:DropDownList></div>
     
    </div>

         <div style="width:100% ; float:right; margin:10px;">
                   
                    <div class="registerValue">
                           <asp:Button id="btnOk" runat="server" OnClick="btnOk_Click" Text="تایید"/>
                        <//div></div>
    </form>
</body>
</html>
