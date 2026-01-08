<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Form_TypeSendAdd.aspx.cs" Inherits="Admin_Form_TypeSendAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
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
                                <div class="Label">نوع آیتم</div>
                                <asp:RadioButtonList ID="rbType" AutoPostBack="true" runat="server" OnSelectedIndexChanged="rbType_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Selected>پیش فرض</asp:ListItem>
                                    <asp:ListItem Value="1">جدید</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
                      <br />
                    <div id="divnew" runat="server" visible="false" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div id="divdefault" runat="server" visible="true" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:DropDownList ID="drptypeDefault" runat="server"></asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" ValidationGroup="formType" Display="Dynamic" ControlToValidate="drptypeDefault" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">فرم</div>
                                <asp:DropDownList ID="drpForm" runat="server"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان ایمیل</div>
                                <asp:TextBox runat="server" ID="txtSubjectEmail" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">متن ایمیل</div>
                                <asp:TextBox runat="server" ID="txtBodyEmail" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">متن پیامک</div>
                                <asp:TextBox TextMode="MultiLine" Rows="5" runat="server" ID="txtSmsText" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <br />
                                <p>
                                    درصورتیکه مایلید از مقادیر داینامیک  استفاده نمایید.
                                </p>
                                <p>
                                    {1} به جای نام کاربری
                                {2} به جای کلمه عبور
                                مثال: کاربر گرامی نام کاربری شما {1} می باشد

                                </p>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">وضعیت پیش فرض</div>
                                <asp:CheckBox ID="chDefaultStatus" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server"  ValidationGroup="formType" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
