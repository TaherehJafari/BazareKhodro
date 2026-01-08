<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="CancelTicketManagment.aspx.cs" Inherits="Admin_Concert_CancelTicketManagment" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/Themes/Admin/Js/Grid.js"></script>
    <link href="/Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
    <script type="text/javascript">

        function ShowPanelSearch() {
            var checked_radio = $("[id*=rbSelectType] input:checked");
            var value = checked_radio.val();

            if (value == "0") {
                if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                    document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
                else
                    document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
            }
            else if (value == "1" || value == "3") {
                if (document.getElementById("<%=pnlSearchHall.ClientID%>").style.display == "none")
                    document.getElementById("<%=pnlSearchHall.ClientID%>").style.display = "Inline";
                else
                    document.getElementById("<%=pnlSearchHall.ClientID%>").style.display = "none";
            }
            else if (value == "2") {
                if (document.getElementById("<%=pnlSearchHallCounselling.ClientID%>").style.display == "none")
                    document.getElementById("<%=pnlSearchHallCounselling.ClientID%>").style.display = "Inline";
                else
                    document.getElementById("<%=pnlSearchHallCounselling.ClientID%>").style.display = "none";
            }
            else if (value == "4") {
                if (document.getElementById("<%=pnlSearchPlace.ClientID%>").style.display == "none")
                    document.getElementById("<%=pnlSearchPlace.ClientID%>").style.display = "Inline";
                else
                    document.getElementById("<%=pnlSearchPlace.ClientID%>").style.display = "none";
            }
            else if (value == "5") {
                if (document.getElementById("<%=pnlSearchGarden.ClientID%>").style.display == "none")
                    document.getElementById("<%=pnlSearchGarden.ClientID%>").style.display = "Inline";
                else
                    document.getElementById("<%=pnlSearchGarden.ClientID%>").style.display = "none";
            }
            else if (value == "6") {
                if (document.getElementById("<%=pnlSearchMead.ClientID%>").style.display == "none")
                    document.getElementById("<%=pnlSearchMead.ClientID%>").style.display = "Inline";
                else
                    document.getElementById("<%=pnlSearchMead.ClientID%>").style.display = "none";
            }
            else if (value == "7") {
                if (document.getElementById("<%=pnlSearchCreativeHouse.ClientID%>").style.display == "none")
                    document.getElementById("<%=pnlSearchCreativeHouse.ClientID%>").style.display = "Inline";
                else
                    document.getElementById("<%=pnlSearchCreativeHouse.ClientID%>").style.display = "none";
            }

        }
        function RefreshPage() {

            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }



        function GetSelectedItem() {
            var rb = document.getElementById("<%=rbSelectType.ClientID%>");
            var radio = rb.getElementsByTagName("input");
            for (var i = 0; i < radio.length; i++) {
                if (radio[i].checked) {
                    return (radio[i].value);

                }
            }


        }
        function IsNumber(e) {
            if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                //display error message
                return false;
            }
        }

    </script>

    <style>
        legend {
            display: block;
            width: 100%;
            padding: 0;
            margin-bottom: 0px;
            font-size: 21px;
            line-height: 40px;
            color: #7FC9EB;
            border: 0;
        }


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
            width: 100%;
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

        .label-white label {
            color: #fff !important;
        }

        .inline-block input, .inline-block label {
            display: inline-block;
            margin-left: 5px;
        }

        .table-data {
            padding: 8px;
        }

        Lable {
            color: white !important;
        }

        label {
            color: #fff !important;
        }
    </style>
    <script>
        function OpenInstallmentPaymentInfo(TicketId) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight(this.id)"  style="border: 1px dotted #000000; background-color: White;width:750px;height:500px;" name="I1" src=ShowInstallmentPaymentInfo.aspx?TicketId=' + TicketId + '></iframe>');
            $("#Add").dialog('open');


        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">

        <asp:Panel ID="Panel1" GroupingText="مدیریت رزروهای کنسل شده" Style="direction: rtl" runat="server">
            <div style="color: white; direction: rtl; border: 1px #91cece solid; border-radius: 12px; width: 50%; padding: 5px; text-align: right !important">
                <asp:RadioButtonList ID="rbSelectType" name="rbSelectType" CssClass="myrbl" clientmode="static" runat="server" RepeatColumns="1" OnSelectedIndexChanged="rbSelectType_SelectedIndexChanged" AutoPostBack="True">
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForEvent %>" Value="0" Selected="True" />
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForSportHall %>" style="display:none;" Value="1" />
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForCounseling %>" style="display:none;" Value="2" />
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForMeetingRoom %>" style="display:none;" Value="3" />
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForEntertainmentCenter %>"  style="display:none;" Value="4" />
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForGarden %>" style="display:none;" Value="5" />
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForNightAppointment %>" style="display:none;" Value="6" />
                    <asp:ListItem Text="<%$ Resources:Resource, CanceledTicketForCreativeHouse %>" style="display:none;" Value="7" />
                </asp:RadioButtonList>
            </div>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                <Triggers>
                    <asp:PostBackTrigger ControlID="drpCategory" />
                    <asp:PostBackTrigger ControlID="drpCategoryHall" />
                    <asp:PostBackTrigger ControlID="drpCategoryPlace" />
                    <asp:PostBackTrigger ControlID="drpCategoryGarden" />
                    <asp:PostBackTrigger ControlID="drpCategoryMead" />
                    <asp:PostBackTrigger ControlID="drpCategoryHallCounselling" />
                     <asp:PostBackTrigger ControlID="drpCreativeHouse" />
                </Triggers>
                <ContentTemplate>
                    <asp:Panel ID="pnlSearch" GroupingText="" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                        runat="server">
                        <table class="Search">
                            <tr>
                                <td><%=Resources.Resource.Factor %> 
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFactor" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td><%=Resources.Resource.CancellationDate %> 
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDate" runat="server"  LabelText="" 
                                        MaxLength="10" placeholder="<%$ Resources:Resource, ClickIcon %>" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="<%$ Resources:Resource, ClickIcon %>" ></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td><%=Resources.Resource.EventTilte %> </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td><%=Resources.Resource.SansTitle %>                               </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>

                            </tr>
                            <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr style="margin-top: 12px;">
                                <td><%=Resources.Resource.BlockTitle %> </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpBlock" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>

                                <td colspan="2">
                                    <asp:RadioButtonList ID="rbRetrun" CssClass="label-white inline-block" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="<%$ Resources:Resource, NoRefund %>" Value="0"/> 
                                        <asp:ListItem Text="<%$ Resources:Resource, HasRefund %>" Value="1"/>
                                    </asp:RadioButtonList>
                                </td>

                            </tr>
                            <tr>
                                <td><%=Resources.Resource.Mobile %>                                </td>
                                <td>
                                    <asp:TextBox ID="txtMobile" onkeypress="return IsNumber(event);" MaxLength="11" Style="width: 100%" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="<%$ Resources:Resource, Search %>" OnClick="btnSubmit_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSearchHall" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                        <table class="Search">
                            <tr>
                                <td>شماره فاکتور:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFactorHall" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td>تاریخ کنسل شدن:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDateHall" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>عنوان سالن :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategoryHall" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategoryHall_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td>بازه ی زمانی :
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpHallSport" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpHallSport_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>

                            </tr>
                            <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr style="margin-top: 12px;">
                                <td>عنوان سانس :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpHallSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                                </td>

                                <td colspan="2">
                                    <asp:RadioButtonList ID="rbRetrunHall" CssClass="label-white inline-block" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="0"> برگشت وجه ندارد</asp:ListItem>
                                        <asp:ListItem Value="1">برگشت وجه دارد</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>

                            </tr>
                            <tr>
                                <td>موبایل :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtHallMobile" onkeypress="return IsNumber(event);" MaxLength="11" Style="width: 100%" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnSubmitHall" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmitHall_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSearchHallCounselling" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                        <table class="Search">
                            <tr>
                                <td>شماره فاکتور:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFactorHallCounselling" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td>تاریخ کنسل شدن:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDateHallCounselling" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>عنوان مرکز :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategoryHallCounselling" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategoryHallCounselling_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td>عنوان جلسه :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpHallSansCounseling" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" AutoPostBack="true" ValueType="System.String" OnSelectedIndexChanged="drpHallSansCounseling_SelectedIndexChanged"></dx:ASPxComboBox>

                                </td>

                            </tr>
                            <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr style="margin-top: 12px;">
                                <td>بازه ی زمانی :
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpHallSportCounselling" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpHallSportCounselling_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>


                                <td>سانس :
                                    <%--<asp:RadioButtonList ID="rbRetrunHallCounseling" cssclass="label-white inline-block" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem  Value="0" > برگشت وجه ندارد</asp:ListItem>
                                        <asp:ListItem  Value="1">برگشت وجه دارد</asp:ListItem>
                                    </asp:RadioButtonList>--%>
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpHallSansTimeCounseling" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" AutoPostBack="true" ValueType="System.String"></dx:ASPxComboBox>

                                </td>

                            </tr>
                            <tr>
                                <td>موبایل :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtHallMobileCounselling" onkeypress="return IsNumber(event);" MaxLength="11" Style="width: 100%" runat="server"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnSubmitHallCounselling" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmitHallCounselling_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSearchPlace" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                        <table class="Search" style="color: black !important;">
                            <tr>
                                <td>شماره فاکتور:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtPlaceFactor" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td>تاریخ کنسل شدن:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDatePlace" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>عنوان مکان :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategoryPlace" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategoryPlace_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td>موبایل :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtPlaceMobile" onkeypress="return IsNumber(event);" MaxLength="11" Style="width: 100%" runat="server"></asp:TextBox>

                                </td>

                            </tr>


                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnSubmitPlace" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmitPlace_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSearchGarden" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                        <table class="Search" style="color: black !important;">
                            <tr>
                                <td>شماره فاکتور:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtGarden" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td>تاریخ کنسل شدن:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDateGarden" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>عنوان مکان :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategoryGarden" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategoryGarden_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td>موبایل :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtGardenMobile" onkeypress="return IsNumber(event);" MaxLength="11" Style="width: 100%" runat="server"></asp:TextBox>

                                </td>

                            </tr>


                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnSubmitGarden" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmitGarden_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSearchMead" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                        <table class="Search" style="color: black !important;">
                            <tr>
                                <td>شماره فاکتور:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMeadFactor" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td>تاریخ کنسل شدن:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDateMead" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>عنوان مکان :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCategoryMead" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategoryMead_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td>موبایل :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMeadMobile" onkeypress="return IsNumber(event);" MaxLength="11" Style="width: 100%" runat="server"></asp:TextBox>

                                </td>

                            </tr>


                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnSubmitMead" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmitMead_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlSearchCreativeHouse" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                        <table class="Search" style="color: black !important;">
                            <tr>
                                <td>شماره فاکتور:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCreativeHouseFactor" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td>تاریخ کنسل شدن:
                                </td>
                                <td>
                                    <rhp:DatePicker ID="StartDateCreativeHouse" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td>عنوان مکان :</td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCreativeHouse" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCreativeHouse_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </td>
                                <td>موبایل :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCreativeHouseMobile" onkeypress="return IsNumber(event);" MaxLength="11" Style="width: 100%" runat="server"></asp:TextBox>

                                </td>

                            </tr>


                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnCreativeHouse" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnCreativeHouse_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    &nbsp;
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" ImageUrl="~/Themes/Admintheme/Image/add.png" OnClientClick="OpenAdd(GetSelectedItem(),'CancelTicket.aspx');"
                    data-toggle="tooltip" data-original-title="Default tooltip"  ToolTip="<%$ Resources:Resource, Cancel %>"
                    runat="server" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />


            </div>


                </ContentTemplate>
            </asp:UpdatePanel>

        </asp:Panel>
        <br />
        <asp:Panel ID="pnlEvent" GroupingText="غرفه های کنسل شده" Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <asp:PostBackTrigger ControlID="imgbtAllInfoExort" />
                </Triggers>
                <ContentTemplate>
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

                    <div style="display: none; float: right">
                        <asp:RadioButtonList ID="RadioButtonList1" CssClass="inline-block" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                            <asp:ListItem Selected="True" Value="1" Text="گزارش بلیت های کنسل شده"></asp:ListItem>
                            <asp:ListItem Value="2" Text="گزارش خرید های کنسل شده"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div style="display: inline-block; float: left">

                        <asp:ImageButton ID="imgbtAllInfoExort" ToolTip="خروجی اکسل" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtAllInfoExort_Click" />

                    </div>

                    <asp:GridView ID="grvCancelTicket" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="TicketId" OnPageIndexChanging="grvCancelTicket_PageIndexChanging" OnRowDataBound="grvCancelTicket_RowDataBound" PageSize="500">
                        <Columns>
                            <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" />
                            <asp:BoundField DataField="EventName" HeaderText="عنوان " />
                            <asp:BoundField DataField="EventDayName" HeaderText=" سانس" />
                            <asp:BoundField DataField="BlockName" HeaderText="عنوان بلاک" />
                            <asp:BoundField DataField="PaymentType" HeaderText="روش پرداخت" />
                            <asp:BoundField DataField="Price" DataFormatString="{0:N0}" HeaderText="هزینه" />
                            <asp:BoundField DataField="TrackingBank" HeaderText="شماره تراکنش بانکی" />

                            <asp:BoundField DataField="ReturnMoneyActive" HeaderText=" استرداد وجه" />



                            <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                             
                            <%--<asp:BoundField DataField="CancelDate" HeaderText="تاریخ کنسل شدن" />--%>
                             <asp:TemplateField HeaderText="تاریخ کنسل شدن">
                                <ItemTemplate>
                                    <asp:Label ID="lblCancelDate" runat="server" Text='<%#(Eval("CancelDate").ToString().Substring(0,10)) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="time" HeaderText="زمان کنسل شدن" />
                            <asp:TemplateField HeaderText="توضیحات کنسل کردن بلیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblDes" runat="server" Text='<%#Eval("CancelDes").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             

                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
        <asp:Panel ID="pnlHallSport" GroupingText="" Style="direction: rtl" runat="server" Visible="false" CssClass="table-data">

            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <asp:PostBackTrigger ControlID="imgbtnAllInfoExportHall" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress1" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <div style="display: inline-block; float: left">

                        <asp:ImageButton ID="imgbtnAllInfoExportHall" ToolTip="خروجی اکسل" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtAllInfoExortHall_Click" />

                    </div>

                    <asp:GridView ID="grvCancelTicketHall" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" OnRowCommand="grvCancelTicketHall_RowCommand"
                        DataKeyNames="TicketId" OnPageIndexChanging="grvCancelTicketHall_PageIndexChanging" PageSize="25">
                        <Columns>
                            <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" />
                            <asp:BoundField DataField="HallName" HeaderText="عنوان سالن" />
                            <asp:TemplateField HeaderText="عنوان سانس">
                                <ItemTemplate>
                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("HallSansName").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PaymentType" HeaderText="روش پرداخت" />
                            <asp:BoundField DataField="Price" DataFormatString="{0:N0}" HeaderText="هزینه" />
                            <asp:BoundField DataField="TrackingBank" HeaderText="شماره تراکنش بانکی" />

                            <asp:BoundField DataField="ReturnMoneyActive" HeaderText=" استرداد وجه" />



                            <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                             <asp:BoundField DataField="DatetTime" HeaderText="تاریخ رزرو" />
                            <asp:BoundField DataField="CancelDate" HeaderText="تاریخ کنسل شدن" />
                            <asp:BoundField DataField="time" HeaderText="زمان کنسل شدن" />
                            <asp:TemplateField HeaderText="توضیحات کنسل کردن بلیت">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("CancelDes").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="پرداخت های اقساطی">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnInstallmentPaymentInfo" CommandName="InstallmentPaymentInfo" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="اطلاعات پرداخت اقساطی" ToolTip="اطلاعات پرداخت اقساطی"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("TicketId")%>' Visible='<%#(Eval("HasInstallmentPayment").ToString()=="1")?true:false %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="PgHall" runat="server">
                            <custom:Pager ID="custPagerHall" runat="server" NewPageSize="1" OnPageChanged="custPagerHall_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

        </asp:Panel>
        <asp:Panel ID="pnlHallSportCounselling" GroupingText=" جلسات کنسل شده برای مراکز مشاوره " Style="direction: rtl" runat="server" Visible="false" CssClass="table-data">

            <asp:UpdatePanel ID="UpdatePanelHallCounselling" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmitHallCounselling" EventName="Click" />
                    <asp:PostBackTrigger ControlID="imgbtnAllInfoExportHallCounselling" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress2" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <div style="display: inline-block; float: left">

                        <asp:ImageButton ID="imgbtnAllInfoExportHallCounselling" ToolTip="خروجی اکسل" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnAllInfoExportHallCounselling_Click" />

                    </div>

                    <asp:GridView ID="grvCancelTicketHallCounselling" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="TicketId" OnPageIndexChanging="grvCancelTicketHallCounselling_PageIndexChanging" PageSize="25">
                        <Columns>
                            <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" />
                            <asp:BoundField DataField="HallName" HeaderText="عنوان مرکز" />
                            <asp:BoundField DataField="HallSansName" HeaderText="عنوان جلسه" />
                            <asp:BoundField DataField="PaymentType" HeaderText="روش پرداخت" />
                            <asp:BoundField DataField="Price" DataFormatString="{0:N0}" HeaderText="هزینه" />
                            <asp:BoundField DataField="TrackingBank" HeaderText="شماره تراکنش بانکی" />

                            <asp:BoundField DataField="ReturnMoneyActive" HeaderText=" استرداد وجه" />

                            <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                            <asp:BoundField DataField="CancelDate" HeaderText="تاریخ کنسل شدن" />
                            <asp:BoundField DataField="time" HeaderText="زمان کنسل شدن" />
                            <asp:TemplateField HeaderText="توضیحات کنسل کردن ">
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("CancelDes").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="PgHallCounselling" runat="server">
                            <custom:Pager ID="custPagerHallCounselling" runat="server" NewPageSize="1" OnPageChanged="custPagerHallCounselling_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

        </asp:Panel>
        <asp:Panel ID="pnlPlace" GroupingText=" بلیت های کنسل شده برای مکان های تفریحی " Style="direction: rtl" runat="server" Visible="false" CssClass="table-data">

            <asp:UpdatePanel ID="UpdatePanelPlace" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmitPlace" EventName="Click" />
                    <asp:PostBackTrigger ControlID="btnExportPlace" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress3" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <div style="display: inline-block; float: left">

                        <asp:ImageButton ID="btnExportPlace" ToolTip="خروجی اکسل" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="btnExportPlace_Click" />

                    </div>

                    <asp:GridView ID="grdPlace" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="TicketId" OnPageIndexChanging="grdPlace_PageIndexChanging" PageSize="25">
                        <Columns>
                            <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" />
                            <asp:BoundField DataField="HallName" HeaderText="عنوان مکان" />
                            <asp:TemplateField HeaderText="عنوان سانس">
                                <ItemTemplate>
                                    <asp:Label ID="lblPlaceSans" runat="server" Text='<%#Eval("HallSansName").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Price" DataFormatString="{0:N0}" HeaderText="مبلغ پرداختی" />
                            <asp:BoundField DataField="TrackingBank" HeaderText="شماره تراکنش بانکی" />
                            <asp:BoundField DataField="PaymentType" HeaderText="نحوه پرداخت" />
                            <asp:BoundField DataField="ReturnMoneyActive" HeaderText=" استرداد وجه" />
                            <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                            <asp:BoundField DataField="CancelDate" HeaderText="تاریخ کنسل شدن" />
                            <asp:BoundField DataField="time" HeaderText="زمان کنسل شدن" />
                            <asp:TemplateField HeaderText="توضیحات کنسل کردن بلیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblCancelDesPlace" runat="server" Text='<%#Eval("CancelDes").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="pgPlace" runat="server">
                            <custom:Pager ID="custPagerPalce" runat="server" NewPageSize="1" OnPageChanged="custPagerPalce_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

        </asp:Panel>
        <asp:Panel ID="pnlGarden" GroupingText=" بلیت های کنسل شده برای باغ های بانوان " Style="direction: rtl" runat="server" Visible="false" CssClass="table-data">

            <asp:UpdatePanel ID="UpdatePanelGarden" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmitGarden" EventName="Click" />
                    <asp:PostBackTrigger ControlID="btnExportGraden" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress4" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <div style="display: inline-block; float: left">

                        <asp:ImageButton ID="btnExportGraden" ToolTip="خروجی اکسل" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="btnExportGraden_Click" />

                    </div>

                    <asp:GridView ID="grdGarden" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="TicketId" OnPageIndexChanging="grdGarden_PageIndexChanging" PageSize="25">
                        <Columns>
                            <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" />
                            <asp:BoundField DataField="HallName" HeaderText="عنوان مکان" />
                            <asp:TemplateField HeaderText="روز انتخابی">
                                <ItemTemplate>
                                    <asp:Label ID="lblGardenSans" runat="server" Text='<%#Eval("HallSansName").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Price" DataFormatString="{0:N0}" HeaderText="مبلغ پرداختی" />
                            <asp:BoundField DataField="TrackingBank" HeaderText="شماره تراکنش بانکی" />
                            <asp:BoundField DataField="PaymentType" HeaderText="نحوه پرداخت" />
                            <asp:BoundField DataField="ReturnMoneyActive" HeaderText=" استرداد وجه" />
                            <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                            <asp:BoundField DataField="CancelDate" HeaderText="تاریخ کنسل شدن" />
                            <asp:BoundField DataField="time" HeaderText="زمان کنسل شدن" />
                            <asp:TemplateField HeaderText="توضیحات کنسل کردن بلیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblCancelDesGarden" runat="server" Text='<%#Eval("CancelDes").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="pgGarden" runat="server">
                            <custom:Pager ID="custPagerGarden" runat="server" NewPageSize="1" OnPageChanged="custPagerGarden_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

        </asp:Panel>
        <asp:Panel ID="pnlMead" GroupingText=" بلیت های کنسل شده برای میعاد های شبانه " Style="direction: rtl" runat="server" Visible="false" CssClass="table-data">

            <asp:UpdatePanel ID="UpdatePanelMead" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmitMead" EventName="Click" />
                    <asp:PostBackTrigger ControlID="btnExportMead" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress5" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <div style="display: inline-block; float: left">

                        <asp:ImageButton ID="btnExportMead" ToolTip="خروجی اکسل" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="btnExportMead_Click" />

                    </div>

                    <asp:GridView ID="grdMead" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="TicketId" OnPageIndexChanging="grdMead_PageIndexChanging" PageSize="25">
                        <Columns>
                            <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" />
                            <asp:BoundField DataField="HallName" HeaderText="عنوان مکان" />
                            <asp:TemplateField HeaderText="روز انتخابی">
                                <ItemTemplate>
                                    <asp:Label ID="lblMeadSans" runat="server" Text='<%#Eval("HallSansName").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Price" DataFormatString="{0:N0}" HeaderText="مبلغ پرداختی" />
                            <asp:BoundField DataField="TrackingBank" HeaderText="شماره تراکنش بانکی" />
                            <asp:BoundField DataField="PaymentType" HeaderText="نحوه پرداخت" />
                            <asp:BoundField DataField="ReturnMoneyActive" HeaderText=" استرداد وجه" />
                            <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                            <asp:BoundField DataField="CancelDate" HeaderText="تاریخ کنسل شدن" />
                            <asp:BoundField DataField="time" HeaderText="زمان کنسل شدن" />
                            <asp:TemplateField HeaderText="توضیحات کنسل کردن بلیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblCancelDesMead" runat="server" Text='<%#Eval("CancelDes").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="pgMead" runat="server">
                            <custom:Pager ID="custPagerMead" runat="server" NewPageSize="1" OnPageChanged="custPagerMead_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

        </asp:Panel>
        <asp:Panel ID="pnlCreativeHouse" GroupingText=" بلیت های کنسل شده برای خانه خلاقیت " Style="direction: rtl" runat="server" Visible="false" CssClass="table-data">

            <asp:UpdatePanel ID="UpdatePanelCreativeHouse" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnCreativeHouse" EventName="Click" />
                    <asp:PostBackTrigger ControlID="btnExportCreativeHouse" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress6" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>


                    <div style="display: inline-block; float: left">

                        <asp:ImageButton ID="btnExportCreativeHouse" ToolTip="خروجی اکسل" Width="40px" Height="40px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="btnExportCreativeHouse_Click" />

                    </div>

                    <asp:GridView ID="grdCreativeHouse" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="TicketId" OnPageIndexChanging="grdCreativeHouse_PageIndexChanging" PageSize="25">
                        <Columns>
                            <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" />
                            <asp:BoundField DataField="HallName" HeaderText="عنوان " />
                            <asp:TemplateField HeaderText="روز انتخابی">
                                <ItemTemplate>
                                    <asp:Label ID="lblCreativeHouseSans" runat="server" Text='<%#Eval("HallSansName").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Price" DataFormatString="{0:N0}" HeaderText="مبلغ پرداختی" />
                            <asp:BoundField DataField="TrackingBank" HeaderText="شماره تراکنش بانکی" />
                            <asp:BoundField DataField="PaymentType" HeaderText="نحوه پرداخت" />
                            <asp:BoundField DataField="ReturnMoneyActive" HeaderText=" استرداد وجه" />
                            <asp:BoundField DataField="FullName" HeaderText="خریدار" />
                            <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                            <asp:BoundField DataField="CancelDate" HeaderText="تاریخ کنسل شدن" />
                            <asp:BoundField DataField="time" HeaderText="زمان کنسل شدن" />
                            <asp:TemplateField HeaderText="توضیحات کنسل کردن بلیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblCancelDesCreativeHouse" runat="server" Text='<%#Eval("CancelDes").ToString() %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="pgCreativeHouse" runat="server">
                            <custom:Pager ID="custPagerCreativeHouse" runat="server" NewPageSize="1" OnPageChanged="custPagerCreativeHouse_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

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

