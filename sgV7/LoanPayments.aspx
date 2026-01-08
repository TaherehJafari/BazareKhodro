<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoanPayments.aspx.cs" Inherits="LoanPayments" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

         <script src='<%= ResolveUrl("~/Themes/Public/shop/js/Custom.js")%>' type="text/javascript"></script>
  <%--  <link href='<%= ResolveUrl("~/Themes/Public/shop/css/Detail.css")%>' rel="stylesheet" />--%>
      <link href='<%=ResolveUrl("Themes/Public/Paging/css/CSS.css") %>' rel="stylesheet" />
    <%-- ----------------------------------------------%>
      <link href='<%= ResolveUrl("~/Themes/Public/shop/css/grd.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />


    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>   
     <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">

 <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">

    <script  type="text/javascript">
        function postRefId(refIdValue) {
            var form = document.createElement("form");
            form.setAttribute("method", "POST");
            form.setAttribute("action", "https://bpm.shaparak.ir/pgwchannel/startpay.mellat");
            form.setAttribute("target", "_self");
            var hiddenField = document.createElement("input");
            hiddenField.setAttribute("name", "RefId");
            hiddenField.setAttribute("value", refIdValue);
            form.appendChild(hiddenField);
            document.body.appendChild(form);
            form.submit();
            document.body.removeChild(form);
        }

        function postTejId(ordValue, paiceValue, merchantId, revertVale) {
            var form = document.createElement("form");
            form.setAttribute("method", "POST");
            form.setAttribute("action", "https://pg.tejaratbank.net/paymentGateway/page");
            form.setAttribute("target", "_self");
            var hiddenField = document.createElement("input");
            hiddenField.setAttribute("name", "amount");
            hiddenField.setAttribute("value", ordValue);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "paymentId");
            hiddenFieldUrl.setAttribute("value", paiceValue);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "merchantId");
            hiddenFieldUrl.setAttribute("value", merchantId);

            var hiddenFieldUrl = document.createElement("input");
            hiddenFieldUrl.setAttribute("name", "revertURL");
            hiddenFieldUrl.setAttribute("value", revertVale);

            form.appendChild(hiddenField);
            form.appendChild(hiddenFieldUrl);
            document.body.appendChild(form);
            form.submit();
            document.body.removeChild(form);
        }
    </script>
     <%--<asp:ScriptManager ID="ScriptManager1" runat="server" > </asp:ScriptManager>--%>
     <div class="product_title_top">پرداخت آنلاین</div>
     <div >
    برای پرداخت وجه از این طریق شما نیازمند کد 16 رقمی کارت رمز دوم و کد CVV2 می باشید
         </div>
    <div>
          <div class="register">
             <div class="registerField">مبلغ واریزی:</div>
             <div class="registerValue">
               <asp:TextBox ID="txtPrice" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                ControlToValidate="txtPrice" Display="Dynamic" ErrorMessage="*" 
                                ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
              <asp:Label ID="lblPriceType" runat="server"></asp:Label>
              </div>
            </div>

         <div class="register">
             <div class="registerField"></div>
             <div class="registerValue">
             <asp:RadioButtonList ID="rblTypePayment" runat="server"></asp:RadioButtonList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                ControlToValidate="rblTypePayment" Display="Dynamic" ErrorMessage="*" 
                                ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
            
              </div>
            </div>

           <div class="register">
          <div class="registerField"></div>
          <div class="registerValue">
                <asp:Button ID="btnSubmit" runat="server" Font-Names="Tahoma" Text="تکمیل مشخصات و پرداخت" 
                                ValidationGroup="Save1"  CssClass="but1" OnClick="btnSubmit_Click"/>
                <asp:Label id="aa" runat="server"></asp:Label>
              <asp:Label ID="lblMassage" runat="server" Visible="false"></asp:Label>
          </div>
       </div>

        </div>

        </div></div>
     </div>
    </asp:Content>