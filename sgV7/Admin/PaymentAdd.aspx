<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentAdd.aspx.cs" Inherits="Admin_Payment" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
<script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
        
    <script type="text/javascript" >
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
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional"  >
        <contenttemplate>
   <div class="DivFieldsContainerSection">

        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">بانک</div>
<asp:DropDownList ID="drpBank" OnSelectedIndexChanged="drpBank_SelectedIndexChanged"  AutoPostBack="true" runat="server"></asp:DropDownList>
              </div>
            </div>
         </div>
         <br />

        <div class="Clear" runat="server" id="UserName" visible="false" >
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">شناسه</div>
        <asp:TextBox runat="server" ID="txtUserName"  Width="400px" style="font-family:Tahoma; border:1px solid #dddddd;" ToolTip="" />
      </div>
            </div>
         </div>


         <br />
        <div class="Clear" runat="server" id="Password" visible="false" >
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">پسورد</div>
        <asp:TextBox runat="server" ID="txtPassword"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px" runat="server" id="Pin" visible="false" >
      <div class="DivFieldSection"  >
        <div  class="Label">
    <asp:Label ID="lblTxt" runat="server" Text="Label"></asp:Label> </div>
        <asp:TextBox runat="server" ID="txtValue"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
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
        <asp:PostBackTrigger ControlID = "btnSubmit"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>