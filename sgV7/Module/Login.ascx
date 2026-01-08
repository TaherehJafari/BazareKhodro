<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Login.ascx.cs" Inherits="Module_Login" %>
<%@ Register Src="~/Module/Registration.ascx" TagPrefix="uc1" TagName="Registration" %>

<%--ماژول فرم ورود به سایت است--%>
<div class="product_title_top form-group"><%=Resources.Resource.Login %></div>
<div runat="server" id="login">
    <div class="user col-md-12 col-sm-12 col-xs-12" style="margin-top: 15px">
        <div class="registerField">
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                ControlToValidate="txtUserName" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                ForeColor="Red"></asp:RequiredFieldValidator>
            <i class="glyphicon glyphicon-envelope"></i>
            <asp:Label ID="LblUserLogin" runat="server"></asp:Label>
        </div>
        <div class="registerValue1">
            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" dir="auto"></asp:TextBox>
            <asp:RegularExpressionValidator ID="regexEmailValid" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txtUserName" ErrorMessage="<%= string.Format(Resources.Resource.CheckFortmat, Resources.Resource.Email) %>" ForeColor="Red" Font-Size="12px"></asp:RegularExpressionValidator>

        </div>
    </div>
    <div class="form-group pass col-md-12 col-sm-12 col-xs-12">
        <div class="registerField">
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                ControlToValidate="txtPassword" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                ForeColor="Red"></asp:RequiredFieldValidator>
            <i class="glyphicon glyphicon glyphicon-lock"></i>
            <asp:Label ID="Label2" runat="server" Text="<%$Resources:Resource, Password %>"></asp:Label>
        </div>
        <div class="registerValue1">
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" dir="auto"></asp:TextBox>
        </div>
    </div>
    <div class="form-group col-md-12 col-sm-12 col-xs-12 text-center">
        <div class="registerValue1">
            <p>
                <asp:Label ID="LabelNotice" runat="server" Visible="False" ForeColor="red"></asp:Label>
            </p>
            <%--<asp:Button ID="btnEnter" runat="server" ValidationGroup="Save" class="btn btn-sm btn-success" Style="width: auto;" Text="<%$Resources:Resource, Login %>" OnClick="btnEnter_Click" />--%>
            <asp:LinkButton ID="btnEnter" Text="  <%$Resources:Resource, Login %>   " ValidationGroup="Save" class="btn btn-sm btn-success"  OnClick="btnEnter_Click" Style="width: auto;" runat="server">
                                                 
            </asp:LinkButton>

            <%--<a href="register.aspx" class="pull-left blk-reg">
                <div class="btn btn-info"><%=Resources.Resource.Register %></div>
            </a>--%>
            <p>
                <asp:HyperLink ID="HyperLink2" Text="<%$Resources:Resource, ForgetPassword %>" NavigateUrl="~/ForgetPassword.aspx" runat="server" ForeColor="red"> </asp:HyperLink>
            </p>
        </div>
    </div>
</div>
<div runat="server" id="divRegister" visible="false">
    <uc1:Registration runat="server" ID="ucRegistration" />
</div>

<script type="text/javascript">
    function ParentOpration() {
        window.top.window.AfterLoginOp();
    }
</script>
