<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="InstallmentPaymentReport.aspx.cs" Inherits="Admin_Concert_InstallmentPaymentReport" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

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
        function SendMessage(Msg) {
            alert(Msg);
            RefreshPage();

        }



        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }


        function OpenEditHallPayment(HallAccessId, Id, UserGroupId, ForAll, Name) {


            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px; name="I1" src=AddHallPayment.aspx?Id=' + Id + '&HallAccessId=' + HallAccessId + '&OldUserGroupId=' + UserGroupId + '&ForAll=' + ForAll + '&Name=' + Name.replace(/\s/g, '+') + '></iframe>');
            $("#Add").dialog('open');


        }
        function OpenEditInstallmentPaymentInfo(Id,TicketId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight(this.id)"  style="border: 1px dotted #000000; background-color: White;width:750px;height:400px;" name="I1" src=InstallmentPaymentInfoEdit.aspx?Id=' + Id + '&TicketId=' + TicketId + '></iframe>');
            $("#Add").dialog('open');

        }

        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            $(this).closest("tr").next().remove();
        });

    </script>
    <style>
        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }


        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border: solid 0 !important;
        }

        .dx {
            float: right;
            width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }



        .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
            /*border: none !important;*/
        }

        .dxeListBoxItem {
            color: black !important;
        }

        .Search td {
            padding: 0 5px 0 0 !important;
        }
    </style>
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
  
     <script type="text/javascript">
         $(function () {
             $("[id*=imgTicketShow]").each(function () {
                 if ($(this)[0].src.indexOf("minus") != -1) {
                     $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");
                     $(this).next().remove();
                 }
             });
             $("[id*=imgInstallmentPaymentInfoShow]").each(function () {
                 if ($(this)[0].src.indexOf("minus") != -1) {
                     $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");
                     $(this).next().remove();
                 }
             });
         });

    </script>
    <style>
        .InstallmentPayment legend {
            color: black !important;
        }
    </style>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
  
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
          
         
        <asp:Panel ID="Panel1" GroupingText="گزارش پرداخت های اقساطی" Style="direction: rtl" runat="server">
             <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />

                      <asp:PostBackTrigger ControlID="imgbtnExport" />
                </Triggers>
                <ContentTemplate>
            <asp:HiddenField id="hfInstallmentId" runat="server"></asp:HiddenField>
            <asp:HiddenField id="hfTicketId" runat="server"></asp:HiddenField>
            <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" stle="display:none;"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl;"  CssClass="innerserchdiv"
                runat="server">

                <table class="Search search-wrapper" style="width:100%">
                    
                    <tr>
                        <td>سالن :
                        </td>
                        <td>
                         
                            <dx:ASPxComboBox ID="drpCategoryHall"  Style="margin-bottom: 7px;" Width="240px" RightToLeft="True" IncrementalFilteringMode="Contains" AutoPostBack="true" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
                        </td>
                                             
                    </tr>
                     <tr>
                        <td>از تاریخ   : 
                        </td>
                        <td style="text-align: right;">
                              <rhp:DatePicker ID="StartDate"  ClientIDMode="Static" runat="server" DatePersian="" LabelText=""
                                    lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                    ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>      
                        </td>
                                             
                    </tr>
                     <tr>
                        <td>تا تاریخ
                        </td>
                        <td style="text-align: right;">
                             <rhp:DatePicker ID="EndDate" ClientIDMode="Static" runat="server" DatePersian="" LabelText=""
                                  lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                  ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>       
                        </td>
                                 
                         
                    </tr>
                    
                      <tr>
                        <td align="left">&nbsp;</td>
                        <td align="right">

                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server"   Text="مشاهده" OnClick="btnSubmit_Click"  />
                        </td>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>
                </table>

            </asp:Panel>
         
        
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl;padding: 5px" runat="server" CssClass="table-data">
           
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
             <asp:GridView ID="grdInstallmentPayment" runat="server" AutoGenerateColumns="False" CssClass="grid" OnDataBound="grdInstallmentPayment_DataBound"
                        DataKeyNames="TicketId" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;" OnRowCommand="grdInstallmentPayment_RowCommand"
                        Width="100%" AllowPaging="True"  BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                        
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lbltId" runat="server" Text='<%# Eval("TicketId") %>' Visible="False"></asp:Label>
                                    <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                    <asp:Panel ID="pnlHallSportInfo" runat="server" Style="display: none">
                                        <asp:GridView ID="grdHallSport" runat="server" AutoGenerateColumns="False"  
                                            CssClass="grid" DataKeyNames="SansId" Width="100%">
                                            <Columns>

                                             <asp:TemplateField HeaderText="سانس" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSans" runat="server" Text='<%#Eval("HallSansName").ToString()%>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="روز" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDay" runat="server" Text='<%#Eval("DayName").ToString() %>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                              <asp:TemplateField HeaderText="تاریخ های رزرو شده" ItemStyle-Width="10%" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDate" style="width: 10%;" runat="server" Text='<%#Eval("DateRange").ToString() %>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField  HeaderText="مبلغ سانس">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink1" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.PriceChairAll")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                            <asp:BoundField  DataField="HallDiscount"   HeaderText="تخفیف سایت(درصد) " />
                                             <asp:TemplateField   HeaderText="مبلغ سانس با احتساب تخفیف سایت" >
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink2" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.PriceWithHallDiscount")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                          
                                           <%-- <asp:BoundField  DataField="DiscountCodePercent"  HeaderText="درصد تخفیف کپن تخفیف" />
                                            <asp:TemplateField  HeaderStyle-CssClass="gridHeader"  HeaderText="مبلغ فاکتور با کپن تخفیف" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink3" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.PriceWithDiscountCode")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>--%>
                                            <asp:BoundField  DataField="CountSession"  HeaderText="تعداد رزرو" />
                                            <asp:TemplateField   HeaderText="مبلغ کل سانس" >
                                            <ItemTemplate>
                                                 <asp:Label ID="lblSansTotal" style="width: 10%;" runat="server" Text='<%#(Convert.ToInt64(DataBinder.Eval(Container, "DataItem.PriceWithHallDiscount"))* Int32.Parse(Eval("CountSession").ToString())).ToString("N0")%>'></asp:Label>
                                            </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:BoundField  DataField="InstallPaymentPercent"  HeaderText="درصد پرداخت اقساطی" />
                                            <asp:TemplateField  HeaderStyle-CssClass="gridHeader"  HeaderText="مبلغ پرداخت اقساط" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink9" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.InstallmentPayment")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-CssClass="gridHeader"   HeaderText="مبلغ پرداخت انلاین" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink10" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.onlinePayment")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>--%>
                                                  
                                              </Columns>
                                            <EmptyDataTemplate>
                                                اطلاعاتی برای نمایش وجود ندارد
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                  </asp:Panel>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                            </asp:TemplateField>
                              <asp:BoundField DataField="TicketId" HeaderText="شماره فاکتور" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="HallName" HeaderText="عنوان سالن" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                             <asp:BoundField DataField="FullName" HeaderText="رزرو کننده" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="ChairCount" HeaderText="تعداد رزرو" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                             <asp:BoundField DataField="UserName" HeaderText="نام کاربری" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="ConfirmInstallPaymentStatus" HeaderText="وضعیت" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                            <asp:TemplateField ItemStyle-Width="10%" HeaderStyle-CssClass="gridHeader" HeaderText="فاکتورهای صادر شده " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                 <asp:LinkButton cssClass="btn btn-success" commandName="ShowTicket" commandArgument='<%# Eval("TicketId").ToString() %>' runat="server">مشاهده</asp:LinkButton>
                                  </ItemTemplate>
                                    <HeaderStyle CssClass="gridHeader" />
                                   <ItemStyle CssClass="gridCell" />
                                </asp:TemplateField>

                        </Columns>
                        <EmptyDataTemplate>
                            اطلاعاتی برای نمایش وجود ندارد
                        </EmptyDataTemplate>
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                      
                      
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#594B9C" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#33276A" />
                    </asp:GridView>



           <%--  <asp:GridView ID="grdInstallmentPayment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="TicketId" OnPageIndexChanging="grdInstallmentPayment_PageIndexChanging"  OnRowCommand="grdInstallmentPayment_RowCommand"  >
                        <Columns>
                                                                                  
                             <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="شماره فاکتور" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink1" runat="server" Style="text-decoration: none;"><%#Eval("TicketId").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="عنوان سالن" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink11" runat="server" Style="text-decoration: none;"><%#Eval("HallName").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                                <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="عنوان سانس" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink10" runat="server" Style="text-decoration: none;"><%#Eval("DayName").ToString()+" "+ Eval("HallSansName").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="تعداد رزرو" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink2" runat="server" Style="text-decoration: none;"><%#Eval("ChairCount").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                              <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="تاریخ رزرو" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink12" runat="server" Style="text-decoration: none;"><%#Eval("DateRange").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="رزرو کننده" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink3" runat="server" Style="text-decoration: none;"><%#Eval("FullName").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                             <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="نام کاربری" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink9" runat="server" Style="text-decoration: none;"><%#Eval("UserName").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                              <asp:TemplateField  ItemStyle-Width="5%" HeaderStyle-CssClass="gridHeader" HeaderText="عنوان گروه کاربری" ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink14" runat="server" Style="text-decoration: none;"><%#Eval("UserGroupTitle").ToString() %></asp:HyperLink>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>
                                     
                            <asp:TemplateField ItemStyle-Width="10%" HeaderStyle-CssClass="gridHeader" HeaderText="فاکتورهای صادر شده " ItemStyle-CssClass="gridCell">
                                <ItemTemplate>
                                  <asp:LinkButton cssClass="btn btn-success" commandName="ShowTicket" commandArgument='<%# Eval("TicketId").ToString() %>' runat="server">مشاهده</asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" />
                            </asp:TemplateField>

                           

                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>--%>
                     <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                        
                    </div>
                     <hr />

                       <asp:Panel ID="pnlTicket" runat="server" cssClass="InstallmentPayment"  GroupingText="لیست فاکتورهای صادر شده" Style="width:100%;color:black ;padding: 5px" Visible="false">
                                     <asp:GridView ID="gvTicket"    DataKeyNames="TicketId" OnPageIndexChanging="gvTicket_PageIndexChanging" OnRowCommand="gvTicket_RowCommand"  ClientIDMode="Predictable"  runat="server" AutoGenerateColumns="false" width="100%" CssClass = "ChildGrid" AllowPaging="True"   pagesize="25"  >
                                       <Columns>
                                                
                                            <asp:BoundField  DataField="TicketId"  HeaderText="شماره فاکتور" />
                                           
                                           
                                           <asp:TemplateField  HeaderStyle-CssClass="gridHeader" HeaderText="مبلغ کل فاکتور" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink4" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.MainPrice")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                            <asp:BoundField  DataField="HallDiscount"   HeaderText="تخفیف سایت(درصد) " />
                                             <asp:TemplateField  HeaderStyle-CssClass="gridHeader" HeaderText="مبلغ کل فاکتور با احتساب تخفیف سایت" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink5" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.PriceWithHallDiscount")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                          
                                            <asp:BoundField  DataField="DiscountCodePercent"  HeaderText="درصد تخفیف کپن تخفیف" />
                                            <asp:TemplateField  HeaderStyle-CssClass="gridHeader"  HeaderText="مبلغ فاکتور با کپن تخفیف" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink6" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.PriceWithDiscountCode")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                           
                                            <asp:BoundField  DataField="InstallPaymentPercent"  HeaderText="درصد پرداخت اقساطی" />
                                            <asp:TemplateField  HeaderStyle-CssClass="gridHeader"  HeaderText="مبلغ پرداخت اقساط" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink7" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.InstallpaymentPrice")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-CssClass="gridHeader"   HeaderText="مبلغ پرداخت انلاین" ItemStyle-CssClass="gridCell">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink8" runat="server" Style="text-decoration: none;"><%#Convert.ToInt64(DataBinder.Eval(Container, "DataItem.onlinePayment")).ToString("N0")%></asp:HyperLink>
                                            </ItemTemplate>
                                           
                                        </asp:TemplateField>
                                            
                                       <asp:TemplateField HeaderText=" لیست چک های پرداخت اقساطی " >
                                            <ItemTemplate>
                                      <asp:LinkButton cssClass="btn btn-success" commandName="Show" commandArgument='<%# Eval("TicketId").ToString() %>' runat="server">مشاهده</asp:LinkButton>
                                         
                                            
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
                          <%--  <asp:PlaceHolder ID="pgTicket" runat="server">
                            <custom:Pager ID="custPager_Ticket" runat="server" NewPageSize="1" OnPageChanged="custPager_Ticket_PageChanged" />
                             </asp:PlaceHolder>--%>
                        
                    </div>
                           <hr />
                           <asp:Panel ID="pnlInstallmentPaymentInfo"  cssClass="InstallmentPayment" GroupingText="لیست چک های صادر شده" runat="server" Style="width:100%;padding:10px" Visible="false">
                               <div style="float:left">
                                <asp:ImageButton ID="imgbtnExport" Width="32px" Height="32px" runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" OnClick="imgbtnExport_Click" />      
                                    <asp:ImageButton ID="imgok" runat="server" ImageUrl="~/Themes/Admin/Image/checked.png" OnClick="imgok_Click" />             
                                    <asp:ImageButton ID="imgCancel" runat="server" ImageUrl="~/Themes/Admin/Image/uncheck.png" OnClick="imgCancel_Click" />             
                                   <asp:ImageButton ID="imgchangePrice" Width="32px" Height="32px" runat="server" ImageUrl="~/Themes/Admintheme/Image/edit.png" title="ویرایش مبالغ چک" OnClick="imgchangePrice_Click" />      
                               </div>
                               <asp:GridView ID="gvInstallmentPaymentInfo" OnPageIndexChanging="gvInstallmentPaymentInfo_PageIndexChanging"  OnRowCommand="gvInstallmentPaymentInfo_RowCommand" OnRowDataBound="gvInstallmentPaymentInfo_RowDataBound"  PageSize="25" DataKeyNames="Id" ClientIDMode="Predictable"  runat="server" AutoGenerateColumns="false" width="100%" CssClass = "ChildGrid" AllowPaging="True"  >
                                               <Columns>
                                                
                                                    <asp:BoundField DataField="TicketId"  HeaderText="شماره فاکتور" />
                                                     <%--<asp:BoundField DataField="HallName"  HeaderText="عنوان سالن" />--%>
                                                     <%-- <asp:TemplateField HeaderText=" عنوان سانس " >
                                                        <ItemTemplate>
                                                              <asp:Label Id="lblSansName" runat="server" Text=<%#Eval("DayName").ToString()+" "+ Eval("HallSansName").ToString()  %>></asp:Label>
                                                       </ItemTemplate>
                                                       </asp:TemplateField>--%>
                                                       <%--  <asp:TemplateField HeaderText="تاریخ رزرو " >
                                                        <ItemTemplate>
                                                              <asp:Label Id="lblDate" runat="server" Text=<%#Eval("DateRange").ToString() %>></asp:Label>
                                                       </ItemTemplate>
                                                       </asp:TemplateField>--%>
                                                    <%--<asp:BoundField  DataField="ChairCount"  HeaderText="تعداد رزرو" />--%>
                                                    <asp:BoundField  DataField="fullname"  HeaderText="رزرو کننده" />
                                                    <asp:BoundField  DataField="CheckNumber"  HeaderText="شماره چک" />
                                                    <asp:BoundField  DataField="CheckDate"  HeaderText="تاریخ چک" />
                                                    <%--<asp:BoundField  DataField="CheckPrice"  HeaderText="مبلغ چک" />--%>
                                                   <asp:TemplateField  HeaderText="مبلغ چک">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtPrice" runat="server" onkeypress="return IsNumber(event);" Text='<%# Eval("CheckPrice") %>'></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                    <asp:BoundField  DataField="CheckBank"  HeaderText="بانک صادر کننده" />

                                                   <asp:TemplateField HeaderText=" وضعیت " >
                                                     <ItemTemplate>
                                                          <asp:Label Id="Label1" runat="server" Text=<%#GetStatus(Eval("ConfirmInstallPaymentStatus").ToString()) %>></asp:Label>
                                                     </ItemTemplate>
                                                   </asp:TemplateField>
                                                    <asp:TemplateField HeaderText=" عملیات " ItemStyle-Width="10%"  >
                                                     <ItemTemplate>
                                                           <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                                                 Width="15px" Height="15px" CommandArgument='<%#Eval("Id")%>' Visible='<%#(bool)Check(2) %>' />
                                                         <asp:HiddenField id="hfStatus" value='<%#Eval("ConfirmInstallPaymentStatus")%>' runat="server"></asp:HiddenField>
                                                          <asp:HiddenField id="hfTrackingCode" value='<%#Eval("TrackingCode")%>' runat="server"></asp:HiddenField>
                                                           <asp:HiddenField ID="hfFactorId" Value='<%#Eval("TicketId").ToString() %>' runat="server" />
                                                         
                                                         <asp:Repeater ID="RpPrint" runat="server" >
                                                             <ItemTemplate>
                                                                   <asp:HyperLink ID="btndown" CssClass="btn btn-primary"  NavigateUrl =<%# "~/"+Eval("Value1").ToString()+"?i="+Eval("TicketId").ToString()+ "&g=" +Eval("TrackingCode").ToString() %>   runat="server"><%# Eval("Name").ToString() %></asp:HyperLink>
                                                                 </ItemTemplate>
        
                                                         </asp:Repeater> 

