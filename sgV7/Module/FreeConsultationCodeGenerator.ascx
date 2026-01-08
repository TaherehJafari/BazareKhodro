<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FreeConsultationCodeGenerator.ascx.cs" Inherits="Module_FreeConsultationCodeGenerator" %>
<div style="width: 100%; float: right;margin-bottom: 30px;background: #eee;">
    <p style="background: #b6e0e7;margin-bottom: 0;padding: 5px;font-size: 14px;"><%=Resources.Resource.FreeConsultation %></p>
    <div style="width: 25%; float: right; text-align: right; direction: ltr;padding: 10px;">
        <asp:Button ID="btnCodeGenerator" runat="server" Text="دریافت کد" OnClick="btnCodeGenerator_Click" CssClass="btn btn-success" Style="margin-top: 20px;" /><br />
    </div>
    <div style="width: 75%; float: right;padding: 10px;">
        <asp:TextBox CssClass="" ID="txtCode" Style="direction: ltr" TextMode="MultiLine" Width="100%" Height="150px" runat="server"></asp:TextBox>
    </div>
</div>