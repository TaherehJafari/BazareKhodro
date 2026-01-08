<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfResourceInfoList.aspx.cs"  Inherits="Admin_SenfResourceInfoList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <title>لیست اصناف جهت واکشی اطلاعات
    </title>
    <script type="text/javascript">
        function OpenMenu(Id, Type, IsImage) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload="setIframeHeight(this.id)" style="border:1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=SenfInfoFetchAdd.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdSenfToFetch.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdSenfToFetch.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                    return true;
                else
                    return false;
            }
        }
        function success(msg) {
            alert(msg)
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel3" GroupingText="لیست اصناف جهت واکشی اطلاعات" Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td>نوع اطلاعات
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlType" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>عنوان صنف
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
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
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenMenu(0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value="" data-toggle="tooltip"
                    data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
        <div id="Add" style="overflow: none; display: none">
        </div>
        <asp:Panel ID="Panel2" GroupingText="" Style="direction: rtl; background-color: white" runat="server">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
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
                    <asp:GridView ID="grdSenfToFetch" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdSenfToFetch_PageIndexChanging" OnRowCommand="grdSenfToFetch_RowCommand">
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
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="ProTitle" HeaderText="نام فروشگاه" />
                            <asp:CheckBoxField DataField="FetchActive" HeaderText="امکان واکشی" />
                            <asp:TemplateField HeaderText="تاریخ ثبت">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCrDate" Text='<%# Function.ConvertToShamsi(Convert.ToDateTime(Eval("CreateDate").ToString())) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CheckBoxField DataField="PriceUpdateActive" HeaderText="بروزرسانی قیمت" />
                            <asp:TemplateField HeaderText="تعداد ردیف واکشی شده">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlCnt" ToolTip="تعداد ردیف واکشی شده" NavigateUrl='<%# "~/Admin/SenfFetchedInfoList.aspx?St=-3&Id=" + Eval("Id")%>' runat="server"><%# Eval("FetchCount")%></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="بررسی نشده">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlCheck" ToolTip="تعداد ردیف بررسی نشده" NavigateUrl='<%# "~/Admin/SenfFetchedInfoList.aspx?Id=" + Eval("Id")%>' runat="server"><%# Eval("ToCheckCount")%></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="بدون عکس">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlAlocCnt" ToolTip="تعداد ردیف بدون عکس" NavigateUrl='<%# "~/Admin/SenfFetchedInfoList.aspx?St=4&Id=" + Eval("Id")%>' runat="server"><%# Eval("AllocatedCount")%></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="اختصاص داده شده">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlByPhotoCnt" ToolTip="تعداد ردیف اختصاص داده شده" NavigateUrl='<%# "~/Admin/SenfFetchedInfoList.aspx?St=1&Id=" + Eval("Id")%>' runat="server"><%# Eval("FullAllocatedCount")%></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="تایید نشده">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlDisCnt" ToolTip="تعداد ردیف تایید نشده" NavigateUrl='<%# "~/Admin/SenfFetchedInfoList.aspx?St=0&Id=" + Eval("Id")%>' runat="server"><%# Eval("DisapprovalCount")%></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="تاریخ بروزرسانی">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblUpDate" Text='<%# Function.ConvertToShamsi(Convert.ToDateTime(Eval("LastUpdate").ToString())) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
                                    <asp:ImageButton ID="ibtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="ibtnSetting" CommandName="RowSetting" ImageUrl="~/Themes/Admintheme/Image/settingIcon.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تنظیمات" ToolTip="تنظیمات"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="ibtnAddField" CommandName="AddField" ImageUrl="~/Themes/Admin/Image/tableColumnAdd.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزودن فیلد جدید" ToolTip="افزودن فیلد جدید"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="imgAddDynamic" CommandName="AddDynField" ImageUrl="~/Themes/Admintheme/Image/column-icon.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزودن فیلد پویا" ToolTip="افزودن فیلد پویا"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="ibtnDemo" CommandName="ShowDemo" ImageUrl="~/Themes/Admin/Image/download1.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده نمونه اطلاعات" ToolTip="مشاهده نمونه اطلاعات"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="ibtnAddSearch" CommandName="SetSearch" ImageUrl="~/Themes/Admin/Image/Search.png" Width="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" ToolTip="انتخاب فیلدهای پویا جهت جستجو"
                                        CommandArgument='<%# Eval("Id")%>' AlternateText="انتخاب فیلدهای پویا جهت جستجو" runat="server" />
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
</asp:Content>

