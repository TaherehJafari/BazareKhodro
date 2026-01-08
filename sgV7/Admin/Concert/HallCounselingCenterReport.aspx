<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="HallCounselingCenterReport.aspx.cs" Inherits="Admin_Concert_HallCounselingCenterReport" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
   <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script>
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }


    </script>
     <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
   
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
          /*border: none !important;*/
      }

      .dxeListBoxItem {
          color: black !important;
      }

      .Search td {
          padding: 0 5px 0 0 !important;
      }

      legend {
          border-bottom: none !important;
      }
  </style>
      
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
            
        <asp:Panel ID="Panel1" GroupingText="گزارش وضعیت سانس های مراکز مشاوره" Style="direction: rtl" runat="server">
             <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                 <asp:PostBackTrigger ControlID="imgbtnReportXls" />
                 <asp:PostBackTrigger ControlID="btnConvert" />
    

            </Triggers>
            <ContentTemplate>
          
            <asp:Panel ID="pnlSearch" class="col-lg-12" GroupingText="جست و جو" Style="direction: rtl;"  CssClass="innerserchdiv"
                runat="server">

                <table class="Search search-wrapper" style="width:100%">
                    
                    <tr>
                        <td>عنوان مرکز :
                        </td>
                        <td>
                         
                            <dx:ASPxComboBox ID="drpCategoryHall" ClientIDMode="Static" ClientInstanceName="chkCategoryHall"  Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="false" CssClass="combodevex" runat="server" ValueType="System.String">
                           
                            </dx:ASPxComboBox>
                        </td>
                                             
                    </tr>
                    
                      <tr>
                        <td align="left">&nbsp;</td>
                        <td align="right">
                                  <asp:Button ID="btnSubmit" CssClass="Submit" runat="server"   Text="مشاهده" OnClick="btnSubmit_Click"  />
                            
                        </td>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>
                </table>

            </asp:Panel>
            <br />
           
             <asp:Panel ID="pnlinfo" ClientIDMode="Static"   class="col-lg-12" Style="direction: rtl;background-color:white;"  visible="false" CssClass="" runat="server">
                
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
                                            CssClass="grid" DataKeyNames="HallSportInfoId" Width="100%">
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
                                              
                                               <asp:TemplateField HeaderText="مشاهده گزارش" >
                                                    <ItemTemplate>
                                                         <asp:LinkButton ID="btnShowReport"    runat="server" CommandArgument='<%#Eval("HallId").ToString()+"~"+Eval("HallSportInfoId").ToString()+"~"+Eval("HallName").ToString() %>' CommandName="ShowReport" >مشاهده</asp:LinkButton>
                                                       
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
                            <asp:BoundField DataField="Name" HeaderText="سانس های مشاورین" HeaderStyle-CssClass="gridHeader"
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
                     <asp:HiddenField ID="hfcenterId" runat="server" />
                   <asp:HiddenField ID="hfName" runat="server" />
                    <asp:HiddenField ID="hfHallId" runat="server" />
                     <asp:HiddenField ID="hfHallSportId" runat="server" />
                    <asp:HiddenField ID="hfInfoReport" runat="server" />

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                 <br />
                 <asp:Panel ID="pnlReportbyEvent" Visible="false" Direction="RightToLeft" runat="server">
                        <div id="divtoPrint" dir="rtl">
                            <div dir="rtl" align="right">
                                <br />
                                <asp:Label ID="lblTitle" style="font-weight: bold;color: blue;" runat="server" ></asp:Label>

                                <asp:Panel ID="pnlReportbyEventinside" Direction="RightToLeft" runat="server">
                                    <br />
                                    <asp:GridView CssClass="grid" ID="GridViewReport" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="GridViewReport_RowCommand" OnPageIndexChanging="GridViewReport_PageIndexChanging" ShowFooter="true" PageSize="25" OnRowDataBound="GridViewReport_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-Width="40%" HeaderText="عنوان سانس" DataField="SansName" />
                                            <asp:BoundField HeaderText="تعداد کل روز های فعال" DataField="CountTicket" />
                                            <asp:TemplateField HeaderText="تعداد روزهای رزور شده توسط مدیران">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnCountByAdmin" CommandName="ShowDetailAdmin" CommandArgument='<%#Eval("HallSansId").ToString()+"~"+Eval("SansName").ToString()+"~"+Eval("CountTicketAdmin").ToString()  %>'
                                                        runat="server"> <%# "(" +Eval("CountTicketAdmin").ToString()+")" %> </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="تعداد روزهای رزرو شده توسط کاربران">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnCountBy" CommandName="ShowDetail" CommandArgument='<%#Eval("HallSansId").ToString()+"~"+Eval("SansName").ToString()+"~"+Eval("CountSellUser").ToString() %>'
                                                        runat="server"> <%# "(" +Eval("CountSellUser").ToString()+")" %> </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="تعداد روزهای آزاد">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblExistTicket" runat="server" Text='<%# (Int32.Parse(Eval("CountTicket").ToString())-(Int32.Parse(Eval("CountTicketAdmin").ToString())+Int32.Parse(Eval("CountSellUser").ToString())) ).ToString()%>'></asp:Label>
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

