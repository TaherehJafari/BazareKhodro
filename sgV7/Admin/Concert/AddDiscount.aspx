<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddDiscount.aspx.cs" Inherits="Admin_Concert_AddDiscount" %>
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
        label{
            font-weight:100 !important;
        }
        body {
            font-family:"byekan";
        }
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
                    <asp:PostBackTrigger ControlID="rbTypeDiscount" />
                </Triggers>
                <ContentTemplate>
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
                    <div class="DivFieldsContainerSection" style="padding: 12px">
                        <div class="Clear">
                            <div class="divRight" style="width: 70%; padding: 5px;">

                                 <div  class="DivFieldSection" style="padding: 5px;">
                                     <div class="Label"> تعریف تخفیف برای : </div>
                                     <asp:RadioButtonList ID="rblDiscountFor" runat="server" RepeatDirection="Horizontal" Width="40%" AutoPostBack="True" OnSelectedIndexChanged="rblDiscountFor_SelectedIndexChanged">
                                         <asp:ListItem Selected="True" Value="0"> برنامه ها </asp:ListItem>
                                         <asp:ListItem Value="1"  > اماکن/سالن ها </asp:ListItem>
                                     </asp:RadioButtonList>
                                </div>
                                <div id="divHallType" runat="server" style="border: solid 1px gray;text-align: center;">
                                      <asp:RadioButtonList ID="rblHallType" runat="server" RepeatDirection="Horizontal"  AutoPostBack="True" OnSelectedIndexChanged="rblDiscountFor_SelectedIndexChanged">
                                         <asp:ListItem Selected="True" Value="0"> سالن های ورزشی </asp:ListItem>
                                         <asp:ListItem Value="1"> سالن های اجتماعات </asp:ListItem>
                                           <asp:ListItem Value="2"> مکان های تفریحی </asp:ListItem>
                                            <asp:ListItem Value="3"> باغ های بانوان </asp:ListItem>
                                           <asp:ListItem Value="4"> میعاد شبانه </asp:ListItem>
                                             <asp:ListItem Value="5"> خانه خلاقیت </asp:ListItem>
                                     </asp:RadioButtonList>
                                </div>

                                <div id="div1" runat="server" class="DivFieldSection" style="padding: 5px;">
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtDiscountCode" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>--%>
                                    <div class="Label">عنوان </div>
                                    <asp:TextBox runat="server" ID="txtTitle" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />&nbsp;
                                </div>
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtDiscountCode" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>--%>
                                    <div class="Label">نوع تخفیف : </div>
                                    <asp:RadioButtonList ID="rbTypeDiscount" AutoPostBack="true" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbTypeDiscount_SelectedIndexChanged">
                                        <asp:ListItem style="padding: 5px;" Selected="True" Value="1"> کد تخفیف </asp:ListItem>
                                        <asp:ListItem style="padding: 5px;" Value="2"> تخفیف سایت </asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div id="divCodeDiscount" runat="server" class="DivFieldSection" style="padding: 5px;">
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtDiscountCode" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>--%>
                                    <div class="Label">کد تخفیف : </div>
                                    <asp:TextBox runat="server" ID="txtDiscountCode" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" MaxLength="10" />&nbsp;
                                    <asp:Button ID="btnGenerateDiscount" runat="server" Text="ساخت خودکار کد تخفیف" CssClass="btn btn-success" OnClick="btnGenerateDiscount_Click" />
                                </div>
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="drpType" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <div class="Label">نوع  : </div>
                                    <asp:DropDownList ID="drpType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpType_SelectedIndexChanged"></asp:DropDownList>
                                    <br />
                                </div>
                                <div id="divAmount" runat="server" visible="true" style="padding: 5px;" class="DivFieldSection">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="txtAmountDiscount" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <div class="Label">مقدار : </div>
                                    <asp:TextBox ID="txtAmountDiscount" runat="server">0</asp:TextBox>
                                    <div id="divdiscountvalue" runat="server" visible="false"  style="color:blueviolet">توجه : «هنگام ویرایش ، مقدار تخفیف در صورتی ویرایش می شود، که بلیتی با آن میزان تخفیف فروخته نشده یاشد .»</div>
                                </div>
                            
                                <div id="divEvent" class="divEvent" runat="server" style="padding: 5px;">
                                    <div class="Label">اعمال به برنامه :</div>
                                    <dx:ASPxComboBox ID="drpEvent" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpEvent_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>

                                <%--<div id="divHall" class="divHall" runat="server" visible="false" style="padding: 5px;">
                                    <div class="Label">اعمال به سالن :</div>
                                    <dx:ASPxComboBox ID="drpHall" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpHall_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>--%>
                                <div id="divsans" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">سانس :</div>
                                    <dx:ASPxComboBox ID="drpSans" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>
                               <%-- <div id="divHallSportInfo" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">بازه زمانی :</div>
                                    <dx:ASPxComboBox ID="drpHallSportInfo" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpHallSportInfo_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>--%>
                                <div id="divBlock" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">جایگاه :</div>
                                    <dx:ASPxComboBox ID="drpBlock" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpBlock_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>
                                <%-- <div id="divHallSans" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">اعمال به سانس :</div>
                                    <dx:ASPxComboBox ID="drpHallSans" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" RightToLeft="True" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="drpHallSans_SelectedIndexChanged" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                </div>--%>
                                <div id="divChairType" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">نوع بلیت ها :</div>
                                    <asp:CheckBoxList ID="chChairType" runat="server"></asp:CheckBoxList>
                                </div>
                               <%-- <div id="divDays" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">انتخاب روز هفته  :</div>
                                    <asp:DropDownList ID="DrpDays" style="margin-bottom: 7px;border: 1px solid black !important;background-color: #eee6; padding: 5px;" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DrpDays_SelectedIndexChanged">
                                        <asp:ListItem Value="-1">همه روزهای هفته</asp:ListItem>
                                        <asp:ListItem Value="0">شنبه</asp:ListItem>
                                        <asp:ListItem Value="1">یکشنبه</asp:ListItem>
                                        <asp:ListItem Value="2">دوشنبه</asp:ListItem>
                                        <asp:ListItem Value="3">سه شنبه</asp:ListItem>
                                        <asp:ListItem Value="4">چهارشنبه</asp:ListItem>
                                        <asp:ListItem Value="5">پنج شنبه</asp:ListItem>
                                        <asp:ListItem Value="6">جمعه</asp:ListItem>
                                    </asp:DropDownList>
                                </div>--%>
                                
                                <%-- <div id="divDate" runat="server" visible="false" style="padding: 5px;" class="DivFieldSection">
                                    <div class="Label">تاریخ اعمال تخفیف :</div>
                                     <rhp:DatePicker ID="SelectedDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </div>--%>
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="StartDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>--%>
                                    <div class="Label">تاریخ شروع اعتبار : </div>
                                    <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </div>
                                <br />
                                <div class="DivFieldSection" style="padding: 5px;">
                                    <div class="Label">تاریخ پایان اعتبار : </div>
                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="EndDate" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>--%>
                                    <rhp:DatePicker ID="EndDate" runat="server" DatePersian="" LabelText=""
                                        lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                        ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                </div>
                                <div id="divUsedCase" runat="server" class="DivFieldSection" style="padding: 5px;">
                                    <div class="Label">
                                        حالت استفاده : 
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="rblTypeUse" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    </div>
                                    <asp:RadioButtonList ID="rblTypeUse" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rblTypeUse_SelectedIndexChanged">
                                        <asp:ListItem Value="1">استفاده از کد تخفیف برای یک نفر</asp:ListItem>
                                        <asp:ListItem Value="2" Selected="True">استفاده از کد تخفیف برای چندین نفر</asp:ListItem>
                                        <asp:ListItem Value="3">استفاده از کد تخفیف چندین بار تا مبلغ کل صفر شود</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div id="divCountPerson" runat="server" visible="true" class="DivFieldSection" style="padding: 5px;">
                                    <div class="Label">تعداد نفرات :</div>
                                    <asp:TextBox ID="txtCount" Text="0" runat="server"></asp:TextBox><span style="color: #0e29f3e6;">مقدارپیش فرض=0=بی نهایت</span>
                                </div>
                                <div id="divUsedFor" runat="server" class="DivFieldSection" style="padding: 5px;">
                                    <table>
                                        <tr>
                                            <td>
                                                <div class="Label">
                                                    مورد استفاده  : 
                                                </div>
                                                <asp:CheckBox ID="chUser" Checked="true" Text="کاربران عادی" runat="server" />
                                                &nbsp;&nbsp;
                                                <asp:CheckBox ID="chAdmin" Visible="false" runat="server" Text="مدیر سایت" OnCheckedChanged="chAdmin_CheckedChanged" AutoPostBack="True" />
                                                <%--<asp:CheckBoxList ID="chUserFor" runat="server" OnSelectedIndexChanged="chUserFor_SelectedIndexChanged" AutoPostBack="True">
                                                      <asp:ListItem Value="2" Selected="True"></asp:ListItem>
                                                     <asp:ListItem Value="1"></asp:ListItem>
                                                </asp:CheckBoxList>--%>
                                            </td>
                                            <td style="width: 10%"></td>
                                            <td id="divListAdmin" visible="false" runat="server" style="background-color: #eee6;">
                                                <center>
                                                    <h4>لیست مدیران</h4>
                                                </center>
                                                <asp:CheckBoxList ID="chAdmines" runat="server">
                                                </asp:CheckBoxList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                 <div id="divForUserGroup" runat="server" visible="false" class="DivFieldSection" style="padding: 5px;font-weight: 100;">
                                   <%-- <div class="Label">استفاده برای گروه های کاربری :</div>--%>
                                    <asp:CheckBox ID="chForUserGroup" runat="server" Text="استفاده برای گروه های کاربری" Checked="false" />
                                </div>
                                 <div id="divUserForCount" visible="false" runat="server"  class="DivFieldSection" style="padding: 5px;font-weight: 100;">
                                   <asp:CheckBox ID="chUserForCount" AutoPostBack="true" runat="server" Text="اعمال روی فاکتور" Checked="false" OnCheckedChanged="chUserForCount_CheckedChanged" />
                                  <div id="divUserForCountItem" visible="false" runat="server"  class="DivFieldSection" style="padding: 5px;font-weight: 100;">
                                    به ازای <asp:TextBox ID="txtUserForCount" style="text-align:center;" Text="2" runat="server"></asp:TextBox> عدد
                                      </div>
                                </div>
                                 <div id="divForRegister" runat="server" visible="false" class="DivFieldSection" style="padding: 5px;font-weight: 100;">
                                     <asp:CheckBox ID="chForEncouragingMembership" runat="server" Text="استفاده برای تشویق عضویت" Checked="false" />
                                </div>
                                <div class="DivFieldSection" style="padding: 5px;font-weight: 100;">
                                <%--    <div class="Label">فعال بودن  :</div>--%>
                                    <asp:CheckBox ID="chActive" runat="server" Text="فعال بودن" Checked="True" />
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
