<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Dashbord.aspx.cs" Inherits="Post" %>

<%@ Register Src="~/Module/Info.ascx" TagPrefix="uc1" TagName="Info" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
   <div class="Dashbord-pg container fullPage">
   <div class="col-md-12 col-sm-12 col-xs-12" style="padding: 20px;">
       <uc1:Info runat="server" ID="Info" PublicId="37" />
</div>
   </div>





</asp:Content>

