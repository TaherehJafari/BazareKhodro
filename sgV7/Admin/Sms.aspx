<%@ Page Title="" Language="C#"  EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Sms.aspx.cs" Inherits="Admin_SmsAdd" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<title>تنظیمات ارسال پیامک</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
      <script type="text/javascript">


       function ShowPanelSearch() {
           if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
               document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
           else
               document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
 
       }






   </script>

        <script type="text/javascript" >
            function SuccessSubmit(msg) {
                alert(msg);
            }

     
    </script>



        <style>
        .divrtl {
        width: 100%; text-align:justify;
        font-family:"B Yekan" !important;
        font-size:13px;
        }
        legend {
        color:#fff !important;
        }
        .Label {
        text-align:right;
        color:#fff;
        }
        .DivFieldSection {
        text-align:right !important;
        }
            .Clear {
            padding:0 5px;
            }
            .DivFieldSection > input {
            margin-top:0 !important;
            }
            .innerserchdiv {
            padding:10px;
            }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">





       <asp:Panel ID="pnlSearch" GroupingText=""  style="direction:rtl; float:left;display:none"  runat="server" CssClass="innerserchdiv" >

               <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام کاربری</div>
        <asp:TextBox runat="server" ID="txtSetUser"  Width="400px"  ValidationGroup="SaveSetting" style="font-family:Tahoma; border:1px solid #ddd;height:27px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtSetUser" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">رمز عبور</div>
        <asp:TextBox runat="server" ID="txtSetPass"  Width="400px" ValidationGroup="SaveSetting"  style="font-family:Tahoma; border:1px solid #ddd;height:27px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator3" Display="Dynamic" ControlToValidate="txtSetPass" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
              
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">شماره فرستنده</div>
        <asp:TextBox runat="server" ID="txtSetSender"  Width="400px" ValidationGroup="SaveSetting" style="font-family:Tahoma; border:1px solid #ddd;height:27px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator4" Display="Dynamic" ControlToValidate="txtSetSender" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
      
               <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">شماره گیرنده</div>
        <asp:TextBox runat="server" ID="txtSetRecive"  Width="400px" ValidationGroup="SaveSetting"  style="font-family:Tahoma; border:1px solid #ddd;height:27px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator5" Display="Dynamic" ControlToValidate="txtSetRecive" ErrorMessage="*"></asp:RequiredFieldValidator>

      </div>
            </div>
         </div>
  
                      <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">متن پیامک</div>
        <asp:TextBox runat="server" ID="txtSetText"  Width="400px" ValidationGroup="SaveSetting"  style="font-family:Tahoma; border:1px solid #ddd;height:27px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator6" Display="Dynamic" ControlToValidate="txtSetText" ErrorMessage="*"></asp:RequiredFieldValidator>

      </div>
            </div>
         </div>
  
          <div id="Div3" class="DivFieldSection">
<asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit"  ValidationGroup="SaveSetting" onclick="btnSubmit_Click" />
          </div>

       </asp:Panel>



    
        <div class="topmenu-head">
        &nbsp;<asp:Panel ID="Panel1" GroupingText=""  style="direction:rtl; float:left;"  runat="server">

        <div class="DivFieldSection">
                 <input id="btnSearch" onclick="ShowPanelSearch();" type="button" class="Add" title="جستجو"  data-toggle="tooltip" data-original-title="Default tooltip"  />                
         
            </div>
        
    </asp:Panel>



            </div>


     <div style="border:1px solid #297395;padding:10px;border-radius:3px;-o-border-radius:3px;-ms-border-radius:3px;
-moz-border-radius:3px;-webkit-border-radius:3px;color:#fff;text-align:right;float:right;width:100%;
">
        <div class="Clear">
               <div class="divRight" style="width:520px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام کاربری</div>
        <asp:TextBox runat="server" ID="txtUserName"  Width="400px" style="font-family:Tahoma; border:1px solid #ddd;height:28px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"  ValidationGroup="SaveInfo"  ClientIDMode="Static" ID="vldRqUserName" Display="Dynamic" ControlToValidate="txtUserName" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         
        <div class="Clear">
               <div class="divRight" style="width:520px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">پسورد</div>
        <asp:TextBox runat="server" ID="txtPassword"  Width="400px" style="font-family:Tahoma; border:1px solid #ddd;height:28px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server"   ValidationGroup="SaveInfo"   ForeColor="Red"   ClientIDMode="Static" ID="vldRqPassword" Display="Dynamic" ControlToValidate="txtPassword" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
              
        <div class="Clear">
               <div class="divRight" style="width:520px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">شماره فرستنده</div>
        <asp:TextBox runat="server" ID="txtNumber"  Width="400px" style="font-family:Tahoma; border:1px solid #ddd;height:28px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server"  ValidationGroup="SaveInfo" ForeColor="Red"   ClientIDMode="Static" ID="vldRqNumber" Display="Dynamic" ControlToValidate="txtNumber" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
        
               <div class="Clear">
               <div class="divRight" style="width:520px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">آدرس سایت(URL)</div>
        <asp:TextBox runat="server" ID="txtUrl"  Width="400px" style="font-family:Tahoma; border:1px solid #ddd;height:28px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtUrl" ErrorMessage="*"></asp:RequiredFieldValidator>

      </div>
            </div>
         </div>
  
      
                   <div id="Div3" class="DivFieldSection">
<asp:Button ID="btnSaveInfo" runat="server" Text="ثبت" CssClass="Submit"  ValidationGroup="SaveInfo"  onclick="btnSaveInfo_Click" />
          </div>
         </div>




</asp:Content>