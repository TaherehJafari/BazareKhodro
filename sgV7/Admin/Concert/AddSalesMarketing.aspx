<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="AddSalesMarketing.aspx.cs" Inherits="Admin_Concert_AddSalesMarketing" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>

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
                            <div class="divRight" style="width:100%; padding: 5px;">
                               
                                <div id="divEvent" class="divEvent" runat="server" style="padding: 5px;">
                                    <div class="Label">اعمال به برنامه :</div>
                                    <dx:ASPxComboBox ID="drpEvent" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpEvent_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>
                               
                                <div id="divsans" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">سانس :</div>
                                    <dx:ASPxComboBox ID="drpSans" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>
                               
                                <div id="divBlock" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">جایگاه :</div>
                                    <dx:ASPxComboBox ID="drpBlock" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpBlock_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>
                              <div id="divDeatil"  visible="false" runat="server">
                                      <asp:Label ID="lblTimeDes" style="color:#841414bf;" runat="server"></asp:Label>
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <div style="display:inline-block;">
                                    <div class="Label" style="width:120px !important">تاریخ و زمان شروع اجرا : </div>
                                        <%--<asp:Label ID="dpStartDate" style="padding: 5px; background-color: #80808040;border-radius: 5px;" runat="server"></asp:Label>--%>
                                    <rhp:DatePicker ID="dpStartDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                        <asp:HiddenField ID="hfStartDate" runat="server" />
                                        </div>
                                    <div style="display:inline-block;direction:ltr;line-height: 1px;">
                                      <cc1:TimeSelector ID="TimeSelectorStart" runat="server" Hour="12" AllowSecondEditing="true"
                                        AmPm="AM" Minute="00" Second="00">
                                    </cc1:TimeSelector>
                                       
                                        </div>
                              
                                     
                                </div>
                                
                                <br />
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <div class="Label" style="width:120px !important">تاریخ و زمان پایان اجرا : </div>
                                    <div style="display:inline-block;">
                                      <%--<asp:Label ID="dpEndDate" style="padding: 5px; background-color: #80808040;border-radius: 5px;" runat="server"></asp:Label>--%>
                                  <rhp:DatePicker ID="dpEndDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                        <asp:HiddenField ID="hfEndDate" runat="server" />
                                    </div>
                                     <div style="display:inline-block;direction:ltr;line-height: 1px;">
                                      <cc1:TimeSelector ID="TimeSelectorEnd" runat="server" Hour="12" AllowSecondEditing="true"
                                        AmPm="AM" Minute="00" Second="00">
                                    </cc1:TimeSelector>
                                        
                                        </div>
                                      
                                </div>
                               
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <div class="Label"> تعداد صندلی ها  :</div>
                                    <asp:TextBox ID="txtCount" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtCount" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                </div>
                                
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <div class="Label">فعال بودن  :</div>
                                    <asp:CheckBox ID="chActive" runat="server" Checked="True" />
                                </div>
                             
                        <br />
                        <div id="Div3" class="DivFieldSection">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        </div>
                                    </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
