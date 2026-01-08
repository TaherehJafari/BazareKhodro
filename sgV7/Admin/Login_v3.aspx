<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login_v3.aspx.cs" Inherits="Admin_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admintheme/Styles/Login_v3.css" rel="stylesheet" type="text/css" />

</head>
<body id="login">
    <%--<div id="wrappertop"></div>--%>
    <div style="width: 100%;margin: 0 auto;position: relative;top: 150px;direction: rtl;">
    <div id="wrapper">
        <div id="content">
            <form id="form1" runat="server">
                <fieldset class="form">
                    <p class="toperror" style="padding-bottom: 10px; text-align: right; font-family: Yekan;">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="validate" ControlToValidate="user_name" runat="server" ErrorMessage="نام کاربری را وارد کنید"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="validate" Style="padding-right: 5px" ControlToValidate="user_password" runat="server" ErrorMessage="رمز عبور را وارد کنید"></asp:RequiredFieldValidator>
                    </p>
                    <p class="panel1">
                        <label for="user_name">نام کاربری</label>
                        <asp:TextBox ID="user_name" runat="server"></asp:TextBox>
                    </p>
                    <p class="panel2">
                        <label for="user_password">رمز عبور</label>
                        <asp:TextBox ID="user_password" TextMode="Password" runat="server"></asp:TextBox>
                    </p>

                    <asp:Button ID="Submit"
                        CssClass="positive" runat="server" Text="ورود"
                        OnClick="Submit_Click" />
                    <div style="clear: both; text-align: right;">
                        <asp:Label ID="lblEroor" CssClass="validate" Style="color: Red;" runat="server" Text=""></asp:Label>
                    </div>
                </fieldset>
            </form>
        </div>
    </div>
    <div class="logo-admin">
        <img src="../Themes/Admintheme/Image/logo-admin.png" alt="admin" />
    </div>
    </div>
    <div id="wrapperbottom_branding">
        <div id="wrapperbottom_branding_text"></div>
    </div>

</body>
</html>
