<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EditSansHall.aspx.cs" Inherits="Admin_Concert_AddSansHall" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <%--<link href="/Themes/Admintheme/Styles/bootstrap.css" rel="stylesheet" type="text/css" />--%>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <%--   <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />--%>

    <script type="text/javascript">
        function SuccessSubmit() {

            window.top.window.RefreshPage();
        }
        function ShowPopup() {

            $("#btnShowPopup").click();
        }
        function HidePopup() {
            $("#btnShowPopup").click();
        }
        function fail(Msg) {
            alert(Msg);
        }
        function ShowMessage(msg) {
            $('#myModal').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
            alert(msg);
        }
        function addCommas(x) {
            var retVal = x.toString().replace(/[^\d]/g, '');
            while (/(\d+)(\d{3})/.test(retVal)) {
                retVal = retVal.replace(/(\d+)(\d{3})/, '$1' + ',' + '$2');
            }
            return retVal;
        }

       <%-- function ValidateModuleList(source, args) {
            var chkListModules = document.getElementById('<%= chDays.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }

        function ValidateModuleList2(source, args) {
            
            var txtprice0 = $('#<%= drpPrice.ClientID %>').val();
            var chActive0 = $('#<%= chActive.ClientID %>');

            if ((txtprice0.toString()=="-1") && ((!chActive0.is(":checked"))) ) {
                args.IsValid = false;
                return;
            }
            else {
            args.IsValid = true;
            return;
            }
        }--%>
        function OnChkSelClick(s, e) {

            if (s.GetChecked())
                chkSelOpt.SelectAll();
            else
                chkSelOpt.UnselectAll();

        }
        function OnChkSelDayClick(s, e) {
            if (s.GetChecked())
                chkDayOpt.SelectAll();
            else
                chkDayOpt.UnselectAll();

        }


    </script>
    <style>
        label {
            display: inline-block !important;
        }

        .raTransp2 {
            opacity: 0.6;
            background-color: #FFFFFF;
            color: #FFFFFF;
            background-image: none;
            left: 0;
            position: absolute;
            top: 0;
            z-index: 1;
            height: 100%;
            margin: 0;
            padding: 0;
            width: 100%;
        }

        .raDiv2 {
            background-color: transparent;
            background-position: center center;
            background-repeat: no-repeat;
            position: absolute;
            z-index: 2;
            height: 50%;
            margin: 0;
            padding: 0;
            width: 50%;
            background-image: url('/Themes/Admin/Image/ajax-loader.gif');
        }
    </style>
    <style>
        label {
            color: black !important;
            padding-right: 5px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg"
        data-toggle="modal" data-target="#myModal">
    </button>
    <button type="button" style="display: none;" id="btnClosePopup" class="btn btn-primary btn-lg"
        data-dismiss="#myModal">
    </button>
    <div align="left">
        <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
            runat="server" OnClick="btnBack_Click" />
    </div>
    <div dir="rtl" style="padding: 10px; background-color: white;">
        <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
            MessageType="Submit" Visible="False" />
        <h3>
            <asp:Label ID="lblHallName" runat="server" Text=""></asp:Label></h3>
        <hr />

        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:PostBackTrigger ControlID="chActive" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="pnlDetaildate" runat="server" Style="border-radius: 5px; margin-bottom: 15px; padding: 5px;" Direction="RightToLeft" BorderColor="#B3ABB1" BorderStyle="Solid" BorderWidth="2px">
                    <table>

                        <tr style="text-align: right; line-height: 47px">
                            <td>مدت زمان  :
                            </td>
                            <td>
                                <asp:Label ID="lblsansTime" Font-Bold="true" runat="server" Text="Label"></asp:Label>
                                <span style="font-weight: bold;">دقیقه</span>


                            </td>

                        </tr>
                        <tr style="text-align: right; line-height: 47px">
                            <td>قیمت  :
                            </td>
                            <td>
                                <asp:Label ID="lblPrice" Font-Bold="true" runat="server" Text=""></asp:Label>
                                <asp:HiddenField ID="hfPriceId" runat="server"></asp:HiddenField>
                                <span style="font-weight: bold;">
                                    <asp:Label ID="lblPriceType" runat="server" Text=""></asp:Label></span>

                            </td>

                        </tr>
                        <tr style="text-align: right; line-height: 47px">
                            <td>تاریخ اعتبار  :
                            </td>
                            <td>
                                <span style="font-weight: bold;">از</span>&nbsp;
                                <asp:Label Style="font-weight: bold; background-color: #8080801a;" ID="lblStartDate" runat="server" Text=""></asp:Label>

                                &nbsp; <span style="font-weight: bold;">تا</span> &nbsp;<asp:Label Style="font-weight: bold; background-color: #8080801a;" ID="lblEndDate" runat="server" Text=""></asp:Label>
                            </td>

                        </tr>




                    </table>
                    <br />
                    <asp:Literal ID="ltrSansList" runat="server"></asp:Literal>

                    <asp:Button ID="btnNext" Visible="false" runat="server" Text="هفته بعد" CssClass="btn btn-info" OnClick="btnNext_Click" />
                    <asp:Button ID="btnPrevious" Visible="false" runat="server" Text="هفته قبل" CssClass="btn btn-info" OnClick="btnPrevious_Click" />
                    <asp:Label ID="lblCurentDate" Visible="false" runat="server" Text=""></asp:Label>
                    <asp:Label ID="lblFirstDayOfWeek" Visible="false" runat="server" Text=""></asp:Label>
                </asp:Panel>
                <asp:UpdateProgress ID="UpdateProgress2" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="UpdatePanel">
                    <ProgressTemplate>
                        <div>
                            <div class="raDiv2">
                            </div>
                            <div class="raTransp2">
                            </div>
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:Panel ID="pnlAddsans" runat="server" GroupingText="ایجاد جلسه جدید" Style="padding: 8px; margin-bottom: 15px; border-radius: 5px;" BackColor="#F8F8F8" Direction="RightToLeft" BorderColor="#B3ABB1" BorderStyle="Solid" BorderWidth="2px">
                    <span style="color: #ee4545">کاربر گرامی : درصورتی که جلسه جدید با جلسه های موجود تداخل داشته باشد ، جلسه جدید ایجاد نخواهد شد</span>

                    <table>
                        <tr style="text-align: right; line-height: 47px">
                            <td>ساعت شروع  :
                            </td>
                            <td style="direction: ltr; padding-left: 133px">
                                <cc1:TimeSelector ID="TimeSelectorStart" runat="server" CssClass="TimeSelecttor" Hour="12" AllowSecondEditing="True" AmPm="AM" Minute="00"></cc1:TimeSelector>
                                <asp:RequiredFieldValidator ID="rvstart" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="TimeSelectorStart" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr style="text-align: right; line-height: 47px">
                            <td align="right">تعداد جلسات   :
                            </td>
                            <td align="right">
                                <asp:TextBox ID="txtCount" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtCount" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ایجاد لیست جلسه ها" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnDelete" runat="server" Text="حذف و ویرایش جلسات ایجاد شده" CssClass="btn btn-danger" OnClick="btnDelete_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>

                <asp:Panel ID="pnlEditNewSans" Visible="false" runat="server" GroupingText="حذف و ویرایش جلسات ایجاد شده" Style="padding: 8px; border-radius: 5px; margin-bottom: 12px;" BackColor="#F8F8F8" Direction="RightToLeft" BorderColor="#B3ABB1" BorderStyle="Solid" BorderWidth="2px">
                    <div style="text-align: left">
                        <asp:Button ID="btnHideSansEdit" runat="server" Text="بستن" CssClass="btn btn-info" OnClick="btnHideSansEdit_Click" />
                    </div>
                    <asp:GridView ID="grdsans" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" OnRowCommand="grdsans_RowCommand"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="HallSansId" PageSize="16">
                        <Columns>
                            <asp:TemplateField HeaderText="شماره " ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblHallSansId" runat="server" Text='<%# Eval("HallSansId").ToString() %>'></asp:Label>

                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="زمان شروع ">
                                <ItemTemplate>
                                    <asp:Label ID="lblStartSansTime" runat="server" Text='<%#Eval("FromTime") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="زمان پایان ">
                                <ItemTemplate>
                                    <asp:Label ID="lblEndSansTime" runat="server" Text='<%#Eval("ToTime") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="حذف " ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("HallSansId").ToString()+"~"+Eval("FromTime").ToString()+"-"+Eval("ToTime").ToString()%>' />

                                    <asp:ImageButton ID="imgBtnDelete"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("HallSansId")%>' Width="15px" runat="server" />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>

                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" HorizontalAlign="Center" />
                        <PagerSettings Position="TopAndBottom" />
                        <PagerStyle CssClass="FooterGrid" />
                    </asp:GridView>




                </asp:Panel>

                <asp:Panel ID="pnlDetail" runat="server" GroupingText="ویرایش  قیمت و وضعیت برای جلسات" Style="padding: 8px; border-radius: 5px;" BackColor="#F8F8F8" Direction="RightToLeft" BorderColor="#B3ABB1" BorderStyle="Solid" BorderWidth="2px">
                    <span style="color: #ee4545; text-align: right;">کاربر گرامی : تغییر قیمت جلسه برای جلسه هایی که درحال رزرو(به رنگ زرد) و یا رزرو شده (به رنگ قرمز) باشند صورت نمی گیرد</span>
                    <br />
                    <span style="color: #ee4545">کاربر گرامی :با تغییر وضعیت  ،قیمت جلسه به قیمت پیش فرض برمی گردد. در صورتی که می خواهید مبلغ دیگری داشته باشد ، مبلغ را وارد کنید</span>
                    <table>
                        <tr style="text-align: right; line-height: 52px">
                            <td colspan="2">از تاریخ :
                                <rhp:DatePicker ID="txtStartDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                تا تاریخ :
                                <rhp:DatePicker ID="txtEndDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>


                        <tr style="text-align: right; line-height: 52px">
                            <td>

                                <dx:ASPxCheckBox ID="chkSel" runat="server" ClientInstanceName="chkSelAll" Text="همه جلسه ها" Font-Bold="true">
                                    <ClientSideEvents CheckedChanged="OnChkSelClick" />
                                </dx:ASPxCheckBox>
                                <dx:ASPxCheckBoxList ID="chHallSans" OnSelectedIndexChanged="chHallSans_SelectedIndexChanged" ClientInstanceName="chkSelOpt" name="chHallSans" runat="server" ValueType="System.String"></dx:ASPxCheckBoxList>

                            </td>
                            <td>
                                <dx:ASPxCheckBox ID="chDays2" runat="server" ClientInstanceName="chkSelAllDays" Text="همه روزهای هفته" Font-Bold="true" Layout="Table">
                                    <ClientSideEvents CheckedChanged="OnChkSelDayClick" />
                                </dx:ASPxCheckBox>
                                <dx:ASPxCheckBoxList ID="ChlistDay" ClientInstanceName="chkDayOpt" OnSelectedIndexChanged="ChlistDay_SelectedIndexChanged" ItemSpacing="12px" runat="server" ValueType="System.String" RepeatDirection="Horizontal" RepeatColumns="7">
                                </dx:ASPxCheckBoxList>
                                <asp:CustomValidator runat="server" ID="cvmodulelist" ValidationGroup="btnSave" ClientValidationFunction="ValidateModuleList" ForeColor="Red" ErrorMessage="روزهای هفته را مشخص کنید"></asp:CustomValidator>
                                <br />

                            </td>
                        </tr>
                        <tr style="text-align: right;">
                            <td>قیمت : 
                                <asp:DropDownList ID="drpPrice" Width="100px" CssClass="textboxx" runat="server"></asp:DropDownList>

                            </td>
                            <td style="vertical-align: top;">&nbsp;
                                     <br />
                                <asp:CustomValidator runat="server" ID="CustomValidator1" ValidationGroup="btnSave" ClientValidationFunction="ValidateModuleList2" ForeColor="Red" ErrorMessage="تغییرات مربوط به قیمت و یا وضعیت  را مشخص کنید"></asp:CustomValidator>
                                <br />

                            </td>
                        </tr>
                        <tr style="text-align: right;">
                            <td colspan="2">وضعیت 
                                <asp:RadioButtonList ID="chActive" runat="server" AutoPostBack="True" OnSelectedIndexChanged="chActive_SelectedIndexChanged">
                                    <asp:ListItem Value="0">غیر فعال</asp:ListItem>
                                    <asp:ListItem Selected="True" Value="1">فعال</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr id="trdesdeactive" runat="server" visible="false" style="text-align: right;">
                            <td colspan="2"><div>علت غیرفعال شدن سانس</div> 
                                <asp:TextBox ID="txtDesNotActive" TextMode="MultiLine" Columns="80" Rows="5" style="width:50% !important" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="text-align: right; line-height: 52px">
                            <td colspan="2" style="text-align: right;">

                                <asp:Button ID="btnSave" runat="server" ValidationGroup="btnSave" Text="اعمال تغییرات" CssClass="btn btn-info" OnClick="btnSave_Click" />
                                <asp:Button ID="btnEndSave" runat="server" Text="ثبت نهایی" CssClass="btn btn-success" OnClick="btnEndSave_Click" />
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
                <div id="myModal" class="modal fade" style="z-index: 999999;" role="dialog">
                    <div class="modal-dialog">

                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title">
                                    <asp:Label ID="lblModalTitle" runat="server" Text=""></asp:Label></h4>
                            </div>
                            <div class="modal-body" style="direction: rtl; text-align: right; box-sizing: inherit !important">
                                <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom: 12px;">
                                    <div class="col-md-4 col-sm-4 col-xs-4 " style="display: inline-block">ساعت شروع :</div>
                                    <div class="col-md-8 col-sm-8 col-xs-8 " style="direction: ltr; display: inline-block; text-align: right">
                                        <cc1:TimeSelector ID="FromTimeSelector" runat="server" CssClass="TimeSelecttor" Hour="12" AllowSecondEditing="True" AmPm="AM" Minute="00"></cc1:TimeSelector>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="FromTimeSelector" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12" style="margin-bottom: 12px;">
                                    <div class="col-md-4 col-sm-4 col-xs-4 " style="display: inline-block">ساعت پایان :</div>
                                    <div class="col-md-8 col-sm-8 col-xs-8 " style="direction: ltr; display: inline-block; text-align: right">
                                        <cc1:TimeSelector ID="ToTimeSelector" runat="server" CssClass="TimeSelecttor" Hour="12" AllowSecondEditing="True" AmPm="AM" Minute="00"></cc1:TimeSelector>
                                        <asp:RequiredFieldValidator ID="rvend" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="ToTimeSelector" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">

                                <asp:LinkButton ID="btnEditSans" CssClass="btn btn-primary" runat="server" OnClick="btnEditSans_Click">ذخیره تغییرات</asp:LinkButton>
                                <asp:Label ID="lblmessage" Style="color: red;" runat="server" Text=""></asp:Label>

                            </div>
                        </div>

                    </div>
                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

    </div>


</asp:Content>

