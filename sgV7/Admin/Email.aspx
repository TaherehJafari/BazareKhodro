<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Email.aspx.cs" Inherits="Admin_EmailAdd" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<title>تنظیمات ارسال پیامک</title>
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
        }
        .DivFieldSection {
        text-align:right !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
                 <asp:Panel ID="Panel4" runat="server" GroupingText="::. توجه .::" 
                        Style="color: #fff !important; font-family: Tahoma;
                                                    font-size: 12px; direction: rtl; width: 100%; text-align:justify; margin-bottom:10px;background-color:#199DBF;color:#fff;padding:10px;
                                                    border-radius:3px;-o-border-radius:3px;-moz-border-radius:3px;-ms-border-radius:3px;-webkit-border-radius:3px;" >
                        <div class="divrtl">
                            <div style="color:#fff;line-height:1.9;">
                                کاربر گرامی : لطفا آدرس smtp را بدرستی وارد نمایید. به طور مثال در هنگام استفاده 
                                از آدرس Yahoo از <span style="color:#FCDA31;font-weight:bold;font-family:verdana;">smtp.mail.yahoo.com</span> و در هنگام 
                                استفاده از آدرس Gmail از آدرس<span style="color:#FCDA31;font-weight:bold;font-family:verdana;">smtp.gmail.com  
                                </span>را درج نمایید.  
                              
                            </div>
                        </div>
                    </asp:Panel>

      <div class="emaill" style="border:1px solid #297395;padding:10px;border-radius:3px;-o-border-radius:3px;-ms-border-radius:3px;
-moz-border-radius:3px;-webkit-border-radius:3px;
">
        <div class="Clear">
               <div class="divRight" style="width:520px;color:#fff;"  >
      <div class="DivFieldSection"  >
        <div  class="Label">ایمیل</div>
        <asp:TextBox runat="server" ID="txtUserName"  Width="400px" style="font-family:Tahoma; border:1px solid #ddd;height:28px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server" ForeColor="Red"  ValidationGroup="SaveInfo"  ClientIDMode="Static" ID="vldRqUserName" Display="Dynamic" ControlToValidate="txtUserName" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         
        <div class="Clear">
               <div class="divRight" style="width:520px;color:#fff;"  >
      <div class="DivFieldSection"  >
        <div  class="Label">پسورد</div>
        <asp:TextBox runat="server" ID="txtPassword"  Width="400px" style="font-family:Tahoma; border:1px solid #ddd;height:28px;" ToolTip="" />
        <asp:RequiredFieldValidator runat="server"   ValidationGroup="SaveInfo"   ForeColor="Red"   ClientIDMode="Static" ID="vldRqPassword" Display="Dynamic" ControlToValidate="txtPassword" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>


               <div class="Clear">
               <div class="divRight" style="width:520px;color:#fff;"  >
      <div class="DivFieldSection"  >
        <div  class="Label">Smtp</div>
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