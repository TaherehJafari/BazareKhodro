<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="BankTransactionReport.aspx.cs" Inherits="Admin_Concert_BankTransactionReport" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
    <script src="../../Themes/Public/scripts-main/jquery-2.1.0.min.js"></script>
   
     
    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
    </script>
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
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                <asp:PostBackTrigger ControlID="imgbtnExport" />
                <asp:PostBackTrigger ControlID="btndetailxls" />
                <%--<asp:PostBackTrigger ControlID="btnConvert" />--%>

            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="گزارش مالی درگاه ها و تراکنش ها" Style="direction: rtl" runat="server">


                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"  runat="server">
                        <table class="Search">
                            <tr>
                                <td>عنوان بانک 
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                            </tr>
                            <tr>
                                <td>تاریخ تراکنش  
                                </td>
                                <td>
                                    <rhp:DatePicker ID="TransactionDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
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
                   <asp:ImageButton ID="imgbtnExport" Width="32px" Height="32px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnExport_Click" />
            </div>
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
                    <asp:GridView ID="grdBankTransaction" CssClass="grid" runat="server"  AllowPaging="true"
                        Width="100%"  AutoGenerateColumns="False" OnRowCommand="grdBankTransaction_RowCommand"
                        DataKeyNames="BankId" OnPageIndexChanging="grdBankTransaction_PageIndexChanging" >
                        <Columns>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                             <asp:BoundField DataField="Name" HeaderText="عنوان بانک" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="تاریخ تراکنش">
                                <ItemTemplate>
                                    <asp:Label Id="lblDate" runat="server" Text=<%# Function.ConvertToShamsi((DateTime)Eval("Date")) %>></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                              <%--<asp:BoundField HeaderText="تعداد تراکنش"  DataField="CountTrans" />--%>
                             <asp:TemplateField HeaderText="تعداد تراکنش">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnCountTransaction" CommandName="ShowDetail" CommandArgument='<%#Function.ConvertToShamsi((DateTime)Eval("Date"))+"~"+Eval("BankId").ToString() %>'
                                                        runat="server"> <%# "(" +Eval("CountTrans").ToString()+")" %> </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                              <asp:BoundField HeaderText="مبلغ تراکنش" DataFormatString="{0:N0}" DataField="Price" />
                          
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                          <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                  

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                    <br />
                    <br />
                     <asp:Panel ID="pnlDetail" GroupingText="جزییات خرید کاربران " visible="false"  Style="direction: rtl" runat="server" CssClass="table-data">
                       <div style="float:left">
                            <asp:ImageButton ID="btndetailxls" Width="32px" Height="32px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="btndetailxls_Click" />
                       </div>
                          <div style="float: right;border: 1px solid gray;padding: 12px;width: 100%;font-size: 15px;">
                             <span style="font-weight: bold;margin-left: 12px;">قیمت کل :</span><asp:Label Id="lblTotal" runat="server" ></asp:Label>&nbsp;&nbsp;
                                <span  style="font-weight: bold;margin-left: 12px;">تخفیفات :</span><asp:Label Id="lblDiscount" runat="server" ></asp:Label>&nbsp;&nbsp;
                               <span  style="font-weight: bold;margin-left: 12px;">مالیات :</span> <asp:Label Id="lblTax" runat="server" ></asp:Label>&nbsp;&nbsp;
                               <span  style="font-weight: bold;margin-left: 12px;">قیمت کل با احتساب تخفیف و مالیات</span> <asp:Label Id="lblTotalWithTaxAndDiscount" runat="server" ></asp:Label>&nbsp;&nbsp;
                       </div>
                         <asp:HiddenField id="hfdate" runat="server"></asp:HiddenField>
                         <asp:HiddenField id="hfbankId" runat="server"></asp:HiddenField>
                         <asp:GridView ID="grdDetail" CssClass="grid" runat="server"  AllowPaging="True"
                        Width="100%"  AutoGenerateColumns="False"  OnPageIndexChanging="grdDetail_PageIndexChanging"
                        DataKeyNames="TicketId"  PageSize="25" >
                        <Columns>

                            
                             <asp:BoundField DataField="TicketId" HeaderText="فاکتور" SortExpression="TicketId" />
                            <asp:BoundField DataField="EventName" HeaderText="عنوان برنامه" SortExpression="EventName" />
                              <asp:BoundField DataField="CustomerName" HeaderText="خریدار" SortExpression="CustomerName" />
                             <asp:BoundField DataField="Mobile" HeaderText="موبایل" SortExpression="Mobile" />
                            <asp:BoundField DataField="ShamsiDateBuy" HeaderText="تاریخ خرید" SortExpression="ShamsiDateBuy" />
                            <asp:BoundField DataField="Time" HeaderText="ساعت خرید" SortExpression="Time" />
                             <asp:BoundField DataField="TrackingBank" HeaderText="تراکنش بانک" SortExpression="TrackingBank" />
                             <asp:BoundField DataField="CountTicket" HeaderText="تعداد بلیت" SortExpression="CountTicket" />
                             <asp:BoundField DataField="PriceAll" HeaderText="مبلغ کل" DataFormatString="{0:N0}"  SortExpression="PriceAll" />
                             <asp:BoundField DataField="DiscountAmount" HeaderText="تخفیف" DataFormatString="{0:N0}"  SortExpression="DiscountAmount" />
                             <asp:BoundField DataField="Price" HeaderText="مبلغ کل با تخفیف" DataFormatString="{0:N0}"  SortExpression="Price" />
                             <asp:BoundField DataField="tax" HeaderText="مالیات" DataFormatString="{0:N0}"  SortExpression="tax" />
                             <asp:BoundField DataField="PriceWithDiscountAndTax" HeaderText="مبلغ کل با احتساب تخفیف و مالیات" DataFormatString="{0:N0}"  SortExpression="PriceWithDiscountAndTax" />
                           
                            
                             
                          
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                          <HeaderStyle CssClass="HeadGrid" />
                    </asp:GridView>
                                         

                  
                         </asp:Panel>
                 
                    


                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
   <%-- <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlReportbyEventinside.ClientID %>");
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
    </script>--%>
</asp:content>

