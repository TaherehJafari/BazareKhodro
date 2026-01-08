<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AddPaymentForEvent.aspx.cs" Inherits="Admin_Concert_AddPaymentForEvent" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    
    
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">




    <div dir="rtl" style="background-color: white; padding: 10px">
        <div align="left">
            <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/EventManage.aspx"
                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                runat="server" />
        </div>
         
        <asp:Panel ID="Panel1" runat="server">
              <asp:Panel ID="pnlBuyType" runat="server">
                 <div class="col-xs-12">
                          <asp:GridView ID="grdEvent" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                    DataKeyNames="Id" >
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="6%">
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                        </td>

                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblID" runat="server" visible="false" Text='<%#Eval("Id")%>'></asp:Label>
                                                <asp:CheckBox ID="chbselect" runat="server" Checked=<%#Convert.ToBoolean(Eval("EventId").ToString()) %> />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      
                                        <asp:BoundField DataField="bankTitle" HeaderText="عنوان یانک" />
                                        <asp:BoundField DataField="PaymentTitle" HeaderText="روش پرداخت" />
                                        <asp:BoundField DataField="AccountOwner" HeaderText="دارنده حساب" />
                                          <asp:BoundField DataField="AccountNumber" HeaderText="شماره حساب" />
                                          <asp:BoundField DataField="CardNumber" HeaderText="شماره کارت" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                      داده ای برای نمایش وجود ندارد
                                    </EmptyDataTemplate>
                                    <HeaderStyle CssClass="HeadGrid" />
                                    <PagerSettings Position="TopAndBottom" />
                                </asp:GridView>
                                <div class="footer-data">
                                    <br />
                                  <asp:LinkButton ID="btnChangeAccess" CssClass="btn btn-success"  style="padding:5px; " runat="server" OnClick="btnChangeAccess_Click">ثبت </asp:LinkButton>
                                </div>
                           

                        </div>
          
            </asp:Panel>
            <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                MessageType="Submit" Visible="False" />
        </asp:Panel>
    </div>

 
</asp:content>

