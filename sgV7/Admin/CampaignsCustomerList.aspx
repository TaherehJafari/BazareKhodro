<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="CampaignsCustomerList.aspx.cs" Inherits="Admin_CampaignsCustomerList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Panel ID="Panel3" GroupingText="لیست مشتریان" Style="direction: rtl" runat="server">
    </asp:Panel>
    <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; background-color: white" runat="server">
       <%-- <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>--%>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <%--<asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />--%>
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
                <asp:GridView ID="grdCustomer" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                    DataKeyNames="UserId" OnPageIndexChanging="grdCustomer_PageIndexChanging" OnRowCommand="grdCustomer_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="CampaignName" HeaderText="عنوان کمپین" />
                        <asp:BoundField DataField="UserName" HeaderText="کاربر" />
                        <asp:BoundField DataField="Name" HeaderText="نام" />
                        <asp:BoundField DataField="LastName" HeaderText="نام خانوادگی" />
                        <asp:TemplateField HeaderText="تاریخ عضویت">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDate" Text='<%# Helper.GetFarsiDate(Eval("CereatDate").ToString(), true) %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
</asp:Content>

