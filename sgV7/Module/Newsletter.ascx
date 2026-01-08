<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Newsletter.ascx.cs" Inherits="Module_Newsletter" %>
<div class="EmailDiv">
    <div class="form-horizontal">
        <div class="form-group" runat="server"  >
            <div class="col-sm-6">
                <asp:Label ID="Label1" runat="server" Text="<%$Resources:Resource, Name %>" ></asp:Label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="نام خود را وارد نمایید"></asp:TextBox>
            </div>
        </div>
    
        <div class="form-group" runat="server" >
            <div class="col-sm-6">
                <asp:Label ID="lblMobile" runat="server" Text="<%$Resources:Resource, Mobile %>" ></asp:Label>
                <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" placeholder="موبایل خود را وارد نمایید"></asp:TextBox>
            </div>
        </div>
            <div class="form-group" runat="server" >
            <div class="col-sm-6">
                <asp:Label ID="lblEmail" runat="server" Text="<%$Resources:Resource, Email %>" ></asp:Label>              
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="ایمیل خود را وارد نمایید"></asp:TextBox>
                  <asp:RegularExpressionValidator ID="regexEmailValid" runat="server" Style="color: red;width: 100%;" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txtEmail" ErrorMessage="(فرمت ایمیل اشتباه است)"></asp:RegularExpressionValidator>
            </div>
        </div>
        <div class="form-group btn-send">
            <div class="col-sm-6">
                <asp:Button ID="BtnSubmit" runat="server" Text="<%$Resources:Resource, Save %>" CssClass="btn btn-primary center-block" OnClick="BtnSubmit_Click"
                    OnClientClick="this.disabled = true;" UseSubmitBehavior="false" />
            </div>
        </div>
      
    </div>
    <script>
        function success(c, n) { alert(c) } function Fail(c) { alert(c) }
    </script>

</div>
