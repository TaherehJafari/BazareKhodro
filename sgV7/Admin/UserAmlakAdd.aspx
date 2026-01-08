<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserAmlakAdd.aspx.cs" Inherits="Admin_UserAmlakAdd" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Admintheme/Styles/Amlak.css" rel="stylesheet" />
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
                <div class="DivFieldsContainerSectionUser">


                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUserUser">
                            <asp:RadioButtonList runat="server" ID="rbUserType" Width="600px">
                                <asp:ListItem Value="1" Selected="True" >کاربر عادی</asp:ListItem>
                                <asp:ListItem Value="2">بنگاه املاک:</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>


                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">نام:</div>
                            <asp:TextBox runat="server" ID="txtName" CssClass="textbox" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqName" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">نام خانوادگی:</div>
                            <asp:TextBox runat="server" ID="txtLastName" CssClass="textbox" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqLastName" Display="Dynamic" ControlToValidate="txtLastName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <br />


                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUserFullSize">
                            <div class="Label">نام کاربری: </div>
                            <asp:TextBox runat="server" ID="txtUserName" CssClass="textbox" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqUserName" Display="Dynamic" ControlToValidate="txtUserName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    
                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">استان: </div>
                            <asp:DropDownList ID="drpProvince" runat="server"
                                CssClass="dropdown" AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqProvinceId" Display="Dynamic" ControlToValidate="drpProvince" InitialValue="" SetFocusOnError="True" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">شهر:</div>
                            <div class="registerValue">
                                <asp:DropDownList ID="drpCity" runat="server" CssClass="dropdown">
                                </asp:DropDownList>

                            </div>
                        </div>
                    </div>


                  
            <div style="height:2px;">
                    <div class="DivUserAdd" id="pass" runat="server">
                        <div class="DivFieldSectionUser">
                            <div class="Label">رمزعبور: </div>
                            <asp:TextBox runat="server" ID="txtPass" TextMode="Password" CssClass="textbox" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtUserName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="DivUserAdd" id="passtwo" runat="server">
                        <div class="DivFieldSectionUser">
                            <div class="Label">تکرار رمزعبور: </div>
                            <asp:TextBox runat="server" ID="txtRPass" TextMode="Password" CssClass="textbox" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtUserName" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtPass" ForeColor="Red" ControlToValidate="txtRPass" ErrorMessage="پسورد یکسان نمی باشد"></asp:CompareValidator>
                    </div>

        </div>

                   


                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">ایمیل:</div>
                            <asp:TextBox runat="server" ID="txtEmail" CssClass="textbox" ToolTip="" />
                        </div>
                    </div>

                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">موبایل:</div>
                            <asp:TextBox runat="server" ID="txtMobile" CssClass="textbox" ToolTip="" />
                        </div>

                    </div>
                    <br />

                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">تلفن:</div>
                            <asp:TextBox runat="server" ID="txtTell" CssClass="textbox" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTell" Display="Dynamic" ControlToValidate="txtTell" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">کد پستی:</div>
                            <asp:TextBox runat="server" ID="txtPostalCode" CssClass="textbox" ToolTip="" />
                        </div>
                    </div>

                    <br />


                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">آدرس:</div>
                            <asp:TextBox runat="server" ID="txtAdress" CssClass="textbox" ToolTip="" />
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqAdress" Display="Dynamic" ControlToValidate="txtAdress" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>


                    <br />

                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">فعال:</div>
                            <asp:CheckBox ID="ChbActive" Checked="true" runat="server" CssClass="checkbox" />
                        </div>
                    </div>

                    <br />

                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUser">
                            <div class="Label">نام بنگاه املاک:</div>

                            <asp:TextBox ID="txtBusiness" runat="server" CssClass="textbox"></asp:TextBox>
                        </div>




                        <div class="DivUserAdd">
                            <div class="DivFieldSectionUser">
                                <div class="Label">نوع فعالیت:</div>

                                <asp:TextBox ID="txtActiveType" runat="server" Font-Names="Tahoma" Width="150px"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <br />

                    <div class="DivUserAdd">
                        <div class="DivFieldSectionUserFullSize">
                            <div class="Label">وب سایت:</div>
                            <asp:TextBox ID="txtWebsite" runat="server" CssClass="textbox"></asp:TextBox>
                        </div>
                    </div>

                    <div id="Div3" class="DivFieldSectionUserFullSize">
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
