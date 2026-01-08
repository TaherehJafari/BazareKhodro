<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="ProductSearchPage.aspx.cs" Inherits="Admin_ProductSearchPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        iframe {
  border: solid 2px #164A6B !important;
  height:auto;
  min-height:629px;
}

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div>
    <iframe src="ProductSearchAttribute.aspx" width="100%"></iframe>
        </div>
</asp:Content>

