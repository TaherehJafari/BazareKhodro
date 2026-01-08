<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TicketSetting.aspx.cs" Inherits="Admin_TicketSetting" %>

<!DOCTYPE html>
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
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="DivFieldsContainerSection">
                    <div class="Clear" runat="server" id="Subject">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">دسته بندی سوال: </div>
                               <asp:DropDownList ID="drpTitle" CssClass="input" runat="server"></asp:DropDownList>
                            </div>
                        </div>
                    </div>                   
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">توضیحات متاتگ</div>
                                <asp:TextBox runat="server" ID="txtKeyWord" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" TextMode="MultiLine"/>
                            </div>
                        </div>
                    </div>
                    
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
