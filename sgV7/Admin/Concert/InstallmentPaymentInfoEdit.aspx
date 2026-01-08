<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InstallmentPaymentInfoEdit.aspx.cs" Inherits="Admin_Concert_InstallmentPaymentInfoEdit" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
        
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:HiddenField ID="hfImagename" runat="server" />
                    <div class="DivFieldsContainerSection">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div class="DivFieldSection">
                                    <div class="Label">شماره چک :</div>
                                    <asp:TextBox runat="server" ID="txtcheckNumber" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RqvtxtcheckNumber" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtcheckNumber" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">تاریخ چک   :</div>
                                   <rhp:DatePicker ID="CheckDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                     <asp:RequiredFieldValidator ID="RqvCheckDate" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="CheckDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">مبلغ چک   :</div>
                                    <asp:TextBox runat="server" ReadOnly="true"  ID="txtPrice" Width="400px" onkeypress="return IsNumber(event);"  Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RqvPrice" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtPrice" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <br />
                                  
                                </div>
                                <br />
                                <div class="DivFieldSection">
                                    <div class="Label">بانک صادر کننده :</div>
                                    <asp:TextBox runat="server" ID="txtBank" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtBank" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>

                                <br />
                             </div>
                        </div>
                       <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                            
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
