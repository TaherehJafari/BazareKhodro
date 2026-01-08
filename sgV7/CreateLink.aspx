<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="CreateLink.aspx.cs" Inherits="CreateLink" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/CreateLink.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="CreateLink-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 create-link">
            <asp:Button runat="server" class="btn btn-success center-block" ID="btnCreateLink" Text="دریافت لینک" OnClick="btnCreateLink_Click" />
            <div runat="server" id="dvUrl" style="padding: 20px;" visible="false">
                <asp:Label runat="server" ID="lblUrl" CssClass="urll"></asp:Label>
                <br />
                <br />
                <input type="button" class="btn btn-info" value="کپی لینک" onclick="copyToClipboard()" />
            </div>
        </div>
    </div>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script type="text/javascript">

        function copyToClipboard() {

            var aux = document.createElement("input");
            aux.setAttribute("value", $(".urll").text());
            document.body.appendChild(aux);
            aux.select();
            document.execCommand("copy");
            // aux.css("display", "none");
            // Remove it from the body
            document.body.removeChild(aux);
        }
    </script>
</asp:Content>

