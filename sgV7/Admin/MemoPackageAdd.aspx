<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemoPackageAdd.aspx.cs" Inherits="Admin_MemoPackageAdd" %>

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
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:Panel ID="Panel1" GroupingText="اطلاعات پکیج" Direction="RightToLeft" runat="server">
            <p>
                <div class="Label">
                    عنوان پکیج :             
                    <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rgTitle" ValidationGroup="vgAdd" ControlToValidate="txtTitle" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
            </p>
            <p>
                <div class="Label">
                    هزینه پکیج :
                    <asp:TextBox ID="txtPrice" runat="server" onkeyup="this.value=price(this.value);"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rgPrice" ValidationGroup="vgAdd" ControlToValidate="txtPrice" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
            </p>
            <p>
                <div class="Label">
                    مدت اعتبار پکیج :
                    <asp:TextBox ID="txtDuration" runat="server" onkeyup="this.value=price(this.value);"></asp:TextBox>
                    روز
                    <asp:RequiredFieldValidator ID="rgDuration" ValidationGroup="vgAdd" ControlToValidate="txtDuration" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
            </p>
            <p>
                <div class="Label">
                    هزینه تمدید پکیج :
                    <asp:TextBox ID="txtContiPrice" runat="server" onkeyup="this.value=price(this.value);"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rgContiPrice" ValidationGroup="vgAdd" ControlToValidate="txtContiPrice" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
            </p>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText="ویژگی های پکیج" Direction="RightToLeft" runat="server">
            <p>
                <div class="Label">
                    حداکثر تعداد تصویر :
                    <asp:TextBox ID="txtPicCount" runat="server" onkeyup="this.value=price(this.value);"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rgPicCount" ValidationGroup="vgAdd" ControlToValidate="txtPicCount" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
                <div class="Label">
                    حداکثر حجم فیلم :
                    <asp:TextBox ID="txtVideoVolume" runat="server" onkeyup="this.value=price(this.value);"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rgVideoVolume" ValidationGroup="vgAdd" ControlToValidate="txtVideoVolume" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
                <div class="Label">
                    حداکثر تعداد اعلامیه :
                    <asp:TextBox ID="txtAnnoCnt" runat="server" onkeyup="this.value=price(this.value);"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rgAnnoCnt" ValidationGroup="vgAdd" ControlToValidate="txtAnnoCnt" ForeColor="Red" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                </div>
                <div class="Label">
                    <asp:CheckBox ID="chbShowUser" runat="server" />
                    قابل نمایش به کاربر 
                </div>
                <div class="Label">
                    <asp:CheckBox ID="chbHasTemp" runat="server" />
                    قابلیت انتخاب قالب های نمایشی 
                </div>
                <div class="Label">
                    <asp:CheckBox ID="chbBarcode" runat="server" />
                    امکان درخواست بارکد 
                </div>
                <div class="Label">
                    <asp:CheckBox ID="chbShare" runat="server" />
                    ارسال به واتساپ و تلگرام 
                </div>
                <div class="Label">
                    <asp:CheckBox ID="chbLocation" runat="server" />
                    امکان تنظیم موقعیت و مسیریابی 
                </div>
                <div class="Label">
                    <asp:CheckBox ID="chbAnswer" runat="server" />
                    امکان پاسخ به پیام ها 
                </div>
            </p>
        </asp:Panel>
        <div>
            <asp:Button ID="btnCancel" runat="server" Text="لغو" OnClick="btnCancel_Click" />
            <asp:Button ID="btnOk" ValidationGroup="vgAdd" runat="server" Text="تایید" OnClick="btnOk_Click" />
        </div>
    </form>
</body>
</html>
