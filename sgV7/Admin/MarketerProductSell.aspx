<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MarketerProductSell.aspx.cs" Inherits="Admin_MarketerProductSell" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>
    <style>
        #Panel2 fieldset{
            border:0 !important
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

        <asp:Panel ID="Panel3" GroupingText="جدول فروش" Style="direction: rtl;font: 13px tahoma,lucida,helvetica,arial,sans-serif;" runat="server">
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                <table class="Search">
                    <tr>
                        <td>عنوان محصول 
                        </td>
                        <td>
                            <asp:TextBox ID="txtTitle" Style="width: 310px" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
                <div class="DivFieldSection">
                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                        runat="server" />
                    <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=""
                        data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                </div>
            </asp:Panel>
            <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; background-color: white" runat="server">
                <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    </Triggers>
                    <ContentTemplate>
                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div>
                                    <div class="raDiv">
                                    </div>
                                    <div class="raTransp">
                                    </div>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <asp:GridView ID="grdProductSell" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                            DataKeyNames="Id" OnPageIndexChanging="grdProductSell_PageIndexChanging">
                            <Columns>
                                <asp:TemplateField HeaderText="تاریخ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDate" runat="server" Text='<%#Helper.GetFarsiDate(DateTime.Parse(Eval("CreatDate").ToString()),true) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Title" ItemStyle-Width="40%" HeaderText="عنوان محصول" />
                                <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                                <asp:BoundField DataField="Quantity" HeaderText="تعداد" />
                                <asp:BoundField DataField="Price" HeaderText="مبلغ" />
                            </Columns>
                            <EmptyDataTemplate>
                                تاکنون هیچ اطلاعاتی ثبت نشده است
                            </EmptyDataTemplate>
                            <HeaderStyle CssClass="HeadGrid" />
                            <PagerSettings Position="TopAndBottom" />
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>
        </asp:Panel>
    </form>
</body>
</html>

