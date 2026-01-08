<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="TicketInfoDownload.aspx.cs" Inherits="Admin_Concert_TicketInfoDownload" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Themes/Admin/Js/Grid.js" type="text/javascript"></script>
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
    <script type="text/javascript">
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
     

       
    </script>
  
    <script src="../../Themes/Admin/Js/jquery.min.js"></script>
    <script type="text/javascript">
        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            $(this).closest("tr").next().remove();
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   

    <asp:Panel ID="Panel3" GroupingText="دانلود اطلاعات رزرو" Style="direction: rtl;" runat="server" BackColor="White">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"
            runat="server" Direction="RightToLeft">
            <table class="Search">
                <tr>
                    <td>نام کنسرت
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Direction="RightToLeft" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">


                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admin/Image/Refresh.png" runat="server" />
                <asp:Button runat="server" Text="دانلود نرم افزار بارکد" ID="btnDownLoadBarcodSoft" OnClick="btnDownLoadBarcodSoft_Click" />
                <asp:Button runat="server" Text="NET Framwork 4.5" ID="btnNetFramwork" OnClick="btnNetFramwork_Click" />
                <asp:Button runat="server" Text="SQLCE 4 براي ويندوز 32 بيتي " ID="btnSQLCE32" OnClick="btnSQLCE32_Click" />
                <asp:Button runat="server" Text="SQLCE 4 براي ويندوز 64 بيتي" ID="btnSQLCE64" OnClick="btnSQLCE64_Click" />
            </div>
        </asp:Panel>

        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
<%--            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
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

                    <asp:Label ID="lblmessage" runat="server" Visible="false"></asp:Label>
                    <asp:GridView ID="grdEvent" runat="server" AutoGenerateColumns="False" CssClass="grid" 
                        DataKeyNames="EventId" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                        Width="100%" AllowPaging="True"  OnRowCommand="grdEvent_RowCommand"   OnDataBound="grdEvent_DataBound" BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                        
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblEventId" runat="server" Text='<%# Eval("EventId") %>' Visible="False"></asp:Label>
                                    <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                    <asp:Panel ID="pnlEventDay" runat="server" Style="display: none">
                                        <asp:GridView ID="grdEventDay" runat="server" AutoGenerateColumns="False" 
                                            CssClass="grid" DataKeyNames="EventDayId" Width="100%">
                                            <Columns>

                                                   <asp:TemplateField HeaderText="دانلود">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="ChbDownload" c runat="server" />     
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="عنوان سانس">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEventDayName" runat="server" Text='<%# Eval("EventDayName")%>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="تاریخ اجرای سانس" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEventDayDate" runat="server" Text='<%#Helper.GetFarsiDate(Eval("EventDayDate"),true)+" ساعت : "+Eval("EventDayStartTime").ToString() %>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                  
                                                

                                            </Columns>
                                            <EmptyDataTemplate>
                                                اطلاعاتی برای نمایش وجود ندارد
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                           <asp:LinkButton ID="LinkDownload" CommandArgument='<%#Eval("EventId") %>'  CommandName="Download"  CssClass="btn  btn-info" runat="server">دانلود</asp:LinkButton>
                                          


                                    </asp:Panel>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader" />
                                <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="EventName" HeaderText="عنوان برنامه" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell" HeaderStyle-ForeColor="#5051E8" SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader" ForeColor="#5051E8"></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="HallName" HeaderText="سالن اجرا" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell" HeaderStyle-ForeColor="#5051E8" SortExpression="Des">
                                <ControlStyle CssClass="textboxx" Width="200px" />
                            <HeaderStyle CssClass="gridHeader" ForeColor="#5051E8" />
                            <ItemStyle CssClass="gridCell" />
                            </asp:BoundField>

                        </Columns>
                        <EmptyDataTemplate>
                            اطلاعاتی برای نمایش وجود ندارد
                        </EmptyDataTemplate>
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                        <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                        <PagerStyle CssClass="gridPager" BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                        <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#594B9C" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#33276A" />
                    </asp:GridView>
                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" NewPageSize="1" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                    

<%--                </ContentTemplate>
            </asp:UpdatePanel>--%>
        </asp:Panel>
    </asp:Panel>
    
</asp:Content>

