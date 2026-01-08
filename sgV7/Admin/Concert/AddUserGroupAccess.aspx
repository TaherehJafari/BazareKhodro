<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="AddUserGroupAccess.aspx.cs" Inherits="Admin_Concert_AddUserGroupAccess" %>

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

        function RefreshPage() {

            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {

            $('#<%=gvUserGroup.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if ((this != chk)) {

                    this.checked = chk.checked;
                }
            });
        }

        function uncheckElements(ch) {

            if (ch.checked == false) {

                //$(".chbSelectAll").prop('checked', false);
                // alert($("#chbSelectAll").length + ' ' + $("#chbSelectAll").prop('checked'))
                $("#chbSelectAll").checked = false;
            }
            //else
                //alert('ffff')

        }
        //document.getElementById('select').onclick = function () {
        //    var checkboxes = document.getElementsByName('vehicle');
        //    for (var checkbox of checkboxes) {
        //        checkbox.checked = true;
        //    }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=gvUserGroup.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
  
   
 <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script type="text/javascript">
        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
            $("input", $(this).closest("tr").next()).each(function () {
                this.value = this.value.substring(this.value.lastIndexOf(",") + 1);
                
            });
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            $(this).closest("tr").next().remove();
        });
    </script>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
       
        <asp:Panel ID="Panel1" GroupingText="مدیریت دسترسی کد های ملی" Style="direction: rtl" runat="server">
                       
            
            <div class="DivFieldSection">
              
                
                <asp:ImageButton ID="btnAdd"  ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                
                <asp:ImageButton ID="btnRefresh" CausesValidation="false"   OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />

                 <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" 
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
             
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
             <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                   
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                     
                   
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
                    <asp:GridView ID="gvUserGroup" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="UserGroupId" OnPageIndexChanging="gvUserGroup_PageIndexChanging"  OnRowDataBound="OnRowDataBound" OnRowCommand="gvUserGroup_RowCommand"  >
                        <Columns>
                              <asp:BoundField ItemStyle-Width="150px" DataField="Title" HeaderText="عنوان گروه کاربری" />
                              <asp:TemplateField>
                                <ItemTemplate>
                                    
                                    <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                    <asp:Panel ID="pnlEventDay" runat="server" Style="width:100%; display: none">
                                     <asp:GridView ID="gvNationCode"   DataKeyNames="Id" ClientIDMode="Predictable" OnRowCommand="gvNationCode_RowCommand"  runat="server" AutoGenerateColumns="false" width="100%" CssClass = "ChildGrid" AllowPaging="True"   pagesize="15"  OnPageIndexChanging="gvNationCode_PageIndexChanging">
                                       <Columns>
                                                <asp:TemplateField ItemStyle-Width="6%">
                                                   <HeaderTemplate>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    
                                                                    <asp:CheckBox ID="chbSelectAll"   ClientIDMode="static"   onclick="SelectAllCheckboxes(this);"    runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:ImageButton ID="imgBtnDelete"  CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                                        OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate> 
                                                        <asp:CheckBox ID="chbDelete"  ClientIDMode="Predictable"  onclick="uncheckElements(this);" runat="server"  />
                                                        <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# Eval("Id").ToString() %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField ItemStyle-Width="150px" DataField="NationCode"  HeaderText="کد ملی کاربر" />
                                               <asp:TemplateField  HeaderText=" تعداد دفعات باقی مانده برای رزرو">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtReserveCount" style="direction: ltr;text-align: center;" runat="server" onkeypress="return IsNumber(event);" Text='<%# Eval("ReserveCount") %>'></asp:TextBox>
                                                        از
                                                         <asp:TextBox ID="txtTotal" readonly="true" style="direction: ltr;text-align: center;" runat="server"  Text='<%#(Eval("MaxReserveCount").ToString()=="0")?"0(بی نهایت )":Eval("MaxReserveCount").ToString() %>'></asp:TextBox>
                                                    </ItemTemplate> 
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="20%"  HeaderText="عملیات">
                                                    <ItemTemplate>
                                                       <asp:ImageButton ID="ImageButton1" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                            CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                                            data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                                    </ItemTemplate>
                                                 </asp:TemplateField>
                                            </Columns>
                                              <HeaderStyle BackColor="#eee9e9" Font-Bold="True" />
                                        </asp:GridView>
                                        
                                      </asp:Panel>
                                </ItemTemplate>
                                
                            </asp:TemplateField>
                             <asp:TemplateField>
                               <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnEditReserveCount"   ImageUrl="~/Themes/Admintheme/Image/edit.png" CommandName="SetReserveCount"  CommandArgument='<%# Eval("UserGroupId")%>'
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش تعداد دفعات مجاز برای رزرو" ToolTip="ویرایش تعداد دفعات مجاز برای رزرو"
                                        runat="server" />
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
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                        
                    </div>
        </ContentTemplate>
            </asp:UpdatePanel>
            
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

