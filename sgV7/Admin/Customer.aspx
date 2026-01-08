<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Customer.aspx.cs" Inherits="Admin_Customer" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
<script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
        
    <script type="text/javascript" >
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function OpenUser(Id) {
            top.location.href = "ShopUser.aspx?Id=" + Id;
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

      <div class="divRight" style="width:350px" visible="false"  runat="server" id="UserName" >
      <div class="DivFieldSection"  >
        <div  class="Label">نام کاربری </div>

          <asp:HyperLink ID="btnuser" NavigateUrl="#"  runat="server"></asp:HyperLink>
           </div>
                   
            </div>
 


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
                    Font-Names="Tahoma" 
                    Width="200px">
                </asp:DropDownList>
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"    ClientIDMode="Static" ID="vldRqProvinceId" Display="Dynamic" ControlToValidate="drpProvince" InitialValue="" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>


         <br />

        <div class="Clear">
               <div class="divRight" style="width:350px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">ایمیل</div>
        <asp:TextBox runat="server" ID="txtEmail"  Width="200px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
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

</contenttemplate>

       </asp:UpdatePanel>
    </form>
</body>
</html>