<%--                                                          <asp:ImageButton ID="btnConfirm"  CommandName="Confirm" 
                                                                 ImageUrl="~/Themes/Admin/Image/checked.png" Visible='<%#(bool)Check(1) %>'
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تائید" ToolTip="تائید"
                                                                CommandArgument='<%# Eval("TicketId")%>' Width="20px" runat="server" />

                                                         <asp:ImageButton ID="ImageButton1" CommandName="DenyInstallmentPayment" runat="server" ImageUrl="~/Themes/Admin/Image/uncheck.png"
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="لغو" ToolTip="لغو"
                                                                Width="15px" Height="15px" CommandArgument='<%#Eval("TicketId")%>' Visible='<%#(bool)Check(2)  %>'  />--%>


                                                            <%--<asp:ImageButton ID="btnCancel" CommandName="Cancel" 
                                                               ImageUrl="~/Themes/Admin/Image/uncheck.png" Visible='<%#(bool)Check(1) %>'
                                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="لغو" ToolTip="لغو"
                                                                CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />--%>
                                                     </ItemTemplate>
                                                    </asp:TemplateField>

                                                    
                                                    </Columns>
                                                  <EmptyDataTemplate>
                                                   داده ای برای نمایش وجود ندارد
                                                        </EmptyDataTemplate>
                                                      <HeaderStyle BackColor="#eee9e9" Font-Bold="True" />
                                                </asp:GridView>
                                         <%-- <div class="footer-data">
                                            <asp:PlaceHolder ID="pgInstallmentPaymentInfo" runat="server">
                                            <custom:Pager ID="custPager_InstallmentPaymentInfo" runat="server" OnPageChanged="custPager_InstallmentPaymentInfo_PageChanged" />
                                             </asp:PlaceHolder>
                                            </div>--%>
                                              </asp:Panel>
                      </asp:Panel>
                                

                           

                     


                 

             
        </asp:Panel>
                  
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

