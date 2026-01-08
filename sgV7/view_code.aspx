<%@ Page Language="C#" AutoEventWireup="true" CodeFile="view_code.aspx.cs" Inherits="view_code" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
   
    <div dir="rtl" align="center" 
        style="margin: 0 auto; font-family: tahoma; height: 374px;">

        <div  class="SuccessfulRegistration">
        &nbsp;<br />
        <br>
        <asp:Label ID="Label3" runat="server" 
            Text="ثبت اطلاعات با موفقیت انجام شد ،کد پیگیری:"></asp:Label>
        <br />
        </br>
        <br />
        <asp:Label ID="lblPeygiri" CssClass="SuccessfulRegistrationCode"   runat="server" ></asp:Label>
        <br />
 <br />
  <asp:Label ID="Label1" CssClass="KeepSuccessfulRegistration" runat="server" 
            Text="مشتری گرامی کد رهگیری خود را به منظور پیگیری سفارش نزد خود نگه دارید."></asp:Label>
    </div>
        <br />
        <br /><br />
         <div runat="server" id="dvPass" visible="false" >
             <span>کاربر گرامی جهت استفاده مجدد از سیستم نام کاربری و رمز عبور شما بصورت زیر است:</span>
         
             <span>نام کاربری:</span>
              <asp:Label ID="lblusernam" runat="server"></asp:Label>
        
             <span>رمز عبور:</span>
            <asp:Label ID="lblpass" runat="server" ></asp:Label>
        
    </div>
        </div>
    </asp:Content>