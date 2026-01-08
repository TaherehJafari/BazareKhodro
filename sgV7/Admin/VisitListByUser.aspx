<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="VisitListByUser.aspx.cs" Inherits="Admin_VisitListByUser" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
        <table class="Search">
            <tr>
                <td>نوع صفحه
                </td>
                <td>
                    <asp:DropDownList ID="ddlPageType" runat="server"></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>نام کاربری
                </td>
                <td>
                    <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
        <div class="DivFieldSection">
            <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                runat="server" />
            <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=""
                data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
        </div>
    </asp:Panel>
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; background-color: white" runat="server">
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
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
                </asp:UpdateProgress>
                <asp:GridView ID="grdUserVisit" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                    DataKeyNames="Type,TableId" OnPageIndexChanging="grdUserVisit_PageIndexChanging" OnRowCommand="grdUserVisit_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="RowNum" HeaderText="ردیف" />
                        <asp:BoundField DataField="UserName" HeaderText="نام کاربری" />
                        <asp:BoundField DataField="FullName" HeaderText="نام و نام خانوادگی" />
                        <asp:BoundField DataField="Name" HeaderText="نوع صفحه" />
                        <asp:BoundField DataField="Title" HeaderText="عنوان صفحه" />
                        <asp:BoundField DataField="Cnt" HeaderText="تعداد مشاهده" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="btnEdit" CommandName="VisitDetail" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/listicon.png"
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده جزییات" ToolTip="مشاهده جزییات"
                                    Width="15px" Height="15px" CommandArgument='<%# Eval("Type") + "-" + Eval("TableId") + "-" + Eval("UserId") %>' />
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
                        <custom:pager id="custPager" runat="server" onpagechanged="custPager_PageChanged" />
                    </asp:PlaceHolder>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
</asp:Content>

