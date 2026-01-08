<%@  Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FreeConsultationRequestList.aspx.cs" Inherits="Admin_FreeConsultationRequestList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function OpenLevelAdd(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload="setIframeHeight( this.id )" style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FreeConsultationRequestAdd.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }

        function getParameterByName(name, url) {
            if (!url) {
                url = window.location.href;
            }
            name = name.replace(/[\[\]]/g, "\\$&");
            var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
                results = regex.exec(url);
            if (!results) return null;
            if (!results[2]) return '';
            return decodeURIComponent(results[2].replace(/\+/g, " "));
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdConsultation.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function SelectAllCallCheckboxes(chk) {
            $('#<%=grdConsultation.ClientID %>').find("input:checkbox[Id*=chbCalled]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="Panel1" GroupingText="لیست درخواست های مشاوره تلفنی رایگان" Style="direction: rtl" runat="server">
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                        <td>شماره موبایل
                        </td>
                        <td>
                            <asp:TextBox ID="txtMobileNumber" Style="width: 200px" runat="server"></asp:TextBox>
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
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnBack" Visible="false" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/NewsCategory.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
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
                    <asp:GridView ID="grdConsultation" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdConsultation_PageIndexChanging" OnRowCommand="grdConsultation_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbCalledAll" onclick="javascript:SelectAllCallCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnOK" CommandName="OKAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/Call.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تایید تماس" ToolTip="تایید تماس"
                                                    OnClientClick="javascript:return CalledAll(this)" runat="server" Visible='<%#(bool)Check(78) %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbCalled" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" ItemStyle-Width="60" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="بررسی شده" ItemStyle-Width="100">
                                <ItemTemplate>
                                    <i class='<%# Eval("CheckedSign")%>'></i>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="MobileNumber" ItemStyle-Width="100" HeaderText="شماره موبایل" />
                            <asp:TemplateField HeaderText="تاریخ درخواست">
                                <ItemTemplate>
                                       <asp:Label ID="lblDateRequest" runat="server" Text='<%# Helper.GetFarsiDate(Eval("CreatDate"),false)%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="صفحه ثبت درخواست">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%# HttpUtility.UrlDecode(Eval("SavedURL").ToString()) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-Width="130">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnCalled" CommandName="CallRow" OnClientClick="javascript:return ConfirmMessageOfGrid(this)"
                                        runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Dial.png" ToolTip="تایید تماس" 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تایید تماس"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%#(bool)Check(78) && !(bool)Eval("IsChecked") %>' />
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
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>
    <script type="text/javascript">
</script>
</asp:Content>


