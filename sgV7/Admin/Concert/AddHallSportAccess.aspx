<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddHallSportAccess.aspx.cs" Inherits="Admin_Concert_AddHallSportAccess" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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



        function OnKeyDownCmb(s, e) {

            if (e.htmlEvent.keyCode == 46 || e.htmlEvent.keyCode == 8) {
                ddNodes.SetKeyValue(null);

            }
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
    </style>

    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />

    <script type="text/javascript">

        function onUpdating() {
            // get the divImage

            var panelProg = $('#divImage');
            var foo = document.getElementById('divImage');

            if (foo.style.display == '' || foo.style.display == 'none') {
                foo.style.display = 'block';
            }
            else {
                foo.style.display = 'none';
            }

            var x = document.getElementById('lblText');
            lbl.innerHTML = '';

        }

        function onUpdated() {
            // get the divImage
            var panelProg = $('divImage');
            // set it to invisible
            panelProg.style.display = 'none';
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

    </script>


</head>
<body>
    <form id="form1" runat="server">

        <div style="direction: rtl; margin-right: 8px">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSat" EventName="Click" />
                    <asp:PostBackTrigger ControlID="btnSun" />
                    <asp:PostBackTrigger ControlID="btnMon" />
                    <asp:PostBackTrigger ControlID="btnTue" />
                    <asp:PostBackTrigger ControlID="btnWed" />
                    <asp:PostBackTrigger ControlID="btnThu" />
                    <asp:PostBackTrigger ControlID="btnFri" />

                </Triggers>
                <ContentTemplate>
                    <h4>
                        <asp:Label ID="lblPageTitle" runat="server" Style="padding: 6px; background-color: #8080801f; width: 100%" Text="Label"></asp:Label>
                    </h4>

                    <div style="margin-bottom: 10px;">

                        <asp:Label ID="lblHallName" runat="server" Text=""></asp:Label>
                    </div>
                    <div id="divImage" style="display: none; float: left;">

                        <asp:Image ID="img1" runat="server" ImageUrl="../../Themes/Concert/images/loading1.gif" />

                    </div>
                    <div class="DivFieldsContainerSection" style="padding: 12px">
                        <div class="Clear">
                            <div style="width: 100%; padding: 5px;">

                                <div id="divStartDate" runat="server" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label" style="width: 20% !important; font-weight: bold;">تاریخ شروع  :</div>
                                    <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="StartDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>

                                </div>

                                <div id="divExpireDate" runat="server" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label" style="width: 20% !important; font-weight: bold;">تازیخ انقضاء  :</div>
                                    <rhp:DatePicker ID="DateExpire" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                    <asp:RequiredFieldValidator ID="rfvDateExpire" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="DateExpire" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                <div id="div1" runat="server" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label" style="width: 20% !important; font-weight: bold;">تعداد دفعات مجاز برای رزور  :</div>
                                      <asp:TextBox ID="txtCountReserve" onkeypress="return IsNumber(event);" runat="server" placeholder="9999 برابر است با بی نهایت"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtCountReserve" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>

                                </div>
                                <div style="margin-bottom: 10px;">
                                    <div class="Label" style="width: 20% !important; font-weight: bold;">بازه زمانی :</div>
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="drpHallSportInfo" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <dx:ASPxComboBox ID="drpHallSportInfo" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpHallSportInfo_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                   
                                </div>
                                

                                  
                                <div id="divHallSans" runat="server" visible="false" style="padding: 15px;" class="row">
                                    <div style="width: 12%" class="Label">اعمال به سانس :</div>
                                    <div style="width: 64%; float: left; margin-left: 137px">
                                        <%--<dx:ASPxComboBox ID="drpHallSans" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpHallSans_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>--%>
                                        <dx:ASPxCheckBox ID="chkSel" runat="server" ClientInstanceName="chkSelAll" Text="همه سانس ها" Font-Bold="true">
                                            <ClientSideEvents CheckedChanged="OnChkSelClick" />
                                        </dx:ASPxCheckBox>
                                        <dx:ASPxCheckBoxList ID="chHallSans" OnSelectedIndexChanged="chHallSans_SelectedIndexChanged" ClientInstanceName="chkSelOpt" name="chHallSans" runat="server" ValueType="System.String"></dx:ASPxCheckBoxList>
                                    </div>
                                </div>

                                <div id="divDays" runat="server" visible="false" class="row">
                                  
                                    <div class="col-md-6" style="display: inline-block; padding-right: 0px;">
                                        <div class="col-md-2" style="display: inline-block; vertical-align: top; padding-left: 0px;">
                                            <div class="Label">انتخاب روز هفته :</div>

                                        </div>
                                        <div class="col-md-10" style="display: inline-block; padding-right: 0px; padding-left: 0px;">
                                            <dx:ASPxCheckBox ID="chDays" runat="server" ClientInstanceName="chkSelAllDays" Text="همه روزهای هفته" Font-Bold="true" Layout="Table">
                                                <ClientSideEvents CheckedChanged="OnChkSelDayClick" />
                                            </dx:ASPxCheckBox>
                                            <dx:ASPxCheckBoxList ID="ChlistDay" ClientInstanceName="chkDayOpt" OnSelectedIndexChanged="ChlistDay_SelectedIndexChanged" ItemSpacing="12px" runat="server" ValueType="System.String">
                                            </dx:ASPxCheckBoxList>
                                        </div>

                                    </div>
                                    <div class="col-md-6" style="display: inline-block; top: 6px; border: solid 1px #665f5fbf; padding: 5px; width: 59%">

                                        <table style="width: 100%">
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
                                </div>


                                <div id="divMsg" runat="server" visible="false" style="border: solid 1px #cc0b0b; padding: 5px; color: #1818b0;margin-top: 12px">
                                    <p>کاربر گرامی ،در صورتی که در بازه ی تاریخی تعریف شده می خواهید  به روزهای خاصی دسترسی دهید (همه ی شنبه ها و...)، لازم به ثبت تاریخ نمی باشد </p>
                                    <p>اما درصورتی که روز ی خاص ، در تاریخ خاصی را مد نظر دارید باید آن را ذکر کنید</p>
                                </div>

                            </div>
                        </div>
                       
                       
                    </div>

                    <div style="margin-bottom: 10px;">
                        <asp:HiddenField ID="hfHasSans" runat="server" />
                        <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت اطلاعات" CssClass="btn btn-info" OnClick="btnSubmit_Click" />

                    </div>
                </ContentTemplate>

            </asp:UpdatePanel>
            <cc1:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1"
                TargetControlID="UpdatePanel" runat="server">
                <Animations>
            <OnUpdating>
               <Parallel duration="0">
                    <ScriptAction Script="onUpdating();" />
                   <%-- <EnableAction AnimationTarget="btnInvoke" Enabled="false" />--%>                   
                </Parallel>
            </OnUpdating>
            <OnUpdated>
                <Parallel duration="0">
                    <ScriptAction Script="onUpdated();" />
                    <%--<EnableAction AnimationTarget="btnInvoke" Enabled="true" />--%>
                </Parallel>
            </OnUpdated>
                </Animations>
            </cc1:UpdatePanelAnimationExtender>
        </div>
    </form>
</body>
</html>
