<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderDetailPublic.aspx.cs" Inherits="Admin_OrderDetailPublic" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head>
<link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admin/Js/jquery.min.js"></script>
<script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
          <link href="../Themes/Admin/Styles/style_admin.css" rel="stylesheet" />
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
    <div>

         <div class="register">
             <div class="registerField">نوع سفارش :</div>
             <div class="registerValue">
               <asp:Label ID="lblOrderType" runat="server"></asp:Label>
                
              </div>
            </div>
          <div class="register">
             <div class="registerField"> سفارش دهنده :</div>
             <div class="registerValue">
               <asp:Label ID="lblRegId" runat="server"></asp:Label>
               <asp:HiddenField id="hfRegId" runat="server"/>
              </div>
            </div>
               <div class="register">
             <div class="registerField">کد:</div>
             <div class="registerValue">
               <asp:Label ID="lblCode" runat="server"></asp:Label>
              </div>
            </div>

          <div class="register">
             <div class="registerField">تاریخ:</div>
             <div class="registerValue">
               <asp:Label ID="lblDate" runat="server"></asp:Label>
              </div>
            </div>

            <div class="register">
             <div class="registerField" style="width:120px;">سفارش دهنده:</div>
             <div class="registerValue">
              <asp:Label ID="lblUserId" runat="server"></asp:Label>
              </div>
            </div>

        <div class="register">
          <div class="registerField" style="width:120px;">نوع کارت یا فرم:</div>
          <div class="registerValue">
         <asp:Label ID="lblCartType" runat="server"></asp:Label>
          </div>
       </div>
         <div class="register">
          <div class="registerField">عنوان :</div>
          <div class="registerValue">
         <asp:Label ID="lblTitle" runat="server"></asp:Label>
          </div>
             
       </div>

         <div class="register">
          <div class="registerField" style="width:120px;">تعداد تقریبی:</div>
          <div class="registerValue">
         <asp:Label ID="lblCount" runat="server"></asp:Label>
          </div>
             
       </div>

           <div class="register">
          <div class="registerField" style="width:120px;">ابعاد تقریبی:</div>
          <div class="registerValue">
               <asp:Label ID="lblDimensions" runat="server"></asp:Label>
            
          </div>
       </div>
         
         <div>
           <div class="register">
             <div class="registerField">قیمت:</div>
             <div class="registerValue">
                <asp:Label ID="lblPrice" runat="server"></asp:Label>
              </div>
            </div>

        <div class="register">
          <div class="registerField" style="width:120px;">مدت تقریبی تحویل:</div>
          <div class="registerValue">
       <asp:Label ID="lblTime" runat="server"></asp:Label>
          </div>
       </div>
      <div class="register" runat="server" id="divFile" visible="false">
          <div class="registerField" style="width:120px;">فایل سفارش:</div>
          <div class="registerValue">
                <asp:Button id="btnDownload" runat="server" Text="فایل سفارش" OnClick="btnDownload_Click"/>
              
          </div>
       </div>
               <div class="register">
          <div class="registerField" style="width:120px;">شرح وتوضیحات:</div>
          <div class="registerValue">
        <asp:Label ID="lblDescription" runat="server"></asp:Label>
          </div>
       </div>
                     </div>
        <br /><hr />
    <div class="register">
          <div class="registerField" style="width:120px;">تغییر وضعیت:</div>
          <div class="registerValue">
        <asp:DropDownList ID="drpChangeStatus" runat="server">

        </asp:DropDownList>
          </div>
       </div>

           <div style="width:100%;float:right;direction:rtl;">
             <asp:Button id="btnchangeStatus" runat="server" OnClick="btnchangeStatus_Click" Text="تایید"/>
               <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
             </div>
            
              
    </div>
    </form>
</body>
</html>
