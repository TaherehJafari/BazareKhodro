<%@ Page Title="" Language="C#" ValidateRequest="false" AutoEventWireup="true" CodeFile="EventReportBlockFree_Detail.aspx.cs" Inherits="Admin_Concert_EventReportBlockFree_Detail" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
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
     <script>
         $(document).ready(function () {
             document.getElementById("btnPrint").onclick = function () { // when clicking the button, print the iframe

                 document.getElementById("myframe").contentWindow.print();
             }
         }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;"
        runat="server">

        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
               &nbsp;
            <div class="DivFieldSection">
        
                <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" OnClick="btnBack_Click" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:PostBackTrigger ControlID="imgbtnReportXls" />
                    <asp:PostBackTrigger ControlID="imgbtnExport" />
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


                    <asp:Panel ID="pnlReport" Direction="RightToLeft" runat="server">
                        <br />
                       
                        <asp:GridView CssClass="grid" ID="GridViewReportDetail" runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" PageSize="25"  >
                            <Columns>
                                <asp:BoundField HeaderText="ردیف" DataField="Radif" />
                                <asp:BoundField HeaderText="غرفه" DataField="ChairInRadif" />
                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <RowStyle HorizontalAlign="Center" />
                        </asp:GridView>
                    </asp:Panel>


                    <div class="footer-data">
                        <asp:PlaceHolder ID="PgDetail" runat="server">
                            <custom:Pager ID="PagerDetail" runat="server" NewPageSize="1" OnPageChanged="PagerDetail_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                    <br />
                    <div style="text-align: left">
                        <asp:Button ID="btnPrintReportSeller" runat="server" CssClass="btn btn-success"
                            OnClientClick="return PrintPanel();" Text="چاپ" />
                        <asp:ImageButton ID="imgbtnExport" runat="server" ImageUrl="../../Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExport_Click" />
                        <asp:ImageButton ID="imgbtnReportXls" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnReportXls_Click" />
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

        </asp:Panel>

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

