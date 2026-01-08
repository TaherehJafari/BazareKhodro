<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShopUserAdd.aspx.cs" Inherits="Admin_ShopUser" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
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
            alert(Msg);
        }
        function price(p) {
            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                if (p > 32767)
                    p = 32767;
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
                <div class="Clear">
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">شناسه کاربری</div>
                            <asp:Label ID="lblUserName" runat="server" Visible="false" Text=""></asp:Label>
                            <asp:TextBox ID="txtUserName" runat="server" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" Visible="false"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="divRight" style="width: 350px" runat="server" id="dvMarketersInfo">
                    <asp:RequiredFieldValidator ID="RqReagentIsRequired" runat="server"
                        ControlToValidate="cmbMarketersInfo" Display="Dynamic" ErrorMessage="*"
                        ForeColor="Red" ValidationGroup="Save1"></asp:RequiredFieldValidator>
                    <div class="Label">شناسه معرف</div>
                    <asp:HiddenField runat="server" Visible="false" ID="hfRegisterType" />
                    <asp:DropDownList runat="server" ID="cmbMarketersInfo" Width="200px"></asp:DropDownList>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">نام</div>
                            <asp:TextBox runat="server" ID="txtName" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">نام خانوادگی</div>
                            <asp:TextBox runat="server" ID="txtLastName" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqLastName" Display="Dynamic" ControlToValidate="txtLastName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <br />
                <asp:PlaceHolder ID="UpProvince" runat="server">
                    <div class="Clear">
                        <div class="divRight" style="width: 350px">
                            <div class="DivFieldSection">
                                <div class="Label">استان: </div>
                                <asp:DropDownList ID="drpProvince" runat="server"
                                    Font-Names="Tahoma" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged" AutoPostBack="true"
                                    Width="200px">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="divRight" style="width: 350px">
                            <div class="DivFieldSection">
                                <div class="Label">شهر: </div>
                                <asp:DropDownList ID="drpCity" runat="server" Font-Names="Tahoma"
                                    Width="200px">
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </asp:PlaceHolder>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">رمزعبور </div>
                            <asp:TextBox runat="server" TextMode="Password" ID="txtPass" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtPass" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>

                        </div>
                    </div>
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">تکرار رمزعبور </div>
                            <asp:TextBox runat="server" TextMode="Password" ID="txtRPass" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtRPass" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>

                        </div>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtPass" ForeColor="Red" ControlToValidate="txtRPass" ErrorMessage="پسورد یکسان نمی باشد"></asp:CompareValidator>
                    </div>
                </div>
                <div class="Clear">
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">ایمیل:</div>
                            <asp:TextBox runat="server" ID="txtEmail" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">موبایل</div>
                            <asp:TextBox runat="server" ID="txtMobile" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">تلفن</div>
                            <asp:TextBox runat="server" ID="txtTell" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">کد پستی</div>
                            <asp:TextBox runat="server" ID="txtPostalCode" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                </div>
                <br />
                <div id="divLevels" runat="server" visible="false" class="Clear">
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">سطح عضویت</div>
                            <asp:DropDownList ID="ddlLevel" runat="server" Font-Names="Tahoma"
                                Width="200px">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="divRight" style="width: 350px">
                    <div class="DivFieldSection">
                        <div class="Label">حداکثر تعداد آگهی ویژه قابل مشاهده</div>
                        <asp:TextBox runat="server" onkeyup="this.value=price(this.value);" ID="txtMaxSpAdv" Width="200px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        <%--<asp:RangeValidator ID="RangeValidator1" ControlToValidate="txtMaxSpAdv" ValidationGroup="Save1"  MinimumValue="0" MaximumValue="32767" 
                               runat="server" ForeColor="Red" Font-Size="Small" ErrorMessage="بزرگترین عدد برای این ویژگی 32,767 میباشد"></asp:RangeValidator>--%>
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">آدرس</div>
                            <asp:TextBox runat="server" ID="txtAdress" Width="400px" TextMode="MultiLine" Rows="2" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">توضیحات</div>
                            <asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine" Rows="2" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        </div>
                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 350px">
                        <div class="DivFieldSection">
                            <div class="Label">فعال</div>
                            <asp:CheckBox ID="ChbActive" Checked="true" runat="server" />
                        </div>
                    </div>
                </div>
                <br />
                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" ValidationGroup="Save1" />
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
