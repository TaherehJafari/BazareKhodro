<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListMelkAdd.aspx.cs" Inherits="ListMelkAdd" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="/Themes/Public/Paging/css/PagingStyle.css" rel="stylesheet" />
    <link href="Themes/Admin/Styles/grd.css" rel="stylesheet" />
   
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
      <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>--%>
    <div id="Add" style="overflow: none; display: none">
    </div>
       <div class="MessageMelkAdd">
        <asp:Label ID="lblMessage" runat="server" Visible="false" ForeColor="Red"></asp:Label>
        </div>
    <asp:Panel ID="Panel3" GroupingText="ملک های سپرده" Style="direction: rtl; font-family: Tahoma;font-size:11px;font-weight:bold;color:#aa0000;"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;"
            runat="server">
             
                 
            <table class="Search">
                 <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
               <%-- <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                </Triggers>--%>
                <ContentTemplate>
                 <tr>
                    <th>
                        استان :
                    </th>
                    <td>
   <asp:DropDownList ID="drpProvince" runat="server" 
             Font-Names="Tahoma" 
             Width="150px"  AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
         </asp:DropDownList>
                    </td>
             
                <th>
                    شهر : 
                    </th><td>
                         <asp:DropDownList ID="drpcity" runat="server"
                                Font-Names="Tahoma"
                                Width="150px" AutoPostBack="true" OnSelectedIndexChanged="drpcity_SelectedIndexChanged" Enabled="false">
                            </asp:DropDownList>
                    </td>
                    <th>
                        منطقه : 
                    </th>
                    <td>
                        <asp:DropDownList ID="drpregion" runat="server" 
             Font-Names="Tahoma" 
             Width="150px" Enabled="false">
         </asp:DropDownList>
<%--<asp:TextBox ID="drpregion" Style="width: 200px" runat="server"></asp:TextBox>--%>
                    </td>
                </tr>
                <tr>
                    <th>
                        نوع ملک : 
                    </th>
                    <td>
                         <asp:DropDownList ID="drpMelkType" runat="server"
                                Font-Names="Tahoma"
                                Width="150px">
                            </asp:DropDownList>
                    </td>
                    <th>
                      نوع کاربری : 
                    </th>
                    <td>
                         <asp:DropDownList ID="drpMelkUse" runat="server"
                                Font-Names="Tahoma"
                                Width="150px">
                            </asp:DropDownList>

                    </td>
                </tr>
                <tr>
                    <th>
                       وضعیت : 
                    </th>
                   
                    <td>
                         <asp:DropDownList ID="drpStatus" runat="server"
                                Font-Names="Tahoma"
                                Width="150px">
                             <asp:ListItem Value="-1">انتخاب کنید</asp:ListItem>
                             <asp:ListItem Value="0">تایید نشده</asp:ListItem>
                             <asp:ListItem Value="1">تایید شده</asp:ListItem>
                            </asp:DropDownList>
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
<%--       <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
           
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " />
             
            </div>
        </asp:Panel>--%>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl;float:right;width:100%"  runat="server">
 <%--           <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <Triggers>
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
                    </asp:UpdateProgress>--%>
                   
                    <asp:GridView ID="grdMelk" CssClass="myGrid" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdMelk_PageIndexChanging" OnRowCommand="grdMelk_RowCommand" >
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"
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
                            <asp:BoundField DataField="Code" HeaderText="کد مسکن" />
<asp:BoundField DataField="ProvinceName" HeaderText="شهر" />
<asp:BoundField DataField="RegionId_fk" HeaderText="منطقه" />
<asp:BoundField DataField="AssignmentTypeName" HeaderText="نوع واگذاری" />
<asp:BoundField DataField="MelkTypeId_fk" HeaderText="نوع ملک" />
<asp:BoundField DataField="MelkUseId_fk" HeaderText="نوع کاربری" />
                          <%--    <asp:TemplateField HeaderText="تصاویر">
          <ItemTemplate>
     <asp:ImageButton ID="btnAddImage"   PostBackUrl='<%# "~/Admin/Image.aspx?Melk="+Eval("Id") %>'    runat="server"   ImageUrl="~/Themes/Admin/Image/Grid/plus.png"
                                Width="15px" Height="15px"      />

          </ItemTemplate>

      </asp:TemplateField>--%>
                             <asp:TemplateField HeaderText="وضعیت">
          <ItemTemplate>
     <asp:Label ID="lblstatus"       runat="server"   Text='<%#Eval("Show").ToString()!="1" ?"تایید نشده":"تایید شده" %>'
                     />

          </ItemTemplate>

      </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admin/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="ویرایش" CommandArgument='<%# Eval("Id")%>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"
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
            
                    <div class="CustomPager">
                    <asp:PlaceHolder ID="Pg" runat="server">
                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                        </div>
               <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>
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
</asp:content>
