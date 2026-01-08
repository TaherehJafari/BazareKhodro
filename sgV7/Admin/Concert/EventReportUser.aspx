<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventReportUser.aspx.cs" Inherits="Admin_Concert_EventReportUser" %>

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
            padding: 0 5px 0 0 !important;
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
                <asp:PostBackTrigger ControlID="imgbtnExportforEventTime" />
                <asp:PostBackTrigger ControlID="imgbtnExportbyEventTimeBlock" />
                <asp:PostBackTrigger ControlID="imgbtnReportChairTypeXls" />
                <asp:PostBackTrigger ControlID="imgbtnExportPdfEvent" />
                <asp:PostBackTrigger ControlID="imgbtnExportPdfEventTime" />
                <asp:PostBackTrigger ControlID="imgbtnExportPdfyEventTimeBlock" />
                <asp:PostBackTrigger ControlID="imgbtnReportPdfChairType" />

            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel1" GroupingText="گزارش رزرو غرفه ها" Style="direction: rtl" runat="server">


                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                        runat="server">
                        <table class="Search">
                            <tr>
                                <td>عنوان برنامه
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
                    <asp:Label ID="lblEventIdSeleted" Visible="false" runat="server"></asp:Label>
                    <asp:GridView ID="grdEvent" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="EventId" OnPageIndexChanging="grdEvent_PageIndexChanging" OnRowCommand="grdEvent_RowCommand">
                        <Columns>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="عنوان برنامه">
                                <ItemTemplate>
                                    <asp:Label ID="lblEventId" Visible="false" runat="server" Text='<%# Eval("EventId") %>'></asp:Label>
                                    <asp:LinkButton CommandName="selectEvent" CommandArgument='<%# Eval("EventId").ToString()+"~"+Eval("EventName").ToString() %>' ID="btnTitle" runat="server"><%# Eval("EventName").ToString() %></asp:LinkButton>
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
                            <custom:Pager ID="custPager" NewPageSize="1" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                    <br />
                    <asp:Panel ID="pnlReport" Visible="false" Style="background-color: white;" runat="server">
                        <div class="row" style="min-height: 300px;">
                            <h3>گزارشات</h3>
                            <hr />
                            <div class="span12">
                                <div class="span3">
                                    <ul class="nav nav-tabs tabs-left">
                                        <li id="liStep1" runat="server">
                                            <asp:LinkButton OnClick="lnkbtnProgram_Click" ID="lnkbtnProgram" runat="server">گزارش فروش  برنامه ها</asp:LinkButton>
                                        </li>
                                        <li id="liStep2" runat="server">
                                            <asp:LinkButton OnClick="lnkbtnByTime_Click" ID="lnkbtnByTime" runat="server">گزارش برنامه ها - زمان اجرا</asp:LinkButton>
                                        </li>
                                        <li id="liStep3" runat="server">
                                            <asp:LinkButton OnClick="lnkbtnByBlock_Click" ID="lnkbtnByBlock" runat="server">گزارش برنامه ها- زمان اجرا - جایگاه ها</asp:LinkButton>
                                        </li>
                                        <li id="liStep4" runat="server">
                                            <asp:LinkButton OnClick="lnkbtnByChairType_Click" ID="lnkbtnByChairType" runat="server">گزارش برنامه ها - زمان اجرا - جایگاه ها - انواع بلیت</asp:LinkButton>
                                        </li>


                                    </ul>
                                </div>
                                <div class="span9">
                                    <!-- Tab panes -->
                                    <div class="tab-content">


                                        <div runat="server" visible="false" id="divHome">
                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel4" runat="server" Direction="RightToLeft">
                                                        <asp:Panel ID="Panel11" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            عنوان برنامه :
                                                            <asp:TextBox ID="txtSearchEvent" runat="server"></asp:TextBox>

                                                            سالن اجرا :
                                                             <asp:DropDownList ID="drpHallEvent" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            <asp:ImageButton ID="imgbtnSearchReportEvent" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearchReportEvent_Click" />
                                                            <asp:ImageButton ID="imgbtnClearReportEvent" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgbtnClearReportEvent_Click" />
                                                        </asp:Panel>

                                                        <asp:Panel ID="pnlReportByEvent" runat="server" Direction="RightToLeft">
                                                            <br />

                                                            <asp:GridView CssClass="grid" ID="GridViewEvent" runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" OnPageIndexChanging="GridViewReport_PageIndexChanging" PageSize="25" AllowPaging="false" Caption=" گزارش فروش    ">
                                                                <Columns>

                                                                    <asp:BoundField HeaderText="عنوان برنامه" DataField="EventName" />
                                                                    <asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />
                                                                    <asp:BoundField HeaderText="مبلغ کل" DataFormatString="{0:N0}" DataField="ChairTypePrice" />

                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" Font-Bold="True" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>
                                                            <br />


                                                        </asp:Panel>

                                                        <div style="text-align: left;">
                                                            <asp:Button ID="btnPrintDate" runat="server" CssClass="btn btn-success"
                                                                OnClientClick="return PrintPanelByEvent();" Text="چاپ" />

                                                            <asp:ImageButton ID="imgbtnExportPdfEvent" runat="server" ImageUrl="~/Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExportPdfEvent_Click" />
                                                            <asp:ImageButton ID="btnExport" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnxls_Click" />
                                                        </div>
                                                        <br />
                                                    </asp:Panel>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </div>
                                        <div runat="server" visible="false" class="tab-pane" id="pnlReportByTime">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel5" runat="server">
                                                        <asp:Panel ID="Panel10" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            عنوان برنامه :<asp:TextBox ID="txtSearchEventTime" runat="server"></asp:TextBox>
                                                            سالن اجرا :
                                                             <asp:DropDownList ID="drpHallTime" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            <asp:ImageButton ID="imgbtnSearchReportEventTime" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearchReportEventTime_Click" />
                                                            <asp:ImageButton ID="imgbtnClearReportEventTime" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgbtnClearReportEventTime_Click" />
                                                        </asp:Panel>
                                                        <br />
                                                        <asp:Panel ID="pnlReportByEventTime" Direction="RightToLeft" runat="server">
                                                            <br />

                                                            <asp:GridView CssClass="grid" ID="GridViewReportByEventTime" Caption=" گزارش فروش برنامه - زمان اجرا -  " runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" AllowPaging="false" PageSize="25" OnPageIndexChanging="GridViewReportByEventTime_PageIndexChanging" OnRowCommand="GridViewReportByEventTime_RowCommand">
                                                                <Columns>

                                                                    <%--<asp:BoundField ItemStyle-Width="11%" HeaderText="عنوان برنامه" DataField="EventName" />--%>
                                                                    <%-- <asp:BoundField ItemStyle-Width="20%" HeaderText="زمان اجرا" DataField="shamsidate" />--%>
                                                                    <asp:TemplateField HeaderText="زمان اجرا" ItemStyle-Width="20%">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblEventDay" Text='<%#Eval("EventDayName").ToString()+"_"+Helper.GetFarsiDate(DateTime.Parse(Eval("EventDayDate").ToString()),true)+"_"+Eval("EventDayStartTime").ToString() %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField HeaderText="تعداد بلیت" ItemStyle-Width="5%" DataField="CountTicket" />
                                                                    <asp:BoundField ItemStyle-Width="25%" HeaderText="مبلغ کل" DataFormatString="{0:N0}" DataField="PriceAll" />
                                                                    <asp:BoundField ItemStyle-Width="25%" HeaderText="مبلغ کل با احتساب تخفیف" DataFormatString="{0:N0}" DataField="PriceWithDiscount" />
                                                                    <asp:BoundField ItemStyle-Width="25%" HeaderText="مبلغ کل با احتساب تخفیف ومالیات" DataFormatString="{0:N0}" DataField="onlinePrice" />

                                                                    <asp:TemplateField ItemStyle-Width="8%" HeaderText="مشاهده جزئیات">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="Button1" Style="top: 0px !important" CssClass="btn btn-success" CommandName="Detail" CommandArgument='<%# Eval("EventId").ToString() + "~" + Eval("EventDayId").ToString() + "~" + Eval("EventName").ToString() + "~" + Helper.GetFarsiDate(DateTime.Parse(Eval("EventDayDate").ToString()),true) %>' Visible='<%#(bool)Check(46) %>' runat="server" Text="جزیات" />

                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>


                                                            <br />
                                                        </asp:Panel>
                                                        <div style="text-align: left;">
                                                            <asp:Button ID="btnPrintEventTime" runat="server" CssClass="btn btn-success"
                                                                OnClientClick="return PrintPanelByEventTime();" Text="چاپ" />
                                                            <asp:ImageButton ID="imgbtnExportPdfEventTime" runat="server" ImageUrl="~/Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExportPdfEventTime_Click" />
                                                            <asp:ImageButton ID="imgbtnExportforEventTime" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnExportforEventTime_Click" />
                                                        </div>
                                                        <br />
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </div>
                                        <div runat="server" visible="false" class="tab-pane" id="pnlReportByBlock">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel6" runat="server">
                                                        <asp:Panel ID="Panel9" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            عنوان برنامه :<asp:TextBox ID="txtSearchEventTimeBlock" runat="server"></asp:TextBox>
                                                            سالن اجرا :
                                                             <asp:DropDownList ID="drpHallTimeBlock" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            <asp:ImageButton ID="imgbtnSearchReportEventTimeBlock" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearchReportEventTimeBlock_Click" />
                                                            <asp:ImageButton ID="imgClearReportEventTimeBlock" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgClearReportEventTimeBlock_Click" />
                                                        </asp:Panel>
                                                        <br />
                                                        <asp:Panel ID="pnlReportbyEventTimeBlock" Direction="RightToLeft" runat="server">

                                                            <asp:GridView CssClass="grid" ID="GridViewReportbyEventTimeBlock" Caption=" گزارش برنامه - زمان اجرا -جایگاه - " runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" AllowPaging="false" PageSize="25" OnPageIndexChanging="GridViewReportbyEventTimeBlock_PageIndexChanging" OnRowCommand="GridViewReportbyEventTimeBlock_RowCommand">
                                                                <Columns>


                                                                    <asp:TemplateField HeaderText="تاریخ اجرا" ItemStyle-Width="20%">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblEventDay" Text='<%#Eval("EventDayName").ToString()+"_"+Helper.GetFarsiDate(DateTime.Parse(Eval("EventDayDate").ToString()),true) %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField HeaderText="جایگاه" ItemStyle-Width="10%" DataField="BlockName" />
                                                                    <asp:BoundField HeaderText="تعداد بلیت" DataField="CountTicket" />
                                                                    <asp:BoundField ItemStyle-Width="30%" HeaderText="مبلغ کل" DataFormatString="{0:N0}" DataField="PriceAll" />
                                                                    <asp:TemplateField HeaderText="مشاهده جزئیات">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="Button1" Style="top: 0px !important" CssClass="btn btn-success" CommandName="Detail" CommandArgument='<%# Eval("EventId").ToString()+"~"+Eval("EventDayId").ToString()+"~"+Eval("BlockId").ToString()+"~"+Eval("EventName").ToString()+"~"+Helper.GetFarsiDate(DateTime.Parse(Eval("EventDayDate").ToString()),true)+"~"+Eval("BlockName").ToString() %>' Visible='<%#(bool)Check(46) %>' runat="server" Text="جزیات" />

                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>
                                                            <br />

                                                        </asp:Panel>
                                                        <div style="text-align: left">
                                                            <asp:Button ID="btnPrintEventTimeBlock" runat="server" CssClass="btn btn-success"
                                                                Text="چاپ" OnClientClick="return PrintPanelByEventTimeBlock();" />
                                                            <asp:ImageButton ID="imgbtnExportPdfyEventTimeBlock" runat="server" ImageUrl="~/Themes/Admintheme/Image/pdf.png" OnClick="imgbtnExportPdfyEventTimeBlock_Click" />
                                                            <asp:ImageButton ID="imgbtnExportbyEventTimeBlock" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnExportbyEventTimeBlock_Click" />
                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div runat="server" visible="false" class="tab-pane" id="pnlReportbyEventTimeBlockChair">
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel7" runat="server">
                                                        <asp:Panel ID="Panel8" runat="server" Direction="RightToLeft" Style="text-align: right;">
                                                            عنوان برنامه  :<asp:TextBox ID="txtSearchEventChairType" runat="server"></asp:TextBox>
                                                            سالن اجرا :
                                                             <asp:DropDownList ID="drpHallEventChairType" runat="server" AutoPostBack="True"></asp:DropDownList>
                                                            <asp:ImageButton ID="imgbtnSearch" runat="server" ImageUrl="~/Themes/Admintheme/Image/Search.png" OnClick="imgbtnSearch_Click" />
                                                            <asp:ImageButton ID="imgbtnClear" runat="server" ImageUrl="~/Themes/Admintheme/Image/clear.png" OnClick="imgbtnClear_Click" />
                                                        </asp:Panel>
                                                        <br />
                                                        <asp:Panel ID="pnlReportEventTimeBlockChairType" Direction="RightToLeft" runat="server">


                                                            <asp:GridView CssClass="grid" ID="GridViewChairType" Caption=" گزارش فروش برنامه-زمان اجرا-جایگاه-انواع بلیت -  " runat="server" ShowFooter="true" AutoGenerateColumns="False" Width="100%" AllowPaging="false" PageSize="25" OnPageIndexChanging="GridViewChairType_PageIndexChanging" OnRowCommand="GridViewChairType_RowCommand">
                                                                <Columns>


                                                                    <asp:TemplateField HeaderText="تاریخ اجرا" ItemStyle-Width="20%">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblEventDay" Text='<%#Eval("EventDayName").ToString()+"_"+Helper.GetFarsiDate(DateTime.Parse(Eval("EventDayDate").ToString()),true) %>' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField HeaderText="جایگاه" DataField="BlockName" />
                                                                    <asp:BoundField HeaderText="نوع بلیت" ItemStyle-Width="10%" DataField="ChairTypeName" />
                                                                    <asp:BoundField ItemStyle-Width="10%" HeaderText="تعداد بلیت" DataField="CountTicket" />
                                                                    <asp:BoundField ItemStyle-Width="30%" HeaderText="مبلغ کل" DataFormatString="{0:N0}" DataField="PriceAll" />
                                                                    <asp:TemplateField HeaderText="مشاهده جزئیات">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="btnSelectByType" Style="top: 0px !important" CssClass="btn btn-success" CommandName="Detail" CommandArgument='<%# Eval("EventId").ToString()+"~"+Eval("EventDayId").ToString()+"~"+Eval("BlockId").ToString()+"~"+Eval("ChairTypeId").ToString()+"~"+Eval("EventName").ToString()+"~"+Helper.GetFarsiDate(DateTime.Parse(Eval("EventDayDate").ToString()),true)+"~"+Eval("BlockName").ToString()+"~"+Eval("ChairTypeName").ToString() %>' Visible='<%#(bool)Check(46) %>' runat="server" Text="جزیات" />

                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <RowStyle HorizontalAlign="Center" />
                                                            </asp:GridView>

                                                            <br />

                                                        </asp:Panel>

                                                        <div style="text-align: left">
                                                            <asp:Button ID="btnPrintReportChairType" runat="server" CssClass="btn btn-success"
                                                                Text="چاپ" OnClientClick="return PrintPanelByEventTimeBlockChairType();" />

                                                            <asp:ImageButton ID="imgbtnReportPdfChairType" runat="server" ImageUrl="~/Themes/Admintheme/Image/pdf.png" OnClick="imgbtnReportPdfChairType_Click" />
                                                            <asp:ImageButton ID="imgbtnReportChairTypeXls" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnReportChairTypeXls_Click" />
                                                        </div>
                                                        <br />
                                                        <div>
                                                            <%--<asp:Chart ID="Chart1" runat="server"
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
                                                            </asp:Chart>--%>
                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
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
        function PrintPanelByEvent() {
            var panel = document.getElementById("<%=pnlReportByEvent.ClientID %>");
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
        function PrintPanelByEventTime() {
            var panel = document.getElementById("<%=pnlReportByEventTime.ClientID %>");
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
        function PrintPanelByEventTimeBlock() {
            var panel = document.getElementById("<%=pnlReportbyEventTimeBlock.ClientID %>");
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
        function PrintPanelByEventTimeBlockChairType() {
            var panel = document.getElementById("<%=pnlReportEventTimeBlockChairType.ClientID %>");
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

