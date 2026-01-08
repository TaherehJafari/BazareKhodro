<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListMelkRequest.aspx.cs" Inherits="ListMelkRequest" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href="/Themes/Public/Paging/css/PagingStyle.css" rel="stylesheet" />
    <link href="Themes/Admin/Styles/grd.css" rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div id="melklist">
    <asp:GridView  CssClass="myGrid" ID="grdMelk" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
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

                              <asp:TemplateField>
                                <ItemTemplate>
                                  
                                    <asp:ImageButton ID="ImageButton1" OnClientClick="javascript:return selectedRowInGridView(this)"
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
    </div>
  </asp:content>
