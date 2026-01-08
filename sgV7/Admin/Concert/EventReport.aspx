<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventReport.aspx.cs" Inherits="Admin_Concert_EventReport" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />

    <style>
        .tabs-left, .tabs-right {

            border-bottom: none;
            padding-top: 2px;
        }

        .tabs-left {
            border-right: 1px solid #ddd;
        }

        .tabs-right {
            border-left: 1px solid #ddd;
        }

            .tabs-left > li, .tabs-right > li {
                float: none;
                margin-bottom: 2px;
            }

        .tabs-left > li {
            margin-right: -1px;
        }

        .tabs-right > li {
            margin-left: -1px;
        }

        .tabs-left > li.active > a,
        .tabs-left > li.active > a:hover,
        .tabs-left > li.active > a:focus {
            border-bottom-color: #ddd;
            border-right-color: transparent;
        }

        .tabs-right > li.active > a,
        .tabs-right > li.active > a:hover,
        .tabs-right > li.active > a:focus {
            border-bottom: 1px solid #ddd;
            border-left-color: transparent;
            background-color: #c9c9c31a;
        }

        .vertical-text {
            margin-top: 50px;
            border: none;
            position: relative;
        }

            .vertical-text > li {
                height: 20px;
                width: 120px;
                margin-bottom: 100px;
            }

                .vertical-text > li > a {
                    border-bottom: 1px solid #ddd;
                    border-right-color: transparent;
                    text-align: center;
                    border-radius: 4px 4px 0px 0px;
                }

                .vertical-text > li.active > a,
                .vertical-text > li.active > a:hover,
                .vertical-text > li.active > a:focus {
                    border-bottom-color: transparent;
                    border-right-color: #ddd;
                    border-left-color: #ddd;
                }

            .vertical-text.tabs-left {
                left: -50px;
            }

            .vertical-text.tabs-right {
                right: -50px;
            }

                .vertical-text.tabs-right > li {
                    -webkit-transform: rotate(90deg);
                    -moz-transform: rotate(90deg);
                    -ms-transform: rotate(90deg);
                    -o-transform: rotate(90deg);
                    transform: rotate(90deg);
                }

            .vertical-text.tabs-left > li {
                -webkit-transform: rotate(-90deg);
                -moz-transform: rotate(-90deg);
                -ms-transform: rotate(-90deg);
                -o-transform: rotate(-90deg);
                transform: rotate(-90deg);
            }
    </style>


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
        padding:0 5px 0 0 !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;"
        runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                

                <asp:PostBackTrigger ControlID="btnExport" />
                <asp:PostBackTrigger ControlID="imgbtnExportPdfByTime" />
                <asp:PostBackTrigger ControlID="imgbtnExportByPrice" />
                <asp:PostBackTrigger ControlID="imgbtnExportPdfByTimePrice" />
                <asp:PostBackTrigger ControlID="imgbtnExportSeller" />

                <asp:PostBackTrigger ControlID="imgbtnExportforPrice" />
                <asp:PostBackTrigger ControlID="imgbtnExportbyTimePrice" />
                <asp:PostBackTrigger ControlID="imgbtnReportSellerXls" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="گزارشات مراکز فروش" Style="direction: rtl" runat="server">


                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                        runat="server">
                        <table class="Search">
                            <tr>
                                <td>عنوان برنامه
                                </td>
                                <td>
                                      <dx:ASPxComboBox ID="drpCategory"  style="margin-bottom:7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains"  CssClass="combodevex"  runat="server" ValueType="System.String" ></dx:ASPxComboBox>
                                    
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
                    <asp:GridView ID="grdEvent" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="EventId" OnPageIndexChanging="grdEvent_PageIndexChanging" OnRowCommand="grdEvent_RowCommand">
                        <Columns>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="عنوان برنامه">
                                <ItemTemplate>
                                    <asp:Label ID="lblEventId" Visible="false" runat="server" Text='<%# Eval("EventId") %>'></asp:Label>
                                    <asp:LinkButton CommandName="selectEvent" CommandArgument='<%# Eval("EventId").ToString()+"~"+Eval("EventName").ToString()+"~"+Eval("HallId").ToString() %>' ID="btnTitle" runat="server"><%# Eval("EventName").ToString() %></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="HallName" HeaderText="سالن " />
                            <asp:BoundField DataField="UserName" HeaderText="تهیه کننده" />





                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <asp:HiddenField ID="hfEventId" runat="server" />


                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                    <br />
                    <asp:Panel ID="pnlReport" Visible="false" Style="background-color: white;" runat="server">
                        <div class="row" style="min-height: 300px;">
                            <h3>گزارشات</h3>
                            <hr />
                            <div class="span12">
                                <div class="span3">
                                    <!-- required for floating -->
                                    <!-- Nav tabs -->
                                    <ul class="nav nav-tabs tabs-left">
                                        <li class="active"><a href="#settings" data-toggle="tab">گزارش کلی مراکز فروش</a></li>
                                        <li><a href="#home" data-toggle="tab">گزارش زمان اجرا - مراکز فروش</a></li>
                                        <li><a href="#profile" data-toggle="tab">گزارش قیمت بلیت - مراکز فروش </a></li>
                                        <li><a href="#messages" data-toggle="tab">گزارش زمان اجرا - قیمت بلیت - مراکز فروش </a></li>
                                        <%--<li><a href="#settings" data-toggle="tab">گزارش کلی مراکز فروش</a></li>--%>
                                    </ul>
                                </div>
                                <div class="span9">
                                    <!-- Tab panes -->
                                    <div class="tab-content">

                                        <div class="tab-pane" id="home">
                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel4" runat="server" Direction="RightToLeft">
                                                        <asp:Panel ID="Panel11" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            <table>
                                                                <tr>
                                                                    <td>مرکز فروش :</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSearchDate" runat="server"></asp:TextBox></td>
                                                                    <td>نوع خرید :</td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpTypePaymentDate" runat="server"></asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td>سالن اجرا : </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpHallDate" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgbtnSearchReportDate" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearchReportDate_Click" />
                                                                        <asp:ImageButton ID="imgbtnClearReportDate" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgbtnClearReportDate_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>


                                                        </asp:Panel>

                                                        <asp:Panel ID="pnlReportByDate" runat="server" Direction="RightToLeft">
                                                            <br />

                                                            <asp:GridView CssClass="grid" ID="GridViewReport" runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" OnPageIndexChanging="GridViewReport_PageIndexChanging" OnRowCommand="GridViewReport_RowCommand"  AllowPaging="false" Caption=" گزارش زمان اجرا- مراکز فروش  " PageSize="25" >
                                                                <Columns>

                                                                    <asp:BoundField ItemStyle-Width="20%" HeaderText="تاریخ اجرا" DataField="shamsidate" />
                                                                    <asp:BoundField HeaderText="مرکز فروش" DataField="CompanyName" />
                                                                    <%--<asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />
                                                                     --%>
                                                                    <asp:TemplateField HeaderText="تعداد بلیت">
                                                                        <ItemTemplate>
                                                                                 <asp:LinkButton ID="LinkButton1" CommandName="ShowDetail" CommandArgument=<%#Eval("AdminId").ToString()+"~"+Eval("EventDayId").ToString() %> runat="server"> <%# Eval("CountTicket").ToString() %> </asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField HeaderText="مبلغ کل" ItemStyle-Width="30%" DataFormatString="{0:N0}" DataField="Price" />
                                                                    <%--<asp:BoundField HeaderText="مبلغ کل با احتساب تخفیفات" DataFormatString="{0:N0}" DataField="MainPrice" />--%>
                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" Font-Bold="True" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>

                                                            <br />


                                                        </asp:Panel>

                                                        <div style="text-align: left;">
                                                            <asp:Button ID="btnPrintDate" runat="server" CssClass="btn btn-success"
                                                                OnClientClick="return PrintPanel();" Text="چاپ" />
                                                            <asp:ImageButton ID="imgbtnExportPdfByTime" runat="server" ImageUrl="../../Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExportPdfByTime_Click" />
                                                            <asp:ImageButton ID="btnExport" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnxls_Click" />
                                                        </div>
                                                        <br />
                                                    </asp:Panel>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </div>
                                        <div class="tab-pane" id="profile">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel5" runat="server">
                                                        <asp:Panel ID="Panel10" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            <table>
                                                                <tr>
                                                                    <td>مرکز فروش :</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSearchPrice" runat="server"></asp:TextBox>
                                                                    </td>
                                                                    <td>نوع خرید :</td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpTypePaymentPrice" runat="server"></asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td>سالن اجرا : </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpHallPrice" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgbtnSearchReportPrice" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearchReportPrice_Click" />
                                                                        <asp:ImageButton ID="imgbtnClearReportPrice" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgbtnClearReportPrice_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>





                                                        </asp:Panel>
                                                        <br />

                                                        <asp:Panel ID="pnlReportByPrice" Direction="RightToLeft" runat="server">
                                                            <br />

                                                            <asp:GridView CssClass="grid" ID="GridViewReportByPrice" Caption="گزارش قیمت - مراکز فروش " runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" OnPageIndexChanging="GridViewReportByPrice_PageIndexChanging" AllowPaging="false" PageSize="25" OnRowCommand="GridViewReportByPrice_RowCommand">
                                                                <Columns>

                                                                    <asp:BoundField HeaderText="قیمت" DataFormatString="{0:N0}" DataField="ChairTypePrice" />
                                                                    <asp:BoundField HeaderText="مرکز فروش" DataField="CompanyName" />
                                                                    <%--<asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />--%>
                                                                    <asp:TemplateField HeaderText="تعداد بلیت">
                                                                        <ItemTemplate>
                                                                                 <asp:LinkButton ID="LinkButton2" CommandName="ShowDetail" CommandArgument=<%#Eval("AdminId").ToString()+"~"+Eval("ChairTypeId").ToString() %> runat="server"> <%# Eval("CountTicket").ToString() %> </asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField HeaderText="مبلغ کل" ItemStyle-Width="35%" DataFormatString="{0:N0}" DataField="Price" />
                                                                    <%--<asp:BoundField HeaderText="مبلغ کل با احتساب تخفیفات" DataFormatString="{0:N0}" DataField="Price" />--%>
                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>


                                                            <br />
                                                        </asp:Panel>

                                                        <div style="text-align: left;">
                                                            <asp:Button ID="btnPrintPrice" runat="server" CssClass="btn btn-success"
                                                                OnClientClick="return PrintPanelByPrice();" Text="چاپ" />
                                                            <asp:ImageButton ID="imgbtnExportByPrice" runat="server" ImageUrl="../../Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExportByPrice_Click" />
                                                            <asp:ImageButton ID="imgbtnExportforPrice" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnExportforPrice_Click" />
                                                        </div>
                                                        <br />
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </div>
                                        <div class="tab-pane" id="messages">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel6" runat="server">
                                                        <asp:Panel ID="Panel9" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            <table>
                                                                <tr>
                                                                    <td>مرکز فروش :</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSearchTimePrice" runat="server"></asp:TextBox>
                                                                    </td>
                                                                    <td>نوع خرید :</td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpTypePaymentTimePrice" runat="server"></asp:DropDownList>
                                                                </tr>
                                                                <tr>
                                                                    <td>سالن اجرا : </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpHallTimePrice" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgbtnSearchReportTimePrice" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearchReportTimePrice_Click" />
                                                                        <asp:ImageButton ID="imgClearReportTimePrice" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgClearReportTimePrice_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        
                                                            
                                                        </asp:Panel>
                                                        <br />

                                                        <asp:Panel ID="pnlReportbyTimePrice" Direction="RightToLeft" runat="server">

                                                            <asp:GridView CssClass="grid" ID="GridViewReportbyTimePrice" Caption="گزارش زمان اجرا-قیمت -مراکز فروش " runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" OnPageIndexChanging="GridViewReportbyTimePrice_PageIndexChanging" AllowPaging="false" PageSize="25" OnRowCommand="GridViewReportbyTimePrice_RowCommand1" >
                                                                <Columns>

                                                                    <asp:BoundField ItemStyle-Width="20%" HeaderText="تاریخ اجرا" DataField="shamsidate" />
                                                                    <asp:BoundField HeaderText="قیمت" DataFormatString="{0:N0}" DataField="ChairTypePrice" />
                                                                    <asp:BoundField HeaderText="مرکز فروش" DataField="CompanyName" />
                                                                   <%-- <asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />--%>
                                                                     <asp:TemplateField HeaderText="تعداد بلیت">
                                                                        <ItemTemplate>
                                                                                 <asp:LinkButton ID="LinkButton3" CommandName="ShowDetail" CommandArgument=<%#Eval("AdminId").ToString()+"~"+Eval("EventDayId").ToString()+"~"+Eval("ChairTypeId").ToString() %> runat="server"> <%# Eval("CountTicket").ToString() %> </asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField HeaderText="مبلغ کل" ItemStyle-Width="30%" DataFormatString="{0:N0}" DataField="Price" />
                                                                    <%--   <asp:BoundField HeaderText="مبلغ کل با احتساب تخفیفات" DataFormatString="{0:N0}" DataField="MainPrice" />--%>
                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>
                                                            <br />

                                                        </asp:Panel>

                                                        <div style="text-align: left">
                                                            <asp:Button ID="btnPrintDatePrice" runat="server" CssClass="btn btn-success"
                                                                OnClientClick="return PrintPanelByTimePrice();" Text="چاپ" />
                                                            <asp:ImageButton ID="imgbtnExportPdfByTimePrice" runat="server" ImageUrl="../../Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExportPdfByTimePrice_Click" />
                                                            <asp:ImageButton ID="imgbtnExportbyTimePrice" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnExportbyTimePrice_Click" />
                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="tab-pane active" id="settings">
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel7" runat="server">
                                                        <asp:Panel ID="Panel8" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            <table>
                                                                <tr>
                                                                    <td>مرکز فروش :</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSearchCompany" runat="server"></asp:TextBox></td>
                                                                    <td>نوع خرید :</td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpTypePayment" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td>سالن اجرا : </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="drpHall" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                                                    <td>
                                                                        <asp:ImageButton ID="imgbtnSearch" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearch_Click" />
                                                                        <asp:ImageButton ID="imgbtnClear" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgbtnClear_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>




                                                        </asp:Panel>
                                                        <br />

                                                        <asp:Panel ID="pnlReportSeller" Direction="RightToLeft" runat="server">


                                                            <asp:GridView CssClass="grid" ID="GridViewSeller" Caption="گزارش کلی مراکز فروش " runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" OnPageIndexChanging="GridViewSeller_PageIndexChanging" AllowPaging="false" PageSize="25" OnRowCommand="GridViewSeller_RowCommand">
                                                                <Columns>

                                                                    <asp:BoundField HeaderText="مرکز فروش" DataField="CompanyName" />
                                                                    <asp:TemplateField HeaderText="تعداد بلیت">
                                                                        <ItemTemplate>
                                                                                 <asp:LinkButton ID="btnCountBy" CommandName="ShowDetail" CommandArgument=<%#Eval("AdminId").ToString() %> runat="server"> <%# Eval("CountTicket").ToString() %> </asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--<asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />--%>
                                                                    <asp:BoundField HeaderText="مبلغ کل" ItemStyle-Width="35%" DataFormatString="{0:N0}" DataField="Price" />
                                                                    <%--   <asp:BoundField HeaderText="مبلغ کل با احتساب تخفیفات" DataFormatString="{0:N0}" DataField="MainPrice" />--%>
                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>
                                                            <br />

                                                        </asp:Panel>

                                                        <div style="text-align: left">
                                                            <asp:Button ID="btnPrintReportSeller" runat="server" CssClass="btn btn-success"
                                                                OnClientClick="return PrintPanelBySeller();" Text="چاپ" />
                                                            <asp:ImageButton ID="imgbtnExportSeller" runat="server" ImageUrl="../../Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExportSeller_Click" />
                                                            <asp:ImageButton ID="imgbtnReportSellerXls" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnReportSellerXls_Click" />
                                                        </div>
                                                        <br />
                                                        <div>
                                                            <asp:Chart ID="Chart1" runat="server"
                                                                BorderlineWidth="0" Palette="None" PaletteCustomColors="Gold; DodgerBlue; MediumAquamarine"
                                                                BorderlineColor="64, 0, 64" EnableViewState="True" Height="400px" RightToLeft="Yes" Width="500px">
                                                                <Titles>
                                                                    <asp:Title ShadowOffset="10" Name="Items" />
                                                                </Titles>
                                                                <Legends>
                                                                    <asp:Legend Alignment="Center" Docking="Bottom" IsTextAutoFit="False" Name="Default"
                                                                        LegendStyle="Row" />
                                                                </Legends>
                                                                <Series>
                                                                    <asp:Series Name="Series1" ChartArea="ChartArea1" Legend="Default" />
                                                                </Series>
                                                                <ChartAreas>
                                                                    <asp:ChartArea Name="ChartArea1" BorderWidth="0" />
                                                                </ChartAreas>
                                                            </asp:Chart>

                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="drpTypePayment" EventName="SelectedIndexChanged" />
                                                </Triggers>
                                            </asp:UpdatePanel>


                                        </div>

                                    </div>
                                </div>
                                <div class="clearfix"></div>
                            </div>

                        </div>
                        <div class="clearfix"></div>

                    </asp:Panel>


                </asp:Panel>

            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlReportByDate.ClientID %>");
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
        function PrintPanelByPrice() {
            var panel = document.getElementById("<%=pnlReportByPrice.ClientID %>");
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
        function PrintPanelByTimePrice() {
            var panel = document.getElementById("<%=pnlReportbyTimePrice.ClientID %>");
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
        function PrintPanelBySeller() {
            var panel = document.getElementById("<%=pnlReportSeller.ClientID %>");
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
</asp:Content>

