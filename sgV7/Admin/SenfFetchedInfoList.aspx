<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfFetchedInfoList.aspx.cs"  Inherits="Admin_SenfFetchedInfoList" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <title>اطلاعات واکشی شده صنف</title>
    <script type="text/javascript">
        function OpenMenu(Id, ResourceId, PageName) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload="setIframeHeight(this.id)" style="border:1px dotted #000000; background-color: White;width:1004px;min-height:300px; name="I1" src="' + PageName + '?fId=' +
                Id + '&Id=' + ResourceId + '"></iframe>');
            $("#Add").dialog('open');
        }
        function OpenMenu2(Id, PageName) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload="setIframeHeight(this.id)" style="border:1px dotted #000000; background-color: White;width:1004px;min-height:300px; name="I1" src="' + PageName + '?Id=' +
                Id + '"></iframe>');
            $("#Add").dialog('open');
        }
        function OpenMenu3(Id, Percentage, CatId, PageName) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload="setIframeHeight(this.id)" style="border:1px dotted #000000; background-color: White;width:1004px;min-height:300px; name="I1" src="' + PageName + '?Id=' +
                Id + '&Pr=' + Percentage + '&CI=' + CatId + '"></iframe>');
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
            $('#<%=grdFetchedInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdFetchedInfo.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا از انجام عملیات اطمینان دارید؟') == true)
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
    <asp:Panel ID="Panel3" GroupingText="لیست اطلاعات واکشی شده از صنف " Style="direction: rtl" runat="server">
        <asp:HiddenField runat="server" ID="hfPath" />
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td>نام کالا
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>وضعیت
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Value="-3" Text="همه موارد"></asp:ListItem>
                            <asp:ListItem Value="2" Selected="True" Text="درحال بررسی"></asp:ListItem>
                            <asp:ListItem Value="0" Text="تایید نشده"></asp:ListItem>
                            <asp:ListItem Value="4" Text="اختصاص داده شده بدون عکس"></asp:ListItem>
                            <asp:ListItem Value="1" Text="اختصاص داده شده با عکس"></asp:ListItem>
                            <asp:ListItem Value="3" Text="تکراری"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>فیلدهای جستجو :</td>
                    <td>
                        <asp:Repeater ID="rptFields" runat="server">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfValue" runat="server" Value='<%# Eval("GroupedDyTitle") %>' />
                                <asp:Label ID="lblTitle" Width="120" runat="server"><%# Eval("GroupedDyTitle").ToString() == string.Empty ? "ویژگی های بدون عنوان":Eval("GroupedDyTitle").ToString() %></asp:Label>
                                <asp:TextBox ID="txtSeValue" runat="server"></asp:TextBox>
                                <br />
                            </ItemTemplate>
                        </asp:Repeater>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Repeater ID="rptEFields" runat="server">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfValue" runat="server" Value='<%# Eval("Id") %>' />
                                <asp:Label ID="lblTitle" Width="120" runat="server"><%# Eval("Title").ToString() == string.Empty ? "ویژگی های بدون عنوان":Eval("Title").ToString() %></asp:Label>
                                <asp:TextBox ID="txtSeValue" runat="server"></asp:TextBox>
                                <br />
                            </ItemTemplate>
                        </asp:Repeater>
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
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value="" data-toggle="tooltip"
                    data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
        <div id="Add" style="overflow: none; display: none; width: 1024px !important;">
        </div>
        <asp:Panel ID="Panel2" GroupingText="" Style="direction: rtl; background-color: white" runat="server">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <%--<asp:AsyncPostBackTrigger ControlID="btnHidden" EventName="Click" />--%>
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
                    <asp:GridView ID="grdFetchedInfo" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,ResourceId" OnRowDataBound="grdFetchedInfo_RowDataBound" OnRowCommand="grdFetchedInfo_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDeny" CommandName="DenyAllRow" ImageUrl="~/Themes/Public/img/no.png" Width="20px" Height="20px"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="عدم تایید" ToolTip="عدم تایید"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible="false" />
                                            </td>
                                            <td>
                                                <%--<button type="button" id="btnOpenModal" runat="server" data-toggle="modal" title="ثبت کالاهای انتخابی" value="ثبت کالاهای انتخابی"
                                                    style="background-image: url('/Themes/Public/img/Insert.svg'); width: 22px; height: 22px; background-color: transparent; border-width: 0px"
                                                    data-target="#gridSystemModal" visible="false">
                                                </button>--%>
                                                <asp:ImageButton ID="imgBtnInsert" CommandName="InsertAllRow" ImageUrl="~/Themes/Public/img/Insert.svg" Width="20px" Height="20px"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ثبت کالاهای انتخابی" ToolTip="ثبت کالاهای انتخابی"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible="false" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnImageInsert" CommandName="InsertImages" ImageUrl="~/Themes/Public/img/upload-image.png" Width="20px" Height="20px"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ثبت تصاویر کالا" ToolTip="ثبت تصاویر کالا"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible="false" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNum" HeaderText="ردیف" />
                            <asp:TemplateField HeaderText="تاریخ واکشی">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCrDate" Text='<%# Function.ConvertToShamsi(Convert.ToDateTime(Eval("FetchDate").ToString())) %>'></asp:Label>
                                    <asp:HiddenField ID="hfPicName" runat="server" Value='<%# Eval("PictureName") %>' />
                                    <asp:HiddenField ID="hfProductId" runat="server" Value='<%# Eval("ProductId") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="وضعیت">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblStatus" Text='<%# GetStatus(Convert.ToInt32(Eval("Status"))) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Title" HeaderText="نام کالا" />
                            <asp:BoundField DataField="HasProduct" HeaderText="موجود" />
                            <asp:CheckBoxField DataField="HasPicture" HeaderText="عکس دار" />
                            <asp:CheckBoxField DataField="HasPrice" HeaderText="قیمت دار" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnDetail" CommandName="ShowDetail" ImageUrl="~/Themes/Admintheme/Image/Search.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده جزییات" ToolTip="مشاهده جزییات"
                                        CommandArgument='<%# Eval("Id") + "-" + Eval("ResourceId") %>' Width="15px" runat="server" />
                                    <asp:HyperLink runat="server" data-toggle="tooltip" data-original-title="Default tooltip" ID="hlProWeb"
                                        Target="_blank" ToolTip="مشاهده کامل روی سایت تامین کننده" NavigateUrl='<%# Eval("Url") %>'>
                                        <img alt="" width="15px" height="15px" src="../Themes/Public/img/webb.png"></img></asp:HyperLink>
                                    <asp:ImageButton ID="ibtnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id") + "-" + Eval("ResourceId")%>' />
                                    <asp:ImageButton ID="ibtnDeny" OnClientClick="javascript:return DenyMessageOfGrid(this)"
                                        CommandName="DenyRow" ImageUrl="~/Themes/Public/img/no.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="عدم تایید" ToolTip="عدم تایید"
                                        CommandArgument='<%# Eval("Id") + "-" + Eval("ResourceId") %>' Width="15px" runat="server" />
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
                    <%-- <div class="modal fade logModal col-md-12 col-sm-12 col-xs-12" tabindex="-1" role="dialog" aria-labelledby="gridSystemModalLabel" id="gridSystemModal">
                        <div class="modal-dialog" role="document">
                            <div class="modal-content col-md-12 col-sm-12 col-xs-12">
                                <button id="btnModalLoginClose" type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                                <div class="modal-body col-md-12 col-sm-12 col-xs-12">
                                    <div runat="server" id="divPassword" class="col-xs-12 form-inlinee form-group" style="padding: 0">
                                        <asp:Panel runat="server" ID="pnl" GroupingText="آیا مایل به بررسی موارد تکراری میباشید؟"><br />
                                            <span class="w-90">انتخاب گروه محصولات</span>
                                            <asp:Button ID="btnHidden" Style="display: none" runat="server" OnClick="btnHidden_Click" />
                                            <asp:TextBox ID="txtSelecedProduct" AutoCompleteType="Disabled" runat="server" CssClass="form-control" onkeyup="LoadNewTree(this.value)"/>
                                            <ajaxToolkit:PopupControlExtender ID="popProduct" runat="server" BehaviorID="ProdPopBehave"
                                                TargetControlID="txtSelecedProduct" PopupControlID="tvCatPro" Position="Bottom">
                                            </ajaxToolkit:PopupControlExtender>
                                            <asp:TreeView ID="tvCatPro" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCatPro_SelectedNodeChanged"
                                                BackColor="Red" PopulateNodesFromClient="true" CssClass="tree" OnTreeNodePopulate="PopulateNode" EnableClientScript="true">
                                            </asp:TreeView>
                                            <asp:Label ID="Label1" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه کالاها وجود ندارد</asp:Label>
                                            <asp:HiddenField ID="hfCatId" runat="server" />
                                            <br />
                                            درصد تشابه
                                            <asp:TextBox ID="txtPercentage" runat="server"></asp:TextBox><br />
                                            <asp:Button runat="server" Text="خیر" ID="btnInsertAll" OnClientClick="closeModal();" OnClick="btnInsertAll_Click" />
                                            <asp:Button runat="server" Text="بررسی موارد تکراری" ID="btnCheckSimillar" OnClientClick="closeModal();" OnClick="btnCheckSimillar_Click" /><br />
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>--%>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>
    <script type="text/javascript">
       <%-- $("#<%=popProduct.ClientID %>").load(function () {
            $find('ProdPopBehave')._popupElement.style.zIndex = 90000;
        });
        function showProductPopup() {
            var input = $("#<%=txtSelecedProduct.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
        }
        function LoadNewTree(searchString) {
            $("#<%= btnHidden.ClientID %>").click();
        }--%>
        function closeModal() {
            $("#btnModalLoginClose").click();
        }
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                width: 1024,
                modal: true
            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 1024,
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
