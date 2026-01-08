<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CmsUserAdd.aspx.cs" Inherits="Admin_CmsUserAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admin/Js/jquery.min.js"></script>
<script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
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
 
                  <br />       
        <div class="Clear">
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام</div>
        <asp:TextBox runat="server" ID="txtName"  Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
      
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام خانوادگی</div>
        <asp:TextBox runat="server" ID="txtLastName"  Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqLastName" Display="Dynamic" ControlToValidate="txtLastName" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />

        <div class="Clear">

 
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">استان: </div>
<asp:DropDownList ID="drpProvince" runat="server"
                    Font-Names="Tahoma"  OnSelectedIndexChanged="drpProvince_SelectedIndexChanged" AutoPostBack="true"
                    Width="200px">
                </asp:DropDownList>
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"    ClientIDMode="Static"    ID="vldRqProvinceId" Display="Dynamic" ControlToValidate="drpProvince" InitialValue="" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>

        <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">شهر: </div>
<asp:DropDownList ID="drpCity" runat="server"
                    Font-Names="Tahoma" 
                    Width="200px">
                </asp:DropDownList>
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"    ClientIDMode="Static" ID="RequiredFieldValidator3" Display="Dynamic" ControlToValidate="drpCity" InitialValue="" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
 
               <br />
         <div class="Clear">
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label"> رمزعبور </div>
        <asp:TextBox runat="server" ID="txtPass"    Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server"    ForeColor="Red"    ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtPass" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>

      </div>
            </div>

               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">تکرار رمزعبور </div>
        <asp:TextBox runat="server" ID="txtRPass"    Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"    ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtRPass" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>
          
            </div>
               <asp:CompareValidator  ID="CompareValidator1"  runat="server" ControlToCompare="txtPass" ForeColor="Red" ControlToValidate="txtRPass"  ErrorMessage="پسورد یکسان نمی باشد"></asp:CompareValidator>
               </div>
         </div>


         <br />

        <div class="Clear">
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">ایمیل(شناسه کاربر):</div>
        <asp:TextBox runat="server" ID="txtEmail"  Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"    ClientIDMode="Static" ID="RequiredFieldValidator4" Display="Dynamic" ControlToValidate="txtEmail" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>

      </div>
            </div>
     
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">موبایل</div>
        <asp:TextBox runat="server" ID="txtMobile"  Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">تلفن</div>
        <asp:TextBox runat="server" ID="txtTell"  Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqTell" Display="Dynamic" ControlToValidate="txtTell" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
    
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">کد پستی</div>
        <asp:TextBox runat="server" ID="txtPostalCode"  Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />

               <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">آدرس</div>
        <asp:TextBox runat="server" ID="txtAdress"  Width="400px" TextMode="MultiLine" Rows="2"   style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqAdress" Display="Dynamic" ControlToValidate="txtAdress" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
       <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">توضیحات</div>
        <asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine" Rows="2"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
               <div class="Clear">
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">فعال</div>
             <asp:CheckBox ID="ChbActive" Checked="true" runat="server" />
      </div>
            </div>
         </div>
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
