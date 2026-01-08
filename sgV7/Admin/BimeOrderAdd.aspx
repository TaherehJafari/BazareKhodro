<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BimeOrderAdd.aspx.cs" Inherits="Admin_BimeOrder" %>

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
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نوع در خواست: </div>
                                <asp:DropDownList ID="drpBimeType" runat="server"
                                    Font-Names="Tahoma"
                                    Width="150px">
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">نام و نام خانوادگی</div>
                                <asp:TextBox runat="server" ID="txtName" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">استان</div>
                                <asp:DropDownList ID="DrpProvince" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DrpProvince_SelectedIndexChanged"
                                    Font-Names="Tahoma"
                                    Width="150px">
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear" runat="server" id="dvCity" visible="false">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">شهر: </div>
                                <asp:DropDownList ID="drpCity" runat="server" 
                                    Font-Names="Tahoma"
                                    Width="150px">
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">تلفن ثابت</div>
                                <asp:TextBox runat="server" ID="txtTell" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">موبایل</div>
                                <asp:TextBox runat="server" ID="txtMobile" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">ایمیل</div>
                                <asp:TextBox runat="server" ID="txtEmail" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">اولویت</div>
                                <asp:CheckBoxList runat="server" ID="chbPriorityIds" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">دسترسی برای همه مدیران</div>
                                <asp:CheckBox ID="ChbAdminAccess" Checked="true" runat="server" />
                            </div>
                        </div>
                    </div>
                    <br />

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
