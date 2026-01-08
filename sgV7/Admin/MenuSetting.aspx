<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="MenuSetting.aspx.cs" Inherits="Admin_MenuSetting" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title></title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }

        function OpenSetting(RoleId, Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=MenuSettingAdd.aspx?Id=' + Id + '&RoleId=' + RoleId + '></iframe>');
            $("#Add").dialog('open');
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="تنظیمات منو" Style="direction: rtl; font-family: Tahoma; float: right; width: 100%;"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" runat="server" CssClass="innerserchdiv">
            <table class="Search">
                <tr>
                    <td>عنوان منو</td>
                    <td>
                        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        &nbsp;
        <asp:Panel ID="Panel1" GroupingText=" " Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnRefresh" CausesValidation="false"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" OnClick="btnRefresh_Click" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnback" Visible="false" Style="float: left" ImageUrl="~/Themes/Admintheme/Image/back.png"
                    runat="server" />
            </div>
        </asp:Panel>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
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
                </asp:UpdateProgress>
                <asp:GridView ID="grdMenu" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                    DataKeyNames="Id" OnPageIndexChanging="grdMenu_PageIndexChanging" OnRowCommand="grdMenu_RowCommand" >
                    <Columns>
                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                        <asp:BoundField DataField="Title" HeaderText="عنوان منو" />
                        <asp:BoundField DataField="Visibility" HeaderText="وضعیت" />
                        <asp:TemplateField HeaderText="نمایش در پنل اصلی" >
                            <ItemTemplate>
                                <i class='<%# Eval("MainPanel")%>'></i>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="MParent" HeaderText="زیرمجموعه منوی" />
                        <asp:BoundField DataField="Direction" HeaderText="نحوه نمایش" />
                        <asp:BoundField DataField="DisplayOrder" HeaderText="ترتیب نمایش" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                    Width="15px" Height="15px" ToolTip="ویرایش" AlternateText="ویرایش" CommandArgument='<%# Eval("Id")%>'
                                    data-toggle="tooltip" data-original-title="Default tooltip" />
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
</asp:Content>

