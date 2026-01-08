<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfInfoFetchAdd.aspx.cs" Inherits="Admin_SenfInfoFetchAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <span style="width: 100px; display: inline-block;">عنوان :</span>
            <asp:TextBox ID="txtTitle" Width="300px" runat="server"></asp:TextBox><br />
            <span style="width: 100px; display: inline-block;">نوع اطلاعات :</span>
            <asp:DropDownList ID="ddlType" AutoPostBack="true" OnSelectedIndexChanged="ddlType_SelectedIndexChanged" runat="server">
            </asp:DropDownList><br />
            <span style="width: 100px; display: inline-block;">امکان واکشی اطلاعات :</span>
            <asp:CheckBox ID="chkActive" runat="server" Text="فعال" /><br />
            <span style="width: 100px; display: inline-block;">بروزرسانی قیمت :</span>
            <asp:CheckBox ID="chkUpdatePrice" runat="server" Text="فعال" /><br />
            <asp:Panel ID="pnlProducer" runat="server" Visible="false">
                <span style="width: 100px; display: inline-block;">تامین کننده :</span>
                <asp:DropDownList ID="ddlProducer" runat="server">
                </asp:DropDownList>
            </asp:Panel>
            <div>
                <asp:Button ID="btnOk" runat="server" Text="ثبت" OnClick="btnOk_Click" />
            </div>
        </div>
    </form>
</body>
</html>
