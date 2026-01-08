<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReagentCreditPaymentAdd.aspx.cs" Inherits="Admin_ReagentCreditPaymentAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
    <style>
        .kind table {
        float:right;
        }
        .kind table input {
        float:right;
        }
    </style>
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

                <div class="Clear kind" style="display:none;">
                    <div class="DivFieldSection">
                        <div class="Label">
                            نوع 
                        </div>
                        <asp:RadioButtonList runat="server" ID="rblType">
                        </asp:RadioButtonList>

                    </div>
                </div>
                <br />
                <div class="Clear">
                    <div class="divRight">
                        <div class="DivFieldSection">
                            <div class="Label">مبلغ: </div>
                            <asp:TextBox ID="txtPrice" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic"
                                ControlToValidate="txtPrice" ErrorMessage="*"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtPrice" Display="Dynamic"
                                ErrorMessage="لطفا عدد وارد نمایید" ForeColor="Red" ValidationExpression="^\d{1,100}"> </asp:RegularExpressionValidator>

                        </div>
                      
                    </div>

                </div>

                <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">تاریخ واریز</div>
                            <asp:TextBox ID="txtDatePaymnt" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqComment" Display="Dynamic" ControlToValidate="txtDatePaymnt" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                 <br />
                <div class="Clear">
                    <div class="divRight" style="width: 600px">
                        <div class="DivFieldSection">
                            <div class="Label">توضیحات</div>
                            <asp:TextBox ID="txtDesc" TextMode="MultiLine" Style="width: 200px" runat="server"></asp:TextBox>
                             </div>
                    </div>
                </div>
                <br />

                <div id="Div3" class="DivFieldSection">
                    <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                    <asp:Label runat="server" ID="lblMsg" ForeColor="red"></asp:Label>
                </div>

            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

    </form>

    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">

        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {

            $('#<%=txtDatePaymnt.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });

        });
    </script>
</body>
</html>
