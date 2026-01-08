<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddSmsReport.aspx.cs" Inherits="Admin_Concert_AddSmsReport" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />

    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <%-- <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />--%>
    <script src="../../Themes/Admin/Js/Grid.js"></script>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }


    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <h3>تعیین کلمه کلیدی برای ارسال گزارش به صورت sms</h3>
                    <div class="DivFieldsContainerSection">
                        <div class="Clear">
                            <div class="divRight" style="width: 600px">
                                <div id="divNew" runat="server">
                                    <div class="DivFieldSection">
                                        <div class="Label">کلمه کلیدی  :</div>
                                        <asp:TextBox runat="server" ID="txtKeyword" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtKeyword" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    </div>
                                    <br />
                                    <div class="DivFieldSection">
                                        <div class="Label">عنوان برنامه :</div>
                                        <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="drpCategory" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    </div>
                                    <br />
                                    <div class="DivFieldSection">
                                        <div class="Label">عنوان سانس  :</div>
                                        <dx:ASPxComboBox ID="drpSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>


                                    </div>
                                    <br />
                                    <div class="DivFieldSection">
                                        <div class="Label">لیست موبایل ها :</div>
                                        <asp:TextBox runat="server" TextMode="MultiLine" ID="txtListMobile" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtListMobile" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                        <br />
                                        <span style="color: #b34f4fe6; font-size: 13px;">کاربرگرامی بعد از ثبت هر شماره موبایل ،کلید " Enter"را بزنید</span>
                                    </div>

                                    <div class="DivFieldSection">
                                        <div class="Label">لیست گزارشات :</div>
                                        <asp:CheckBoxList ID="chReport" CssClass="styled" runat="server" ClientIDMode="Static">
                                            <asp:ListItem Value="1">جمع فروش کاربران</asp:ListItem>
                                            <asp:ListItem Value="2">جمع  فروش مدیران</asp:ListItem>
                                            <asp:ListItem Value="3">تعداد صندلی فروخته شده</asp:ListItem>
                                            <asp:ListItem Value="4">تعداد صندلی آزاد</asp:ListItem>
                                            <asp:ListItem Value="5">جمع کل فروش</asp:ListItem>
                                        </asp:CheckBoxList>
                                        <asp:CustomValidator runat="server" ID="cvmodulelist" ValidationGroup="btnsubmit"
                                            ClientValidationFunction="ValidateModuleList"
                                            ErrorMessage="*"></asp:CustomValidator>
                                    </div>

                                </div>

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
    <script>
        function ValidateModuleList(source, args) {
          
          var chkListModules = document.getElementById('<%= chReport.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }
    </script>
</body>
</html>
