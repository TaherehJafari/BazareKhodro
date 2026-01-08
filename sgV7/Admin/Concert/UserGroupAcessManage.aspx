<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="UserGroupAcessManage.aspx.cs" Inherits="Admin_Concert_UserGroupAcessManage" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <title></title>
   <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <script>
        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
        function ShowPopup() {

            $("#btnShowPopup").click();
        }
        function HidePopup() {
            $("#btnShowPopup").click();
        }
        function RefreshPage() {

            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdUserAccess.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdUserAccess.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
        function ShowMessage(msg) {
            $('#myModal').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
            alert(msg);
        }

    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
    <div id="Add" style="overflow: none; display: none">
    </div>
    <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg"
                data-toggle="modal" data-target="#myModal"></button>
        <button type="button" style="display: none;" id="btnClosePopup" class="btn btn-primary btn-lg"
                 data-dismiss ="#myModal"></button>
    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">

        <asp:Panel ID="Panel1" GroupingText="مدیریت دسترسی گروه های کاربری" Style="direction: rtl" runat="server">
                       
            <div class="DivFieldSection">
              
                
                <asp:ImageButton ID="btnAdd"  ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="imgbtnReservecount" ImageUrl="~/Themes/Admintheme/Image/Grid/dt.png"  OnClientClick="ShowPopup();"  
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تعداد دفعات مجاز رزرو، برای هر کاربر" ToolTip="تعداد دفعات مجاز رزرو، برای هر کاربر" 
                                        Width="35px" runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false"   OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                 <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/HallManage.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
             
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                   
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="imgbtnReservecount" EventName="Click" />
                     <asp:AsyncPostBackTrigger ControlID="drpHallSportInfo" EventName="SelectedIndexChanged" />
                   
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
                    <asp:HiddenField id="hfGroupAccessId" runat="server"></asp:HiddenField>
                    <asp:GridView ID="grdUserAccess" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="UserGroupAccessId" OnPageIndexChanging="grdUserAccess_PageIndexChanging" OnRowCommand="grdUserAccess_RowCommand"  >
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgbtnDeleteAll" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Visible='<%#(bool)Check(1) %>'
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
                           
                              <asp:TemplateField ItemStyle-Width="20%" HeaderStyle-CssClass="gridHeader"  HeaderText="بازه زمانی " ItemStyle-CssClass="gridCell"   >
                                <ItemTemplate>
                                    <asp:HyperLink ID="hylEndDate" runat="server" Style="text-decoration: none;"><%#Eval("StartDate").ToString()+" - "+Eval("EndDate").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                                <asp:TemplateField  ItemStyle-Width="12%" HeaderStyle-CssClass="gridHeader" HeaderText=" سانس " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink1" runat="server" Style="text-decoration: none;"><%#Eval("FromTime").ToString()+" - "+Eval("ToTime").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField  ItemStyle-Width="9%" HeaderStyle-CssClass="gridHeader" HeaderText="روز هفته " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink2" runat="server" Style="text-decoration: none;"><%#Eval("DayId") != DBNull.Value? Portal.EnumHelper.GetEnumDescription(typeof(Portal.EnumHelper.EnumDayOfWeek), ((Portal.EnumHelper.EnumDayOfWeek)Eval("DayId")).ToString()) :"" %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink3" runat="server" Style="text-decoration: none;"><%# Eval("Date").ToString().Length>0? Function.ConvertToShamsi((DateTime)Eval("Date")):""%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ شروع رزرو " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hyExpireStartDate" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("ExpireStartDate"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ انقضای رزرو " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink4" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("ExpireDate"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تعداد دفعات مجاز برای رزرو " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink5" runat="server" Style="text-decoration: none;"><%#Eval("ReserveCount").ToString()%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             

                            <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                     
                                     <asp:ImageButton ID="imgbtnAccessUser" CommandName="UserGroupAccess" runat="server" ImageUrl="~/Themes/Admintheme/Image/listproduct.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسترسی گروه های کاربری" ToolTip="دسترسی گروه های کاربری"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("UserGroupAccessId").ToString()%>' Visible='<%#(bool)Check(104) %>'  />

                                     <asp:ImageButton ID="ImageButton6" Style='<%#((bool)Function.GetBooleanValue(Eval("IsInstallmentPayment"))&&(bool)Check(114) ) ?"display :inline-block": "display:none" %>' 
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/Payment.png"  CommandName="InstallmentPayment" CommandArgument='<%#Eval("UserGroupAccessId").ToString()%>' 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مدیریت پرداخت اقساطی" ToolTip="مدیریت پرداخت اقساطی" 
                                        Width="15px" runat="server" />
                                    
                                   <%-- <asp:ImageButton ID="imgbtnReservecount" ImageUrl="~/Themes/Admintheme/Image/Grid/dt.png"  CommandName="ReserveCount" CommandArgument='<%#Eval("UserGroupAccessId").ToString()+"~"+Eval("ReserveCount").ToString() %>' 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تعداد دفعات مجاز رزرو، برای هر کاربر" ToolTip="تعداد دفعات مجاز رزرو، برای هر کاربر" 
                                        Width="15px" runat="server" />--%>
                                    
                                    
                                   <%--<asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("UserGroupAccessId").ToString()%>' Visible='<%#(bool)Check(2) %>'   />--%>

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" 
                                        CommandArgument='<%# Eval("UserGroupAccessId")%>' Width="15px" runat="server" />
                                  
                                    
                               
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
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                        
                    </div>

         


                </ContentTemplate>
            </asp:UpdatePanel>
            <div id="myModal" class="modal fade" style="z-index: 999999;" role="dialog">
        <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title"><asp:Label id="lblModalTitle" runat="server" Text=""></asp:Label></h4>
                     <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                      <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div  class="modal-body" style=" direction: rtl;text-align: right;box-sizing:inherit !important">
                   
                     <div class="row" style="margin-bottom:12px;">
                          <div class="col-md-4 col-sm-4 col-xs-4 " style="display:inline-block"> بازه زمانی :</div>
                            <div class="col-md-8 col-sm-8 col-xs-8 "  style="direction:ltr;display:inline-block;text-align:right">        
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="*" ControlToValidate="drpHallSportInfo" ValidationGroup="btnsubmit"></asp:RequiredFieldValidator>
                                    <dx:ASPxComboBox ID="drpHallSportInfo" Style="margin-bottom: 7px; border: 1px solid black !important; background-color: #eee6; padding: 5px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" AutoPostBack="true" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                                   
                                </div>
                  </div>
                     <div class="row" style="margin-bottom:12px;">
                          <div class="col-md-4 col-sm-4 col-xs-4 " style="display:inline-block"> تعداد رزرو مجاز برای هر کاربر :</div>
                          <div class="col-md-8 col-sm-8 col-xs-8 "  style="direction:ltr;display:inline-block;text-align:right">
                         <asp:TextBox id="txtReserveCount" style="text-align:center;" onkeypress="return IsNumber(event);" runat="server"></asp:TextBox> 
                          
                          </div>
                          <span>9999 (بی نهایت)</span>
                    </div>
                </div>
                <div class="modal-footer">

                    <asp:LinkButton ID="btnsave" CssClass="btn btn-primary" runat="server"  OnClick="btnsave_Click"  >ذخیره تغییرات</asp:LinkButton>
                    <asp:Label ID="lblmessage" style="color:red;" runat="server" Text=""></asp:Label>

                </div>
            </div>

        </div>
    </div>
        </asp:Panel>
    </asp:Panel>
    <script type="text/javascript">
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
</asp:content>

