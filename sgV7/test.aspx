<%@ Page Language="C#" AutoEventWireup="true" CodeFile="test.aspx.cs" Inherits="test" %>

<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="uc1" TagName="MenuMultipurpose" %>
<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link href="Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.6.3/css/font-awesome.css" rel="stylesheet" />
    <link href='https://fonts.googleapis.com/css?family=Open+Sans:400,700' rel='stylesheet' type='text/css' />
    <link href="Themes/Public/bootsnav-master/css/animate.css" rel="stylesheet" />
    <link href="Themes/Public/bootsnav-master/css/bootsnav.css" rel="stylesheet" />
    <script src="Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js"></script>
    <script src="Themes/Public/bootsnav-master/js/bootsnav.js"></script>
</head>

<body style="position: relative">
    <form id="form1" runat="server">
        <uc1:MenuMultipurpose runat="server" ID="MenuMultipurpose" PublicId="2" />

        <asp:Image ID="Image1" runat="server" CssClass="img-responsive img-res-slide2" ImageUrl='https://www.gettyimages.ca/gi-resources/images/FotoFeaturedStories/FOTO-SurrealEarth-536999005.jpg' AlternateText='salam'></asp:Image>

       <%-- <uc1:Comments runat="server" ID="Comments" TableId="" />--%>
    </form>
</body>
</html>
