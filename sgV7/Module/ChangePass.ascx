<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ChangePass.ascx.cs" Inherits="Module_ChangePass" %>


    <div class="col-md-12 noPad">
        <h3 class="title-change titr-pg">
            <%=Resources.Resource.ChangePassword %>
        </h3>
    </div>
<div id="login" class="col-md-12 col-sm-12 col-xs-12 noPad">
    <div class="form-group col-md-6 col-md-offset-3">
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
            ControlToValidate="txtOldPass" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
            ForeColor="Red"></asp:RequiredFieldValidator>
        <asp:Label ID="Label1" runat="server" Text="<%$Resources:Resource, OldPassword %>" ></asp:Label>
        <asp:TextBox ID="txtOldPass" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
    </div>
    <div class="form-group col-md-6 col-md-offset-3">
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
            ControlToValidate="txtPassword" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
            ForeColor="Red"></asp:RequiredFieldValidator>
        <asp:Label ID="Label2" runat="server" Text="<%$Resources:Resource, NewPassword %>"  ></asp:Label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
    </div>
    <div class="form-group col-md-6 col-md-offset-3">
        <asp:CompareValidator ID="RequiredFieldValidator3" runat="server"
            ControlToValidate="txtRePass" ControlToCompare="txtPassword" Display="Dynamic" ErrorMessage="<%$Resources:Resource, Confirmpassword %>"  ValidationGroup="Save"
            ForeColor="Red"></asp:CompareValidator>
        <asp:Label ID="Label3" runat="server" Text="<%$Resources:Resource, RepeatNew %>"  ></asp:Label>
        <asp:TextBox ID="txtRePass" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
    </div>
    <div class="form-group col-md-6 col-md-offset-3">
        <asp:Button ID="btnEnter" CssClass="btn btn-primary center-block" runat="server" Text="<%$Resources:Resource, Save %>"  OnClick="btnEnter_Click" ValidationGroup="Save" />
        <asp:Label ID="LabelNotice" runat="server" Visible="false" ForeColor="red"></asp:Label>
    </div>
</div>

