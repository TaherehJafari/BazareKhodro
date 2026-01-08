<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ContactUsAdd.aspx.cs" Inherits="Admin_ContactUs" %>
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
        <div  class="Label">نام</div>
        <asp:TextBox runat="server" ID="txtName"  Width="400px" style="font-family:Tahoma; border:1px solid #dddddd;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
       <br />

          <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام خانوادگی</div>
        <asp:TextBox runat="server" ID="txtFamily"  Width="400px" style="font-family:Tahoma; border:1px solid #dddddd;" ToolTip="" />
           </div>
            </div>
         </div>

        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">بخش</div>
        <asp:DropDownList ID="drpTitle" runat="server" Width="200px"></asp:DropDownList>
           </div>
            </div>
         </div>

         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">ایمیل</div>
        <asp:TextBox runat="server" ID="txtEmail"  Width="400px" style="font-family:Tahoma; border:1px solid #dddddd;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">موبایل</div>
        <asp:TextBox runat="server" ID="txtMobile"  Width="400px" style="font-family:Tahoma; border:1px solid #dddddd;" ToolTip="" />
     <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtMobile" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">عنوان</div>
        <asp:TextBox runat="server" ID="txtTitle"  Width="400px" style="font-family:Tahoma; border:1px solid #dddddd;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">توضیحات</div>
        <asp:TextBox runat="server" ID="txtDescription" Rows="3"  TextMode="MultiLine" Width="400px" style="font-family:Tahoma; border:1px solid #dddddd;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqDescription" Display="Dynamic" ControlToValidate="txtDescription" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
       <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">فایل</div>
          <asp:HiddenField runat="server" ID="hfFile" />
        <asp:FileUpload ID="FileUpload" runat="server" Width="403px" /></div>
                   <div>
                        <asp:Button ID="btnDownload"  CssClass="TicketDetailbtn" runat="server" Visible="false" Text="دانلود فایل"
                                                    OnClick="btnDownload_Click" />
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
               <asp:PostBackTrigger ControlID = "btnDownload"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>