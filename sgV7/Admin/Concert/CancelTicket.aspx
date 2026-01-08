<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CancelTicket.aspx.cs" Inherits="Admin_Concert_CancelTicket" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admintheme/Styles/ReportCss.css" rel="stylesheet" />
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <script src="/Themes/Admintheme/Js/jquery.min.js"></script>
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <style>
        .input-cancel {
            display: block;
            width: 100%;
            float: right;
            margin-bottom: 5px;
        }

        tr.spaceUnder > td {
            padding-bottom: 1em;
        }
    </style>
    <script>
        function IsNumber(e) {
            if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                //display error message
                return false;
            }
        }

    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; padding-right: 10px" runat="server" BackColor="White" Direction="RightToLeft">
            <div dir="rtl" align="right">


                <br />
                <asp:Panel ID="pnlAllCancelEvent" runat="server" Style="border: solid 2px #aba4a4; padding: 5px; border-radius: 10px">

                    <table class="Search">

                        <tr>
                            <td><%=Resources.Resource.Factor %> </td>
                            <td>
                                <asp:TextBox ID="txtFactor" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td><%=Resources.Resource.Mobile %></td>
                            <td>
                                <asp:TextBox ID="txtMobile" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td><%=Resources.Resource.CustomerName %></td>
                            <td>
                                <asp:TextBox ID="txtName" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td><%=Resources.Resource.EventTilte %></td>
                            <td>
                                <dx:ASPxComboBox ID="drpCategory" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr id="trSans" runat="server" visible="false" style="line-height: 3px;">
                            <td><%=Resources.Resource.SansTitle %>
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                        </tr>

                        <tr id="trblock" runat="server" visible="false" style="line-height: 3;">
                            <td><%=Resources.Resource.BlockTitle %></td>
                            <td>
                                <dx:ASPxComboBox ID="drpBlock" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 12px;">
                                <asp:LinkButton ID="btnshow" CssClass="btn btn-info" runat="server" OnClick="btnshow_Click"><%=Resources.Resource.View %> </asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                    <div id="divshlowinfo" runat="server" visible="false">
                        <asp:GridView ID="grvAllCancel" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grvAllCancel_PageIndexChanging" OnRowDataBound="grvAllCancel_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="برنامه" DataField="EventName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="سانس" DataField="EventDayName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="جایگاه" DataField="BlockName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />

                                <asp:TemplateField HeaderText="تعداد بلیت" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="ChairCount" runat="server" Text='<%# Eval("ChairCount").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="صندلی های انتخابی" ItemStyle-Width="20%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">><%=Resources.Resource.Select %>
                                                    <asp:CheckBox ID="chbSelectAllCheckbox" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:CheckBoxList ID="chlist" runat="server"></asp:CheckBoxList>
                                            <asp:Label ID="lblTicketId" runat="server" Visible="false" Text='<%# Eval("TicketId").ToString() %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;"><%=Resources.Resource.Select %>
                                                    <asp:CheckBox ID="chbSelectAll" Enabled="" onclick="javascript:HeaderClick(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:HiddenField ID="hdnFldId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfIsForLessChair" Value='<%#Eval("IsForLessChair").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate><%=Resources.Resource.Norecords %>  </EmptyDataTemplate>


                        </asp:GridView>
                        <asp:HiddenField ID="hdnFldSelectedValues" runat="server" />
                        <asp:HiddenField ID="hfnChairList" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="Pg" runat="server">
                                <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                            </asp:PlaceHolder>
                            <br />

                        </div>
                        <div style="text-align: left;">
                            <asp:LinkButton ID="btnSelect" CssClass="btn btn-success" runat="server" OnClick="btnSelect_Click"><%=Resources.Resource.Select %>    </asp:LinkButton>

                        </div>
                    </div>
                    <div runat="server" id="divlist" visible="false">
                        <asp:GridView ID="grdEnd" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grdEnd_PageIndexChanging" OnRowDataBound="grdEnd_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="برنامه" DataField="EventName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="سانس" DataField="EventDayName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="جایگاه" DataField="BlockName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="تعداد بلیت" DataField="ChairCount" />
                                <asp:TemplateField HeaderText="صندلی های انتخابی" ItemStyle-Width="20%">
                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                            <asp:CheckBoxList ID="chlist" OnSelectedIndexChanged="chlist_SelectedIndexChanged" runat="server"></asp:CheckBoxList>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="تعداد کنسلی" ControlStyle-Width="100%" HeaderStyle-Width="5%">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtcount" Style="text-align: center;" Text='<%# Eval("ChairCount").ToString() %>' onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;"><%=Resources.Resource.Cancelcancellation %>
                                                    <asp:CheckBox ID="chbSelectAll2" onclick="javascript:HeaderClick2(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete2" runat="server" />
                                        <asp:HiddenField ID="hdnFldId2" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfCountTicket" Value='<%#Eval("ChairCount").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;"><%=Resources.Resource.Refund %>
                                                    <asp:CheckBox ID="chbReturnPrice" onclick="javascript:HeaderClick3(this);" Enabled='<%#(bool)Check(85,true) %>' runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbRetrun" Enabled='<%#(bool)Check(85,true) %>' runat="server" />
                                        <asp:HiddenField ID="hdnFldId3" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfIsForLessChair" Value='<%#Eval("IsForLessChair").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate><%=Resources.Resource.Norecords %> </EmptyDataTemplate>


                        </asp:GridView>
                        <br />
                        <asp:HiddenField ID="hdnFldSelectedValues2" runat="server" />
                        <asp:HiddenField ID="hdnFldSelectedValues3" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="pg2" runat="server">
                                <custom:Pager ID="custPager2" runat="server" OnPageChanged="custPager2_PageChanged" />
                            </asp:PlaceHolder>
                            <br />
                            <div class="col-sm-2">
                            </div>
                            <div class="col-sm-4" style="vertical-align: top;">
                                <%=Resources.Resource.Descriptionofinvoicecancellation %>
                                <asp:TextBox ID="txtDescription" Style="width: 57%; border: solid 1px gray; border-radius: 5px;" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <asp:LinkButton ID="btnDeleteSelectItem" CssClass="btn btn-success" runat="server" OnClick="btnDeleteSelectItem_Click"><%=Resources.Resource.Cancellationselectedcancellation %>   </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelItem" CssClass="btn btn-success" runat="server" OnClick="btnCancelItem_Click"> <%=Resources.Resource.Cancelselectedinvoices %>  </asp:LinkButton>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCancelHallSport" runat="server" Visible="false" Style="border: solid 2px #aba4a4; padding: 5px; border-radius: 10px">

                    <table class="Search">

                        <tr>
                            <td>شماره فاکتور :</td>
                            <td>
                                <asp:TextBox ID="txtHallFactor" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>موبایل خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtHallMobile" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>نام خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtHallName" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td>عنوان سالن :</td>
                            <td>
                                <dx:ASPxComboBox ID="drpHallSport" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpHallSport_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr id="trHallSans" runat="server" visible="false" style="line-height: 3px;">
                            <td>عنوان سانس :
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpHallSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpHallSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr id="trSansDateStart" runat="server" visible="false" style="line-height: 3px;">
                            <td>از تاریخ  
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartDate" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr id="trSansDateEnd" runat="server" visible="false" style="line-height: 3px;">
                            <td>تا تاریخ   
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartEnd" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 12px;">
                                <asp:LinkButton ID="btnShowHall" CssClass="btn btn-info" runat="server" OnClick="btnshowHall_Click">مشاهده </asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                    <div id="divshlowinfoHall" runat="server" visible="false">
                        <asp:GridView ID="grdAllCancelHall" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdAllCancelHall_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="سالن" DataField="HallName" />
                                <%--<asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="سانس" DataField="SansName" />--%>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />

                                <asp:TemplateField HeaderText="تعداد روزهای رزرو شده" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="ChairCount" runat="server" Text='<%# Eval("ChairCount").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="روز های انتخابی" ItemStyle-Width="40%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">روز های انتخابی
                                            <asp:CheckBox ID="chbSelectAllCheckbox" onclick="javascript:SelectAllCheckboxesHall(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:CheckBoxList ID="Daylist" runat="server"></asp:CheckBoxList>
                                            <asp:Label ID="lblTicketId" runat="server" Visible="false" Text='<%# Eval("TicketId").ToString() %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انتخاب
                                            <asp:CheckBox ID="chbSelectAll" Enabled="" onclick="javascript:HeaderClickHall(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:HiddenField ID="hdnFldId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>

                        <asp:HiddenField ID="hdnFldSelectedValuesHall" runat="server" />
                        <asp:HiddenField ID="hfnChairListHall" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="PlaceHolder1" runat="server">
                                <custom:Pager ID="PagergrdAllCancelHall" runat="server" OnPageChanged="PagergrdAllCancelHall_PageChanged" />
                            </asp:PlaceHolder>
                            <br />

                        </div>
                        <div style="text-align: left;">
                            <asp:LinkButton ID="btnSelectHall" CssClass="btn btn-success" runat="server" OnClick="btnSelectHall_Click">انتخاب   </asp:LinkButton>
                        </div>
                    </div>
                    <div runat="server" id="divlistHall" visible="false">
                        <asp:GridView ID="grdEndHall" DataKeyNames="TicketId" Width="100%" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grdEndHall_PageIndexChanging" OnRowDataBound="grdEndHall_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="عنوان سالن" DataField="HallName" />
                                <%--<asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="سانس" DataField="SansName" />--%>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="تعداد روز رزرو شده" DataField="ChairCount" />
                                <asp:TemplateField HeaderText="روزهای انتخابی" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                            <asp:CheckBoxList ID="chlistHall" runat="server"></asp:CheckBoxList>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انصراف از کنسل
                                            <asp:CheckBox ID="chbSelectAllHall2" onclick="javascript:HeaderClickHall2(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDeleteHall2" runat="server" />
                                        <asp:HiddenField ID="hdnFldIdHall2" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfCountTicket" Value='<%#Eval("ChairCount").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">برگشت وجه
                                            <asp:CheckBox ID="chbReturnPriceHall" Enabled='<%#(bool)Check(103,true) %>' onclick="javascript:HeaderClickHall3(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbRetrunHall" Enabled='<%#(bool)Check(103,true) %>' runat="server" />
                                        <asp:HiddenField ID="hdnFldId3Hall" Value='<%#Eval("TicketId").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>


                        <br />
                        <asp:HiddenField ID="hdnFldSelectedValuesHall2" runat="server" />
                        <asp:HiddenField ID="hdnFldSelectedValuesHall3" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="plccustPagerHallEnd" runat="server">
                                <custom:Pager ID="custPagerHallEnd" runat="server" OnPageChanged="custPagerHallEnd_PageChanged" />
                            </asp:PlaceHolder>
                            <br />
                            <div class="col-sm-2">
                            </div>
                            <div class="col-sm-4" style="vertical-align: top;">
                                توضیحات کنسل کردن فاکتور :
                                <asp:TextBox ID="txtDescritionHallSport" Style="width: 57%; border: solid 1px gray; border-radius: 5px;" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <asp:LinkButton ID="btnDeleteSelectItemHall" CssClass="btn btn-success" runat="server" OnClick="btnDeleteSelectItemHall_Click">انصراف فاکتورهای انتخابی برای کنسل کردن  </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelItemHall" CssClass="btn btn-success" runat="server" OnClick="btnCancelItemHall_Click">کنسل کردن فاکتورهای انتخابی  </asp:LinkButton>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCancelHallCounselling" runat="server" Visible="false" Style="border: solid 2px #aba4a4; padding: 5px; border-radius: 10px">

                    <table class="Search">

                        <tr>
                            <td>شماره فاکتور :</td>
                            <td>
                                <asp:TextBox ID="txtHallCounsellingFactor" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>موبایل خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtHallCounsellingMobile" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>نام خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtHallCounsellingName" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td>عنوان مرکز :</td>
                            <td>
                                <dx:ASPxComboBox ID="drpHallCounselling" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpHallCounselling_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr id="trHallSansCounselling" runat="server" visible="false" style="line-height: 3px;">
                            <td>زمانبندی حضور مشاور:
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpHallCounsellingSans" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpHallCounsellingSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr id="trHallCounsellingTime" runat="server" visible="false" style="line-height: 3px;">
                            <td>بازه زمانی : 
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpHallCounsellingTime" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpHallCounsellingTime_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>
                        </tr>
                        <tr id="trHallCounsellingSession" runat="server" visible="false" style="line-height: 3px;">
                            <td>جلسات : 
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpHallCounsellingSession" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpHallCounsellingTime_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>
                        </tr>
                        <tr id="trSansDateStartCounselling" class="spaceUnder" runat="server" visible="false" style="line-height: 3px;">
                            <td>از تاریخ  
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartDateCounselling" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <br />
                        <tr id="trSansDateEndCounselling" runat="server" visible="false" style="line-height: 3px;">
                            <td>تا تاریخ   
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartEndCounselling" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 12px;">
                                <asp:LinkButton ID="btnshowHallCounselling" CssClass="btn btn-info" runat="server" OnClick="btnshowHallCounselling_Click">مشاهده </asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                    <div id="divshlowinfoHallCounselling" runat="server" visible="false">
                        <asp:GridView ID="grdAllCancelHallCounselling" Style="width: 100%" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdAllCancelHallCounselling_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="جلسه" DataField="HallName" />
                                <%-- <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="ساعت" DataField="SansName" />--%>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />

                                <asp:TemplateField HeaderText="تعداد جلسات رزرو شده" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="ChairCount" runat="server" Text='<%# Eval("ChairCount").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="تاریخ جلسه انتخابی" ItemStyle-Width="20%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">تاریخ جلسات انتخابی
                                            <asp:CheckBox ID="chbSelectAllCheckbox" onclick="javascript:SelectAllCheckboxesHallCounselling(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:CheckBoxList ID="Daylist" runat="server"></asp:CheckBoxList>
                                            <asp:Label ID="lblTicketId" runat="server" Visible="false" Text='<%# Eval("TicketId").ToString() %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انتخاب
                                            <asp:CheckBox ID="chbSelectAll" Enabled="" onclick="javascript:HeaderClickHallCounselling(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:HiddenField ID="hdnFldId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>

                        <asp:HiddenField ID="hdnFldSelectedValuesHallCounselling" runat="server" />
                        <asp:HiddenField ID="hfnChairListHallCounselling" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="pgHallCounselling" runat="server">
                                <custom:Pager ID="custPagerCounselling" runat="server" OnPageChanged="custPagerCounselling_PageChanged" />
                            </asp:PlaceHolder>
                            <br />

                        </div>
                        <div style="text-align: left;">
                            <asp:LinkButton ID="btnSelectHallCounselling" CssClass="btn btn-success" runat="server" OnClick="btnSelectHallCounselling_Click">انتخاب   </asp:LinkButton>
                        </div>
                    </div>
                    <div runat="server" id="divlistHallCounselling" visible="false">
                        <asp:GridView ID="grdEndHallCounselling" DataKeyNames="TicketId" Width="100%" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grdEndHallCounselling_PageIndexChanging" OnRowDataBound="grdEndHallCounselling_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="عنوان مشاور" DataField="HallName" />
                                <%--  <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="سانس" DataField="SansName" />--%>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="تعداد جلسه رزرو شده" DataField="ChairCount" />
                                <asp:TemplateField HeaderText="تاریخ های انتخابی" ItemStyle-Width="20%">
                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                            <asp:CheckBoxList ID="chlistHall" runat="server"></asp:CheckBoxList>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انصراف از کنسل
                                            <asp:CheckBox ID="chbSelectAllHall2" onclick="javascript:HeaderClickHallCounselling2(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDeleteHall2" runat="server" />
                                        <asp:HiddenField ID="hdnFldIdHall2" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfCountTicket" Value='<%#Eval("ChairCount").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">برگشت وجه
                                            <asp:CheckBox ID="chbReturnPriceHall" Enabled='<%#(bool)Check(103,true) %>' onclick="javascript:HeaderClickHallCounselling3(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbRetrunHall" Enabled='<%#(bool)Check(103,true) %>' runat="server" />
                                        <asp:HiddenField ID="hdnFldId3Hall" Value='<%#Eval("TicketId").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>


                        <br />
                        <asp:HiddenField ID="hdnFldSelectedValuesHallCounselling2" runat="server" />
                        <asp:HiddenField ID="hdnFldSelectedValuesHallCounselling3" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="pgHallCounsellingEnd" runat="server">
                                <custom:Pager ID="custPagerHallCounsellingEnd" runat="server" OnPageChanged="custPagerHallCounsellingEnd_PageChanged" />
                            </asp:PlaceHolder>
                            <br />
                            <div class="col-sm-2">
                            </div>
                            <div class="col-sm-4" style="vertical-align: top;">
                                توضیحات کنسل کردن فاکتور :
                                <asp:TextBox ID="txtCancelDescriptionCounselling" Style="width: 57%; border: solid 1px gray; border-radius: 5px;" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <asp:LinkButton ID="btnDeleteSelectItemHalCounselling" CssClass="btn btn-success" runat="server" OnClick="btnDeleteSelectItemHallCounselling_Click">انصراف فاکتورهای انتخابی برای کنسل کردن  </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelItemHallCounselling" CssClass="btn btn-success" runat="server" OnClick="btnCancelItemHallCounselling_Click">کنسل کردن فاکتورهای انتخابی  </asp:LinkButton>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCancelPlace" runat="server" Visible="false" Style="border: solid 2px #aba4a4; padding: 5px; border-radius: 10px">

                    <table class="Search">

                        <tr>
                            <td>شماره فاکتور :</td>
                            <td>
                                <asp:TextBox ID="txtPlaceFactor" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>موبایل خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtPlaceMobile" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>نام خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtPlaceCustomer" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td>عنوان مکان :</td>
                            <td>
                                <dx:ASPxComboBox ID="drpPlace" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpPlace_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr id="trPlaceSans" runat="server" visible="false" style="line-height: 3px;">
                            <td>عنوان سانس :
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpPlaceSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpPlaceSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr id="tr2" runat="server" visible="false" style="line-height: 3px;">
                            <td>از تاریخ  
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartDatePlace" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr id="tr3" runat="server" visible="false" style="line-height: 3px;">
                            <td>تا تاریخ   
                            </td>
                            <td>
                                <rhp:DatePicker ID="EndDatePlace" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 12px;">
                                <asp:LinkButton ID="btnShowPlace" CssClass="btn btn-info" runat="server" OnClick="btnShowPlace_Click">مشاهده </asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                    <div id="divPlaceInfo" runat="server" visible="false">
                        <asp:GridView ID="grdPlace" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdPlace_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="مکان" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />

                                <asp:TemplateField HeaderText="تعداد بلیت های رزرو شده" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="ChairCount" runat="server" Text='<%# Eval("ChairCount").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="سانس انتخابی" ItemStyle-Width="40%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">سانس انتخابی
                                            <asp:CheckBox ID="chbSelectAllCheckbox" onclick="javascript:SelectAllCheckboxesPlace(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:CheckBoxList ID="Daylist" runat="server"></asp:CheckBoxList>
                                            <asp:Label ID="lblTicketId" runat="server" Visible="false" Text='<%# Eval("TicketId").ToString() %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انتخاب
                                            <asp:CheckBox ID="chbSelectAll" Enabled="" onclick="javascript:HeaderClickPlace(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:HiddenField ID="hdnFldId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>

                        <asp:HiddenField ID="hdnFldSelectedValuesPlace" runat="server" />
                        <asp:HiddenField ID="hfnChairListPlace" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="pgPlace" runat="server">
                                <custom:Pager ID="PagerPlace" runat="server" OnPageChanged="PagerPlace_PageChanged" />
                            </asp:PlaceHolder>
                            <br />

                        </div>
                        <div style="text-align: left;">
                            <asp:LinkButton ID="btnSelectPlace" CssClass="btn btn-success" runat="server" OnClick="btnSelectPlace_Click">انتخاب   </asp:LinkButton>
                        </div>
                    </div>
                    <div runat="server" id="divlistPlace" visible="false">
                        <asp:GridView ID="grdEndPlace" DataKeyNames="TicketId" Width="100%" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grdEndPlace_PageIndexChanging" OnRowDataBound="grdEndPlace_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="عنوان سالن" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="تعداد سانس رزرو شده" DataField="ChairCount" />
                                <asp:TemplateField HeaderText="سانس انتخابی" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                            <asp:CheckBoxList ID="chlistPlace" runat="server"></asp:CheckBoxList>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انصراف از کنسل
                                            <asp:CheckBox ID="chbSelectAllPlace2" onclick="javascript:HeaderClickPlace2(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDeletePlace2" runat="server" />
                                        <asp:HiddenField ID="hdnFldIdPlace2" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfCountTicket" Value='<%#Eval("ChairCount").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">برگشت وجه
                                            <asp:CheckBox ID="chbReturnPricePlace" Enabled='<%#(bool)Check(103,true) %>' onclick="javascript:HeaderClickPlace3(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbRetrunPlace" Enabled='<%#(bool)Check(103,true) %>' runat="server" />
                                        <asp:HiddenField ID="hdnFldId3Place" Value='<%#Eval("TicketId").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>


                        <br />
                        <asp:HiddenField ID="hdnFldSelectedValuesPlace2" runat="server" />
                        <asp:HiddenField ID="hdnFldSelectedValuesPlace3" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="phPlaceEnd" runat="server">
                                <custom:Pager ID="custPagerPlaceEnd" runat="server" OnPageChanged="custPagerPlaceEnd_PageChanged" />
                            </asp:PlaceHolder>
                            <br />
                            <div class="col-sm-2">
                            </div>
                            <div class="col-sm-4" style="vertical-align: top;">
                                توضیحات کنسل کردن فاکتور :
                                <asp:TextBox ID="txtDescriptionPlace" Style="width: 57%; border: solid 1px gray; border-radius: 5px;" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <asp:LinkButton ID="btnDeleteSelectItemPlace" CssClass="btn btn-success" runat="server" OnClick="btnDeleteSelectItemPlace_Click">انصراف فاکتورهای انتخابی برای کنسل کردن  </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelItemPlace" CssClass="btn btn-success" runat="server" OnClick="btnCancelItemPlace_Click">کنسل کردن فاکتورهای انتخابی  </asp:LinkButton>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCancelGarden" runat="server" Visible="false" Style="border: solid 2px #aba4a4; padding: 5px; border-radius: 10px">

                    <table class="Search">

                        <tr>
                            <td>شماره فاکتور :</td>
                            <td>
                                <asp:TextBox ID="txtGardenFactor" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>موبایل خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtGardenMobile" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>نام خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtGardenCustomer" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td>عنوان مکان :</td>
                            <td>
                                <dx:ASPxComboBox ID="drpGarden" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpGarden_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr id="trGardenSans" runat="server" visible="false" style="line-height: 3px;">
                            <td>عنوان سانس :
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpGardenSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpGardenSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr id="tr4" runat="server" visible="false" style="line-height: 3px;">
                            <td>از تاریخ  
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartDateGarden" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr id="tr5" runat="server" visible="false" style="line-height: 3px;">
                            <td>تا تاریخ   
                            </td>
                            <td>
                                <rhp:DatePicker ID="EndDateGarden" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 12px;">
                                <asp:LinkButton ID="btnShowGarden" CssClass="btn btn-info" runat="server" OnClick="btnShowGarden_Click">مشاهده </asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                    <div id="divGardenInfo" runat="server" visible="false">
                        <asp:GridView ID="grdGarden" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdGarden_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="مکان" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />

                                <asp:TemplateField HeaderText="تعداد بلیت های رزرو شده" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="ChairCount" runat="server" Text='<%# Eval("ChairCount").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="روز انتخابی" ItemStyle-Width="40%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">روز انتخابی
                                            <asp:CheckBox ID="chbSelectAllCheckbox" onclick="javascript:SelectAllCheckboxesGarden(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:CheckBoxList ID="Daylist" runat="server"></asp:CheckBoxList>
                                            <asp:Label ID="lblTicketId" runat="server" Visible="false" Text='<%# Eval("TicketId").ToString() %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انتخاب
                                            <asp:CheckBox ID="chbSelectAll" Enabled="" onclick="javascript:HeaderClickGarden(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:HiddenField ID="hdnFldId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>

                        <asp:HiddenField ID="hdnFldSelectedValuesGarden" runat="server" />
                        <asp:HiddenField ID="hfnChairListGarden" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="pgGarden" runat="server">
                                <custom:Pager ID="PagerGarden" runat="server" OnPageChanged="PagerGarden_PageChanged" />
                            </asp:PlaceHolder>
                            <br />

                        </div>
                        <div style="text-align: left;">
                            <asp:LinkButton ID="btnSelectGarden" CssClass="btn btn-success" runat="server" OnClick="btnSelectGarden_Click">انتخاب   </asp:LinkButton>
                        </div>
                    </div>
                    <div runat="server" id="divlistGarden" visible="false">
                        <asp:GridView ID="grdEndGarden" DataKeyNames="TicketId" Width="100%" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grdEndGarden_PageIndexChanging" OnRowDataBound="grdEndGarden_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="عنوان سالن" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="روزهای انتخابی" DataField="ChairCount" />
                                <asp:TemplateField HeaderText=" روز انتخابی" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                            <asp:CheckBoxList ID="chlistGarden" runat="server"></asp:CheckBoxList>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انصراف از کنسل
                                            <asp:CheckBox ID="chbSelectAllGarden2" onclick="javascript:HeaderClickGarden2(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDeleteGarden2" runat="server" />
                                        <asp:HiddenField ID="hdnFldIdGarden2" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfCountTicket" Value='<%#Eval("ChairCount").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">برگشت وجه
                                            <asp:CheckBox ID="chbReturnPriceGarden" Enabled='<%#(bool)Check(103,true) %>' onclick="javascript:HeaderClickGarden3(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbRetrunGarden" Enabled='<%#(bool)Check(103,true) %>' runat="server" />
                                        <asp:HiddenField ID="hdnFldId3Garden" Value='<%#Eval("TicketId").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>


                        <br />
                        <asp:HiddenField ID="hdnFldSelectedValuesGarden2" runat="server" />
                        <asp:HiddenField ID="hdnFldSelectedValuesGarden3" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="phGardenEnd" runat="server">
                                <custom:Pager ID="custPagerGardenEnd" runat="server" OnPageChanged="custPagerGardenEnd_PageChanged" />
                            </asp:PlaceHolder>
                            <br />
                            <div class="col-sm-2">
                            </div>
                            <div class="col-sm-4" style="vertical-align: top;">
                                توضیحات کنسل کردن فاکتور :
                                <asp:TextBox ID="txtDescriptionGarden" Style="width: 57%; border: solid 1px gray; border-radius: 5px;" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <asp:LinkButton ID="btnDeleteSelectItemGarden" CssClass="btn btn-success" runat="server" OnClick="btnDeleteSelectItemGarden_Click">انصراف فاکتورهای انتخابی برای کنسل کردن  </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelItemGarden" CssClass="btn btn-success" runat="server" OnClick="btnCancelItemGarden_Click">کنسل کردن فاکتورهای انتخابی  </asp:LinkButton>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCancelMead" runat="server" Visible="false" Style="border: solid 2px #aba4a4; padding: 5px; border-radius: 10px">

                    <table class="Search">

                        <tr>
                            <td>شماره فاکتور :</td>
                            <td>
                                <asp:TextBox ID="txtMeadFactor" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>موبایل خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtMeadMobile" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>نام خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtMeadName" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td>عنوان مکان :</td>
                            <td>
                                <dx:ASPxComboBox ID="drpMead" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpMead_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr id="trMeadSans" runat="server" visible="false" style="line-height: 3px;">
                            <td>عنوان سانس :
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpMeadSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpMeadSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr id="tr6" runat="server" visible="false" style="line-height: 3px;">
                            <td>از تاریخ  
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartDateMead" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr id="tr7" runat="server" visible="false" style="line-height: 3px;">
                            <td>تا تاریخ   
                            </td>
                            <td>
                                <rhp:DatePicker ID="EndDateMead" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 12px;">
                                <asp:LinkButton ID="btnShowMead" CssClass="btn btn-info" runat="server" OnClick="btnShowMead_Click">مشاهده </asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                    <div id="divMeadInfo" runat="server" visible="false">
                        <asp:GridView ID="grdMead" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdMead_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="مکان" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />

                                <asp:TemplateField HeaderText="تعداد بلیت های رزرو شده" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="ChairCount" runat="server" Text='<%# Eval("ChairCount").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="روز انتخابی" ItemStyle-Width="40%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">روز انتخابی
                                            <asp:CheckBox ID="chbSelectAllCheckbox" onclick="javascript:SelectAllCheckboxesMead(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:CheckBoxList ID="Daylist" runat="server"></asp:CheckBoxList>
                                            <asp:Label ID="lblTicketId" runat="server" Visible="false" Text='<%# Eval("TicketId").ToString() %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انتخاب
                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:HeaderClickMead(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:HiddenField ID="hdnFldId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>

                        <asp:HiddenField ID="hdnFldSelectedValuesMead" runat="server" />
                        <asp:HiddenField ID="hfnChairListMead" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="pgMead" runat="server">
                                <custom:Pager ID="PagerMead" runat="server" OnPageChanged="PagerMead_PageChanged" />
                            </asp:PlaceHolder>
                            <br />

                        </div>
                        <div style="text-align: left;">
                            <asp:LinkButton ID="btnSelectMead" CssClass="btn btn-success" runat="server" OnClick="btnSelectMead_Click">انتخاب   </asp:LinkButton>
                        </div>
                    </div>
                    <div runat="server" id="divlistMead" visible="false">
                        <asp:GridView ID="grdEndMead" DataKeyNames="TicketId" Width="100%" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grdEndMead_PageIndexChanging" OnRowDataBound="grdEndMead_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="عنوان سالن" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="روزهای انتخابی" DataField="ChairCount" />
                                <asp:TemplateField HeaderText=" روز انتخابی" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                            <asp:CheckBoxList ID="chlistMead" runat="server"></asp:CheckBoxList>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انصراف از کنسل
                                            <asp:CheckBox ID="chbSelectAllMead2" onclick="javascript:HeaderClickMead2(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDeleteMead2" runat="server" />
                                        <asp:HiddenField ID="hdnFldIdMead2" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfCountTicket" Value='<%#Eval("ChairCount").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">برگشت وجه
                                            <asp:CheckBox ID="chbReturnPriceMead" Enabled='<%#(bool)Check(103,true) %>' onclick="javascript:HeaderClickMead3(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbRetrunMead" Enabled='<%#(bool)Check(103,true) %>' runat="server" />
                                        <asp:HiddenField ID="hdnFldId3Mead" Value='<%#Eval("TicketId").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>


                        <br />
                        <asp:HiddenField ID="hdnFldSelectedValuesMead2" runat="server" />
                        <asp:HiddenField ID="hdnFldSelectedValuesMead3" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="phMeadEnd" runat="server">
                                <custom:Pager ID="custPagerMeadEnd" runat="server" OnPageChanged="custPagerMeadEnd_PageChanged" />
                            </asp:PlaceHolder>
                            <br />
                            <div class="col-sm-2">
                            </div>
                            <div class="col-sm-4" style="vertical-align: top;">
                                توضیحات کنسل کردن فاکتور :
                                <asp:TextBox ID="txtDescriptionMead" Style="width: 57%; border: solid 1px gray; border-radius: 5px;" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <asp:LinkButton ID="btnDeleteSelectItemMead" CssClass="btn btn-success" runat="server" OnClick="btnDeleteSelectItemMead_Click">انصراف فاکتورهای انتخابی برای کنسل کردن  </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelItemMead" CssClass="btn btn-success" runat="server" OnClick="btnCancelItemMead_Click">کنسل کردن فاکتورهای انتخابی  </asp:LinkButton>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCancelCreativeHouse" runat="server" Visible="false" Style="border: solid 2px #aba4a4; padding: 5px; border-radius: 10px">

                    <table class="Search">

                        <tr>
                            <td>شماره فاکتور :</td>
                            <td>
                                <asp:TextBox ID="txtCreativeHouseFactor" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td colspan="2"></td>
                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>موبایل خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtCreativeHouseMobile" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr runat="server" style="line-height: 3px;">
                            <td>نام خریدار :</td>
                            <td>
                                <asp:TextBox ID="txtCreativeHouseCustomer" runat="server" CssClass="input-cancel"></asp:TextBox>

                            </td>


                        </tr>
                        <tr>
                            <td>عنوان  :</td>
                            <td>
                                <dx:ASPxComboBox ID="drpCreativeHouse" Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" OnSelectedIndexChanged="drpGarden_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>

                            </td>


                        </tr>
                        <tr id="trCreativeHouseSans" runat="server" visible="false" style="line-height: 3px;">
                            <td>عنوان سانس :
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="drpCreativeHouseSans" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" OnSelectedIndexChanged="drpGardenSans_SelectedIndexChanged" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr id="trStartDateCreativeHouse" runat="server" visible="false" style="line-height: 3px;">
                            <td>از تاریخ  
                            </td>
                            <td>
                                <rhp:DatePicker ID="StartDateCreativeHouse" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr id="trEndDateCreativeHouse" runat="server" visible="false" style="line-height: 3px;">
                            <td>تا تاریخ   
                            </td>
                            <td>
                                <rhp:DatePicker ID="EndDateCreativeHouse" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center; padding-top: 12px;">
                                <asp:LinkButton ID="btnCreativeHouse" CssClass="btn btn-info" runat="server" OnClick="btnCreativeHouse_Click">مشاهده </asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                    <div id="divCreativeHouseInfo" runat="server" visible="false">
                        <asp:GridView ID="grdCreativeHouse" DataKeyNames="TicketId" CssClass="grid" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdCreativeHouse_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="مکان" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />

                                <asp:TemplateField HeaderText="تعداد بلیت های رزرو شده" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="ChairCount" runat="server" Text='<%# Eval("ChairCount").ToString() %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="روز انتخابی" ItemStyle-Width="40%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">روز انتخابی
                                            <asp:CheckBox ID="chbSelectAllCheckbox" onclick="javascript:SelectAllCheckboxesCreativeHouse(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:CheckBoxList ID="Daylist" runat="server"></asp:CheckBoxList>
                                            <asp:Label ID="lblTicketId" runat="server" Visible="false" Text='<%# Eval("TicketId").ToString() %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انتخاب
                                            <asp:CheckBox ID="chbSelectAll" Enabled="" onclick="javascript:HeaderClickCreativeHouse(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                        <asp:HiddenField ID="hdnFldId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>

                        <asp:HiddenField ID="hdnFldSelectedValuesCreativeHouse" runat="server" />
                        <asp:HiddenField ID="hfnChairListCreativeHouse" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="pgCreativeHouse" runat="server">
                                <custom:Pager ID="PagerCreativeHouse" runat="server" OnPageChanged="PagerCreativeHouse_PageChanged" />
                            </asp:PlaceHolder>
                            <br />

                        </div>
                        <div style="text-align: left;">
                            <asp:LinkButton ID="btnSelectCreativeHouse" CssClass="btn btn-success" runat="server" OnClick="btnSelectCreativeHouse_Click">انتخاب   </asp:LinkButton>
                        </div>
                    </div>
                    <div runat="server" id="divlistCreativeHouse" visible="false">
                        <asp:GridView ID="grdEndCreativeHouse" DataKeyNames="TicketId" Width="100%" CssClass="grid" runat="server" AutoGenerateColumns="False" OnPageIndexChanging="grdEndCreativeHouse_PageIndexChanging" OnRowDataBound="grdEndCreativeHouse_RowDataBound">

                            <Columns>
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="شماره فاکتور" DataField="TicketId" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="عنوان سالن" DataField="HallName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="خریدار" DataField="CustomerName" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="موبایل" DataField="Mobile" />
                                <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="روزهای انتخابی" DataField="ChairCount" />
                                <asp:TemplateField HeaderText=" روز انتخابی" ItemStyle-Width="40%">
                                    <ItemTemplate>
                                        <div style="overflow-y: auto; height: 160px; width: 100%; float: right;">
                                            <asp:HiddenField ID="hfChairId" Value='<%#Eval("AllTimesanse").ToString() %>' runat="server" />
                                            <asp:CheckBoxList ID="chlistCreativeHouse" runat="server"></asp:CheckBoxList>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">انصراف از کنسل
                                            <asp:CheckBox ID="chbSelectAllCreativeHouse2" onclick="javascript:HeaderClickCreativeHouse2(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbDeleteCreativeHouse2" runat="server" />
                                        <asp:HiddenField ID="hdnFldIdCreativeHouse2" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                        <asp:HiddenField ID="hfCountTicket" Value='<%#Eval("ChairCount").ToString() %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="6%">
                                    <HeaderTemplate>
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="color: white;">برگشت وجه
                                            <asp:CheckBox ID="chbReturnPriceCreativeHouse" Enabled='<%#(bool)Check(103,true) %>' onclick="javascript:HeaderClickCreativeHouse3(this);" runat="server" />
                                                </td>

                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chbRetrunCreativeHouse" Enabled='<%#(bool)Check(103,true) %>' runat="server" />
                                        <asp:HiddenField ID="hdnFldId3CreativeHouse" Value='<%#Eval("TicketId").ToString() %>' runat="server" />

                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                            <EmptyDataTemplate>داده ای برای نمایش وجود ندارد</EmptyDataTemplate>


                        </asp:GridView>


                        <br />
                        <asp:HiddenField ID="hdnFldSelectedValuesCreativeHouse2" runat="server" />
                        <asp:HiddenField ID="hdnFldSelectedValuesCreativeHouse3" runat="server" />
                        <div class="footer-data">
                            <asp:PlaceHolder ID="phCreativeHouseEnd" runat="server">
                                <custom:Pager ID="custPagerCreativeHouseEnd" runat="server" OnPageChanged="custPagerCreativeHouseEnd_PageChanged" />
                            </asp:PlaceHolder>
                            <br />
                            <div class="col-sm-2">
                            </div>
                            <div class="col-sm-4" style="vertical-align: top;">
                                توضیحات کنسل کردن فاکتور :
                                <asp:TextBox ID="txtDescriptionCreativeHouse" Style="width: 57%; border: solid 1px gray; border-radius: 5px;" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <asp:LinkButton ID="btnDeleteSelectItemCreativeHouse" CssClass="btn btn-success" runat="server" OnClick="btnDeleteSelectItemCreativeHouse_Click">انصراف فاکتورهای انتخابی برای کنسل کردن  </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelItemCreativeHouse" CssClass="btn btn-success" runat="server" OnClick="btnCancelItemCreativeHouse_Click">کنسل کردن فاکتورهای انتخابی  </asp:LinkButton>
                    </div>
                </asp:Panel>
                <br />
            </div>
        </asp:Panel>
        <br />
        <script>
            function SuccessSubmit(Msg) {
                alert(Msg);
                window.top.window.RefreshPage();
            }

            function fail(Msg) {
                alert(Msg);
            }

        </script>

        <script type="text/javascript">
            //Reference of the GridView. 
            var TargetBaseControl = null;
            var TargetBaseControlHall = null;
            var TargetBaseControlHallCounselling = null;
            var TargetBaseControlPlace = null;
            var TargetBaseControlGarden = null;
            var TargetBaseControlMead = null;
            var TargetBaseControlCreativeHouse = null;

            //Total no of checkboxes in a particular column inside the GridView.
            var CheckBoxes;
            var CheckBoxesHall;
            var CheckBoxesHallCounselling;
            var CheckBoxesPlace;
            var CheckBoxesGarden;
            var CheckBoxesMead;
            var CheckBoxesCreativeHouse;

            //Total no of checked checkboxes in a particular column inside the GridView.
            var CheckedCheckBoxes;
            var CheckedCheckBoxesHall;
            var CheckedCheckBoxesHallCounselling;
            var CheckedCheckBoxesPlace;
            var CheckedCheckBoxesGarden;
            var CheckedCheckBoxesMead;
            var CheckedCheckBoxesCreativeHouse;

            //Array of selected item's Ids.
            var SelectedItems;
            var SelectedItemsHall;
            var SelectedItemsHallCounselling;
            var SelectedItemsPlace;
            var SelectedItemsGarden;
            var SelectedItemsMead;
            var SelectedItemsCreativeHouse;


            //Hidden field that wil contain string of selected item's Ids separated by '|'.
            var SelectedValues;
            var SelectedValuesHall;
            var SelectedValuesHallCounselling;
            var SelectedValuesPlace;
            var SelectedValuesGarden;
            var SelectedValuesMead;
            var SelectedValuesCreativeHouse;

            //Reference of the GridView. 
            var TargetBaseControl2 = null;
            var TargetBaseControlHall2 = null;
            var TargetBaseControlHallCounselling2 = null;
            var TargetBaseControlPlace2 = null;
            var TargetBaseControlGarden2 = null;
            var TargetBaseControlMead2 = null;
            var TargetBaseControlCreativeHouse2 = null;


            //Total no of checkboxes in a particular column inside the GridView.
            var CheckBoxes2;
            var CheckBoxesHall2;
            var CheckBoxesHallCounselling2;
            var CheckBoxesPlace2;
            var CheckBoxesGarden2;
            var CheckBoxesMead2;
            var CheckBoxesCreativeHouse2;

            //Total no of checked checkboxes in a particular column inside the GridView.
            var CheckedCheckBoxes2;
            var CheckedCheckBoxesHall2;
            var CheckedCheckBoxesHallCounselling2;
            var CheckedCheckBoxesPlace2;
            var CheckedCheckBoxesGarden2;
            var CheckedCheckBoxesMead2;
            var CheckedCheckBoxesCreativeHouse2;


            //Array of selected item's Ids.
            var SelectedItems2;
            var SelectedItemsHall2;
            var SelectedItemsHallCounselling2;
            var SelectedItemsPlace2;
            var SelectedItemsGarden2;
            var SelectedItemsMead2;
            var SelectedItemsCreativeHouse2;



            //Hidden field that wil contain string of selected item's Ids separated by '|'.
            var SelectedValues2;
            var SelectedValuesHall2;
            var SelectedValuesHallCounselling2;
            var SelectedValuesPlace2;
            var SelectedValuesGarden2;
            var SelectedValuesMead2;
            var SelectedValuesCreativeHouse2;


            var TargetBaseControl3 = null;
            var TargetBaseControlHall3 = null;
            var TargetBaseControlHallCounselling3 = null;
            var TargetBaseControlPlace3 = null;
            var TargetBaseControlGarden3 = null;
            var TargetBaseControlMead3 = null;
            var TargetBaseControlCreativeHouse3 = null;

            //Total no of checkboxes in a particular column inside the GridView.
            var CheckBoxes3;
            var CheckBoxesHall3;
            var CheckBoxesHallCounselling3;
            var CheckBoxesPlace3;
            var CheckBoxesGarden3;
            var CheckBoxesMead3;
            var CheckBoxesCreativeHouse3;

            //Total no of checked checkboxes in a particular column inside the GridView.
            var CheckedCheckBoxes3;
            var CheckedCheckBoxesHall3;
            var CheckedCheckBoxesHallCounselling3;
            var CheckedCheckBoxesPlace3;
            var CheckedCheckBoxesGarden3;
            var CheckedCheckBoxesMead3;
            var CheckedCheckBoxesCreativeHouse3;

            //Array of selected item's Ids.
            var SelectedItems3;
            var SelectedItemsHall3;
            var SelectedItemsHallCounselling3;
            var SelectedItemsPlace3;
            var SelectedItemsGarden3;
            var SelectedItemsMead3;
            var SelectedItemsCreativeHouse3;

            //Hidden field that wil contain string of selected item's Ids separated by '|'.
            var SelectedValues3;
            var SelectedValuesHall3;
            var SelectedValuesHallCounselling3;
            var SelectedValuesPlace3;
            var SelectedValuesGarden3;
            var SelectedValuesMead3;
            var SelectedValuesCreativeHouse3;


            var TargetBaseControl4 = null;
            //Total no of checkboxes in a particular column inside the GridView.
            var CheckBoxes4;
            //Total no of checked checkboxes in a particular column inside the GridView.
            var CheckedCheckBoxes4;
            //Array of selected item's Ids.
            var SelectedItems4;
            //Hidden field that wil contain string of selected item's Ids separated by '|'.
            var SelectedValues4;

            const removeDuplicates = function (nums) {
                for (let i = nums.length - 1; i >= 0; i--) {
                    for (let j = 0; j < i; j++)
                        if (nums[j] === nums[i]) {
                            nums.splice(i, 1);
                            break;
                        }
                }
            };



            window.onload = function () {
                //Get reference of the GridView. 
                try {
                    TargetBaseControl = document.getElementById('<%= this.grvAllCancel.ClientID %>');

                    TargetBaseControlHall = document.getElementById('<%= this.grdAllCancelHall.ClientID %>');
                    TargetBaseControlHallCounselling = document.getElementById('<%= this.grdAllCancelHallCounselling.ClientID %>');
                    TargetBaseControlPlace = document.getElementById('<%= this.grdPlace.ClientID %>');
                    TargetBaseControlGarden = document.getElementById('<%= this.grdGarden.ClientID %>');
                    TargetBaseControlMead = document.getElementById('<%= this.grdMead.ClientID %>');
                    TargetBaseControlCreativeHouse = document.getElementById('<%= this.grdCreativeHouse.ClientID %>');

                }
                catch (err) {
                    TargetBaseControl = null;
                    TargetBaseControlHall = null;
                    TargetBaseControlHallCounselling = null;
                    TargetBaseControlPlace = null;
                    TargetBaseControlGarden = null;
                    TargetBaseControlMead = null;
                    TargetBaseControlCreativeHouse = null;
                }

                //Get total no of checkboxes in a particular column inside the GridView.
                try {
                    CheckBoxes = parseInt('<%= this.grvAllCancel.Rows.Count %>');
                    CheckBoxesHall = parseInt('<%= this.grdAllCancelHall.Rows.Count %>');
                    CheckBoxesHallCounselling = parseInt('<%= this.grdAllCancelHallCounselling.Rows.Count %>');
                    CheckBoxesPlace = parseInt('<%= this.grdPlace.Rows.Count %>');
                    CheckBoxesGarden = parseInt('<%= this.grdGarden.Rows.Count %>');
                    CheckBoxesMead = parseInt('<%= this.grdMead.Rows.Count %>');
                    CheckBoxesCreativeHouse = parseInt('<%= this.grdCreativeHouse.Rows.Count %>');

                }
                catch (err) {
                    CheckBoxes = 0;
                    CheckBoxesHall = 0;
                    CheckBoxesHallCounselling = 0;
                    CheckBoxesPlace = 0;
                    CheckBoxesGarden = 0;
                    CheckBoxesMead = 0;
                    CheckBoxesCreativeHouse = 0;
                }

                //Get total no of checked checkboxes in a particular column inside the GridView.
                CheckedCheckBoxes = 0;
                CheckedCheckBoxesHall = 0;
                CheckedCheckBoxesHallCounselling = 0;
                CheckedCheckBoxesPlace = 0;
                CheckedCheckBoxesGarden = 0;
                CheckedCheckBoxesMead = 0;
                CheckedCheckBoxesCreativeHouse = 0;



                //Get hidden field that wil contain string of selected item's Ids separated by '|'.
                SelectedValues = document.getElementById('<%= this.hdnFldSelectedValues.ClientID %>');
                SelectedValuesHall = document.getElementById('<%= this.hdnFldSelectedValuesHall.ClientID %>');
                SelectedValuesHallCounselling = document.getElementById('<%= this.hdnFldSelectedValuesHallCounselling.ClientID %>');
                SelectedValuesPlace = document.getElementById('<%= this.hdnFldSelectedValuesPlace.ClientID %>');
                SelectedValuesGarden = document.getElementById('<%= this.hdnFldSelectedValuesGarden.ClientID %>');
                SelectedValuesMead = document.getElementById('<%= this.hdnFldSelectedValuesMead.ClientID %>');
                SelectedValuesCreativeHouse = document.getElementById('<%= this.hdnFldSelectedValuesCreativeHouse.ClientID %>');



                //Get an array of selected item's Ids.
                if (SelectedValues != null) {
                    if (SelectedValues.value == '')
                        SelectedItems = new Array();
                    else
                        SelectedItems = SelectedValues.value.split('|');

                    removeDuplicates(SelectedItems);
                    // alert(SelectedValues.value )
                }
                if (SelectedValuesHall != null) {
                    if (SelectedValuesHall.value == '')
                        SelectedItemsHall = new Array();
                    else
                        SelectedItemsHall = SelectedValuesHall.value.split('|');
                }

                if (SelectedValuesHallCounselling != null) {
                    if (SelectedValuesHallCounselling.value == '')
                        SelectedItemsHallCounselling = new Array();
                    else
                        SelectedItemsHallCounselling = SelectedValuesHallCounselling.value.split('|');
                }

                if (SelectedValuesPlace != null) {
                    if (SelectedValuesPlace.value == '')
                        SelectedItemsPlace = new Array();
                    else
                        SelectedItemsPlace = SelectedValuesPlace.value.split('|');
                }

                if (SelectedValuesGarden != null) {
                    if (SelectedValuesGarden.value == '')
                        SelectedItemsGarden = new Array();
                    else
                        SelectedItemsGarden = SelectedValuesGarden.value.split('|');
                }

                if (SelectedValuesMead != null) {
                    if (SelectedValuesMead.value == '')
                        SelectedItemsMead = new Array();
                    else
                        SelectedItemsMead = SelectedValuesMead.value.split('|');
                }
                if (SelectedValuesCreativeHouse != null) {
                    if (SelectedValuesCreativeHouse.value == '')
                        SelectedItemsCreativeHouse = new Array();
                    else
                        SelectedItemsCreativeHouse = SelectedValuesCreativeHouse.value.split('|');
                }

                //Restore selected CheckBoxes' states.
                if (TargetBaseControl != null)
                    RestoreState();

                if (TargetBaseControlHall != null)
                    RestoreStateHall();

                if (TargetBaseControlHallCounselling != null)
                    RestoreStateHallCounselling();

                if (TargetBaseControlPlace != null)
                    RestoreStatePlace();

                if (TargetBaseControlGarden != null)
                    RestoreStateGarden();

                if (TargetBaseControlMead != null)
                    RestoreStateMead();

                if (TargetBaseControlCreativeHouse != null)
                    RestoreStateCreativeHouse();
                //Get reference of the GridView. /////////////////////////////////////////////////////////////////////////////////////////////////////
                try {
                    TargetBaseControl2 = document.getElementById('<%= this.grdEnd.ClientID %>');
                }
                catch (err) {
                    TargetBaseControl2 = null;
                }

                try {
                    TargetBaseControlHall2 = document.getElementById('<%= this.grdEndHall.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlHall2 = null;
                }

                try {
                    TargetBaseControlHallCounselling2 = document.getElementById('<%= this.grdEndHallCounselling.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlHallCounselling2 = null;
                }

                try {
                    TargetBaseControlPlace2 = document.getElementById('<%= this.grdEndPlace.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlPlace2 = null;
                }

                try {
                    TargetBaseControlGarden2 = document.getElementById('<%= this.grdEndGarden.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlGarden2 = null;
                }
                try {
                    TargetBaseControlMead2 = document.getElementById('<%= this.grdEndMead.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlMead2 = null;
                }
                try {
                    TargetBaseControlCreativeHouse2 = document.getElementById('<%= this.grdEndCreativeHouse.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlCreativeHouse2 = null;
                }
                //Get total no of checkboxes in a particular column inside the GridView.
                try {
                    CheckBoxes2 = parseInt('<%= this.grdEnd.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxes2 = 0;
                }


                try {
                    CheckBoxesHall2 = parseInt('<%= this.grdEndHall.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxesHall2 = 0;
                }

                try {
                    CheckBoxesHallCounselling2 = parseInt('<%= this.grdEndHallCounselling.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxesHallCounselling2 = 0;
                }

                try {
                    CheckBoxesPlace2 = parseInt('<%= this.grdEndPlace.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxesPlace2 = 0;
                }

                try {
                    CheckBoxesGarden2 = parseInt('<%= this.grdEndGarden.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxesGarden2 = 0;
                }

                try {
                    CheckBoxesMead2 = parseInt('<%= this.grdEndMead.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxesMead2 = 0;
                }
                try {
                    CheckBoxesCreativeHouse2 = parseInt('<%= this.grdEndCreativeHouse.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxesCreativeHouse2 = 0;
                }
                //Get total no of checked checkboxes in a particular column inside the GridView.
                CheckedCheckBoxes2 = 0;
                CheckedCheckBoxesHall2 = 0;
                CheckedCheckBoxesHallCounselling2 = 0;
                CheckedCheckBoxesPlace2 = 0;
                CheckedCheckBoxesGarden2 = 0;
                CheckedCheckBoxesMead2 = 0;
                CheckedCheckBoxesCreativeHouse2 = 0;

                //Get hidden field that wil contain string of selected item's Ids separated by '|'.
                SelectedValues2 = document.getElementById('<%= this.hdnFldSelectedValues2.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValues2 != null) {
                    if (SelectedValues2.value == '')
                        SelectedItems2 = new Array();
                    else
                        SelectedItems2 = SelectedValues2.value.split('|');
                }


                SelectedValuesHall2 = document.getElementById('<%= this.hdnFldSelectedValuesHall2.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesHall2 != null) {
                    if (SelectedValuesHall2.value == '')
                        SelectedItemsHall2 = new Array();
                    else
                        SelectedItemsHall2 = SelectedValuesHall2.value.split('|');
                }

                SelectedValuesHallCounselling2 = document.getElementById('<%= this.hdnFldSelectedValuesHallCounselling2.ClientID %>');///////////////////////////////////////////////////////////

                //Get an array of selected item's Ids.
                if (SelectedValuesHallCounselling2 != null) {
                    if (SelectedValuesHallCounselling2.value == '')
                        SelectedItemsHallCounselling2 = new Array();
                    else
                        SelectedItemsHallCounselling2 = SelectedValuesHallCounselling2.value.split('|');
                }


                SelectedValuesPlace2 = document.getElementById('<%= this.hdnFldSelectedValuesPlace2.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesPlace2 != null) {
                    if (SelectedValuesPlace2.value == '')
                        SelectedItemsPlace2 = new Array();
                    else
                        SelectedItemsPlace2 = SelectedValuesPlace2.value.split('|');
                }

                SelectedValuesMead2 = document.getElementById('<%= this.hdnFldSelectedValuesMead2.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesCreativeHouse2 != null) {
                    if (SelectedValuesMead2.value == '')
                        SelectedItemsMead2 = new Array();
                    else
                        SelectedItemsMead2 = SelectedValuesMead2.value.split('|');
                }

                SelectedValuesCreativeHouse2 = document.getElementById('<%= this.hdnFldSelectedValuesCreativeHouse2.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesCreativeHouse2 != null) {
                    if (SelectedValuesCreativeHouse2.value == '')
                        SelectedItemsCreativeHouse2 = new Array();
                    else
                        SelectedItemsCreativeHouse2 = SelectedValuesCreativeHouse2.value.split('|');
                }

                //Restore selected CheckBoxes' states.
                if (TargetBaseControl2 != null)
                    RestoreState2();



                //Get reference of the GridView. 
                try {
                    TargetBaseControl3 = document.getElementById('<%= this.grdEnd.ClientID %>');
                }
                catch (err) {
                    TargetBaseControl3 = null;
                }

                try {
                    TargetBaseControlHall3 = document.getElementById('<%= this.grdEndHall.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlHall3 = null;
                }


                try {
                    TargetBaseControlHallCounselling3 = document.getElementById('<%= this.grdEndHallCounselling.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlHallCounselling3 = null;
                }

                try {
                    TargetBaseControlPlace3 = document.getElementById('<%= this.grdEndPlace.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlPlace3 = null;
                }

                try {
                    TargetBaseControlGarden3 = document.getElementById('<%= this.grdEndGarden.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlGarden3 = null;
                }
                try {
                    TargetBaseControlMead3 = document.getElementById('<%= this.grdEndMead.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlMead3 = null;
                }

                try {
                    TargetBaseControlCreativeHouse3 = document.getElementById('<%= this.grdEndCreativeHouse.ClientID %>');
                }
                catch (err) {
                    TargetBaseControlCreativeHouse3 = null;
                }

                //Get total no of checkboxes in a particular column inside the GridView.
                try {
                    CheckBoxes3 = parseInt('<%= this.grdEnd.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxes3 = 0;
                }

                //Get total no of checked checkboxes in a particular column inside the GridView.
                CheckedCheckBoxes3 = 0;
                CheckedCheckBoxesHall3 = 0;
                CheckedCheckBoxesPlace3 = 0;
                CheckedCheckBoxesGarden3 = 0;
                CheckedCheckBoxesMead3 = 0;
                CheckedCheckBoxesCreativeHouse3 = 0;


                //Get hidden field that wil contain string of selected item's Ids separated by '|'.
                SelectedValues3 = document.getElementById('<%= this.hdnFldSelectedValues3.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValues3 != null) {
                    if (SelectedValues3.value == '')
                        SelectedItems3 = new Array();
                    else
                        SelectedItems3 = SelectedValues3.value.split('|');
                }

                SelectedValuesHall3 = document.getElementById('<%= this.hdnFldSelectedValuesHall3.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesHall3 != null) {
                    if (SelectedValuesHall3.value == '')
                        SelectedItemsHall3 = new Array();
                    else
                        SelectedItemsHall3 = SelectedValuesHall3.value.split('|');
                }

                SelectedValuesPlace3 = document.getElementById('<%= this.hdnFldSelectedValuesPlace3.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesPlace3 != null) {
                    if (SelectedValuesPlace3.value == '')
                        SelectedItemsPlace3 = new Array();
                    else
                        SelectedItemsPlace3 = SelectedValuesPlace3.value.split('|');
                }

                SelectedValuesGarden3 = document.getElementById('<%= this.hdnFldSelectedValuesGarden3.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesGarden3 != null) {
                    if (SelectedValuesGarden3.value == '')
                        SelectedItemsGarden3 = new Array();
                    else
                        SelectedItemsGarden3 = SelectedValuesGarden3.value.split('|');
                }

                SelectedValuesMead3 = document.getElementById('<%= this.hdnFldSelectedValuesMead3.ClientID %>');

                if (SelectedValuesMead3 != null) {
                    if (SelectedValuesMead3.value == '')
                        SelectedItemsMead3 = new Array();
                    else
                        SelectedItemsMead3 = SelectedValuesMead3.value.split('|');
                }

                SelectedValuesCreativeHouse3 = document.getElementById('<%= this.hdnFldSelectedValuesCreativeHouse3.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValuesCreativeHouse3 != null) {
                    if (SelectedValuesCreativeHouse3.value == '')
                        SelectedItemsCreativeHouse3 = new Array();
                    else
                        SelectedItemsCreativeHouse3 = SelectedValuesCreativeHouse3.value.split('|');
                }



                //Restore selected CheckBoxes' states.
                if (TargetBaseControl3 != null)
                    RestoreState3();

                if (TargetBaseControlHall3 != null)
                    RestoreStateHall3();

                if (TargetBaseControlPlace3 != null)
                    RestoreStatePlace3();

                if (TargetBaseControlGarden3 != null)
                    RestoreStateGarden3();

                if (TargetBaseControlMead3 != null)
                    RestoreStateMead3();

                if (TargetBaseControlCreativeHouse3 != null)
                    RestoreStateCreativeHouse3();

                //Get reference of the GridView. 
                try {
                    TargetBaseControl4 = document.getElementById('<%= this.grvAllCancel.ClientID %>');
                }
                catch (err) {
                    TargetBaseControl4 = null;
                }

                //Get total no of checkboxes in a particular column inside the GridView.
                try {
                    CheckBoxes4 = parseInt('<%= this.grvAllCancel.Rows.Count %>');
                }
                catch (err) {
                    CheckBoxes4 = 0;
                }

                //Get total no of checked checkboxes in a particular column inside the GridView.
                CheckedCheckBoxes4 = 0;

                //Get hidden field that wil contain string of selected item's Ids separated by '|'.
                SelectedValues4 = document.getElementById('<%= this.hfnChairList.ClientID %>');

                //Get an array of selected item's Ids.
                if (SelectedValues4 != null) {
                    if (SelectedValues4.value == '')
                        SelectedItems4 = new Array();
                    else
                        SelectedItems4 = SelectedValues4.value.split('|');
                }
                //Restore selected CheckBoxes' states.
                //if (TargetBaseControl4 != null)/////////////////////////////////////////////////////////
                // RestoreState4();



            }

            function HeaderClick(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItems.push(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                        else
                            DeleteItem(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                    }


                //Update Selected Values. 
                SelectedValues.value = SelectedItems.join('|');

                //Reset Counter
                CheckedCheckBoxes = CheckBox.checked ? CheckBoxes : 0;
            }
            function HeaderClickHall(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHall.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsHall.push(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                        else
                            DeleteItemHall(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                    }


                //Update Selected Values. 
                SelectedValuesHall.value = SelectedItemsHall.join('|');

                //Reset Counter
                CheckedCheckBoxesHall = CheckBox.checked ? CheckBoxesHall : 0;
            }
            function HeaderClickHallCounselling(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHallCounselling.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsHallCounselling.push(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                        else
                            DeleteItemHallCounselling(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                    }


                //Update Selected Values. 
                SelectedValuesHallCounselling.value = SelectedItemsHallCounselling.join('|');

                //Reset Counter
                CheckedCheckBoxesHallCounselling = CheckBox.checked ? CheckBoxesHallCounselling : 0;
            }
            function HeaderClickPlace(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlPlace.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsPlace.push(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                        else
                            DeleteItemPlace(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                    }


                //Update Selected Values. 
                SelectedValuesPlace.value = SelectedItemsPlace.join('|');

                //Reset Counter
                CheckedCheckBoxesPlace = CheckBox.checked ? CheckBoxesPlace : 0;
            }
            function HeaderClickGarden(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlGarden.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsGarden.push(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                        else
                            DeleteItemGarden(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                    }


                //Update Selected Values. 
                SelectedValuesGarden.value = SelectedItemsGarden.join('|');

                //Reset Counter
                CheckedCheckBoxesGarden = CheckBox.checked ? CheckBoxesGarden : 0;
            }
            function HeaderClickMead(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlMead.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsMead.push(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                        else
                            DeleteItemMead(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                    }


                //Update Selected Values. 
                SelectedValuesMead.value = SelectedItemsMead.join('|');

                //Reset Counter
                CheckedCheckBoxesMead = CheckBox.checked ? CheckBoxesMead : 0;
            }
            function HeaderClickCreativeHouse(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlCreativeHouse.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsCreativeHouse.push(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                        else
                            DeleteItemCreativeHouse(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value);
                    }


                //Update Selected Values. 
                SelectedValuesCreativeHouse.value = SelectedItemsCreativeHouse.join('|');

                //Reset Counter
                CheckedCheckBoxesCreativeHouse = CheckBox.checked ? CheckBoxesMead : 0;
            }

            function ChildClick(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxes < CheckBoxes)
                    CheckedCheckBoxes++;
                else if (CheckedCheckBoxes > 0)
                    CheckedCheckBoxes--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxes < CheckBoxes)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxes == CheckBoxes)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItems.push(Id);
                else
                    DeleteItem(Id);

                //Update Selected Values. 
                SelectedValues.value = SelectedItems.join('|');
            }
            function ChildClickHall(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesHall < CheckBoxesHall)
                    CheckedCheckBoxesHall++;
                else if (CheckedCheckBoxesHall > 0)
                    CheckedCheckBoxesHall--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHall < CheckBoxesHall)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHall == CheckBoxesHall)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsHall.push(Id);
                else
                    DeleteItemHall(Id);

                //Update Selected Values. 
                SelectedValuesHall.value = SelectedItemsHall.join('|');
            }
            function ChildClickHallCounselling(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesHallCounselling < CheckBoxesHallCounselling)
                    CheckedCheckBoxesHallCounselling++;
                else if (CheckedCheckBoxesHallCounselling > 0)
                    CheckedCheckBoxesHallCounselling--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHallCounselling < CheckBoxesHallCounselling)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHallCounselling == CheckBoxesHallCounselling)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsHallCounselling.push(Id);
                else
                    DeleteItemHallCounselling(Id);

                //Update Selected Values. 
                SelectedValuesHallCounselling.value = SelectedItemsHallCounselling.join('|');
            }
            function ChildClickPlace(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesPlace < CheckBoxesPlace)
                    CheckedCheckBoxesPlace++;
                else if (CheckedCheckBoxesPlace > 0)
                    CheckedCheckBoxesPlace--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesPlace < CheckBoxesPlace)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesPlace == CheckBoxesPlace)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsPlace.push(Id);
                else
                    DeleteItemPlace(Id);

                //Update Selected Values. 
                SelectedValuesPlace.value = SelectedItemsPlace.join('|');
            }
            function ChildClickGarden(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesGarden < CheckBoxesGarden)
                    CheckedCheckBoxesGarden++;
                else if (CheckedCheckBoxesGarden > 0)
                    CheckedCheckBoxesGarden--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesGarden < CheckBoxesGarden)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesGarden == CheckBoxesGarden)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsGarden.push(Id);
                else
                    DeleteItemGarden(Id);

                //Update Selected Values. 
                SelectedValuesGarden.value = SelectedItemsGarden.join('|');
            }
            function ChildClickMead(CheckBox, HCheckBox, Id) {

                ////Modifiy Counter;
                if (CheckBox.checked && CheckedCheckBoxesMead < CheckBoxesMead)
                    CheckedCheckBoxesMead++;
                else if (CheckedCheckBoxesMead > 0)
                    CheckedCheckBoxesMead--;

                ////Change state of the header CheckBox.
                if (CheckedCheckBoxesMead < CheckBoxesMead)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesMead == CheckBoxesMead)
                    HCheckBox.checked = true;


                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsMead.push(Id);
                else
                    DeleteItemMead(Id);

                //Update Selected Values. 
                SelectedValuesMead.value = SelectedItemsMead.join('|');
            }
            function ChildClickCreativeHouse(CheckBox, HCheckBox, Id) {

                ////Modifiy Counter;
                if (CheckBox.checked && CheckedCheckBoxesCreativeHouse < CheckBoxesCreativeHouse)
                    CheckedCheckBoxesCreativeHouse++;
                else if (CheckedCheckBoxesCreativeHouse > 0)
                    CheckedCheckBoxesCreativeHouse--;

                ////Change state of the header CheckBox.
                if (CheckedCheckBoxesCreativeHouse < CheckBoxesCreativeHouse)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesCreativeHouse == CheckBoxesCreativeHouse)
                    HCheckBox.checked = true;


                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsCreativeHouse.push(Id);
                else
                    DeleteItemCreativeHouse(Id);

                //Update Selected Values. 
                SelectedValuesCreativeHouse.value = SelectedItemsCreativeHouse.join('|');
            }

            function RestoreState() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0)
                        if (IsItemExists(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxes++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxes < CheckBoxes)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxes == CheckBoxes)
                    HCheckBox.checked = true;
            }
            function RestoreStateHall() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHall.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0)
                        if (IsItemExistsHall(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesHall++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHall < CheckBoxesHall)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHall == CheckBoxesHall)
                    HCheckBox.checked = true;
            }
            function RestoreStateHallCounselling() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHallCounselling.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0)
                        if (IsItemExistsHallCounselling(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesHallCounselling++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHallCounselling < CheckBoxesHallCounselling)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHallCounselling == CheckBoxesHallCounselling)
                    HCheckBox.checked = true;
            }
            function RestoreStatePlace() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlPlace.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0)
                        if (IsItemExistsPlace(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesPlace++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesPlace < CheckBoxesPlace)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesPlace == CheckBoxesPlace)
                    HCheckBox.checked = true;
            }
            function RestoreStateGarden() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlGarden.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0)
                        if (IsItemExistsGarden(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesGarden++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesGarden < CheckBoxesGarden)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesGarden == CheckBoxesGarden)
                    HCheckBox.checked = true;
            }
            function RestoreStateMead() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlMead.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0)
                        if (IsItemExistsMead(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesMead++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesMead < CheckBoxesMead)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesMead == CheckBoxesMead)
                    HCheckBox.checked = true;
            }
            function RestoreStateCreativeHouse() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlCreativeHouse.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete', 0) >= 0)
                        if (IsItemExistsCreativeHouse(document.getElementById(Inputs[n].id.replace('chbDelete', 'hdnFldId')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesCreativeHouse++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesCreativeHouse < CheckBoxesCreativeHouse)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesCreativeHouse == CheckBoxesCreativeHouse)
                    HCheckBox.checked = true;
            }


            function DeleteItem(Text) {
                var n = IsItemExists(Text);
                if (n > -1)
                    SelectedItems.splice(n, 1);
            }
            function DeleteItemHall(Text) {
                var n = IsItemExistsHall(Text);
                if (n > -1)
                    SelectedItemsHall.splice(n, 1);
            }
            function DeleteItemHallCounselling(Text) {
                var n = IsItemExistsHallCounselling(Text);
                if (n > -1)
                    SelectedItemsHallCounselling.splice(n, 1);
            }
            function DeleteItemPlace(Text) {
                var n = IsItemExistsPlace(Text);
                if (n > -1)
                    SelectedItemsPlace.splice(n, 1);
            }
            function DeleteItemGarden(Text) {
                var n = IsItemExistsGarden(Text);
                if (n > -1)
                    SelectedItemsGarden.splice(n, 1);
            }
            function DeleteItemMead(Text) {
                var n = IsItemExistsMead(Text);
                if (n > -1)
                    SelectedItemsMead.splice(n, 1);
            }
            function DeleteItemCreativeHouse(Text) {
                var n = IsItemExistsCreativeHouse(Text);
                if (n > -1)
                    SelectedItemsCreativeHouse.splice(n, 1);
            }

            function IsItemExists(Text) {
                for (var n = 0; n < SelectedItems.length; ++n)
                    if (SelectedItems[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsHall(Text) {
                for (var n = 0; n < SelectedItemsHall.length; ++n)
                    if (SelectedItemsHall[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsHallCounselling(Text) {
                for (var n = 0; n < SelectedItemsHallCounselling.length; ++n)
                    if (SelectedItemsHallCounselling[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsPlace(Text) {
                for (var n = 0; n < SelectedItemsPlace.length; ++n)
                    if (SelectedItemsPlace[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsGarden(Text) {
                for (var n = 0; n < SelectedItemsGarden.length; ++n)
                    if (SelectedItemsGarden[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsMead(Text) {
                for (var n = 0; n < SelectedItemsMead.length; ++n)
                    if (SelectedItemsMead[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsCreativeHouse(Text) {
                for (var n = 0; n < SelectedItemsCreativeHouse.length; ++n)
                    if (SelectedItemsCreativeHouse[n] == Text)
                        return n;

                return -1;
            }


            function HeaderClick2(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl2.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete2', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItems2.push(document.getElementById(Inputs[n].id.replace('chbDelete2', 'hdnFldId2')).value);
                        else
                            DeleteItem2(document.getElementById(Inputs[n].id.replace('chbDelete2', 'hdnFldId2')).value);
                    }

                //Update Selected Values. 
                SelectedValues2.value = SelectedItems2.join('|');

                //Reset Counter
                CheckedCheckBoxes2 = CheckBox.checked ? CheckBoxes2 : 0;
            }
            function HeaderClickHall2(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHall2.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDeleteHall2', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsHall2.push(document.getElementById(Inputs[n].id.replace('chbDeleteHall2', 'hdnFldIdHall2')).value);
                        else
                            DeleteItemHall2(document.getElementById(Inputs[n].id.replace('chbDeleteHall2', 'hdnFldIdHall2')).value);
                    }

                //Update Selected Values. 
                SelectedValuesHall2.value = SelectedItemsHall2.join('|');

                //Reset Counter
                CheckedCheckBoxesHall2 = CheckBox.checked ? CheckBoxesHall2 : 0;
            }
            function HeaderClickHallCounselling2(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHallCounselling2.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDeleteHall2', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsHallCounselling2.push(document.getElementById(Inputs[n].id.replace('chbDeleteHall2', 'hdnFldIdHall2')).value);
                        else
                            DeleteItemHallCounselling2(document.getElementById(Inputs[n].id.replace('chbDeleteHall2', 'hdnFldIdHall2')).value);
                    }

                //Update Selected Values. 
                SelectedValuesHallCounselling2.value = SelectedItemsHallCounselling2.join('|');

                //Reset Counter
                CheckedCheckBoxesHallCounselling2 = CheckBox.checked ? CheckBoxesHallCounselling2 : 0;
            }
            function HeaderClickPlace2(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlPlace2.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDeletePlace2', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsPlace2.push(document.getElementById(Inputs[n].id.replace('chbDeletePlace2', 'hdnFldIdPlace2')).value);
                        else
                            DeleteItemPlace2(document.getElementById(Inputs[n].id.replace('chbDeletePlace2', 'hdnFldIdPlace2')).value);
                    }

                //Update Selected Values. 
                SelectedValuesPlace2.value = SelectedItemsPlace2.join('|');

                //Reset Counter
                CheckedCheckBoxesPlace2 = CheckBox.checked ? CheckBoxesPlace2 : 0;
            }
            function HeaderClickGarden2(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlGarden2.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDeleteGarden2', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsGarden2.push(document.getElementById(Inputs[n].id.replace('chbDeleteGarden2', 'hdnFldIdGarden2')).value);
                        else
                            DeleteItemGarden2(document.getElementById(Inputs[n].id.replace('chbDeleteGarden2', 'hdnFldIdGarden2')).value);
                    }

                //Update Selected Values. 
                SelectedValuesGarden2.value = SelectedItemsGarden2.join('|');

                //Reset Counter
                CheckedCheckBoxesGarden2 = CheckBox.checked ? CheckBoxesGarden2 : 0;
            }
            function HeaderClickMead2(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlMead2.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDeleteMead2', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsMead2.push(document.getElementById(Inputs[n].id.replace('chbDeleteMead2', 'hdnFldIdMead2')).value);
                        else
                            DeleteItemMead2(document.getElementById(Inputs[n].id.replace('chbDeleteMead2', 'hdnFldIdMead2')).value);
                    }

                //Update Selected Values. 
                SelectedValuesMead2.value = SelectedItemsMead2.join('|');

                //Reset Counter
                CheckedCheckBoxesMead2 = CheckBox.checked ? CheckBoxesMead2 : 0;
            }
            function HeaderClickCreativeHouse2(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlCreativeHouse2.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDeleteCreativeHouse2', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsCreativeHouse2.push(document.getElementById(Inputs[n].id.replace('chbDeleteCreativeHouse2', 'hdnFldIdCreativeHouse2')).value);
                        else
                            DeleteItemCreativeHouse2(document.getElementById(Inputs[n].id.replace('chbDeleteCreativeHouse2', 'hdnFldIdCreativeHouse2')).value);
                    }

                //Update Selected Values. 
                SelectedValuesCreativeHouse2.value = SelectedItemsCreativeHouse2.join('|');

                //Reset Counter
                CheckedCheckBoxesCreativeHouse2 = CheckBox.checked ? CheckBoxesMead2 : 0;
            }

            function ChildClick2(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxes2 < CheckBoxes2)
                    CheckedCheckBoxes2++;
                else if (CheckedCheckBoxes2 > 0)
                    CheckedCheckBoxes2--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxes2 < CheckBoxes2)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxes2 == CheckBoxes2)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItems2.push(Id);
                else
                    DeleteItem2(Id);

                //Update Selected Values. 
                SelectedValues2.value = SelectedItems2.join('|');
            }
            function ChildClickHall2(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesHall2 < CheckBoxesHall2)
                    CheckedCheckBoxesHall2++;
                else if (CheckedCheckBoxesHall2 > 0)
                    CheckedCheckBoxesHall2--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHall2 < CheckBoxesHall2)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHall2 == CheckBoxesHall2)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsHall2.push(Id);
                else
                    DeleteItemHall2(Id);

                //Update Selected Values. 
                SelectedValuesHall2.value = SelectedItemsHall2.join('|');
            }
            function ChildClickHallCounselling2(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesHallCounselling2 < CheckBoxesHallCounselling2)
                    CheckedCheckBoxesHallCounselling2++;
                else if (CheckedCheckBoxesHallCounselling2 > 0)
                    CheckedCheckBoxesHallCounselling2--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHallCounselling2 < CheckBoxesHallCounselling2)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHallCounselling2 == CheckBoxesHallCounselling2)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsHallCounselling2.push(Id);
                else
                    DeleteItemHallCounselling2(Id);

                //Update Selected Values. 
                SelectedValuesHallCounselling2.value = SelectedItemsHallCounselling2.join('|');
            }
            function ChildClickPlace2(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesPlace2 < CheckBoxesPlace2)
                    CheckedCheckBoxesPlace2++;
                else if (CheckedCheckBoxesPlace2 > 0)
                    CheckedCheckBoxesPlace2--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesPlace2 < CheckBoxesPlace2)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesPlace2 == CheckBoxesPlace2)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsPlace2.push(Id);
                else
                    DeleteItemPlace2(Id);

                //Update Selected Values. 
                SelectedValuesPlace2.value = SelectedItemsPlace2.join('|');
            }
            function ChildClickGarden2(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesGarden2 < CheckBoxesGarden2)
                    CheckedCheckBoxesGarden2++;
                else if (CheckedCheckBoxesGarden2 > 0)
                    CheckedCheckBoxesGarden2--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesGarden2 < CheckBoxesGarden2)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesGarden2 == CheckBoxesGarden2)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsGarden2.push(Id);
                else
                    DeleteItemGarden2(Id);

                //Update Selected Values. 
                SelectedValuesGarden2.value = SelectedItemsGarden2.join('|');
            }
            function ChildClickMead2(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesMead2 < CheckBoxesMead2)
                    CheckedCheckBoxesMead2++;
                else if (CheckedCheckBoxesMead2 > 0)
                    CheckedCheckBoxesMead2--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesMead2 < CheckBoxesMead2)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesMead2 == CheckBoxesMead2)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsMead2.push(Id);
                else
                    DeleteItemMead2(Id);

                //Update Selected Values. 
                SelectedValuesMead2.value = SelectedItemsMead2.join('|');
            }

            function RestoreState2() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl2.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)


                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbDelete2', 0) >= 0)
                        if (IsItemExists2(document.getElementById(Inputs[n].id.replace('chbDelete2', 'hdnFldId2')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxes2++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbSelectAll2', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxes2 < CheckBoxes2)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxes2 == CheckBoxes2)
                    HCheckBox.checked = true;
            }

            function DeleteItem2(Text) {
                var n = IsItemExists2(Text);
                if (n > -1)
                    SelectedItems2.splice(n, 1);
            }
            function DeleteItemHall2(Text) {
                var n = IsItemExistsHall2(Text);
                if (n > -1)
                    SelectedItemsHall2.splice(n, 1);
            }
            function DeleteItemHallCounselling2(Text) {
                var n = IsItemExistsHallCounselling2(Text);
                if (n > -1)
                    SelectedItemsHallCounselling2.splice(n, 1);
            }
            function DeleteItemPlace2(Text) {
                var n = IsItemExistsPlace2(Text);
                if (n > -1)
                    SelectedItemsPlace2.splice(n, 1);
            }
            function DeleteItemGarden2(Text) {
                var n = IsItemExistsGarden2(Text);
                if (n > -1)
                    SelectedItemsGarden2.splice(n, 1);
            }
            function DeleteItemMead2(Text) {
                var n = IsItemExistsMead2(Text);
                if (n > -1)
                    SelectedItemsMead2.splice(n, 1);
            }
            function DeleteItemCreativeHouse2(Text) {
                var n = IsItemExistsCreativeHouse2(Text);
                if (n > -1)
                    SelectedItemsCreativeHouse2.splice(n, 1);
            }


            function IsItemExists2(Text) {
                for (var n = 0; n < SelectedItems2.length; ++n)
                    if (SelectedItems2[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsHall2(Text) {
                for (var n = 0; n < SelectedItemsHall2.length; ++n)
                    if (SelectedItemsHall2[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsHallCounselling2(Text) {
                for (var n = 0; n < SelectedItemsHallCounselling2.length; ++n)
                    if (SelectedItemsHallCounselling2[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsPlace2(Text) {
                for (var n = 0; n < SelectedItemsPlace2.length; ++n)
                    if (SelectedItemsPlace2[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsGarden2(Text) {
                for (var n = 0; n < SelectedItemsGarden2.length; ++n)
                    if (SelectedItemsGarden2[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsMead2(Text) {
                for (var n = 0; n < SelectedItemsMead2.length; ++n)
                    if (SelectedItemsMead2[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsCreativeHouse2(Text) {
                for (var n = 0; n < SelectedItemsCreativeHouse2.length; ++n)
                    if (SelectedItemsCreativeHouse2[n] == Text)
                        return n;

                return -1;
            }


            function HeaderClick3(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl3.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrun', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItems3.push(document.getElementById(Inputs[n].id.replace('chbRetrun', 'hdnFldId3')).value);
                        else
                            DeleteItem3(document.getElementById(Inputs[n].id.replace('chbRetrun', 'hdnFldId3')).value);
                    }

                //Update Selected Values. 
                SelectedValues3.value = SelectedItems3.join('|');

                //Reset Counter
                CheckedCheckBoxes3 = CheckBox.checked ? CheckBoxes3 : 0;

            }
            function HeaderClickHall3(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHall3.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunHall', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsHall3.push(document.getElementById(Inputs[n].id.replace('chbRetrunHall', 'hdnFldId3Hall')).value);
                        else
                            DeleteItemHall3(document.getElementById(Inputs[n].id.replace('chbRetrunHall', 'hdnFldId3Hall')).value);
                    }

                //Update Selected Values. 
                SelectedValuesHall3.value = SelectedItemsHall3.join('|');

                //Reset Counter
                CheckedCheckBoxesHall3 = CheckBox.checked ? CheckBoxesHall3 : 0;

            }
            function HeaderClickHallCounselling3(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHallCounselling3.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunHall', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsHallCounselling3.push(document.getElementById(Inputs[n].id.replace('chbRetrunHall', 'hdnFldId3Hall')).value);
                        else
                            DeleteItemHallCounselling3(document.getElementById(Inputs[n].id.replace('chbRetrunHall', 'hdnFldId3Hall')).value);
                    }

                //Update Selected Values. 
                SelectedValuesHallCounselling3.value = SelectedItemsHallCounselling3.join('|');

                //Reset Counter
                CheckedCheckBoxesHallCounselling3 = CheckBox.checked ? CheckBoxesHallCounselling3 : 0;

            }
            function HeaderClickPlace3(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlPlace3.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunPlace', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsPlace3.push(document.getElementById(Inputs[n].id.replace('chbRetrunPlace', 'hdnFldId3Place')).value);
                        else
                            DeleteItemPlace3(document.getElementById(Inputs[n].id.replace('chbRetrunPlace', 'hdnFldId3Place')).value);
                    }

                //Update Selected Values. 
                SelectedValuesPlace3.value = SelectedItemsPlace3.join('|');

                //Reset Counter
                CheckedCheckBoxesPlace3 = CheckBox.checked ? CheckBoxesPlace3 : 0;

            }
            function HeaderClickGarden3(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlGarden3.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunGarden', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsGarden3.push(document.getElementById(Inputs[n].id.replace('chbRetrunGarden', 'hdnFldId3Garden')).value);
                        else
                            DeleteItemGarden3(document.getElementById(Inputs[n].id.replace('chbRetrunGarden', 'hdnFldId3Garden')).value);
                    }

                //Update Selected Values. 
                SelectedValuesGarden3.value = SelectedItemsGarden3.join('|');

                //Reset Counter
                CheckedCheckBoxesGarden3 = CheckBox.checked ? CheckBoxesGarden3 : 0;

            }
            function HeaderClickMead3(CheckBox) {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlMead3.getElementsByTagName('input');

                //Checked/Unchecked all the checkBoxes in side the GridView & modify selected items array.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunMead', 0) >= 0) {
                        Inputs[n].checked = CheckBox.checked;
                        if (CheckBox.checked)
                            SelectedItemsMead3.push(document.getElementById(Inputs[n].id.replace('chbRetrunMead', 'hdnFldId3Mead')).value);
                        else
                            DeleteItemMead3(document.getElementById(Inputs[n].id.replace('chbRetrunMead', 'hdnFldId3Mead')).value);
                    }

                //Update Selected Values. 
                SelectedValuesMead3.value = SelectedItemsMead3.join('|');

                //Reset Counter
                CheckedCheckBoxesMead3 = CheckBox.checked ? CheckBoxesMead3 : 0;

            }

            function ChildClick3(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxes3 < CheckBoxes3)
                    CheckedCheckBoxes3++;
                else if (CheckedCheckBoxes3 > 0)
                    CheckedCheckBoxes3--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxes3 < CheckBoxes3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxes3 == CheckBoxes3)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItems3.push(Id);
                else
                    DeleteItem3(Id);

                //Update Selected Values. 
                SelectedValues3.value = SelectedItems3.join('|');
            }
            function ChildClickHall3(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesHall3 < CheckBoxesHall3)
                    CheckedCheckBoxesHall3++;
                else if (CheckedCheckBoxesHall3 > 0)
                    CheckedCheckBoxesHall3--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHall3 < CheckBoxesHall3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHall3 == CheckBoxesHall3)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsHall3.push(Id);
                else
                    DeleteItemHall3(Id);

                //Update Selected Values. 
                SelectedValuesHall3.value = SelectedItemsHall3.join('|');
            }
            function ChildClickHallCounselling3(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesHallCounselling3 < CheckBoxesHallCounselling3)
                    CheckedCheckBoxesHallCounselling3++;
                else if (CheckedCheckBoxesHallCounselling3 > 0)
                    CheckedCheckBoxesHallCounselling3--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHallCounselling3 < CheckBoxesHallCounselling3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHallCounselling3 == CheckBoxesHallCounselling3)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsHallCounselling3.push(Id);
                else
                    DeleteItemHallCounselling3(Id);

                //Update Selected Values. 
                SelectedValuesHallCounselling3.value = SelectedItemsHallCounselling3.join('|');
            }
            function ChildClickPlace3(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesPlace3 < CheckBoxesPlace3)
                    CheckedCheckBoxesPlace3++;
                else if (CheckedCheckBoxesPlace3 > 0)
                    CheckedCheckBoxesPlace3--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesPlace3 < CheckBoxesPlace3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesPlace3 == CheckBoxesPlace3)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsPlace3.push(Id);
                else
                    DeleteItemPlace3(Id);

                //Update Selected Values. 
                SelectedValuesPlace3.value = SelectedItemsPlace3.join('|');
            }
            function ChildClickGarden3(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesGarden3 < CheckBoxesGarden3)
                    CheckedCheckBoxesGarden3++;
                else if (CheckedCheckBoxesGarden3 > 0)
                    CheckedCheckBoxesGarden3--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesGarden3 < CheckBoxesGarden3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesGarden3 == CheckBoxesGarden3)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsGarden3.push(Id);
                else
                    DeleteItemGarden3(Id);

                //Update Selected Values. 
                SelectedValuesGarden3.value = SelectedItemsGarden3.join('|');
            }
            function ChildClickMead3(CheckBox, HCheckBox, Id) {
                //Modifiy Counter;            
                if (CheckBox.checked && CheckedCheckBoxesMead3 < CheckBoxesMead3)
                    CheckedCheckBoxesMead3++;
                else if (CheckedCheckBoxesMead3 > 0)
                    CheckedCheckBoxesMead3--;

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesMead3 < CheckBoxesMead3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesMead3 == CheckBoxesMead3)
                    HCheckBox.checked = true;

                //Modify selected items array.
                if (CheckBox.checked)
                    SelectedItemsMead3.push(Id);
                else
                    DeleteItemMead3(Id);

                //Update Selected Values. 
                SelectedValuesMead3.value = SelectedItemsMead3.join('|');
            }



            function RestoreState3() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl3.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)


                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrun', 0) >= 0)
                        if (IsItemExists3(document.getElementById(Inputs[n].id.replace('chbRetrun', 'hdnFldId3')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxes3++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbReturnPrice', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxes3 < CheckBoxes3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxes3 == CheckBoxes3)
                    HCheckBox.checked = true;
            }
            function RestoreStateHall3() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlHall3.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)


                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunHall', 0) >= 0)
                        if (IsItemExistsHall3(document.getElementById(Inputs[n].id.replace('chbRetrunHall', 'hdnFldId3Hall')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesHall3++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbReturnPriceHall', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesHall3 < CheckBoxesHall3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesHall3 == CheckBoxesHall3)
                    HCheckBox.checked = true;
            }
            function RestoreStatePlace3() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlPlace3.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)


                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunPlace', 0) >= 0)
                        if (IsItemExistsPlace3(document.getElementById(Inputs[n].id.replace('chbRetrunPlace', 'hdnFldId3Place')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesPalce3++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbReturnPricePlace', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesPlace3 < CheckBoxesPlace3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesPlace3 == CheckBoxesPlace3)
                    HCheckBox.checked = true;
            }
            function RestoreStateGarden3() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlGarden3.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)


                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunGarden', 0) >= 0)
                        if (IsItemExistsGarden3(document.getElementById(Inputs[n].id.replace('chbRetrunGarden', 'hdnFldId3Garden')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesGarden3++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbReturnPriceGarden', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesGarden3 < CheckBoxesGarden3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesGarden3 == CheckBoxesGarden3)
                    HCheckBox.checked = true;
            }
            function RestoreStateMead3() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlMead3.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)


                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunMead', 0) >= 0)
                        if (IsItemExistsMead3(document.getElementById(Inputs[n].id.replace('chbRetrunMead', 'hdnFldId3Mead')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesMead3++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbReturnPriceMead', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesMead3 < CheckBoxesMead3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesMead3 == CheckBoxesMead3)
                    HCheckBox.checked = true;
            }

            function RestoreStateCreativeHouse3() {
                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControlCreativeHouse3.getElementsByTagName('input');

                //Header CheckBox
                var HCheckBox = null;

                //Restore previous state of the all checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)


                    if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbRetrunCreativeHouse', 0) >= 0)
                        if (IsItemExistsCreativeHouse3(document.getElementById(Inputs[n].id.replace('chbRetrunCreativeHouse', 'hdnFldId3CreativeHouse')).value) > -1) {
                            Inputs[n].checked = true;
                            CheckedCheckBoxesCreativeHouse3++;
                        }
                        else
                            Inputs[n].checked = false;
                    else if (Inputs[n].type == 'checkbox' && Inputs[n].id.indexOf('chbReturnPriceCreativeHouse', 0) >= 0)
                        HCheckBox = Inputs[n];

                //Change state of the header CheckBox.
                if (CheckedCheckBoxesCreativeHouse3 < CheckBoxesCreativeHouse3)
                    HCheckBox.checked = false;
                else if (CheckedCheckBoxesCreativeHouse3 == CheckBoxesCreativeHouse3)
                    HCheckBox.checked = true;
            }

            function DeleteItem3(Text) {
                var n = IsItemExists3(Text);
                if (n > -1)
                    SelectedItems3.splice(n, 1);
            }
            function DeleteItemHall3(Text) {
                var n = IsItemExistsHall3(Text);
                if (n > -1)
                    SelectedItemsHall3.splice(n, 1);
            }
            function DeleteItemHallCounselling3(Text) {
                var n = IsItemExistsHallCounselling3(Text);
                if (n > -1)
                    SelectedItemsHallCounselling3.splice(n, 1);
            }
            function DeleteItemPlace3(Text) {
                var n = IsItemExistsPlace3(Text);
                if (n > -1)
                    SelectedItemsPlace3.splice(n, 1);
            }
            function DeleteItemGarden3(Text) {
                var n = IsItemExistsGarden3(Text);
                if (n > -1)
                    SelectedItemsGarden3.splice(n, 1);
            }
            function DeleteItemMead3(Text) {
                var n = IsItemExistsMead3(Text);
                if (n > -1)
                    SelectedItemsMead3.splice(n, 1);
            }
            function DeleteItemCreativeHouse3(Text) {
                var n = IsItemExistsCreativeHouse3(Text);
                if (n > -1)
                    SelectedItemsCreativeHouse3.splice(n, 1);
            }


            function IsItemExists3(Text) {
                for (var n = 0; n < SelectedItems3.length; ++n)
                    if (SelectedItems3[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsHall3(Text) {
                for (var n = 0; n < SelectedItemsHall3.length; ++n)
                    if (SelectedItemsHall3[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsPlace3(Text) {
                for (var n = 0; n < SelectedItemsPlace3.length; ++n)
                    if (SelectedItemsPlace3[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsHallCounselling3(Text) {
                for (var n = 0; n < SelectedItemsHallCounselling3.length; ++n)
                    if (SelectedItemsHallCounselling3[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsGarden3(Text) {
                for (var n = 0; n < SelectedItemsGarden3.length; ++n)
                    if (SelectedItemsGarden3[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsMead3(Text) {
                for (var n = 0; n < SelectedItemsMead3.length; ++n)
                    if (SelectedItemsMead3[n] == Text)
                        return n;

                return -1;
            }
            function IsItemExistsCreativeHouse3(Text) {
                for (var n = 0; n < SelectedItemsCreativeHouse3.length; ++n)
                    if (SelectedItemsCreativeHouse3[n] == Text)
                        return n;

                return -1;
            }


            function SelectAllCheckboxes(chk) {
                $('#<%=grvAllCancel.ClientID %>').find("input:checkbox[Id*=chlist]").each(function () {

                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }

            function SelectAllCheckboxesHall(chk) {
                $('#<%=grdAllCancelHall.ClientID %>').find("input:checkbox[Id*=Daylist]").each(function () {

                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }

            function SelectAllCheckboxesHallCounselling(chk) {
                $('#<%=grdAllCancelHallCounselling.ClientID %>').find("input:checkbox[Id*=Daylist]").each(function () {

                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }

            function SelectAllCheckboxesPlace(chk) {
                $('#<%=grdPlace.ClientID %>').find("input:checkbox[Id*=Daylist]").each(function () {

                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }

            function SelectAllCheckboxesGarden(chk) {
                $('#<%=grdGarden.ClientID %>').find("input:checkbox[Id*=Daylist]").each(function () {

                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }
            function SelectAllCheckboxesMead(chk) {
                $('#<%=grdMead.ClientID %>').find("input:checkbox[Id*=Daylist]").each(function () {

                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }
            function SelectAllCheckboxesCreativeHouse(chk) {
                $('#<%=grdCreativeHouse.ClientID %>').find("input:checkbox[Id*=Daylist]").each(function () {

                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }
        </script>
    </form>





</body>
</html>
