<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddInfoForHallSport.aspx.cs" Inherits="Admin_Concert_AddInfoForHallSport" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <%--<link href="../../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />--%>
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

        function addCommas(x) {
            var retVal = x.toString().replace(/[^\d]/g, '');
            while (/(\d+)(\d{3})/.test(retVal)) {
                retVal = retVal.replace(/(\d+)(\d{3})/, '$1' + ',' + '$2');
            }
            return retVal;
        }
    </script>

    <style>
        td, th {
            vertical-align: inherit !important;
            text-align: center !important;
            padding: 3px !important;
        }

        body {
            font-family: 'b yekan';
            font-size: 13px;
        }
    </style>
    <script type="text/javascript">

        function clickon() {


        }
        DisableDate()
        {
            alert('hi');

        }

        <%-- EnableDate()
        {
            $('#<%=StartDate.ClientID %>').datepicker('enable');
            $('#<%=EndDate.ClientID %>').datepicker('enable');
        }--%>
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl; margin-right: 8px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <h4>
                        <asp:Label ID="lblPageTitle" runat="server" Text="Label"></asp:Label>
                    </h4>

                    <div style="margin-bottom: 10px;">
                        تاریخ اعتبار سانس  :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                                          از
                        <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText="" Style="padding: 0 !important"
                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        <asp:RequiredFieldValidator ID="rvStartDate" ControlToValidate="StartDate" runat="server" ValidationGroup="btnsubmit" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                        <asp:Label ID="lblStartDate" runat="server" Visible="false" Text="Label"></asp:Label>
                        تا
                        <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText="" Style="padding: 0 !important"
                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                        <asp:RequiredFieldValidator ID="rvEndDate" ControlToValidate="EndDate" runat="server" ValidationGroup="btnsubmit" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                        <asp:Label ID="lblEndDate" runat="server" Visible="false" Text="Label"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                        <br />
                        <asp:Label ID="lblmsg" ForeColor="Red" Visible="false" runat="server" Text=""></asp:Label>
                    </div>

                    <div style="margin-bottom: 10px;">
                        قیمت هر سانس :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         <asp:DropDownList ID="drpPrice" Width="100px" CssClass="textboxx" runat="server">
                         </asp:DropDownList>
                        <%-- <asp:Label ID="lblPriceType" runat="server" Text="Label"></asp:Label>--%>
                        <asp:RequiredFieldValidator ID="rvtxtTimeSans" ControlToValidate="txtTimeSans" runat="server" ValidationGroup="btnsubmit" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>

                    </div>
                    <div style="margin-bottom: 10px;">
                        مدت زمان هر سانس :
                                            <asp:TextBox ID="txtTimeSans" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>(دقیقه)
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtTimeSans" runat="server" ValidationGroup="btnsubmit" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>

                    </div>
                    <div id="divshowtime" runat="server" style="margin-bottom: 10px;">
                        مدت زمان بازدید :
                       <asp:TextBox ID="txtShowTime" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>(دقیقه)
                                          

                    </div>
                    <div style="margin-bottom: 10px;">
                        عنوان پیش فرض هر سانس :
                    <asp:TextBox ID="txtDefaultCaption" runat="server"></asp:TextBox>

                    </div>

                    <div style="margin-bottom: 10px;">
                        مدیریت مجموعه  :&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtManager" runat="server"></asp:TextBox>
                    </div>
                    <div style="margin-bottom: 10px;">
                        تلفن مدیریت مجموعه  :&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtManagerMobile" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                    </div>
                    <div style="margin-bottom: 10px;">
                        زمانبندی اطلاعات سالن برای سال جدید :&nbsp;&nbsp;&nbsp;&nbsp;
                       <asp:CheckBox ID="ChForNewYear" runat="server" />
                    </div>
                    <div id="divPurchasableNumber" runat="server" style="margin-bottom: 10px;">
                        تعداد نفرات مجاز برای خرید هر سانس :&nbsp;&nbsp;&nbsp;&nbsp;
                      <asp:TextBox ID="txtPurchasableNumber" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                    </div>
                      <div id="divdisableSanscaption" runat="server" style="margin-bottom: 10px;">
                        عنوان موردنظر برای سانس های غیرفعال :&nbsp;&nbsp;&nbsp;&nbsp;
                      <asp:TextBox ID="txtDisableSansCaption" Text="غیرفعال" runat="server"></asp:TextBox>
                    </div>
                     <div id="divShowDiscount" runat="server" style="margin-bottom: 10px;">
                      نمایش کد تخفیف :&nbsp;&nbsp;&nbsp;&nbsp;
                         <asp:CheckBox ID="chshowDiscount" runat="server" />
                    </div>
                    <div style="margin-bottom: 10px;">
                        <asp:HiddenField ID="hfHasSans" runat="server" />
                        <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت اطلاعات" CssClass="btn btn-info" OnClick="btnSubmit_Click" />
                    </div>
                </ContentTemplate>
                <Triggers>
                    <%--<asp:PostBackTrigger ControlID="btnSubmit" />--%>
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
