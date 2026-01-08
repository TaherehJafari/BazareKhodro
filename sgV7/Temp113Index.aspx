<%@ Page Title="" Language="C#" MasterPageFile="~/Temp113Master.master" AutoEventWireup="true" CodeFile="Temp113Index.aspx.cs" Inherits="Temp113Index" %>
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Temp113/css/superslides.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="slides" oncontextmenu="return false">
        <div class="slides-container">
            <Image:Image runat="server" ID="Image" PublicId="1" />
        </div>
        <nav class="slides-navigation">
            <a href="#" class="next"></a>
            <a href="#" class="prev"></a>
        </nav>
    </div>

    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp113/scripts/jquery.easing.1.3.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp113/scripts/jquery.animate-enhanced.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp113/scripts/jquery.superslides.js")%>' type="text/javascript"></script>
    <script>
        $(function () {
            $('#slides').superslides({
                animation: 'fade',
                play: 4000
            });
        });
  </script>

</asp:Content>

