<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormBuilderDefaultValue.aspx.cs" Inherits="Admin_FormBuilderDefaultValue" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
        <div>
            <div class="Clear" dir="rtl">
                <div class="divRight" style="width: 600px">
                    <div class="Clear" runat="server" id="Div1" >
                        <div class="divRight" style="width: 200px">
                            <div class="DivFieldSection">
                                <asp:Label runat="server" ID="Label1" Text="نوع فیلد"></asp:Label>
                                <asp:RadioButtonList runat="server" ID="rblDefaultType" OnSelectedIndexChanged="rblDefaultType_SelectedIndexChanged" AutoPostBack="true"></asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="divRight" style="width: 600px">
                    <div class="Clear" runat="server" id="dvLevelFields" visible="false">
                        <div class="divRight" style="width: 200px">
                            <div class="DivFieldSection">
                                <asp:Label runat="server" ID="Label2" Text="مقدار فیلد"></asp:Label>
                                <div  runat="server" id="dvLevelFieldsDrp" >
                     </div>
                            </div>
                        </div>
                    </div>
                    <div class="Clear" runat="server" id="dvFields" visible="false">
                        <div class="divRight" style="width: 200px">
                            <div class="DivFieldSection">
                                <asp:Label runat="server" ID="lblTitle" Text="مقدار فیلد"></asp:Label>
                                <asp:DropDownList runat="server" ID="drpFileds"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="DivFieldSection" runat="server" id="dvText">
                        <asp:Label Text="" ID="DetailValue" runat="server">مقدار خصوصیت</asp:Label>
                        <asp:TextBox runat="server" ID="txtValues" Width="150px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                        <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic"
                            ValidationGroup="a" ControlToValidate="txtValues" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                    <asp:Button ID="btnAddValue" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnAddValue_Click" ValidationGroup="a" />

                </div>
            </div>
        </div>
    </form>
</body>
</html>
