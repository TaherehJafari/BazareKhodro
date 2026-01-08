<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddUnitOfProduct.aspx.cs" Inherits="Admin_AddUnitOfProduct" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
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
                                <div class="Label" style="width: 100%">
                                    <asp:Label ID="LblMessage" CssClass="ErrorMsg" runat="server" Text="تعیین واحد های شمارش کالا" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                   
                    <div runat="server" id="divOwner" class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtCaption" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="txtCaption" ValidationGroup="btnSubmit"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="btnSubmit" OnClick="btnSubmit_Click" />
                    </div>

                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

        <script type="text/javascript">
            function SuccessSubmit() {
                window.top.window.RefreshPage();
            }

            function fail(Msg) {
                alert(Msg);
            }
        </script>


    </form>
</body>
</html>
