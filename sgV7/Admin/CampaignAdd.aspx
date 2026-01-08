<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CampaignAdd.aspx.cs" Inherits="Admin_CampaignAdd" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>کمپین</title>    
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>

    <script language="javascript" type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function fail(Msg) {
            success(Msg);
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
                        <div class="divRight" style="width: 800px">
                            <div class="DivFieldSection">
                                <div class="Label"> عنوان کمپین : </div>
                                <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="divRight" style="width: 800px">
                            <div class="DivFieldSection">
                                <div class="Label">مبلغ پرداخت شده : </div>
                                <asp:TextBox ID="txtPrice" onkeyup="this.value=price(this.value);" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="divRight" style="width: 800px">
                            <div class="DivFieldSection">
                                <div class="Label">آدرس مقصد : </div>
                                <asp:TextBox ID="txtDestinationUrl" Width="300px" runat="server"></asp:TextBox>
                                
                            </div>
                        </div>
                        <div class="divRight" style="width: 800px">
                            <div class="DivFieldSection">
                                <div class="Label">لینک تبلیغ : </div>
                                <asp:Label ID="lblAdLink" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="divRight" style="width: 600px">
                            <br />
                            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
    <script type="text/javascript" language="javascript">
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
</body>
</html>
