<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BankInfoAdd.aspx.cs" Inherits="Admin_BankInfo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>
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
                                    <asp:Label ID="LblMessage" CssClass="ErrorMsg" runat="server" Text="فیلد های مورد نظر را وارد نمایید" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px;margin-bottom: 9px;">
                            <div class="DivFieldSection">
                                <div class="Label">نام بانک</div>
                                <asp:DropDownList ID="drpbank" runat="server" OnSelectedIndexChanged="drpbank_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqBankId" Display="Dynamic" ControlToValidate="drpbank" InitialValue=" " ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                   
                    <div runat="server" id="divOwner" class="Clear" style="margin-bottom: 9px;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    <asp:Label ID="lblOwner" runat="server" Text="دارنده حساب"></asp:Label></div>
                                <asp:TextBox runat="server" ID="txtOwner" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    
                    <div runat="server" id="divAcountNumbr" visible="true" class="Clear" style="margin-bottom: 9px;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">
                                    <asp:Label ID="lblAccountNumber" runat="server" Text="شماره حساب"></asp:Label></div>
                                <asp:TextBox runat="server" ID="txtAccountNumber" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                   
                    <div runat="server" id="divCardNumbr" visible="true" class="Clear" style="margin-bottom: 9px;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">شماره کارت</div>
                                <asp:TextBox runat="server" ID="txtCardNumber" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    
                    <div runat="server" id="divPinCode" visible="true" class="Clear" style="margin-bottom: 9px;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                 <div class="Label"><asp:Label ID="lblPincode" runat="server" Text="شناسه"></asp:Label></div>
                                <asp:TextBox runat="server" ID="txtPinCode" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    
                    <div runat="server" id="divPassword" visible="false" class="Clear" style="margin-bottom: 9px;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">پسورد</div>
                                <asp:TextBox runat="server" ID="txtPassword" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                   
                    <div runat="server" id="divTerminal" visible="false" class="Clear" style="margin-bottom: 9px;">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label"><asp:Label ID="lblTerminal" runat="server" Text="ترمینال"></asp:Label></div>
                                <asp:TextBox runat="server" ID="txtTerminal" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>

                    <br />



                    <br />
                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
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
                success(Msg);
            }
        </script>


    </form>
</body>
</html>
