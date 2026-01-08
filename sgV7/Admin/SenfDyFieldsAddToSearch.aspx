<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfDyFieldsAddToSearch.aspx.cs" Inherits="Admin_SenfDyFieldsAddToSearch" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            try {
                window.top.window.RefreshPage();
            }
            catch (exp) {
                window.top.top.window.RefreshPage();
            }
        }

        function fail(Msg) {
            alert(Msg);
        }
     </script>
</head>
<body dir="rtl">
    <form id="form1" runat="server">
        <div>
            <asp:Repeater ID="rptFields" runat="server">
                <ItemTemplate>
                    <asp:HiddenField ID="hfValue" runat="server" Value='<%# Eval("GroupedDyTitle") %>' />
                    <asp:CheckBox runat="server" Checked='<%# Eval("HasCheck").ToString() == string.Empty ? false : true %>' ID="chkDy" />
                    <%# Eval("GroupedDyTitle").ToString() == string.Empty ? "ویژگی های بدون عنوان":Eval("GroupedDyTitle").ToString() %><br />
                </ItemTemplate>
            </asp:Repeater>
            <br />
            <asp:Button ID="btnSave" runat="server" Text="تایید" OnClick="btnSave_Click" />
        </div>
    </form>
</body>
</html>

