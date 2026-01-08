<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventReportFactorForEachCustomer.aspx.cs" Inherits="Admin_Concert_EventReportFactorForEachCustomer" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
    <style>
        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }


        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border: solid 0 !important;
        }

        .dx {
            float: right;
            width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }



        .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
            border: none !important;
        }

        .dxeListBoxItem {
            color: black !important;
        }

        .Search td {
            padding: 0 5px 0 0 !important;
        }
    </style>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>

                <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                <asp:PostBackTrigger ControlID="imgbtnReportXls" />
                <%-- <asp:PostBackTrigger ControlID="imgbtnExport" />--%>
                <asp:PostBackTrigger ControlID="drpCategory" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">


                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;" CssClass="innerserchdiv" runat="server">
                        <table class="Search search-wrapper">
                            <tr>
                                <td>عنوان برنامه
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>

                            </tr>
                             <tr>
                                <td>ردیف
                                </td>
                                <td>
                                   <asp:TextBox ID="txtRadif" Style="width: 200px" runat="server"></asp:TextBox>

                                </td>

                            </tr>
                             <tr>
                                <td>شماره صندلی
                                </td>
                                <td>
                                    <asp:TextBox ID="txtChairInRadif" Style="width: 200px" runat="server"></asp:TextBox>

                                </td>

                            </tr>

                            <tr>
                                <td align="left">&nbsp;</td>
                                <td align="right">

                                    <asp:ImageButton ID="btnSubmit" runat="server" AlternateText="جست و جو" CausesValidation="false" data-original-title="Default tooltip" data-toggle="tooltip" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="btnSubmit_Click" ToolTip="جست و جو" />

                                </td>
                                <td></td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </asp:Panel>

                </asp:Panel>
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">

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


                    <asp:Panel ID="pnlReport" Direction="RightToLeft" runat="server">
                        <br />
                        <asp:GridView CssClass="grid" ID="GridViewReportDetail" runat="server" ShowFooter="true" OnRowDataBound="GridViewReportDetail_RowDataBound" AutoGenerateColumns="False" Width="100%" PageSize="25" Caption="گزارش خرید کاربران" OnPageIndexChanging="GridViewReportDetail_PageIndexChanging">
                            <Columns>
                                <asp:BoundField HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField HeaderText="نام خریدار" DataField="Name" />
                                <asp:BoundField HeaderText="نام خانوادگی خریدار" DataField="LastName" />
                                <asp:BoundField HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField HeaderText="کد ملی" DataField="NationalCode" />
                                <asp:BoundField HeaderText="شماره ردیف" DataField="Radif" />
                                <asp:BoundField HeaderText="شماره صندلی" DataField="ChairInRadif" />
                                <asp:BoundField HeaderText="رزرو شده توسط" DataField="AdminOrUser" />
                                <asp:TemplateField HeaderText="کد رهگیری">
                                    <ItemTemplate>
                                        <itemtemplate>
                                            <asp:Label ID="lblTrackingCode" runat="server"></asp:Label>
                                        </itemtemplate>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField HeaderText="کد رهگیری" DataField="TrackingCode" />--%>
                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <RowStyle HorizontalAlign="Center" />
                        </asp:GridView>
                    </asp:Panel>


                    <div class="footer-data">
                        <asp:PlaceHolder ID="PgDetail" runat="server">
                            <custom:Pager ID="PagerDetail" NewPageSize="1" runat="server" OnPageChanged="PagerDetail_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                    <br />
                    <div style="text-align: left">
                        <%--   <asp:Button ID="btnPrintReportSeller" runat="server" CssClass="btn btn-success"
                            OnClientClick="return PrintPanel();" Text="چاپ" />--%>

                        <%--<asp:ImageButton ID="imgbtnExport" runat="server" ImageUrl="../../Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExport_Click" />--%>
                        <asp:ImageButton ID="imgbtnReportXls" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnReportXls_Click" />
                    </div>

                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>

    </asp:Panel>
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlReport.ClientID %>");
            var printWindow = window.open('', '', 'height=400,width=800');
            printWindow.document.write('<html><head><title>چاپ گزارش</title>');
            printWindow.document.write('</head><body style=Direction:rtl>');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                width: 800,
                modal: true


            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 800,
                    modal: true


                });
            }
        }
    </script>
</asp:Content>

