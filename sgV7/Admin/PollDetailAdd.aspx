<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PollDetailAdd.aspx.cs" Inherits="Admin_PollDetailAdd" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" type="text/css" />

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
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام گزینه</div>
        <asp:TextBox runat="server" ID="txtName"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
      <br />
          <div id="Div3" class="DivFieldSection">
<asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit"  onclick="btnSubmit_Click" />
          </div>
</contenttemplate>
          <Triggers>
        <asp:AsyncPostBackTrigger ControlID = "btnSubmit"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>