<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="FormOrder.aspx.cs" Inherits="FormOrder" %>

<%@ Register src="Module/FormRender.ascx" tagname="FormRender" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
    <style>
        .forminner .DivFieldSection .Clear {
  width: 100% !important;
  float: right;
}
        .forminner .DivFieldSection .formdrop, .forminner .DivFieldSection .formtxt {
  border: 1px solid #c1c1c1 !important;
  border-radius: 5px;
  min-height:32px !important;
  width:40% !important;
}

    </style>
       <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">

            <div class="forminner">  <uc1:FormRender ID="FormRender" runat="server" /></div>

            </div></div></div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">
</asp:Content>

