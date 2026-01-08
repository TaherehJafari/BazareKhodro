<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="HallReportHallSans.aspx.cs" Inherits="Admin_Concert_HallReportHallSans" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
    <script src="../../Themes/Public/scripts-main/jquery-2.1.0.min.js"></script>
    <script src="../../Themes/Public/scripts-main/ExportToPDF.js"></script>

    <script type="text/javascript">
        $(document).on('click', '#btnPrint', function () {
            ExportToPDF($('#divtoPrint'), [], '', PDFPageType.Portrait);
        });
    </script>
     <script src="../../Themes/Admin/Js/jquery.min.js"></script>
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
                <asp:PostBackTrigger ControlID="imgbtnReportXls" />
                <asp:PostBackTrigger ControlID="btnConvert" />

            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="گزارش وضعیت سانس های سالن" Style="direction: rtl" runat="server">
                    <div  style="direction: rtl;border: 1px #8bdfdf solid;border-radius: 12px;width: 50%;padding: 5px;text-align:right !important">
                            <asp:RadioButtonList id="rbSelectType" name="rbSelectType" CssClass="myrbl" clientmode="static" runat="server"  RepeatColumns="1" AutoPostBack="True" OnSelectedIndexChanged="rbSelectType_SelectedIndexChanged" >
                                  <asp:ListItem Value="1" Selected="True" > سالن های ورزشی</asp:ListItem>
                                  <asp:ListItem Value="3" > سالن های اجتماعات</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                        runat="server">
                        
                        <table class="Search">
                            <tr>
                                <td>عنوان سالن
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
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
                    <asp:HiddenField id="hfHallName" runat="server"></asp:HiddenField>
                      <asp:GridView ID="grdHallReport" runat="server" AutoGenerateColumns="False" CssClass="grid"
                        DataKeyNames="HallId" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                        Width="100%" AllowPaging="True"  onPageIndexChanging= "grdHallReport_PageIndexChanging"  OnDataBound="grdHallReport_DataBound" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                        
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblhId" runat="server" Text='<%# Eval("HallId") %>' Visible="False"></asp:Label>
                                    <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                    <asp:Panel ID="pnlHallSportInfo" runat="server" Style="display: none">
                                        <asp:GridView ID="grdHallSport" runat="server" AutoGenerateColumns="False"  OnRowCommand="grdHallSport_RowCommand"
                                            CssClass="grid" DataKeyNames="HallSportId" Width="100%">
                                            <Columns>

                                             <asp:TemplateField HeaderText="از تاریخ">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStartDate" runat="server" Text='<%#Helper.GetFarsiDate(Eval("StartDate"),true)%>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="تا تاریخ" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEnddate" runat="server" Text='<%#Helper.GetFarsiDate(Eval("EndDate"),true) %>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                              <asp:TemplateField HeaderText="مدیریت" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblManager" runat="server" Text='<%#Eval("ManagerName").ToString() %>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               <asp:TemplateField HeaderText="مشاهده گزارش" >
                                                    <ItemTemplate>
                                                         <asp:LinkButton ID="btnShowReport"    runat="server" CommandArgument='<%#Eval("HallId").ToString()+"~"+Eval("HallSportId").ToString()+"~"+Eval("HallName").ToString() %>' CommandName="ShowReport" >مشاهده</asp:LinkButton>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                

                                            </Columns>
                                            <EmptyDataTemplate>
                                                اطلاعاتی برای نمایش وجود ندارد
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                  </asp:Panel>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="Name" HeaderText="عنوان سالن" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                           

                        </Columns>
                        <EmptyDataTemplate>
                            اطلاعاتی برای نمایش وجود ندارد
                        </EmptyDataTemplate>
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                      
                      
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#594B9C" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#33276A" />
                    </asp:GridView>
                    
                    <asp:HiddenField ID="hfHallId" runat="server" />
                     <asp:HiddenField ID="hfHallSportId" runat="server" />
                    <asp:HiddenField ID="hfInfoReport" runat="server" />

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                    <br />
                    <br />


                    <asp:Panel ID="pnlReportbyEvent" Visible="false" Direction="RightToLeft" runat="server">
                        <div id="divtoPrint" dir="rtl">
                            <div dir="rtl" align="right">


                                <asp:Panel ID="pnlReportbyEventinside" Direction="RightToLeft" runat="server">
                                    <br />
                                    <asp:GridView CssClass="grid" ID="GridViewReport" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="GridViewReport_RowCommand" OnPageIndexChanging="GridViewReport_PageIndexChanging" ShowFooter="true" PageSize="25" OnRowDataBound="GridViewReport_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-Width="40%" HeaderText="عنوان سانس" DataField="SansName" />
                                            <asp:BoundField HeaderText="تعداد کل روز های فعال" DataField="CountTicket" />
                                            <asp:TemplateField HeaderText="تعداد روزهای رزور شده توسط مدیران">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnCountByAdmin" CommandName="ShowDetailAdmin" CommandArgument='<%#Eval("HallSansId").ToString()+"~"+Eval("SansName").ToString()  %>'
                                                        runat="server"> <%# "(" +Eval("CountTicketAdmin").ToString()+")" %> </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="تعداد روزهای رزرو شده توسط کاربران">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnCountBy" CommandName="ShowDetail" CommandArgument='<%#Eval("HallSansId").ToString()+"~"+Eval("SansName").ToString() %>'
                                                        runat="server"> <%# "(" +Eval("CountTicketUser").ToString()+")" %> </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="تعداد روزهای آزاد">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblExistTicket" runat="server" Text='<%#Eval("CountExist").ToString()%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                                                                                                 
                                        </Columns>
                                        <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <RowStyle HorizontalAlign="Center" />
                                    </asp:GridView>
                                    
                                </asp:Panel>
                            </div>
                        </div>
                        <br />
                        <div id="divOperation" runat="server" style="text-align: left">
                            <asp:Button ID="btnPrintReport" runat="server" CssClass="btn btn-success"
                                OnClientClick="return PrintPanel();" Text="چاپ" />

                            <asp:ImageButton ID="imgbtnReportXls" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnReportXls_Click" />
                            <asp:ImageButton ID="btnConvert" runat="server" ImageUrl="~/Themes/Admintheme/Image/pdf.png" OnClick="btnConvert_Click" />

                        </div>
                    </asp:Panel>
                    <br />


                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
    <script type="text/javascript">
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
    </script>
</asp:content>

