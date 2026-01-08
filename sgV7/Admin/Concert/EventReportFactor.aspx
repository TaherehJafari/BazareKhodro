<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventReportFactor.aspx.cs" Inherits="Admin_Concert_EventReportFactor" %>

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
/* ظاهر کلی GridView */
#<%= GridViewMain.ClientID %> {
    border-collapse: collapse;
    width: 100%;
    font-family: Tahoma, Arial, sans-serif;
    font-size: 13px;
}

/* هدر GridView */
#<%= GridViewMain.ClientID %> th, 
#<%= GridViewMain.ClientID %> .header {
    background-color: #297395;
    color: white;
    font-weight: bold;
    padding: 8px;
    text-align: center;
    border-bottom: 2px solid #ddd;
}

/* ردیف های GridView */
#<%= GridViewMain.ClientID %> td {
    padding: 8px;
    border-bottom: 1px solid #ddd;
    text-align: center;
}

/* hover روی ردیف اصلی */
#<%= GridViewMain.ClientID %> tr.data-row:hover {
    background-color: #f1f1f1;
}

/* ردیف جزئیات بازشونده */
.detail-panel {
    background-color: #f9f9f9;
    padding: 10px;
}

/* جدول داخل جزئیات ماشین */
.detail-panel table {
    width: 100%;
    border-collapse: collapse;
}

.detail-panel table td, .detail-panel table th {
    border: 1px solid #ccc;
    padding: 5px;
    text-align: center;
    font-size: 12px;
}

.detail-panel table th {
    background-color: #e2e2e2;
    font-weight: bold;
}

/* تصویر + و - */
img.expand-icon {
    width: 18px;
    height: 18px;
    cursor: pointer;
}
</style>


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
        function ToggleRow(img) {
            var panel = $(img).closest("td").find(".detail-panel");
            if (panel.is(":visible")) {
                panel.hide();
                $(img).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            } else {
                panel.show();
                $(img).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
            }
        }

    </script>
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
        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            $(this).closest("tr").next().remove();
        });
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
                <asp:PostBackTrigger ControlID="imgbtAllInfoExort" />
                <asp:PostBackTrigger ControlID="imgbtnExport" />
                <asp:PostBackTrigger ControlID="drpCategory" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">


                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;" CssClass="innerserchdiv" runat="server">
                        <table class="Search search-wrapper">
                            <tr>
                                <td>عنوان 
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" AutoPostBack="true" Width="240px" RightToLeft="True" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>
                                <td>عنوان سانس:
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                            </tr>
                            <tr>
                                <td>تاریخ رزرو از
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                                <td>تاریخ رزرو تا
                                </td>
                                <td>
                                    <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>نام رزرو کننده
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBuyer" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                                <td>موبایل
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMobile" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>کد ملی
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodeMeli" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                                <td>شماره فاکتور
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFactorId" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>نام کاربری خریدار
                                </td>
                                <td>
                                    <asp:TextBox ID="txtUserName" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                                <td>کد شناسایی بلیت 	
                                </td>
                                <td>
                                    <asp:TextBox ID="txtIdentificationCode" Style="width: 200px" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">&nbsp;</td>
                                <td align="right">

                                    <asp:ImageButton ID="btnSubmit" runat="server" AlternateText="جست و جو" CausesValidation="false" data-original-title="Default tooltip" data-toggle="tooltip" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="btnSubmit_Click" ToolTip="جست و جو" />
                                    <asp:ImageButton ID="btnRefresh" runat="server" AlternateText="به روز رسانی" CausesValidation="false" data-original-title="Default tooltip" data-toggle="tooltip" ImageUrl="~/Themes/Admintheme/Image/Refresh.png" OnClick="btnRefresh_Click" ToolTip="به روز رسانی" />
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

                        <asp:GridView ID="GridViewMain" runat="server" OnRowDataBound="GridViewMain_RowDataBound" AutoGenerateColumns="False" AllowPaging="true" PageSize="500" CssClass="gridview-main">
                            <Columns>
                                <asp:TemplateField ItemStyle-Width="5%">
                                    <ItemTemplate>
                                        <img id="imgExpand" runat="server" cssclass="expand-icon" src="../../Themes/Admintheme/Image/Grid/plusa.png"  />
                                        <asp:Panel ID="pnlDetail" runat="server" CssClass="detail-panel" Style="display: none;">
                                            <asp:Literal ID="ltDetail" runat="server" Text='<%# Eval("DetailHtml") %>'></asp:Literal>
                                        </asp:Panel>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="شماره فاکتور" DataField="FactorId" />
                                <asp:BoundField HeaderText="عنوان" DataField="EventName" />
                                <asp:BoundField HeaderText="سانس" DataField="EventDayName" />
                                <asp:BoundField HeaderText="تاریخ رزرو" DataField="ShamsiDateBuy" />
                                <asp:BoundField HeaderText="زمان رزرو" DataField="time" />
                                <asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />
                                <asp:BoundField HeaderText="مبلغ " DataField="Price" DataFormatString="{0:N0}" />
                                <asp:BoundField HeaderText="رهگیری بانک" DataField="TrackingBank" />
                                 <asp:TemplateField ItemStyle-Width="15%">
                                    <ItemTemplate>
                                    
                                        <asp:HiddenField ID="hfFactorId" Value='<%#Eval("FactorId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfTrackingCode" Value='<%#Eval("TrackingCode").ToString()  %>' runat="server" />
                                        <asp:Repeater ID="RpPrint" runat="server">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="btndown" style="margin-bottom:5px;" CssClass="btn btn-success" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                                            </ItemTemplate>

                                        </asp:Repeater>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        




                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <div id="Div1" runat="server"></div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </asp:Panel>


                    <div class="footer-data">
                        <asp:PlaceHolder ID="PgDetail" runat="server">
                            <custom:Pager ID="PagerDetail" NewPageSize="1" runat="server" OnPageChanged="PagerDetail_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                    <br />
                    <div style="text-align: left">
                        <asp:Button ID="btnPrintReportSeller" runat="server" CssClass="btn btn-success"
                            OnClientClick="return PrintPanel();" Text="چاپ" />
                        <asp:Button ID="imgbtAllInfoExort" runat="server" CssClass="btn btn-success" OnClick="imgbtAllInfoExort_Click"
                            Text="خروجی از شماره موبایل" />

                        <%--<asp:ImageButton ID="d" runat="server" Width="40px" Height="40px" ImageUrl="~/Themes/Admintheme/Image/excel.png"  />--%>
                        <asp:ImageButton ID="imgbtnExport" runat="server" ImageUrl="../../Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExport_Click" />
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

