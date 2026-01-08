<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RssAdd.aspx.cs" Inherits="Admin_Rss" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" type="text/css" />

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
        <div  class="Label">عنوان</div>
        <asp:TextBox runat="server" ID="txtTitle"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />   <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">ادرس</div>
        <asp:TextBox runat="server" ID="txtAdress"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqAdress" Display="Dynamic" ControlToValidate="txtAdress" ErrorMessage="*"></asp:RequiredFieldValidator>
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