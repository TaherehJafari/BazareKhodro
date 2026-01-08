<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="InstallmentPaymentManage.aspx.cs" Inherits="Admin_Concert_InstallmentPaymentManage" %>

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

        function OpenHallPayment(HallAccessId,Id, Name) {


            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHallPayment.aspx?HallAccessId=' + HallAccessId + '&Id=' + Id+ '&ISForDiscount=0'+ '&Name=' + Name.replace(/\s/g, '+') + '></iframe>');
            $("#Add").dialog('open');


        }
        function OpenEditHallPayment(HallAccessId,Id,UserGroupId,ForAll, Name) {


            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHallPayment.aspx?Id=' + Id + '&HallAccessId=' + HallAccessId + '&OldUserGroupId=' + UserGroupId + '&ForAll=' + ForAll + '&ISForDiscount=0' + '&Name=' + Name.replace(/\s/g, '+') + '></iframe>');
            $("#Add").dialog('open');


        }
       

    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">

        <asp:Panel ID="Panel1" GroupingText="مدیریت پرداخت به صورت اقساطی" Style="direction: rtl" runat="server">
                       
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
                    <asp:GridView ID="grdInstallmentPayment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"  PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdInstallmentPayment_PageIndexChanging" OnRowCommand="grdInstallmentPayment_RowCommand"  >
                        <Columns>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان گروه کاربری" SortExpression="Title" />
                              <%--<asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="لیست کاربران " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                   <asp:Label runat="server" style='<%#(Eval("ForAll").ToString()=="True")?"display:block;text-align: center":"display:none"%>' Text="همه کاربران"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>--%>
                            
                            <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                     
                                  
                                   <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" OnClientClick=<%# "OpenEditHallPayment('"+Eval("HallAccessId").ToString()+"','"+Eval("Id").ToString()+"','"+Eval("UserGroupId").ToString()+"','"+(bool.Parse(Eval("ForAll").ToString())?"1":"0")+"','"+Eval("Title").ToString()+"')" %>  
                                   
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id").ToString()%>' Visible='<%#(bool)Check(2) %>'   />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" 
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

