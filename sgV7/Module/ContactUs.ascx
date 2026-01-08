<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ContactUs.ascx.cs" Inherits="Module_ContactUs" %>

<%--ماژول فرم تماس با ما در سایت است--%>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<script >
    function SuccessSubmit(Msg) {
        alert(Msg);
    }


</script>


<asp:Label ID="LblTitleModule" runat="server" Text="" ClientIDMode="Static" CssClass="LblTitleContactUs" >
    <Info:Info runat="server" ID="Info3" PublicId="10" />
</asp:Label>

<div class="form-horizontal">
    <div class="form-group">
        <div class="col-sm-6">
            <asp:TextBox ID="txtNameModule" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, Name %>" ></asp:TextBox>
            <asp:RequiredFieldValidator ID="vldRqLink0M" runat="server" ClientIDMode="Static" ControlToValidate="txtNameModule"
                Display="Dynamic" ErrorMessage="*" ValidationGroup="SaveModule" ForeColor="Red" style="position: absolute;top: 7px;right:1px">
            </asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-6">
            <asp:TextBox ID="txtFamily" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, LastName %>" ></asp:TextBox>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-6">
            <asp:TextBox ID="txtEmailModule" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, Email %>"></asp:TextBox>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-6">
            <asp:TextBox ID="txtTitleModule" runat="server" CssClass="form-control" placeholder="<%$Resources:Resource, Subject %>"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2M" runat="server" ClientIDMode="Static" ValidationGroup="SaveModule"
                ControlToValidate="txtTitleModule" Display="Dynamic" ErrorMessage="*" ForeColor="Red" style="position: absolute;top: 7px;right:1px">
            </asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-6">
            <asp:TextBox ID="txtContactModule" ClientIDMode="Static" runat="server" Rows="3" TextMode="MultiLine" CssClass="form-control" class="txtContact" placeholder="<%$Resources:Resource, Text %>"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3M" runat="server" ClientIDMode="Static" ValidationGroup="SaveModule"
                ControlToValidate="txtContactModule" Display="Dynamic" ErrorMessage="*" ForeColor="Red" style="position: absolute;top: 7px;right:1px"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-6">
        <%--     OnClientClick= "this.disabled = true; this.value = '...';"--%>
            <asp:Button ID="btnSendModule" CssClass="btn btn-primary pull-left" ClientIDMode="Static" runat="server" Text="<%$Resources:Resource, Save %>" class="btnSendModule" OnClick="btnSend_Click" ValidationGroup="SaveModule"
          />
        </div>
    </div>
</div>
