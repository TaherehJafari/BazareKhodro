<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="SignIn.aspx.cs" Inherits="SignIn" %>
<%@ Register Src="~/Module/SignIN.ascx" TagName="login" TagPrefix="NN" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="Themes/Public/shop/css/domtab.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">

   <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">
    <style>
        #Wrraper > div {
  background-color: #fff;
}
    </style>

    <div id="register">
     <NN:login runat="server"   ID="loginUser"/>


            <div class="registerarti">

<p class="pictures"></p>
       <p> تازه وارد هستید؟
</p>
        <p>
برای تکمیل فرآیند خرید خود ثبت نام کنید
            </p>

                
                <p class="linkreg">  
                    <asp:HyperLink ID="lblShop" Text="ثبت نام در سایت" NavigateUrl="Reg.aspx" runat="server" CssClass="regbt"> </asp:HyperLink>
                    
                </p>


        <p>
با عضویت در سایت تجربه متفاوتی از خرید اینترنتی داشته باشید. وضعیت سفارش خود را پیگیری نموده و سوابق خریدتان را مشاهده کنید. 
            </p>
   

    </div>



    </div>


        </div></div>
       </div>

</asp:Content>

