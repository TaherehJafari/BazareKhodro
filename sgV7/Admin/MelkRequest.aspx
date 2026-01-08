<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MelkRequest.aspx.cs" Inherits="Admin_MelkRequest" EnableEventValidation="false" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>لیست درخواست ملک</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">

        function openStatus(Id) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=MelkRequestStatus.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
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
            $('#<%=grdMelk.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        // function DeleteAll(chk) {
        // var isSelected = 0;
        //   $('#<%=grdMelk.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
        //       if (this.checked == true) {
        //          isSelected = 1;
        //    }
        //  });
        //  if (isSelected == 0) {
        //      alert('هیچ سطری انتخاب نشده است ');
        //      return false;
        //  }
        //  else {
        //     if (confirm('آیا برای حذف مطمئن هستید؟') == true)
        //       return true;
        //   else
        //      return false;

        //}
        // }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="Melk" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
             <tr>
                    <td>
                        استان
                    </td>
                    <td>
   <asp:DropDownList ID="drpProvince" runat="server" 
             Font-Names="Tahoma" 
             Width="150px"  AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
         </asp:DropDownList>
                    </td>
                </tr>
                <tr><td>
                    شهر
                    </td><td>
                         <asp:DropDownList ID="drpcity" runat="server"
                                Font-Names="Tahoma"
                                Width="150px" AutoPostBack="true" OnSelectedIndexChanged="drpcity_SelectedIndexChanged" Visible="false">
                            </asp:DropDownList>
                         </td></tr>
                <tr>
                    <td>
                        منطقه
                    </td>
                    <td>
                        <asp:DropDownList ID="drpregion" runat="server" 
             Font-Names="Tahoma" 
             Width="150px" Visible="false">
         </asp:DropDownList>
<%--<asp:TextBox ID="drpregion" Style="width: 200px" runat="server"></asp:TextBox>--%>
                    </td>
                </tr>
                <tr>
                    <td>
                        نوع ملک
                    </td>
                   
                    <td>
                         <asp:DropDownList ID="drpMelkType" runat="server"
                                Font-Names="Tahoma"
                                Width="150px">
                            </asp:DropDownList>
                    </td>
                </tr>
                
                   <tr>
                    <td>
                       وضعیت
                    </td>
                   
                    <td>
                         <asp:DropDownList ID="drpMelkStatus" runat="server"
                                Font-Names="Tahoma"
                                Width="150px">
                             <asp:ListItem Value="-1">انتخاب کنید</asp:ListItem>
                             <asp:ListItem Value="0">رسیدگی نشده</asp:ListItem>
                             <asp:ListItem Value="1">رسیدگی شده</asp:ListItem>
                            </asp:DropDownList>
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
              <%--  <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','MelkAdd.aspx');" ImageUrl="~/Themes/Admin/Image/add.png"
                    runat="server" />--%>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " 
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو"
                    />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                <%--    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />--%>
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
                    <asp:GridView ID="grdMelk" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdMelk_PageIndexChanging" OnRowCommand="grdMelk_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                          <%--  <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />--%>
<asp:BoundField DataField="ProvinceName" HeaderText="شهر" />
<asp:BoundField DataField="RegionId" HeaderText="منطقه" />
<asp:BoundField DataField="AssignmentTypeName" HeaderText="نوع واگذاری" />
<asp:BoundField DataField="MelkTypeId_fk" HeaderText="نوع ملک" />
                             <asp:BoundField DataField="CreateDate" HeaderText="تاریخ" />
                                 <asp:TemplateField HeaderText="وضعیت">
          <ItemTemplate>
     <asp:Label ID="lblstatus"  runat="server"   Text='<%#Eval("MelkStatus").ToString()=="1" ?"رسیدگی شده ":"رسیدگی نشده " %>'
                     />

          </ItemTemplate>

      </asp:TemplateField>
<%--<asp:BoundField DataField="LowPrice" HeaderText="حداقل قیمت" />

                            <asp:BoundField DataField="HighPrice" HeaderText="حداکثر قیمت" />
                            <asp:BoundField DataField="LowPricemortgage" HeaderText="حداقل قیمت رهن" />
                            <asp:BoundField DataField="HighPricemortgage" HeaderText="حداکثر قیمت رهن" />
                            <asp:BoundField DataField="LowPriceRent" HeaderText="حداقل قیمت اجاره" />
                             <asp:BoundField DataField="HighPriceRent" HeaderText="حداکثر قیمت اجاره" />--%>
                               <asp:BoundField DataField="UserName" HeaderText="نام کاربر" />
                             <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditStatus" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="ویرایش" CommandArgument='<%# Eval("Id")%>' />
                                 
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                              <asp:TemplateField>
                                <ItemTemplate>
                                  
                                    <asp:ImageButton ID="ImageButton1" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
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
