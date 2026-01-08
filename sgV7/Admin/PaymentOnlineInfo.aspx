<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentOnlineInfo.aspx.cs" Inherits="Admin_PaymentOnlineInfo" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
<script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>

    <title></title>


</head>
<body>
    <form id="form1" runat="server">
   <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
  <div class="DivFieldsContainerSection">
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام</div>
     <asp:TextBox ID="txtName" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                    ControlToValidate="txtName" Display="Dynamic" ErrorMessage="*"
                    ForeColor="Red" ValidationGroup="SaveRegister"></asp:RequiredFieldValidator>      </div>
            </div>
         </div>
       <br />


              <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نام خانوادگی</div>
   <asp:TextBox ID="txtFamily" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                    ControlToValidate="txtFamily" Display="Dynamic" ErrorMessage="*"
                    ForeColor="Red" ValidationGroup="SaveRegister"></asp:RequiredFieldValidator>     </div>
            </div>
         </div>
       <br />


                    <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">کد ملی</div>
          <asp:TextBox ID="txtNationalcode" runat="server" Font-Names="Tahoma"
                    Width="150px"></asp:TextBox>
                <asp:CompareValidator ID="CompareValidator1" runat="server"
                    ControlToValidate="txtNationalcode" Display="Dynamic"
                    ErrorMessage="*لطفا عدد وارد نمایید" Font-Size="9pt" ForeColor="Red"
                    Operator="DataTypeCheck" Type="Integer" ValidationGroup="SaveRegister"></asp:CompareValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                    ControlToValidate="txtNationalcode" Display="Dynamic" ErrorMessage="*"
                    Font-Names="Tahoma" ForeColor="Red" ValidationGroup="SaveRegister"></asp:RequiredFieldValidator>    </div>
            </div>
         </div>
       <br />
                    <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">موبایل</div>
                  <asp:TextBox ID="txtMobile" runat="server" Font-Names="Tahoma"
                    Width="150px"></asp:TextBox>
                <%-- <asp:CompareValidator ID="CompareValidator6" runat="server" 
                                ControlToValidate="txtMobile" Display="Dynamic" 
                                ErrorMessage="*لطفا عدد وارد نمایید" Font-Size="9pt" ForeColor="Red" 
                                Operator="DataTypeCheck" Type="Integer" ValidationGroup="SaveRegister"></asp:CompareValidator>--%>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server"
                    ControlToValidate="txtMobile" Display="Dynamic" ErrorMessage="*"
                    Font-Names="Tahoma" ForeColor="Red" ValidationGroup="SaveRegister"></asp:RequiredFieldValidator>   </div>
            </div>
         </div>
       <br />



                            <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">پرداخت بابت</div>
                <asp:TextBox ID="txtWhyDescription" runat="server" Width="150px" TextMode="MultiLine"></asp:TextBox>  </div>
            </div>
         </div>
       <br />
                   <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>

                                        
                                  <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">روش پرداخت</div>
                               <asp:RadioButtonList ID="rblPayment" runat="server" AutoPostBack="True" Enabled="false"
                                            DataTextField="Name" DataValueField="Value" RepeatDirection="Horizontal" RepeatLayout="Table" Width="100%"
                                           CssClass="selectway">
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*" ForeColor="Red" ControlToValidate="rblPayment"
                                            SetFocusOnError="True" InitialValue=""> </asp:RequiredFieldValidator>  </div>
            </div>
         </div>
       <br />

                                                                                
                                  <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">بانک</div>
                               <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text"
                                                    DataValueField="Id" Font-Size="13px" Visible="false">
                                                </asp:DropDownList>  </div>
            </div>
         </div>
       <br />

                                                                         <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label"></div>
                            

                                        <asp:PlaceHolder ID="plcPayment" Visible="false" runat="server">
                                            <div class="alrigt">
                                                <asp:Label ID="lblTextNumber" runat="server" Text="" CssClass="Label"></asp:Label>
                                                <asp:TextBox ID="txtNumber" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="alrigt">
                                                <asp:Label ID="lblDate" runat="server" Text="" CssClass="Label"></asp:Label>
                                                <asp:TextBox ID="txtDate" runat="server"></asp:TextBox>
                                            </div>
                               
                                        </asp:PlaceHolder>  </div>
            </div>
         </div>
       <br />

                                    </ContentTemplate>
                                </asp:UpdatePanel>


                                    <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">مبلغ</div>
                               <asp:TextBox ID="txtPrice"  onkeypress="return isNumber(event)"  onkeyup="javascript:this.value=itpro(this.value);" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                    ControlToValidate="txtPrice" Display="Dynamic" ErrorMessage="*"
                    ForeColor="Red" ValidationGroup="SaveRegister"></asp:RequiredFieldValidator> 
              
                <asp:Label ID="lblPriceType" runat="server"></asp:Label>  </div>
            </div>
         </div>
       <br />


    
                            <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">وضعیت پرداخت</div>
                                      <asp:DropDownList ID="drpStatus"       runat="server">
                                        <asp:ListItem Text="تائید" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="در انتظار تائید " Value="2"></asp:ListItem>
                                        <asp:ListItem Text="عدم تائید" Value="3"   ></asp:ListItem>
                                        <asp:ListItem Text="پرداخت کمتر از مبلغ" Value="4"   ></asp:ListItem>
                                    </asp:DropDownList>  </div>
            </div>
         </div>
       <br />


                                  <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">توضیحات مدیریت</div>
 <asp:TextBox ID="txtDescription" runat="server" Width="150px" TextMode="MultiLine"></asp:TextBox>  </div>
            </div>
         </div>
       <br />
   






        <div class="register">
            <div class="registerField"></div>
            <div class="registerValue">
                <asp:Button ID="btnSubmit" runat="server" Font-Names="Tahoma" OnClick="btnSubmit_Click"
                     Text="ویرایش"
                    ValidationGroup="SaveRegister" CssClass="Submit" />
       
                <asp:Label ID="lblError" runat="server" Visible="false"></asp:Label>
            </div>
        </div>

    </div>
   <script type="text/javascript">
       function SuccessSubmit() {
           window.top.window.RefreshPage();
       }

       function fail(Msg) {
           success(Msg);
       }
        </script>

    <script type="text/javascript">

        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }

        function itpro(Number) {
            Number += '';
            Number = Number.replace(',', ''); Number = Number.replace(',', ''); Number = Number.replace(',', '');
            Number = Number.replace(',', ''); Number = Number.replace(',', ''); Number = Number.replace(',', '');
            x = Number.split('.');
            y = x[0];
            z = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(y))
                y = y.replace(rgx, '$1' + ',' + '$2');
            return y + z;
        }

    </script>

        
    </form>
</body>
</html>