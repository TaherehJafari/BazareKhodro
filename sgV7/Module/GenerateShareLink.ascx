<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GenerateShareLink.ascx.cs" Inherits="Module_GenerateShareLink" %>
<link href="../Themes/ModuleCss/ContentSharing.css" rel="stylesheet" />

<div style="width: 100%; float: right;margin-bottom: 30px;background: #eee;">
    <p style="background: #b6e0e7;margin-bottom: 0;padding: 5px;font-size: 14px;"><%=Resources.Resource.SharingInSocialMedia %></p>
    <div style="width: 25%; float: right; text-align: right; direction: ltr;padding: 10px;">
        <i><%=Resources.Resource.ShareOnFacebook %></i>&nbsp;<i style="margin-bottom: 3px;" class="fab fa-facebook-f font-hover face"></i>&nbsp;<asp:CheckBox ID="chkFacebook" runat="server" /><br />
        <i><%=Resources.Resource.ShareOnTwitter %></i>&nbsp;<i style="margin-bottom: 3px;" class="fab fa-twitter font-hover twit"></i>&nbsp;<asp:CheckBox ID="chkTwitter" runat="server" /><br />
        <i><%=Resources.Resource.ShareOnGooglePlus %></i>&nbsp;<i style="margin-bottom: 3px;" class="fab fa-google-plus-g font-hover gogle"></i>&nbsp;<asp:CheckBox ID="chkGooglePlus" runat="server" /><br />
        <i><%=Resources.Resource.ShareOnTelegram %></i>&nbsp;<i style="margin-bottom: 3px;" class="fab fa-telegram-plane font-hover tlgram"></i>&nbsp;<asp:CheckBox ID="chkTelegram" runat="server" /><br />

        <asp:Button ID="btnCodeGenerator" runat="server" Text="دریافت کد" OnClick="btnCodeGenerator_Click" CssClass="btn btn-success" Style="margin-top: 20px;" /><br />
    </div>
    <div style="width: 75%; float: right;padding: 10px;">
        <asp:TextBox CssClass="" ID="txtCode" Style="direction: ltr" TextMode="MultiLine" Width="100%" Height="150px" runat="server"></asp:TextBox>
    </div>
</div>
