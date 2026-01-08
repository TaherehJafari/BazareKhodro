<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="MarketerRequestList.aspx.cs" Inherits="Admin_MarketerRequestList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
  
    <script type="text/javascript">
        function OpenRequest(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload = "setIframeHeight(this.id)"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px;" name="I1" src="MarketerRequestAdd.aspx?Id=' + Id + '" ></iframe>');
            $("#Add").dialog('open');
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
     <asp:Panel ID="Panel3" GroupingText="لیست درخواست های دریافت وجه" Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td>
                        وضعیت
                    </td>
                    <td>
                        <asp:DropDownList id="ddlStatus" runat="server"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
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
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenRequest(0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=""
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
    <div id="Add" style="overflow: none; display: none">
    </div>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl;background-color:white" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                     <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    <asp:GridView ID="grdRequest" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdRequest_PageIndexChanging" OnRowCommand="grdRequest_RowCommand" >
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" />
                            <asp:TemplateField HeaderText="تاریخ">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text=<%#Helper.GetFarsiDate(DateTime.Parse(Eval("RDate").ToString()),true) %> ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="FullName" HeaderText="درخواست دهنده" />
                            <asp:TemplateField HeaderText="مبلغ">
                                <ItemTemplate>
                                    <asp:Label ID="lblPrice" runat="server" Text=<%# SplitMoney(Eval("RequestedPrice").ToString()) %> ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="مربوط به">
                                <ItemTemplate>
                                    <asp:Label ID="lblPeriod" runat="server" Text=<%# "ماه : " + Eval("Month") + " - سال : " + Eval("Year") %> ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="وضعیت">
                                <ItemTemplate>
                                    <asp:Label ID="lblStatus" runat="server" Text=<%# Portal.EnumHelper.GetEnumDescription(typeof(Portal.EnumHelper.EnumPayStatus), ((Portal.EnumHelper.EnumPayStatus)Convert.ToInt16(Eval("RStatus"))).ToString()) %> ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnDetail" CommandName="ViewDetail" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده جزییات" ToolTip="مشاهده جزییات" 
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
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

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
    </script>
</asp:content>

