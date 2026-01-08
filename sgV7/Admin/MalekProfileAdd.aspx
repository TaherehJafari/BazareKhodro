<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MalekProfileAdd.aspx.cs" Inherits="Admin_MalekProfile" %>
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
        <div  class="Label">MelkId_fk: </div>
<asp:DropDownList ID="drpMelk" runat="server"
                    Font-Names="Tahoma" 
                    Width="150px">
                </asp:DropDownList>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام</div>
        <asp:TextBox runat="server" ID="txtName"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام خانوادگی</div>
        <asp:TextBox runat="server" ID="txtFamily"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">ایمیل</div>
        <asp:TextBox runat="server" ID="txtEmail"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">موبایل</div>
        <asp:TextBox runat="server" ID="txtMobile"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">تلفن</div>
        <asp:TextBox runat="server" ID="txtTell"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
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