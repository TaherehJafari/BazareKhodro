<%@ Page Title="" Language="C#" ValidateRequest="false" AutoEventWireup="true" CodeFile="EventReportBlock_Detail.aspx.cs" Inherits="Admin_Concert_EventReportBlock_Detail" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }

        function getParameterByName(name, url) {
            if (!url) {
                url = window.location.href;
            }
            name = name.replace(/[\[\]]/g, "\\$&");
            var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
                results = regex.exec(url);
            if (!results) return null;
            if (!results[2]) return '';
            return decodeURIComponent(results[2].replace(/\+/g, " "));
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");


        }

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


            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                        <td>نام خربدار
                        </td>
                        <td>
                            <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>

            &nbsp;
            <div class="DivFieldSection">

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" OnClick="btnBack_Click" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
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
                        <%--  <iframe src="../../Default.aspx" id="myframe" height="200"></iframe>--%>
                        <asp:GridView CssClass="grid" ID="GridViewReportDetail" runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" PageSize="25" OnRowDataBound="GridViewReportDetail_RowDataBound" OnRowCommand="GridViewReportDetail_RowCommand">
                            <Columns>
                                <asp:BoundField HeaderText="شماره فاکتور" DataField="FactorId" />
                                <asp:BoundField HeaderText="خریدار" DataField="FullName" />
                                <asp:BoundField HeaderText="ایمیل" DataField="Email" />
                                <asp:BoundField HeaderText="آدرسIP" DataField="IpAddress" />
                                <%-- <asp:BoundField  HeaderText="تهیه کننده" DataField="AdminName" />--%>
                                <%--<asp:BoundField HeaderText="موبایل" DataField="Mobile" />--%>
                                <asp:TemplateField HeaderText="موبایل">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMobile" runat="server" Text=<%# Eval("Mobile").ToString() %>></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField HeaderText="کد ملی" DataField="NationalCode" />--%>
                                <asp:BoundField HeaderText="تاریخ خرید" DataField="ShamsiDateBuy" />
                                <asp:BoundField HeaderText="ساعت خرید" DataField="time" />
                                <asp:BoundField HeaderText="جایگاه" DataField="BlockName" />
                                <asp:BoundField HeaderText="تعداد بلیت" DataField="ChairCount" />
                                 <asp:TemplateField HeaderText="روش پرداخت">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPayment" runat="server" Text=<%# Eval("PaymentType").ToString()=="1"?"نقدی":Eval("PaymentType").ToString()=="2"?"پرداخت اعتباری":"پرداخت با کارت تخفیف" %>></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                  <asp:BoundField HeaderText="قیمت فاکتور" DataFormatString="{0:N0}" DataField="PriceAll" />
                                <asp:BoundField HeaderText="قیمت فاکتور با احتساب تخفیف و مالیات" DataFormatString="{0:N0}" DataField="Price" />
                               <asp:BoundField HeaderText="توضیحات خرید" DataFormatString="{0:N0}" DataField="CreditPaymentDescription" />
                                <asp:TemplateField ItemStyle-Width="15%">
                                    <ItemTemplate>
                                        <%--<asp:LinkButton ID="btnDownload" CommandName="download" CommandArgument='<%#Eval("FactorId").ToString()%>'  CssClass="btn btn-success"  runat="server">دانلود بلیت</asp:LinkButton>--%>
                                        <%--<asp:HyperLink ID="HyperLink1" CssClass="btn btn-success" NavigateUrl='<%#"~/ShowTicket.ashx?i="+Eval("FactorId").ToString() + "&g=" +Eval("TrackingCode").ToString()%>' Target="_blank" runat="server">دانلود بلیت</asp:HyperLink>--%>
                                        <asp:HiddenField ID="hfFactorId" Value='<%#Eval("FactorId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfTrackingCode" Value='<%#Eval("TrackingCode").ToString()  %>' runat="server" />
                                         <%--<asp:Button id="btnPrint" runat="server" Text="ارسال به پرینتر" ></asp:Button>--%> <%--commandName="print"--%>
                                        <asp:Repeater ID="RpPrint" runat="server">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="btndown" style="margin-bottom:5px;" CssClass="btn btn-success" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                                            </ItemTemplate>

                                        </asp:Repeater>
                                    </ItemTemplate>
                                </asp:TemplateField>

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

