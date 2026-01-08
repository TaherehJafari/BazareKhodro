<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdvPriceAdd.aspx.cs" Inherits="Admin_AdvPriceAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }

        function price(p) { 
            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                p = '' + p
                var p2 = ''
                p = p.substr(0, 14)
                var j = 0
                for (var i = p.length - 1; i >= 0; i--) {
                    j++
                    p2 = p.charAt(i) + p2
                    if (j == 3 && i != 0) {
                        p2 = ',' + p2
                        j = 0
                    }
                }
            }
            return p2
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="DivFieldsContainerSection">
                    <div class="Clear">
                        <div style="margin-bottom:10px">
                            <asp:Label ID="Label1" runat="server" Text="نوع آگهی" Style="width: 70px !important;display: inline-block;"></asp:Label>
                            <asp:DropDownList ID="ddlAdvType" runat="server" style="width:200px"></asp:DropDownList>
                        </div>
                        <div style="margin-bottom:10px">
                            <asp:Label ID="Label2" runat="server" Text="دوره زمانی" Style="width: 70px !important;display: inline-block;"></asp:Label>
                            <asp:DropDownList ID="ddlDuration" runat="server" style="width:200px"></asp:DropDownList>
                        </div>
                        <div style="margin-bottom:10px">
                            <asp:Label ID="Label3" runat="server" Text="مبلغ" Style="width: 70px !important;display: inline-block;"></asp:Label>
                            <asp:TextBox ID="txtPrice" runat="server" onkeyup="this.value=price(this.value);" style="width:196px"></asp:TextBox>
                        </div>
                        <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
