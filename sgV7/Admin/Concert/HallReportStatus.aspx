<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="HallReportStatus.aspx.cs" Inherits="Admin_Concert_HallReportStatus" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script>
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
        function SendMessage(Msg) {
            alert(Msg);
            RefreshPage();

        }



       <%-- function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }--%>


        function OpenEditHallPayment(HallAccessId, Id, UserGroupId, ForAll, Name) {


            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHallPayment.aspx?Id=' + Id + '&HallAccessId=' + HallAccessId + '&OldUserGroupId=' + UserGroupId + '&ForAll=' + ForAll + '&Name=' + Name.replace(/\s/g, '+') + '></iframe>');
            $("#Add").dialog('open');


        }
        function OpenEditInstallmentPaymentInfo(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight(this.id)"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px;" name="I1" src=InstallmentPaymentInfoEdit.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');

        }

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
    </style>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>


    <style>
        .InstallmentPayment legend {
            color: black !important;
        }

        label {
            display: initial !important;
            margin-bottom: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">


        <asp:Panel ID="Panel1" GroupingText="گزارش وضعیت سالن های ورزشی" Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                   


                </Triggers>
                <ContentTemplate>
                    <asp:HiddenField ID="hfTicketId" runat="server"></asp:HiddenField>
                   
                    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;" CssClass="innerserchdiv"
                        runat="server">

                        <table class="Search search-wrapper" style="width: 100%">

                            <tr>
                                <td>سالن :
                                </td>
                                <td>

                                    <dx:ASPxComboBox ID="drpCategoryHall" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>

                            </tr>
                            <tr>
                                <td>از تاریخ   : 
                                </td>
                                <td style="text-align: right;">
                                    <rhp:DatePicker ID="StartDate" ClientIDMode="Static" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>

                            </tr>
                            <tr>
                                <td>تا تاریخ
                                </td>
                                <td style="text-align: right;">
                                    <rhp:DatePicker ID="EndDate" ClientIDMode="Static" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>


                            </tr>
                            <tr>
                                <td>نوع گزارش
                                </td>
                                <td style="text-align: right;">
                                    <asp:RadioButtonList ID="rbType" runat="server" Width="100%">
                                        <asp:ListItem Selected="True" Value="0">سانس های خریداری شده توسط کاربران</asp:ListItem>
                                        <asp:ListItem Value="1">سانس های خریداری شده توسط مدیران</asp:ListItem>
                                        <asp:ListItem Value="2">سانس های آزادو فعال</asp:ListItem>
                                        <asp:ListItem Value="3">سانس های غیرفعال</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>


                            </tr>
                            <tr>
                                <td align="left">&nbsp;</td>
                                <td align="right">

                                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="مشاهده" OnClick="btnSubmit_Click" />
                                </td>
                                <td></td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>

                    </asp:Panel>


                    <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; padding: 5px" runat="server" CssClass="table-data">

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
                        <asp:Panel ID="PanelReportActive" GroupingText=" " Style="direction: rtl; padding: 5px" runat="server" CssClass="table-data">
                            <asp:GridView ID="grdHallReportStatus" runat="server" AutoGenerateColumns="False" CssClass="grid" OnPageIndexChanging="grdHallReportStatus_PageIndexChanging" OnRowDataBound="grdHallReportStatus_RowDataBound"
                                DataKeyNames="TicketId" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                                Width="100%" AllowPaging="False" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">

                                <Columns>

                                    <asp:TemplateField HeaderText="تاریخ" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldate" runat="server" Text='<%#Helper.GetFarsiDate( Eval("Date").ToString(),false)%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="سانس" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%#Eval("SansTime").ToString()%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="وضعیت" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" Text='<%#bool.Parse( Eval("IsActive").ToString())?"فعال":"غیرفعال"+(!string.IsNullOrEmpty( Eval("TicketId").ToString())?"- فروخته شده":"")%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>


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
                            <div class="footer-data">
                                <asp:PlaceHolder ID="Pg" runat="server">
                                    <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                                </asp:PlaceHolder>

                            </div>

                        </asp:Panel>
                          <asp:Panel ID="PanelReportTicket" Visible="false" GroupingText=" " Style="direction: rtl; padding: 5px" runat="server" CssClass="table-data">
                            <asp:GridView ID="grdHallReportStatusByTicket" runat="server" AutoGenerateColumns="False" CssClass="grid" OnPageIndexChanging="grdHallReportStatusByTicket_PageIndexChanging" 
                                DataKeyNames="TicketId" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                                Width="100%" AllowPaging="false" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">

                                <Columns>

                                    <asp:TemplateField HeaderText="شماره فاکتور" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTicketId" runat="server" Text='<%#Eval("TicketId").ToString()%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="تعداد" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCount" runat="server" Text='<%#Eval("ChairCount").ToString()%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>
                                       <asp:TemplateField HeaderText="مبلغ فاکتور" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblprice" runat="server" Text='<%#Int64.Parse(Eval("Price").ToString()).ToString("#,0 ریال")%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="خریدار" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCustomerName" runat="server" Text='<%#Eval("CustomerName").ToString()%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="موبایل" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCustomerMobile" runat="server" Text='<%#Eval("Mobile").ToString()%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="کد ملی" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNationalCode" runat="server" Text='<%#Eval("NationalCode").ToString()%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="سانس های رزرو شده" ItemStyle-Width="6%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsans" runat="server" Text='<%#Eval("ReserveDays").ToString()%>'></asp:Label>

                                        </ItemTemplate>
                                        <ItemStyle CssClass="gridCell"></ItemStyle>
                                        <HeaderStyle CssClass="gridHeader" />
                                    </asp:TemplateField>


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
                            <div class="footer-data">
                                <asp:PlaceHolder ID="PgTicket" runat="server">
                                    <custom:Pager ID="pgReportByTicket" runat="server" NewPageSize="1" OnPageChanged="pgReportByTicket_PageChanged" />
                                </asp:PlaceHolder>

                            </div>

                        </asp:Panel>
                        
                    </asp:Panel>

                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>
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

