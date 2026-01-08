<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddDiscountAccessLevel.aspx.cs" Inherits="Admin_Concert_AddDiscountAccessLevel" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admin/Js/jquery.blockUI.js"></script>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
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


        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script type="text/javascript">
        function ValidateCheckBoxList(sender, args) {
            if ($("[id*=chUserFor] input:checked").length > 0)
                args.IsValid = true;
            else
                args.IsValid = false;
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
            /*border: none !important;*/
        }

        .dxeListBoxItem {
            color: black !important;
        }

        .Search td {
            padding: 0 5px 0 0 !important;
        }
        /*.bg-odd:nth-last-of-type(2n) {
            background: #e6e6e6;
            border-bottom: 1px solid #ccc;
                padding-bottom: 15px;
        }*/
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />

                </Triggers>
                <ContentTemplate>
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
                    <div class="DivFieldsContainerSection" style="padding: 12px">
                        <div class="Clear">
                            <div style="width: 100%; padding: 5px;">

                                <div id="divHall" class="divHall" runat="server" style="padding: 5px;">
                                    <div class="Label">اعمال به سالن :</div>
                                    <dx:ASPxComboBox ID="drpHall" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpHall_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>

                                <div id="divHallSportInfo" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">بازه زمانی :</div>
                                    <dx:ASPxComboBox ID="drpHallSportInfo" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpHallSportInfo_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>

                                <div id="divHallSans" runat="server" visible="false" style="padding: 15px;" class="row">
                                    <div style="width: 12%" class="Label">اعمال به سانس :</div>
                                    <div style="width: 64%; float: left; margin-left: 137px">
                                        <%--<dx:ASPxComboBox ID="drpHallSans" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpHallSans_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>--%>

                                        <dx:ASPxCheckBox ID="chkSel" runat="server" ClientInstanceName="chkSelAll" Text="همه سانس ها" Font-Bold="true">
                                            <ClientSideEvents CheckedChanged="OnChkSelClick" />
                                        </dx:ASPxCheckBox>
                                        <dx:ASPxCheckBoxList ID="chHallSans" AutoPostBack="true" OnSelectedIndexChanged="chHallSans_SelectedIndexChanged" ClientInstanceName="chkSelOpt" name="chHallSans" runat="server" ValueType="System.String"></dx:ASPxCheckBoxList>

                                    </div>

                                </div>

                                <div id="divDays" runat="server" visible="false"  class="row">
                                    <%--<div class="Label">انتخاب روز هفته  :</div>
                                    <asp:DropDownList ID="DrpDays" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" runat="server" AutoPostBack="True">
                                        <asp:ListItem Value="-1">همه روزهای هفته</asp:ListItem>
                                        <asp:ListItem Value="0">شنبه</asp:ListItem>
                                        <asp:ListItem Value="1">یکشنبه</asp:ListItem>
                                        <asp:ListItem Value="2">دوشنبه</asp:ListItem>
                                        <asp:ListItem Value="3">سه شنبه</asp:ListItem>
                                        <asp:ListItem Value="4">چهارشنبه</asp:ListItem>
                                        <asp:ListItem Value="5">پنج شنبه</asp:ListItem>
                                        <asp:ListItem Value="6">جمعه</asp:ListItem>
                                    </asp:DropDownList>--%>
                                    <div class="col-md-6" style="display: inline-block;padding-right: 0px;">
                                        <div class="col-md-2" style="display:inline-block;vertical-align: top;padding-left: 0px;">
                                            <div class="Label">انتخاب روز هفته :</div>
                                        </div>
                                        <div class="col-md-10" style="display:inline-block;padding-right: 0px;padding-left: 0px;top: -6px;">
                                            <dx:ASPxCheckBox ID="chDays" runat="server" AutoPostBack="true" OnCheckedChanged="chDays_CheckedChanged" ClientInstanceName="chkSelAllDays" Text="همه روزهای هفته" Font-Bold="true" Layout="Table">
                                                <ClientSideEvents CheckedChanged="OnChkSelDayClick" />
                                            </dx:ASPxCheckBox>
                                            <dx:ASPxCheckBoxList ID="ChlistDay" AutoPostBack="true" ClientInstanceName="chkDayOpt" OnSelectedIndexChanged="ChlistDay_SelectedIndexChanged" ItemSpacing="17px" runat="server" ValueType="System.String">
                                            </dx:ASPxCheckBoxList>
                                        </div>

                                    </div>
                                    <div class="col-md-6" style="display: inline-block; top: 6px; border: solid 1px #665f5fbf; padding: 5px; width: 59%;margin-top: 27px;">

                                        <table style="width: 100%" style="margin-top: 18px;">
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                    <asp:TextBox ID="txtdpSat" Style="width: 45%" runat="server"></asp:TextBox>
                                                    <rhp:DatePicker ID="dpSat" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال " ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                    <asp:Button ID="btnSat" runat="server" ValidationGroup="btnSat" Text="ثبت" CssClass="btn btn-success" OnClick="btnSat_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                     <asp:TextBox ID="txtdpSun" Style="width: 45%" runat="server"></asp:TextBox>
                                                    <rhp:DatePicker ID="dpSun" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال " ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                    <asp:Button ID="btnSun" runat="server"  Text="ثبت" CssClass="btn btn-success"  OnClick="btnSun_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                     <asp:TextBox ID="txtdpMon" Style="width: 45%" runat="server"></asp:TextBox>
                                                    <rhp:DatePicker ID="dpMon" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال " ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                    <asp:Button ID="btnMon" runat="server"  Text="ثبت" CssClass="btn btn-success" OnClick="btnMon_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                     <asp:TextBox ID="txtdpTue" Style="width: 45%" runat="server"></asp:TextBox>
                                                    <rhp:DatePicker ID="dpTue" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال " ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                    <asp:Button ID="btnTue" runat="server"  Text="ثبت" CssClass="btn btn-success"  OnClick="btnTue_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                     <asp:TextBox ID="txtdpWed" Style="width: 45%" runat="server"></asp:TextBox>
                                                    <rhp:DatePicker ID="dpWed" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال " ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                    <asp:Button ID="btnWed" runat="server"  Text="ثبت" CssClass="btn btn-success" OnClick="btnWed_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                     <asp:TextBox ID="txtdpThu" Style="width: 45%" runat="server"></asp:TextBox>
                                                    <rhp:DatePicker ID="dpThu" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال " ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                    <asp:Button ID="btnThu" runat="server"  Text="ثبت" CssClass="btn btn-success"  OnClick="btnThu_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                     <asp:TextBox ID="txtdpFri" Style="width: 45%" runat="server"></asp:TextBox>
                                                    <rhp:DatePicker ID="dpFri" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال " ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                    <asp:Button ID="btnFri" runat="server"  Text="ثبت" CssClass="btn btn-success" OnClick="btnFri_Click"  />
                                                </td>
                                            </tr>
                                        </table>


                                    </div>
                                    <%--<div class="col-md-6" style="display: inline-block;top:6px;border: solid 1px #665f5fbf;padding: 5px">
                                        <table>
                                            <tr>
                                                <td style="padding-bottom: 5px;">

                                                    <rhp:DatePicker ID="dpSat" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال تخفیف" ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;"> 
                                                    <rhp:DatePicker ID="dpSun" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال تخفیف" ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                    <rhp:DatePicker ID="dpMon" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال تخفیف" ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                    <rhp:DatePicker ID="dpTue" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال تخفیف" ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                    <rhp:DatePicker ID="dpWed" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال تخفیف" ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                    <rhp:DatePicker ID="dpThu" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال تخفیف" ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 5px;">
                                                    <rhp:DatePicker ID="dpFri" runat="server" DatePersian="" LabelText=""
                                                        lang="fa-IR" MaxLength="10" placeholder="تاریخ اعمال تخفیف" ShowOthers="False"
                                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                                </td>
                                            </tr>
                                        </table>


                                    </div>--%>

                                </div>

                            </div>
                        </div>
                        <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
