<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="EventAccessManage.aspx.cs" Inherits="Admin_Concert_EventAccessManage" %>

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

        function OpenEventAccessManage(ForEdit,EventId, IsForLessChair, EventName) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=EventAccessAdd.aspx?EventId=' + EventId + '&IsForLessChair=' + IsForLessChair + '&ForEdit=' + ForEdit + '&EventName=' + EventName.replace(/\s/g, '+') + '></iframe>');
            $("#Add").dialog('open');

        }
        function ShowPopup() {

            $("#btnShowPopup").click();
        }
        function HidePopup() {
            $("#btnShowPopup").click();
        }


    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">

        <asp:Panel ID="Panel1" GroupingText="مدیریت دسترسی گروه های کاربری" Style="direction: rtl" runat="server">
                       
            <div class="DivFieldSection">
              
                
                <asp:ImageButton ID="btnAdd"  ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
               
                <asp:ImageButton ID="btnRefresh" CausesValidation="false"   OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                 <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/EventManage.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
             
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
             <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg"
            data-toggle="modal" data-target="#myModal">
        </button>
        <button type="button" style="display: none;" id="btnClosePopup" class="btn btn-primary btn-lg"
            data-dismiss="#myModal">
        </button>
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
                    <asp:GridView ID="grdUserAccess" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="500"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdUserAccess_PageIndexChanging" OnRowCommand="grdUserAccess_RowCommand"  >
                        <Columns>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                                       
                                <asp:TemplateField  ItemStyle-Width="12%" HeaderStyle-CssClass="gridHeader" HeaderText=" سانس " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink1" runat="server" Style="text-decoration: none;"><%#Eval("EventDayName").ToString().Length==0?"همه سانس ها":Eval("EventDayName").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField  ItemStyle-Width="9%" HeaderStyle-CssClass="gridHeader" HeaderText="غرفه " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink2" runat="server" Style="text-decoration: none;"><%#Eval("BlockName").ToString().Length==0?"کل غرفه":Eval("BlockName").ToString()  %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                              
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ شروع دسترسی " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hyExpireStartDate" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("StartDate"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ انقضای دسترسی " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink4" runat="server" Style="text-decoration: none;"><%#Function.ConvertToShamsi((DateTime)Eval("ExpireDate"))%></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderStyle-CssClass="gridHeader" HeaderText="لیست صندلی ها " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:ImageButton ID="ImageButton1" CommandName="ShowChair" runat="server" ImageUrl="~/Themes/Admintheme/Image/listproduct.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="لیست صندلی های انتخابی" ToolTip="لیست صندلی های انتخابی"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("ChairList").ToString()%>' Visible='<%#(bool)Check(104) %>'  />
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>--%>
                             

                            <asp:TemplateField ItemStyle-Width="20%">
                                <ItemTemplate>
                                     
                                     <%--<asp:ImageButton ID="imgbtnAccessUser" CommandName="UserGroupAccess" runat="server" ImageUrl="~/Themes/Admintheme/Image/users.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسترسی گروه های کاربری" ToolTip="دسترسی گروه های کاربری"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id").ToString()%>' Visible='<%#(bool)Check(104) %>'  />--%>
                                    
                                    <asp:ImageButton ID="imgbtnAccessUser" CommandName="UserGroupAccess" runat="server" ImageUrl="~/Themes/Admintheme/Image/users.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسترسی گروه های کاربری" ToolTip="دسترسی گروه های کاربری"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("Id").ToString()+"~"+Eval("EventId").ToString()+"~"+Eval("EventDayId").ToString()+"~"+Eval("BlockId").ToString()+"~"+Eval("EventDayName").ToString()+"~"+Eval("BlockName").ToString() %>' Visible='<%#(bool)Check(104) %>'  />
                                  
                                     <asp:ImageButton ID="ImageButton1" 
                                        CommandName="EditRow" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" 
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />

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
                            <custom:Pager ID="custPager" NewPageSize="1"  runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                        
                    </div>
      <div id="myModal" class="modal fade" style="z-index: 999999;" role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                      <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                          <span aria-hidden="true">&times;</span>
                     </button>
                    <h4 class="modal-title"><asp:Label id="lblModalTitle" runat="server" Text="صندلی های انتخاب شده"></asp:Label></h4>

                </div>
                <div  class="modal-body" style=" direction: rtl;text-align: right;box-sizing:inherit !important">
                    <asp:Label id="lblContent" runat="server" Text=""></asp:Label>
                    
                </div>
                <div class="modal-footer">

                    
                </div>
            </div>

        </div>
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

