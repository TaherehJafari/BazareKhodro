<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="TempOrder.aspx.cs" Inherits="Admin_TempOrder" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>سبد خرید</title>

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
        
        function OpenDelete(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=TempOrderDelete.aspx></iframe>');
           $("#Add").dialog('open');
        }

        function OpenOrder(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=TempOrderDetail.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenCustomer(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=Customer.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdProductOrder.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
               }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdProductOrder.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    <asp:Panel ID="Panel3" GroupingText="سبد خرید" Style="direction: rtl; font-family: Tahoma" 
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none;" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">   
                <tr>
                    <td>
                         از تاریخ
                    </td>
                    <td>
                        <asp:TextBox ID="txtDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;
        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
   
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " 
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" 
                    />
               <asp:ImageButton ID="btnAdd" OnClientClick="OpenDelete(0,0);" ImageUrl="~/Themes/Admintheme/Image/delete.png" ToolTip="حذف بازه زمانی" AlternateText="حذف بازه زمانی" data-toggle="tooltip" data-original-title="Default tooltip"
                    runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />                        
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />     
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
                    <asp:GridView ID="grdProductOrder" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" 
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" 
                        DataKeyNames="Id" OnPageIndexChanging="grdProductOrder_PageIndexChanging" OnRowCommand="grdProductOrder_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Visible='<%#(bool)Check(1) %>'
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>
              
                          <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                             
                          <asp:TemplateField  HeaderText="نام">
                            <ItemTemplate>
                                <asp:ImageButton ID="btnCustomerDetail" CommandName="Customer"  CommandArgument='<%# Eval("Id")%>'   runat="server"  ImageUrl="~/Themes/Admintheme/Image/Grid/profile.png" Visible='<%#(bool)Check(43) %>'
                                    Width="15px" Height="15px" 
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشخصات مشتری" ToolTip="مشخصات مشتری"
                                        />
                                <%# Eval("Name")%>                      
                            </ItemTemplate>                      
                         </asp:TemplateField>

                        <asp:BoundField DataField="Title" HeaderText="محصول" />
                        <asp:BoundField DataField="Count" HeaderText="تعداد" />
                        <asp:BoundField DataField="CreatDate" HeaderText="تاریخ ثبت" />
                                                     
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

        <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
        <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
        <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
        <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

        <script type="text/javascript">

            $.datepicker.setDefaults($.datepicker.regional['fa']);
            $(function () {
                // حالت پیشفرض
                $('#<%=txtDate.ClientID %>').datepicker({
                        dateFormat: 'yy/mm/dd',
      
            
               
                    });
                });
        $(document).ready(function () {
        $("#Add").dialog({
        autoOpen: false
        ,width: 800,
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