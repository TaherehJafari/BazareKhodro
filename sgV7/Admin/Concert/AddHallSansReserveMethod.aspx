<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddHallSansReserveMethod.aspx.cs" Inherits="Admin_Concert_AddHallSansReserveMethod" %>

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

</head>
<body>
    <form id="form1" runat="server">
        <div style="direction: rtl; margin-right: 8px">
           <%--  <input type="hidden" id="hidtext" runat="server" value="" />--%>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <h4>
                        <asp:Label ID="lblPageTitle" runat="server" Text="Label"></asp:Label>
                    </h4>

                    <div style="margin-bottom: 10px;">
                        شیوه رزرو سانس :  <asp:Label ID="lblExpireDateDes" style="color:#ae1212a8;font-weight:bold;" runat="server" Text="Label"></asp:Label>
                        <asp:CheckBoxList ID="chMethod" AutoPostBack="true" runat="server" OnSelectedIndexChanged="chMethod_SelectedIndexChanged"></asp:CheckBoxList>
                    </div>
                    <asp:HiddenField ID="hfEditId" Value="0" runat="server" />

                    <asp:Panel ID="pnlReserveBySession" Visible="false" Style="margin-bottom: 15px; width: 60%; border: 2px solid gray; padding: 5px; background-color: #fbf6f650;" GroupingText="رزرو سالن به صورت جلسه ای" runat="server">
                        <div style="margin-bottom: 10px;">
                            حداقل تعداد جلسات:&nbsp;
                             <asp:TextBox ID="txtMinSession" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rvtxtMinSession" ControlToValidate="txtMinSession" runat="server" ValidationGroup="btnsubmit" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>

                        <div style="margin-bottom: 10px;">
                            حداکثر تعداد جلسات :
                         <asp:TextBox ID="txtMaxSession" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rvtxtMaxSession" ControlToValidate="txtMaxSession" runat="server" ValidationGroup="btnsubmit" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>

                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlReserveByTerm" Visible="false" Style="margin-bottom: 15px; width: 60%; border: 2px solid gray; padding: 5px; background-color: #fbf6f650;" GroupingText="رزرو سالن به صورت دوره ای" runat="server">
                        <div style="text-align: left">
                            <asp:ImageButton ID="btnAddTerm" Style="width: 20px;" ImageUrl="~/Themes/Admintheme/Image/add.png"
                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ایجاد دوره جدید" ToolTip="ایجاد دوره جدید"
                                runat="server" OnClick="btnAddTerm_Click" />
                        </div>
                        <asp:GridView ID="grvHallSportInfo" runat="server" Width="99%" EmptyDataText="تاکنون اطلاعاتی ثبت نشده" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grvHallSportInfo_RowCommand">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                    
                                    <asp:BoundField DataField="Caption" HeaderText="عنوان دوره" />
                                    
                                <asp:TemplateField HeaderText="تاریخ انقضاء دوره">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExpireDate" runat="server" Text=<%#Function.ConvertToShamsi((DateTime)Eval("ExpireDate")) %>></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="وضعیت دوره">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsActive" runat="server" Text=<%#bool.Parse(Eval("IsActive").ToString())?"فعال":"غیر فعال" %>></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="حذف دوره" ItemStyle-Width="20%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                       <asp:ImageButton ID="imgbtnEdit"
                                        CommandName="EditRow" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                       <asp:ImageButton ID="imgBtnDelete"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                 
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>

                            </Columns>

                            <EditRowStyle BackColor="#999999" />
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#E9E7E2" />
                            <SortedAscendingHeaderStyle BackColor="#506C8C" />
                            <SortedDescendingCellStyle BackColor="#FFFDF8" />
                            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />

                        </asp:GridView>
                        <div id="divReserveByTermInfo" runat="server" visible="false" style="margin-top:12px;border: 1px solid;padding: 5px;">
                            <div style="margin-bottom: 10px;">
                                عنوان دوره:&nbsp;
                                <asp:TextBox ID="txtCaption"  runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtCaption" runat="server" ValidationGroup="btnInsertTerm" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>

                            <div style="margin-bottom: 10px;">
                                تاریخ انقضاء دوره :
                          <rhp:DatePicker ID="txtExpireDate" runat="server" DatePersian="" LabelText="" Style="padding: 0 !important"
                            lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False" EnableViewState= "false"
                            ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtExpireDate" runat="server" ValidationGroup="btnInsertTerm" Display="Dynamic" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>

                            </div>
                              <div style="margin-bottom: 10px;">
                               فعال:&nbsp;
                               <asp:CheckBox ID="ChActive" runat="server" />
                               
                            </div>
                              <div style="text-align: left">
                            <asp:Button ID="btnInsertTerm"   CssClass="btn btn-info" 
                                data-toggle="tooltip" data-original-title="Default tooltip" ValidationGroup="btnInsertTerm" Text="ایجاد دوره جدید" AlternateText="ایجاد دوره جدید" ToolTip="ایجاد دوره جدید"
                                runat="server" OnClick="btnInsertTerm_Click" />
                        </div>
                        </div>
                    </asp:Panel>
                    <div style="margin-bottom: 10px;">
                        <asp:HiddenField ID="hfTermId" runat="server"  />
                        <asp:Button ID="btnSubmit"  runat="server" ValidationGroup="btnsubmit" Text="ثبت اطلاعات" CssClass="btn btn-info" OnClick="btnSubmit_Click" />
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                     <asp:PostBackTrigger ControlID="btnAddTerm" />
                     <asp:PostBackTrigger ControlID="btnInsertTerm" />
                     <asp:AsyncPostBackTrigger ControlID="chMethod" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
