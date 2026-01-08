<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ReagentCreditDetail.aspx.cs" Inherits="Admin_ReagentCreditDetail" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>صورتحساب اعتبار کاربران </title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <style>
        .sumerryshop {
        color:#fff;
        text-align:right;
        }
        .sumerrytt {
        font-size:13px;
        color:#fff;
        margin-left:5px;
        }
.sumerryshop > fieldset {
  border: 1px solid lightblue !important;
  margin-top: 10px;
  padding: 0 15px 15px;
}
        .sumerryshop > fieldset legend {
  padding: 10px 16px;
  position: relative;
  right: 15px;
  width: auto;
}
    </style>
    <script type="text/javascript">
        function OpenPayment(Id, ReagentId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=ReagentCreditPaymentAdd.aspx?ReagentId=' + ReagentId + '&Id=' + Id + ' ></iframe>');
            $("#Add").dialog('open');
        }
        

        function ShowPanelCreditSearch() {
            if (document.getElementById("<%=pnlSearchCredit.ClientID%>").style.display == "none")
                 document.getElementById("<%=pnlSearchCredit.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearchCredit.ClientID%>").style.display = "none";

        }
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdCredit.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

       
        function PaymntAll(chk) {
            var isSelected = 0;
            $('#<%=grdCredit.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا از پرداخت این مقادیر مطمئن هستید؟') == true)
                    return true;
                else
                    return false;
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="لیست خرید کاربران" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>نام خریدار 
                    </td>
                    <td>
                        <asp:TextBox ID="txtName" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td> نام خانوادگی خریدار
                    </td>
                    <td>
                        <asp:TextBox ID="txtLastName" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>از تاریخ
                    </td>
                    <td>
                         <asp:TextBox ID="txtStartDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>تا تاریخ
                    </td>
                    <td>
                        <asp:TextBox ID="txtEndDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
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
                    <asp:GridView ID="grdCredit" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdCredit_PageIndexChanging" OnRowCommand="grdCredit_RowCommand">
                        <Columns>
                           <%-- <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            
                                            <td>
                                                <asp:ImageButton ID="imgBtnPaymnt" CommandName="PaymntAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/paymnt.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="پرداخت" ToolTip="پرداخت"
                                                    OnClientClick="javascript:return PaymntAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Name" HeaderText="نام خریدار" />                            
                            <asp:BoundField DataField="AllPrice" HeaderText="مبلغ کل خرید کاربر" />
                            <asp:BoundField DataField="Percent" HeaderText="درصد معرف" />
                            <asp:BoundField DataField="Price" HeaderText="مبلغ قابل پرداخت به معرف" />
                       <%--  <asp:CheckBoxField DataField="IsPaymnt" HeaderText="پرداخت شده" />--%>
                            <asp:CheckBoxField DataField="IsActive" HeaderText="اعمال در محاسبات" />

                            <asp:TemplateField>
                                <ItemTemplate>
                                    <%--<asp:ImageButton ID="btnEdit" CommandName="Detail" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جزئیات خرید کاربر" ToolTip="جزئیات خرید کاربر"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />--%>
                                    <asp:ImageButton ID="btnDeactive" CommandName="Deactive" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="عدم محاسبه در اعتبار" ToolTip="عدم محاسبه در اعتبار"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%# Convert.ToBoolean(Eval("IsActive"))%>' />
                                     <asp:ImageButton ID="btnActive" CommandName="Active" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="محاسبه در اعتبار" ToolTip="محاسبه در اعتبار"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%# !Convert.ToBoolean(Eval("IsActive"))%>' />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                             </asp:TemplateField>
                             <asp:TemplateField  HeaderText="مشخصات خرید">
                             <ItemTemplate>
                                  <asp:ImageButton ID="btbOrderLine" CommandName="Order"  CommandArgument='<%# Eval("ProductOrderId")%>'   runat="server"  ImageUrl="~/Themes/Admintheme/Image/Grid/basket.png"
                                    Width="17px" Height="15px"
                                      data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="سفارشات" ToolTip="سفارشات"     />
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
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>
   
    <asp:Panel ID="PanelCredit3" GroupingText="جزئیات واریز به کاربر" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearchCredit" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                
                <tr>
                    <td> واریز از تاریخ:
                    </td>
                    <td>
                         <asp:TextBox ID="txtStartDateCredit" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>تا تاریخ:
                    </td>
                    <td>
                        <asp:TextBox ID="txtEndDateCredit" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmitCredit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmitCredit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="PanelCredit1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd"  ImageUrl="~/Themes/Admintheme/Image/add.png" ToolTip="جدید" AlternateText="جدید" data-toggle="tooltip" data-original-title="Default tooltip"
                    runat="server" OnClick="btnAdd_Click" />
                <input id="btnSearchCredit" type="button" onclick="ShowPanelCreditSearch();" class="Add" value=" " data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefreshCredit" CausesValidation="false" OnClick="btnRefreshCredit_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="PanelCredit2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanelCredit" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefreshCredit" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmitCredit" EventName="Click" />
                      <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgressCredit" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    <asp:GridView ID="grdCreditDetail" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdCreditDetail_PageIndexChanging" OnRowCommand="grdCreditDetail_RowCommand">
                        <Columns>
                           <%-- <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            
                                            <td>
                                                <asp:ImageButton ID="imgBtnPaymnt" CommandName="PaymntAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/paymnt.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="پرداخت" ToolTip="پرداخت"
                                                    OnClientClick="javascript:return PaymntAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Price" HeaderText="مبلغ" />                            
                            <asp:BoundField DataField="PaymntDate" HeaderText="تاریخ واریز" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ ثبت" />
                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />
                            <%--<asp:CheckBoxField DataField="IsPaymnt" HeaderText="پرداخت شده" />--%>
                            <asp:BoundField DataField="TypeDesc" HeaderText="نوع اعتبار" />
                            <asp:TemplateField>
                                <ItemTemplate>                                  
                                    <asp:ImageButton ID="btnEditCredit" CommandName="EditCredit" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>'  /> <%--Visible='<%# Convert.ToBoolean(Eval("IsActive"))%>'--%>                                    
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="PgCredit" runat="server">
                            <custom:Pager ID="custPagerCredit" runat="server" OnPageChanged="custPagerCredit_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>

    <asp:Panel runat="server" ID="pnlCreditDetail" GroupingText="خلاصه حساب کاربر" CssClass="sumerryshop" >
        <div class="sumerryshopdiv">
        <span class="sumerrytt">مجموع اعتبار در سیستم:</span>
        <asp:Label runat="server" ID="lblAllCredit" Text="-"></asp:Label> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </div>
        <div class="sumerryshopdiv">
        <span class="sumerrytt">مجموع واریز:</span>
        <asp:Label runat="server" ID="lblAllPayment" Text="-"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </div>
        <div class="sumerryshopdiv">
        <span class="sumerrytt">مانده واریز نشده:</span>
        <asp:Label runat="server" ID="LblNoPaymnt" Text="-"></asp:Label>
            </div>
    </asp:Panel>
   
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">

        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {

            $('#<%=txtEndDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
            $('#<%=txtStartDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });

            $('#<%=txtEndDateCredit.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
            $('#<%=txtStartDateCredit.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
        });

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
