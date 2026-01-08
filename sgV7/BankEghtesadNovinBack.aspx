<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BankEghtesadNovinBack.aspx.cs" Inherits="BankEghtesadNovinBack" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>خرید اینترنتی</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="verifyBtn" runat="server" Text="Verify" onclick="VerifyTrans" />
        <asp:Button ID="reverseBtn" runat="server" Text="Reverse" OnClick="ReverseTrans" />
    </div>
        <asp:Label ID="lbltest" runat="server" Text="Label"></asp:Label>
   
    <div id="Receipt" style="display: none;" runat="server">
        Amount: <asp:TextBox ID="Amount" runat="server" Enabled="false"></asp:TextBox><br />
        Reference Number: <asp:TextBox ID="RefNum" runat="server" Enabled="false"></asp:TextBox><br />
        MID: <asp:TextBox ID="MID" runat="server" Enabled="false"></asp:TextBox><br />
        Reserved Number: <asp:TextBox ID="ResNum" runat="server" Enabled="false"></asp:TextBox><br />
        Good Reference Id: <asp:TextBox ID="goodReferenceId" runat="server" Enabled="false"></asp:TextBox><br />
        Customer RefNum: <asp:TextBox ID="CustomerRefNum" runat="server" Enabled="false"></asp:TextBox>
    </div>
    <div id="Error" style="display: none;" runat="server">
        <asp:TextBox ID="ErrorMsg" runat="server"></asp:TextBox>
    </div>
    
    <div id="Reverse" style="display: none;" runat="server">
        <asp:TextBox ID="ReverseMsg" runat="server" Enabled="false"></asp:TextBox><br />
        Amount: <asp:TextBox ID="revAmount" runat="server" Enabled="false"></asp:TextBox><br />
        Reference Number: <asp:TextBox ID="revRefNum" runat="server" Enabled="false"></asp:TextBox><br />
    </div>
     <div id="Error2" style="display: none;" runat="server">
        <asp:TextBox ID="ErrorMsg2" runat="server"></asp:TextBox>
    </div>

 </form>
</body>
</html>

