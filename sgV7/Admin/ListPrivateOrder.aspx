<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListPrivateOrder.aspx.cs" Inherits="Admin_ListPrivateOrder"
 EnableEventValidation="false" %>



<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<title>لیست پروژه های خصوصی</title>
     <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
   
  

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

        function SelectAllCheckboxes(chk) {
            $('#<%=grdOrder.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdOrder.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    <asp:Panel ID="Panel3" GroupingText="لیست پروژه های خصوصی" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"  CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                 <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
               <%-- <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                </Triggers>--%>
                <ContentTemplate>
                 <tr>
                  <%--  <th>
                        نوع سفارش :
                    </th>
                    <td>
   <asp:DropDownList ID="drpOrderType" runat="server" 
             Font-Names="Tahoma" 
             Width="150px" >
         </asp:DropDownList>
                    </td>--%>
             
              
                    <th style="color:#fff; font-weight:normal;">
                        وضعیت : 
                    </th>
                    <td>
                        <asp:DropDownList ID="drpStatus" runat="server" 
             Font-Names="Tahoma" 
             Width="150px" >
         </asp:DropDownList>
<%--<asp:TextBox ID="drpregion" Style="width: 200px" runat="server"></asp:TextBox>--%>
                    </td>
                </tr>
                <tr>
                    <th style="color:#fff; font-weight:normal;">
                       شماره سفارش : 
                    </th>
                    <td>
                         <asp:TextBox ID="txtCode" runat="server" Width="220px"></asp:TextBox>
                    </td>
                    <th style="color:#fff; font-weight:normal;">
                      عنوان : 
                    </th>
                    <td>
                        <asp:TextBox ID="txtOrderTitle" runat="server" Width="220px"></asp:TextBox>

                    </td>
                </tr>
                
              </ContentTemplate>
                  </asp:UpdatePanel>  
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
               <%-- <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','InfoAdd.aspx');" ImageUrl="~/Themes/Admin/Image/add.png"
                    runat="server" />--%>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " 
                    title="جستجو" data-toggle="tooltip" data-original-title="Default tooltip"
                    />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip"
                     />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server"  CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                   <%-- <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />--%>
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
                    <asp:GridView ID="grdOrder" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" 
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdOrder_PageIndexChanging" OnRowCommand="grdOrderCart_RowCommand" >
                        <Columns>
                          
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            
                            <asp:BoundField DataField="Code" HeaderText="کد" />
                            <asp:BoundField DataField="CreateDate" HeaderText="زمان سفارش" />
                          <%--  <asp:BoundField DataField="CartType" HeaderText="نوع سفارش" />--%>
                             <asp:BoundField DataField="TitleOrder" HeaderText="عنوان سفارش" />
                                 <asp:BoundField DataField="Status" HeaderText="وضیعت" />
                             <%--<asp:TemplateField HeaderText="قیمت">
                                <ItemTemplate>
                                  
                                    <asp:Label ID="lblPrice" runat="server"><%# Eval("AllPrice")%></asp:Label>
                                     <asp:Label ID="Label2" runat="server"><%# Eval("UnitPrice")%></asp:Label>
                                   
                                    </ItemTemplate>
                                 </asp:TemplateField>--%>
                           
                             <%--<asp:BoundField DataField="StatusOkProjectName" HeaderText="زمان تحویل" />
                             <asp:BoundField DataField="StatusOkProjectName" HeaderText="نحوه تحویل" />--%>
                             <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnShow" CommandName="ShowRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" 
                                        ToolTip="ویرایش"
                                         data-toggle="tooltip" data-original-title="Default tooltip"
                                         CommandArgument='<%# Eval("Id")%>' />
                                    
                                  <%--  <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />--%>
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
