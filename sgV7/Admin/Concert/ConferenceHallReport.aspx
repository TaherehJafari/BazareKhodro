<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ConferenceHallReport.aspx.cs" Inherits="Admin_Concert_ConferenceHallReport" %>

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
        function format(input) {
            var nStr = input.value + '';
            nStr = nStr.replace(/\,/g, "");
            var x = nStr.split('.');
            var x1 = x[0];
            var x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1)) {
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            }
            input.value = x1 + x2;
        }
        function ShowPopup() {

            $("#btnShowPopup").click();
        }
        function HidePopup() {
            $("#btnShowPopup").click();
        }
        function ShowMessage(msg) {
            $('#myModal').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
            alert(msg);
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
    <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg"
        data-toggle="modal" data-target="#myModal">
    </button>
    <button type="button" style="display: none;" id="btnClosePopup" class="btn btn-primary btn-lg"
        data-dismiss="#myModal">
    </button>
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">


        <asp:Panel ID="Panel1" GroupingText="گزارش سانس های رزرو شده برای سالن های اجتماعات" Style="direction: rtl" runat="server">
          <%--  <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />


                </Triggers>
                <ContentTemplate>--%>
                    <asp:HiddenField ID="hfInstallmentId" runat="server"></asp:HiddenField>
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
                                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                                        ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" stle="display:none;"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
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
                        <asp:GridView ID="grdConferenceHall" runat="server" AutoGenerateColumns="False" CssClass="grid" OnPageIndexChanging="grdConferenceHall_PageIndexChanging" OnRowDataBound="grdConferenceHall_RowDataBound" OnRowCommand="grdConferenceHall_RowCommand"
                            DataKeyNames="FactorId" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                            Width="100%" AllowPaging="True" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">

                            <Columns>
                                <asp:TemplateField HeaderText="فاکتور" ItemStyle-Width="8%">
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("FactorId").ToString()%>'></asp:Label>

                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="سالن" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblSans" runat="server" Text='<%#Eval("HallName").ToString()%>'></asp:Label>

                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="خریدار" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblDay" runat="server" Text='<%#Eval("CustomerName").ToString() %>'></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="موبایل" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblMobile" runat="server" Text='<%#Eval("Mobile").ToString() %>'></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="کد ملی">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNationCode" runat="server" Text='<%#Eval("NationalCode").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="تاریخ رزرو" ItemStyle-Width="14%" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblSansTotal" runat="server" Text='<%#Eval("ReserveDateTime").ToString()%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="عنوان برنامه">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEventName" runat="server" Text='<%#Eval("ConferenceEventName").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText=" تعداد">
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%#Eval("CountTicket").ToString()%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader"></HeaderStyle>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="شیوه پرداخت" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblPaymentPay" runat="server" Text='<%#Eval("PaymentWay")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="توضیحات" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblDes" runat="server" Text='<%#Eval("CreditPaymentDescription")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gridCell"></ItemStyle>
                                    <HeaderStyle CssClass="gridHeader" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="سایر اطلاعات" ItemStyle-Width="3%">
                                    <ItemTemplate>

                                        <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />

                                        <asp:Panel ID="pnlHallSportInfo" runat="server" Style="display: none">
                                            <table class="grid" id="otherinfo" style="background-color: White; border-color: White; border-width: 2px; border-style: Ridge; width: 100%; width: 100%;" cellspacing="1" cellpadding="3">
                                                <tbody>
                                                    <tr>
                                                        <th class="gridHeader" scope="col" style="width: 10%;">قیمت کل</th>
                                                        <th class="gridHeader" scope="col" style="width: 10%;">تخفیف</th>
                                                        <th class="gridHeader" scope="col" style="width: 10%;">مبلغ کل با تخفیف</th>
                                                        <th class="gridHeader" scope="col" style="width: 10%;">درصد پرداخت اقساطی </th>
                                                        <th class="gridHeader" scope="col" style="width: 10%;">پرداخت آنلاین</th>
                                                        <th class="gridHeader" scope="col" style="width: 10%;">پرداخت چکی</th>
                                                        <th class="gridHeader" scope="col" style="width: 10%;">قیمت توافق شده نهایی</th>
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
                                                            <span><%#Convert.ToInt64(Eval("PriceForPaymentByOrder")).ToString("N0")%></span>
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
                                <asp:TemplateField HeaderText="عملیات">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFactorId" Value='<%#Eval("FactorId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfTrackingCode" Value='<%#Eval("TrackingCode").ToString()  %>' runat="server" />
                                        <asp:HiddenField ID="hfPaymentWay" Value='<%#Eval("PaymentWayId").ToString()  %>' runat="server" />
                                        <asp:HiddenField ID="hfConfirm" Value='<%#Eval("ConfirmStatusForPaymentByOrder").ToString()  %>' runat="server" />
                                        <asp:HiddenField ID="hfPaymentType" Value='<%#Eval("PaymentType").ToString()  %>' runat="server" />

                                        <asp:LinkButton ID="lnkbtnConfirm" data-toggle="tooltip" data-original-title="تایید فاکتور" CommandName="Confirm" CommandArgument='<%#Eval("OrderPaymentId").ToString()+"~"+Eval("PriceWithDiscount").ToString()+"~"+Eval("FactorId").ToString() %>' Visible='<%#Eval("PaymentType").ToString()=="5"?true:false %>' Style="margin-bottom: 5px; font-size: 9px" CssClass="btn btn-primary" runat="server">تایید فاکتور</asp:LinkButton>
                                        <asp:Repeater ID="RpPrint" runat="server">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="btndown" data-toggle="tooltip" data-original-title="دانلود فاکتور" Style="margin-bottom: 5px; font-size: 9px" CssClass="btn btn-success" NavigateUrl='<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>' runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                                            </ItemTemplate>

                                        </asp:Repeater>

                                    </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                    <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="فایل ارسالی">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnfiledownload"  CommandName="Download" CommandArgument='<%#Eval("FileName").ToString() %>' Visible='<%# Eval("FileName")!=null && Eval("FileName").ToString().Length>0?true:false %>' Style="margin-bottom: 5px; font-size: 9px" CssClass="btn btn-primary" runat="server">دانلود</asp:LinkButton>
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

                        <asp:HiddenField ID="hfOrderPaymentId" runat="server"></asp:HiddenField>
                    </asp:Panel>
                    <div id="myModal" class="modal fade" style="z-index: 999999;" role="dialog">
                        <div class="modal-dialog">

                            <!-- Modal content-->
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h4 class="modal-title">
                                        <asp:Label ID="lblModalTitle" runat="server" Text=""></asp:Label></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body" style="direction: rtl; text-align: right; box-sizing: inherit !important">
                                    <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom: 12px;">
                                        <div class="col-md-4 col-sm-4 col-xs-4 " style="display: inline-block">قیمت فاکتور :</div>
                                        <div class="col-md-8 col-sm-8 col-xs-8 " style="direction: ltr; display: inline-block; text-align: right">
                                            ریال 
                                            <asp:TextBox ID="txtFactorPrice" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom: 12px;">
                                        <div class="col-md-4 col-sm-4 col-xs-4 " style="display: inline-block">قیمت توافق شده :</div>
                                        <div class="col-md-8 col-sm-8 col-xs-8 " style="direction: ltr; display: inline-block; text-align: right">
                                            ریال 
                                            <asp:TextBox ID="txtNewFactorPrice" onkeyup="format(this);" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">

                                    <asp:LinkButton ID="btnsave" CssClass="btn btn-primary" runat="server" OnClick="btnsave_Click">ذخیره تغییرات</asp:LinkButton>
                                    <asp:Label ID="lblmessage" Style="color: red;" runat="server" Text=""></asp:Label>

                                </div>
                            </div>

                        </div>
                    </div>
               <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>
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

