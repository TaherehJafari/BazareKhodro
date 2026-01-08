<%@ Page Language="C#" AutoEventWireup="true" CodeFile="samanTest.aspx.cs" Inherits="samanTest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   <%-- <script>
        function postBankSaman(param, url) {

            var t = document.createElement("form");
            t.setAttribute("method", "POST");
            t.setAttribute("action", url);
            t.setAttribute("target", "_self");

            var token = document.createElement("input");
            token.setAttribute("name", "Token");
            token.setAttribute("value", param);
            t.appendChild(token);

            var languge = document.createElement("input");
            languge.setAttribute("name", "GetMethod");
            languge.setAttribute("value", "true");
            t.appendChild(languge);

            document.body.appendChild(t),
                t.submit(),
                document.body.removeChild(t)

        }
    </script>--%>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        </div>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />
        <p>
            &nbsp;</p>
    </form>
</body>
</html>
