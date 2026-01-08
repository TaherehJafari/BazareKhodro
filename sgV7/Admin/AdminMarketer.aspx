<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AdminMarketer.aspx.cs" Inherits="Admin_AdminMarketer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        .offset3 {
            margin-right: 26.659574%;
            margin-left: 26.659574%;
        }

        .span6 {
            width: 47.93617% !important;
        }

        .table-banersize table tr td {
            border: 0px;
            padding: 0 5px;
        }

            .table-banersize table tr td label {
                color: #000;
                display: inline-block;
                padding-right: 5px;
            }

        .table-banersize table {
            width: 100%;
            padding: 0;
        }
    </style>

    <div class="span12">
        <span style="color: #fff">سال</span><asp:DropDownList ID="drpYears" AutoPostBack="True" OnSelectedIndexChanged="drpMonths_SelectedIndexChanged" runat="server"></asp:DropDownList>
        <span style="color: #fff; margin-right: 20px;">ماه</span>
        <asp:DropDownList ID="drpMonths" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpMonths_SelectedIndexChanged">
            <asp:ListItem Text="فروردین" Value="1"></asp:ListItem>
            <asp:ListItem Text="اردیبهشت" Value="2"></asp:ListItem>
            <asp:ListItem Text="خرداد" Value="3"></asp:ListItem>
            <asp:ListItem Text="تیر" Value="4"></asp:ListItem>
            <asp:ListItem Text="مرداد" Value="5"></asp:ListItem>
            <asp:ListItem Text="شهریور" Value="6"></asp:ListItem>
            <asp:ListItem Text="مهر" Value="7"></asp:ListItem>
            <asp:ListItem Text="آبان" Value="8"></asp:ListItem>
            <asp:ListItem Text="آذر" Value="9"></asp:ListItem>
            <asp:ListItem Text="دی" Value="10"></asp:ListItem>
            <asp:ListItem Text="بهمن" Value="11"></asp:ListItem>
            <asp:ListItem Text="اسفند" Value="12"></asp:ListItem>
        </asp:DropDownList>
    </div>
    <div class="span6 offset3" style="background: #fff; border-radius: 4px;">
        <table class="table tabel-border" style="width: 100%; margin-bottom: 0;">
            <tr>
                <td><b>سود این ماه :</b> </td>
                <td>
                    <asp:Label ID="lblCurrentMonth" runat="server" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td><b>سود این سال :</b> </td>
                <td>
                    <asp:Label ID="lblCurrentYear" runat="server" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td><b>لینک اختصاصی به صفحه ثبت نام:</b></td>
                <td>
                    <asp:Label ID="lblLink" runat="server" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td><b>لینک اختصاصی به صفحه اول سایت :</b></td>
                <td>
                    <asp:Label ID="lblHomeLink" runat="server" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td><b>کد بازاریاب : </b></td>
                <td>
                    <asp:Label ID="lblCode" runat="server" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td><b>تصویر بنر اختصاصی : </b></td>
                <td>
                    <asp:HiddenField runat="server" ID="hfImageName" />
                    <asp:FileUpload ID="FileUpload" runat="server" />
                    <asp:Button ID="btnSubmit" runat="server" Text="ذخیره" CssClass="Submit" OnClick="btnSubmit_Click" /></td>
            </tr>
            <tr>
                <td><b>سایز بنر اختصاصی : </b></td>
                <td class="table-banersize">
                    <asp:RadioButtonList ID="rdbList" ForeColor="Black" RepeatDirection="Horizontal" runat="server">
                        <asp:ListItem Text="100 * 100" Value="100" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="200 * 200" Value="200"></asp:ListItem>
                        <asp:ListItem Text="" Value="300">300 * 300</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:TextBox CssClass="" ID="txtCode" Style="direction: ltr" TextMode="MultiLine" Width="100%" Height="100px" runat="server">
                    </asp:TextBox>
                </td>
            </tr>
        </table>
    </div>

    <div class="container">
        <ul>
            <asp:Literal ID="LiteralItems" runat="server"></asp:Literal>
        </ul>
    </div>

    <script type="text/javascript">
        var nodes = document.querySelectorAll('.container li'),
            _nodes = [].slice.call(nodes, 0);

        var getDirection = function (ev, obj) {
            var w = obj.offsetWidth,
                h = obj.offsetHeight,
                x = (ev.pageX - obj.offsetLeft - (w / 2) * (w > h ? (h / w) : 1)),
                y = (ev.pageY - obj.offsetTop - (h / 2) * (h > w ? (w / h) : 1)),
                d = Math.round(Math.atan2(y, x) / 1.57079633 + 5) % 4;

            return d;
        };

        var addClass = function (ev, obj, state) {
            var direction = getDirection(ev, obj),
                class_suffix = "";

            obj.className = "";

            switch (direction) {
                case 0:
                    class_suffix = '-top';
                    break;
                case 1:
                    class_suffix = '-right';
                    break;
                case 2:
                    class_suffix = '-bottom';
                    break;
                case 3:
                    class_suffix = '-left';
                    break;
            }

            obj.classList.add(state + class_suffix);
        };

        // bind events
        _nodes.forEach(function (el) {
            el.addEventListener('mouseover', function (ev) {
                addClass(ev, this, 'in');
            }, false);

            el.addEventListener('mouseout', function (ev) {
                addClass(ev, this, 'out');
            }, false);
        });
    </script>
</asp:Content>

