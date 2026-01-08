<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Credit.aspx.cs" Inherits="Admin_Credit" EnableEventValidation="false"%>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>لیست اعتبارات </title>

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
<%--    <link href="../Themes/Public/Paging/datepicker/css/jquery-ui-1.8.14.css" rel="stylesheet" />--%>

 

    <script type="text/javascript">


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

        function OpenPayment(Id,Status) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=UserCreditStatus.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
      
        function SelectAllCheckboxes(chk) {
            $('#<%=grdCredit.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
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
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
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
    <asp:Panel ID="Panel3" GroupingText="لیست اعتبارات " Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
   
                <tr>
                    <td>
                       شماره فیش
                    </td>
                    <td>
<asp:TextBox ID="txtfishNumber" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server" >
            <div class="DivFieldSection">
   
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو"/>
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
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
                    <asp:GridView ID="grdCredit" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" 
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" 
                        DataKeyNames="Id" OnPageIndexChanging="grdCredit_PageIndexChanging" OnRowCommand="grdCredit_RowCommand">
                        <Columns>
                          
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                             <asp:BoundField DataField="AllName"  HeaderText="نام" />
                             <asp:BoundField DataField="CreditValue" HeaderText=" میزان اعتبار" />
                            <asp:BoundField DataField="CreateDate" HeaderText="تاریخ ثبت" />
                            <asp:BoundField DataField="StatusName" HeaderText=" وضعیت اعتبار" />
                             <asp:BoundField DataField="CreditTypeName" HeaderText=" نوع اعتبار" />
                             <asp:TemplateField  HeaderText="نحوه پرداخت">
                        <ItemTemplate>
                     <asp:Label ID="lblStatus" runat="server" Visible='<%#Eval("PayStatus").ToString()!=""?true:false %>' Text='<%#Eval("PayStatus").ToString()=="1"?"پرداخت آنلاین":"پرداخت با فیش" %>'></asp:Label>
                      </ItemTemplate>
                    </asp:TemplateField>
                   <asp:TemplateField  HeaderText="تغییر وضعیت">
                        <ItemTemplate>
                      <asp:ImageButton ID="btnOrderPayment" CommandName="PaymentOrder"   runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Payment.png"
                      Width="15px" Height="15px" ToolTip="تغییر وضعیت" Visible='<%#(bool)Check(23) %>'     CommandArgument='<%# Eval("Id")%>' />
                      </ItemTemplate>
                    </asp:TemplateField>

                        
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                        <PagerStyle CssClass="FooterGrid" />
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

<script type="text/javascript">
    $(document).ready(function () {
        $("#Add").dialog({
            autoOpen: false
        , width: 800,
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