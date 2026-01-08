<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoanPayments.aspx.cs" Inherits="Admin_LoanPayments"  %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
   
    <title></title>
       <script type="text/javascript" >
           function SuccessSubmit() {
               window.top.window.RefreshPage();
           }

           function fail(Msg) {

               success(Msg);
           }


           function ShowPanelSearch() {
               if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")sear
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
            $('#<%=grdOnlinePayment.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdOnlinePayment.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
  
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>
                       شماره حساب
                    </td>
                    <td>
<asp:TextBox ID="txtNumberAccount" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    <asp:Panel ID="Panel1" GroupingText="پرداخت وام" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
               <%-- <asp:ImageButton ID="btnAdd" OnClientClick="OpenProduct('','');" ImageUrl="~/Themes/Admin/Image/add.png"
                    runat="server" />--%>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " 
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو"
                    />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" />
            </div>
        </asp:Panel>
        <%--    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional" >

        <contenttemplate>--%>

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
       
   
 <asp:GridView ID="grdOnlinePayment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id"   OnPageIndexChanging="grdOnlinePayment_PageIndexChanging" OnRowCommand="grdProduct_RowCommand">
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
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
              
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="AllName" HeaderText="نام ونام خانوادگی" />
                            <asp:BoundField DataField="PaymentStatus" HeaderText="وضعیت پرداخت" />
                            <asp:BoundField DataField="BankName" HeaderText="بانک" />
                                     <asp:TemplateField HeaderText="قیمت" ItemStyle-HorizontalAlign="Center" >
                          <ItemTemplate    >
         <asp:Label ID="lblPrice" runat="server" Font-Names="Tahoma"   ViewStateMode="Enabled" EnableViewState="true"
                                     Text='<%# Bind("Price") %>'></asp:Label> 
                         <%#Eval("Price").ToString()!="" ? Eval("priceType"):"-" %>
                   
                   </ItemTemplate>
                   </asp:TemplateField>
                           <asp:BoundField DataField="TypeName" HeaderText="نوع پرداخت" />

                              <asp:BoundField DataField="NumberAccount" HeaderText="شماره حساب/وام " />

                             <asp:BoundField DataField="BankDescription" HeaderText="توضیحات بانک" />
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
    
            <asp:HiddenField ID="hfId" runat="server" />
            
<%--  </contenttemplate>
  </asp:UpdatePanel>--%>

    
  <%--  id="Button2" type="button" onclick="window.top.window.Test();"    value="button" />--%>
</asp:Content>
