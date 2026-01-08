<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="HallSportReportbyPaymentWay.aspx.cs" Inherits="Admin_Concert_HallSportReportbyPaymentWay" %>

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



        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }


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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">


        <asp:Panel ID="Panel1" GroupingText="گزارش پرداخت های سالن های ورزشی" Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />


                </Triggers>
                <ContentTemplate>
                    <asp:HiddenField ID="hfInstallmentId" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="hfTicketId" runat="server"></asp:HiddenField>
                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                        ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" stle="display:none;"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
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
                                <td>شیوه پرداخت
                                </td>
                                <td style="text-align: right;">
                                    <asp:DropDownList ID="drpPaymentWay" runat="server">
                                        <asp:ListItem Value="-1">انتخاب کنید</asp:ListItem>
                                        <asp:ListItem Value="1">اقساطی</asp:ListItem>
                                        <asp:ListItem Value="2">نقدی</asp:ListItem>
                                        <asp:ListItem Value="3">اعتباری</asp:ListItem>
                                    </asp:DropDownList>
                                </td>


                            </tr>
                            <tr>
                                <td>شماره فاکتور
                                </td>
                                <td style="text-align: right;">
                                    <asp:TextBox ID="txtTicket" runat="server"></asp:TextBox>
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
                        <asp:GridView ID="grdHallReportbyPayment" runat="server" AutoGenerateColumns="False" CssClass="grid" OnPageIndexChanging="grdHallReportbyPayment_PageIndexChanging" OnRowDataBound="grdHallReportbyPayment_RowDataBound"
                            DataKeyNames="FactorId" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                            Width="100%" AllowPaging="True" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">

                            <Columns>
                                <asp:TemplateField HeaderText="فاکتور" ItemStyle-Width="7%">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("FactorId").ToString()%>'></asp:Label>

                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="سالن" ItemStyle-Width="6%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSans" runat="server" Text='<%#Eval("HallName").ToString()%>'></asp:Label>

                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="خریدار" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDay" runat="server" Text='<%#Eval("CustomerName").ToString() %>'></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="موبایل" ItemStyle-Width="12%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMobile" runat="server" Text='<%#Eval("Mobile").ToString() %>'></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="کد ملی" ItemStyle-Width="11%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNationCode" runat="server" Text='<%#Eval("NationalCode").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="تاریخ رزرو" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSansTotal" runat="server" Text='<%#Eval("ReserveDateTime").ToString()%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText=" تعداد" ItemStyle-Width="6%">
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%#Eval("CountTicket").ToString()%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="شیوه پرداخت" ItemStyle-Width="6%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPaymentPay" runat="server" Text='<%#Eval("PaymentWay")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="شماره تراکنش" ItemStyle-Width="6%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTracking" runat="server" Text='<%#Eval("TrackingBank")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="توضیحات خرید اعتباری" ItemStyle-Width="14%">
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%#Eval("CreditPaymentDescription")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="سایر اطلاعات">
                                    <ItemTemplate>

                                        <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />

                                        <asp:Panel ID="pnlHallSportInfo" runat="server" Style="display: none">
                                            <table class="grid" id="otherinfo" style="background-color: White; border-color: White; border-width: 2px; border-style: Ridge; width: 100%; width: 100%;" cellspacing="1" cellpadding="3">
                                                <tbody>
                                                    <tr>
                                                        <th class="gridHeader" scope="col">قیمت کل</th>
                                                        <th class="gridHeader" scope="col">تخفیف</th>
                                                        <th class="gridHeader" scope="col">مبلغ کل با تخفیف</th>
                                                        <th class="gridHeader" scope="col">درصد پرداخت اقساطی </th>
                                                        <th class="gridHeader" scope="col">پرداخت آنلاین</th>
                                                        <th class="gridHeader" scope="col">پرداخت چکی</th>
                                                        <th class="gridHeader" scope="col">سانس های رزرو شده</th>

                                                    </tr>
                                                    <tr>
                                                        <td class="gridCell">
                                                            <span><%#Convert.ToInt64(Eval("TotalPrice")).ToString("N0")%></span>
                                                        </td>
                                                        <td class="gridCell">
                                                            <span><%#Convert.ToInt64(Eval("Discount")).ToString("N0")%></span>
                                                        </td>
                                                        <td class="gridCell">
                                                            <span><%#Convert.ToInt64(Eval("PriceWithDiscount")).ToString("N0")%></span>
                                                        </td>
                                                        <td class="gridCell">
                                                            <span><%#Convert.ToInt64(Eval("InstallPaymentPercent")).ToString("N0")%></span>
                                                        </td>
                                                        <td class="gridCell">
                                                            <span><%#Convert.ToInt64(Eval("onlinePrice")).ToString("N0")%></span>
                                                        </td>
                                                        <td class="gridCell">
                                                            <span><%#Convert.ToInt64(Eval("InstallmentAmount")).ToString("N0")%></span>
                                                        </td>
                                                        <td class="gridCell">
                                                            <span><%#Eval("ReserveDays").ToString()%></span>
                                                        </td>
                                                </tbody>
                                            </table>

                                        </asp:Panel>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="سایر اطلاعات">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFactorId" Value='<%#Eval("FactorId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfTrackingCode" Value='<%#Eval("TrackingCode").ToString()  %>' runat="server" />
                                        <asp:HiddenField ID="hfPaymentWay" Value='<%#Eval("PaymentWayId").ToString()  %>' runat="server" />
                                        <asp:Repeater ID="RpPrint" runat="server">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="btndown" Style="margin-bottom: 5px;" CssClass="btn btn-success" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                                            </ItemTemplate>

                                        </asp:Repeater>

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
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

