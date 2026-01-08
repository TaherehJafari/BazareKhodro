<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderInfoDetail.aspx.cs" Inherits="FormBuilderInfoDetail" %>
<%@ Register Src="~/Module/FBRender.ascx" TagPrefix="uc2" TagName="FBRender" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <link href='<%# "Themes/Public/bootstrap/css/"+(GetLanguage()==true? "bootstrap.rtl.min.css":"bootstrap.min.css" )%>' rel="stylesheet" />
   <script src='<%# ResolveUrl("~/Themes/Public/scripts-main/jquery-1.11.1.js")%>' type="text/javascript"></script>
    <script src='<%# ResolveUrl( "~/Themes/Public/bootstrap/scripts/"+(GetLanguage()==true? "bootstrap.rtl.min.js":"bootstrap.min.js"))%>' type="text/javascript"></script>
    
    <title></title>

</head>
<body>
    <form id="form1" runat="server">
       <%-- <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
        <uc2:FBRender runat="server" id="FBRender" />
         


    </form>
</body>
</html>
