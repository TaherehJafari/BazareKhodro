<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SignIN.ascx.cs" Inherits="Module_SignIN" %>

 <div class="product_title_top">ورود مشتریان</div>

          <%--<div class="register_title">
            در صورتیکه مشتری قبلی فروشگاه می باشید با وارد کردن پست الکترونیک و رمز عبور خود 
                به بخش ويژه مشتریان وارد خواهید شد.
          </div>--%>
    <div id="login">
          <div class="register">
             <div class="registerField">
                 <asp:Label ID="Label1" runat="server" Text="شناسه کاربری:"></asp:Label>
             </div>         
            <div class="registerValue">
               <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
               <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
           ControlToValidate="txtUserName" Display="Dynamic" ErrorMessage="*"   ValidationGroup="Save"
           ForeColor="Red"></asp:RequiredFieldValidator>
   
              </div>
            </div>

   
          <div class="register">
             <div class="registerField">
                 <asp:Label ID="Label2" runat="server" Text="رمز عبور:"></asp:Label>
             </div>
            <div class="registerValue">
               <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
               <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
           ControlToValidate="txtPassword" Display="Dynamic" ErrorMessage="*"  ValidationGroup="Save"
           ForeColor="Red"></asp:RequiredFieldValidator>
   
              </div>
            </div>

          <div class="register">
             <div class="registerField">
                
             </div>
            <div class="registerValue">
         <asp:Label ID="LabelNotice" runat="server" Font-Names="Tahoma" Visible="False" 
           Font-Size="9pt" ForeColor="red"></asp:Label>
       
       <asp:Button ID="btnEnter" runat="server" Font-Names="Tahoma"  ValidationGroup="Save" class="but1"
            Text="ورود" OnClick="btnEnter_Click" />
              </div>
            </div>
        
         <%-- <div id="divloginFail" runat="server" visible="false">
             <asp:Label ID="Label3" runat="server" Font-Names="Tahoma" 
           Font-Size="9pt" Text="رمز عبور یا شناسه کاربری ناصحیح است" ForeColor="Red"></asp:Label> 
              </div> --%>
        
       <%--<asp:PlaceHolder ID="responsepage" runat="server" Visible="False">

         <div id="divloginOk" runat="server" visible="false">
            
             <asp:Label ID="lblName" runat="server" Font-Names="Tahoma"
           Font-Size="9pt" ></asp:Label>
              <asp:Label ID="Label3" runat="server" Font-Names="Tahoma" 
           Font-Size="9pt" Text=" خوش آمدید."></asp:Label>
             <br />
             <asp:LinkButton runat="server" ID="lbOrder" Text="پیگیری سفارش"></asp:LinkButton><br />
             <asp:LinkButton runat="server" ID="LinkButton1" Text="پیگیری سوابق خرید"></asp:LinkButton><br />
             <asp:LinkButton runat="server" ID="lbEditProfile" Text="ویرایش پروفایل" OnClick="lbEditProfile_Click"></asp:LinkButton><br />
         </div>
             </asp:PlaceHolder>--%>

      </div>
