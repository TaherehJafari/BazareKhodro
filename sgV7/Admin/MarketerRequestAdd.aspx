<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MarketerRequestAdd.aspx.cs" Inherits="Admin_MarketerRequestAdd" %>

<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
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

        .Submit {
            font-size: 11pt;
            font-family: BYekan;
            color: rgb(255, 255, 255);
            font-weight: normal;
            cursor: pointer;
            width: 100px;
            background: url(../Module/images/ui-bg_glass_45_0078ae_1x400.png) 50% 50% repeat-x scroll rgb(0, 120, 174);
            border-width: 1px;
            border-style: solid;
            border-color: rgb(119, 213, 247);
            border-image: initial;
            margin: 0.5em 0.4em 0.5em 0px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <span style="width: 100px; display: inline-block;">مبلغ درخواستی :</span>
            <asp:DropDownList ID="ddlMonthBenefit" runat="server"></asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvBenefit" ControlToValidate="ddlMonthBenefit" runat="server"
                ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
            <asp:Label ID="lblPrice" runat="server" Visible="false"></asp:Label>
            <br />
            <br />
            <div runat="server" id="divCheck" visible="false">
                <div>
                    <span style="width: 100px; display: inline-block;">وضعیت درخواست :</span>
                    <asp:DropDownList ID="ddlStatus" runat="server"></asp:DropDownList>
                </div>
                <br />
                <div>
                    <span style="width: 100px; display: inline-block;">مبلغ پرداخت شده :</span>
                    <asp:TextBox ID="txtPayedPrice" onkeyup="this.value=price(this.value);" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPayedPrice" ControlToValidate="txtPayedPrice" runat="server"
                        ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
                <br />
                <div>
                    <span style="width: 100px; display: inline-block;">تاریخ پرداخت : 
                    </span>
                    <rhp:DatePicker ID="txtPayedDate" runat="server" DatePersian="" LabelText=""
                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                    <asp:RequiredFieldValidator ID="rfvPayedDate" ControlToValidate="txtPayedDate" runat="server"
                        ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
                <br />
                <div>
                    <span style="width: 100px; display: inline-block;">توضیحات :</span>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <br />
            <br />
            <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
        </div>
    </form>
</body>
</html>
