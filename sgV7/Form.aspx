<%@ Page Title="" Language="C#" AutoEventWireup="true"    CodeFile  ="Form.aspx.cs" Inherits="Form" %>

<%@ Register Src="Module/FbRender.ascx" TagName="FormRender" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .form-build {
            margin-top: 20px;
            margin-bottom: 20px;
            background: #f7f7f7;
            padding: 0px 15px 15px 15px;
            border: 1px solid #e2e2e2;
            border-radius: 8px;
        }
       	.form-inline .form-control {
    width: auto;
    float: left!important;

}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
        
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>

    <div class="Form-pg container fullPage">

      

    
        <div class="form-build col-md-12 col-sm-12 col-xs-12">
            <%--<link href="Themes/Admintheme/Module/forminfo.css" rel="stylesheet" type="text/css" />--%>
           
            <uc2:FormRender ID="Formsaz" runat="server"  />
        </div>
    </div>
</asp:Content>

