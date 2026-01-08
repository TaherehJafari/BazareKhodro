<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MarketerAdd.aspx.cs" Inherits="Admin_MarketerAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script type="text/javascript" src="../Themes/Admin/Js/jquery.min.js"></script>
    <script type="text/javascript" src="../Themes/Admin/Js/jquery.blockUI.js"></script>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
     <style>
        .form-control {
            padding: 6px 12px;
            background-color: #fff;
            border: 1px solid #ccc;
            border-radius: 4px;
            -webkit-box-shadow: inset 0 1px 1px rgba(0,0,0,.075);
            box-shadow: inset 0 1px 1px rgba(0,0,0,.075);
            -webkit-transition: border-color ease-in-out .15s,box-shadow ease-in-out .15s;
            transition: border-color ease-in-out .15s,box-shadow ease-in-out .15s;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="divRight" style="width:100%">
                    <div>
                        <span>گروه کالا : </span>
                        <asp:Label ID="lblCategory" runat="server" Text=""></asp:Label>
                        <span>عنوان محصول : </span>
                        <asp:Label ID="lblProduct" runat="server" Text="کلیه محصولات"></asp:Label>
                    </div>
                    <br />
                    <div>
                        <span style="width: 80px;display: inline-block;">نوع کاربر : </span>
                        <asp:DropDownList ID="drpUserType" runat="server" CssClass="form-control" style=" width: 195px;"></asp:DropDownList>
                    </div>
                    <br />
                    <div>
                        <span>تعداد فروش کالا : </span>
                        <br />
                        <span style="width: 80px;display: inline-block;">از : </span>
                        <asp:TextBox ID="txtFrom" onkeypress="return isNumber(event)" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFrom" ControlToValidate="txtFrom" ForeColor="Red" ValidationGroup="Save"
                            runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                        <span style="width: 100px;display: inline-block;text-align: left;">تا : </span>
                        <asp:TextBox ID="txtTo" onkeypress="return isNumber(event)" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTo" ControlToValidate="txtTo" ForeColor="Red" ValidationGroup="Save"
                            runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                    <br />
                    <div>
                        <span style="width: 80px;display: inline-block;">مبلغ پورسانت : </span>
                        <asp:TextBox ID="txtPrice" onkeyup="this.value=price(this.value);" runat="server" CssClass="form-control"></asp:TextBox>
                        <span style="width: 100px;display: inline-block;text-align: left;">درصد پورسانت : </span>
                        <asp:TextBox ID="txtPercentage" onkeypress="return isNumber(event)" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <br />
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="Save" OnClick="btnSubmit_Click" />
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
    <script type="text/javascript">
        function isNumber(e) {
            if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                //display error message
                return false;
            }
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
</body>
</html>
