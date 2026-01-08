<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SiteInfoAdd.aspx.cs" Inherits="Admin_SiteInfo" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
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
    <asp:HiddenField ID="hfImagename" runat="server" />
   <div class="DivFieldsContainerSection">
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">عنوان</div>
        <asp:TextBox runat="server" ID="txtName"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
          <div  class="Label">ایکون: </div>
          <asp:FileUpload ID="FileUpload" runat="server" />
       <asp:Image ID="ProductImage" Visible="false"  runat="server" />
                    <div class="DivFieldSection" style="direction: rtl" runat="server" id="SizeImage">
                            سایز عکس 
                                         <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                            <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                        </div>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">اطلاعات</div>
        <asp:TextBox runat="server" ID="txtInfo"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqInfo" Display="Dynamic" ControlToValidate="txtInfo" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
      <br />
          <div id="Div3" class="DivFieldSection">
<asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit"  onclick="btnSubmit_Click" />
<asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false" 
                  onclick="btnDeleteImage_Click1" />
          </div>
</contenttemplate>
          <Triggers>
        <asp:PostBackTrigger ControlID = "btnSubmit"/>
        <asp:PostBackTrigger ControlID = "btnDeleteImage"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>