<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AdvertiseQueue.aspx.cs" Inherits="Admin_AdvertiseQueue" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <style>
        .ui-dialog.ui-widget.ui-widget-content.ui-corner-all.ui-draggable.ui-resizable {
            width: 900px !important;
        }

        .Advertismentspage {
            float: right;
            width: 100%;
        }

        .item-table {
            float: right;
            height: auto;
            min-height: 35px;
            padding-top: 5px;
            width: 100%;
        }

        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }

        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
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
    </style>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function OpenAdvertisment(Id, Type, Page, Opration) {
            if (Page == 0)
                Page = 'AdvertiseCheck';
            var OpParam = '';
            if (Page == 'AdvertiseCheck' && Opration == "Copy")
                OpParam = "&opr=Copy";
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=' +
                Page + '.aspx?Id=' + (Id == 0 ? '' : Id) + OpParam + '&IdParent=' + ($('#<%= drpCategory.ClientID %>').val() != "" ? $('#<%= drpCategory.ClientID %>').val() : Type) + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenDesignerPercentage(AdvertismentId, CategoryId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=DesignerPercentage.aspx?AdvertismentId=' + AdvertismentId + '&CategoryId=' + CategoryId + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenCategories(Id, Type, Page) {
            if (Page == 0)
                Page = 'CategoryAdd';
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=' + Page + '.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }

        function OnTreeViewNodeClick(s, e) {
            $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }

        function RefreshPage() {

            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function ChangeCategory() {
            var dlg = $('#ChangeGroup').dialog({
                modal: true,
                height: 200,
                width: 500,
                resizable: false,
                show: 'fold',
                hide: 'fold',
            });
            dlg.parent().appendTo(jQuery("form:first"));
            $("#ChangeGroup").dialog('open');
        }
        function CloseChange() {
            $("#ChangeGroup").dialog('close');
        }
        function selectedRowInGridViewGroup() {
            return confirm(' اگر برای این گروه زیر گروه تعریف شده باشد و آگهی ها تمامی ان ها حذف می گردد آیا برای حذف مطمئن هستید ؟');
        }
    </script>
    <style>
        .grid {
            border-bottom: 1px gray !important;
            border-left: hidden !important;
        }

            .grid td {
                border-color: #eee !important;
            }
    </style>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="Panel3" GroupingText="لیست آگهی های در انتظار تایید" Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td>عنوان  
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 310px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>دسته بندی
                    </td>
                    <td class="undersearch">
                        <dx:ASPxComboBox ID="drpCategory" ForeColor="Black" Width="310px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex"
                            runat="server" ValueType="System.String">
                            <ItemStyle ForeColor="Black" />
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>وضعیت
                    </td>
                    <td class="undersearch" style="padding-top: 5px">
                        <dx:ASPxComboBox ID="drpStatus" ForeColor="Black" Width="310px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex"
                            runat="server" ValueType="System.String">
                            <ItemStyle ForeColor="Black" />
                            <Items>
                                <dx:ListEditItem Selected="True" Text="در انتظار تایید" Value="-1"></dx:ListEditItem>
                                <dx:ListEditItem Text="تایید شده" Value="1"></dx:ListEditItem>
                                <dx:ListEditItem Text="تایید نشده" Value="0"></dx:ListEditItem>
                            </Items>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>نام کاربری
                    </td>
                    <td class="undersearch" style="padding-top: 5px">
                        <asp:TextBox ID="txtUserName" Style="width: 310px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <div id="Add" style="overflow: none; display: none">
        </div>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick='<%#  "OpenAdvertisment(0,"+Eval("Id")+",0)"  %>' ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" runat="server"
                    Visible='<%#(bool)Check(3, Convert.ToInt32(Eval("Id"))) %>' AlternateText="آگهی جدید" ToolTip="آگهی جدید" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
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
                    <asp:HiddenField ID="hfId" runat="server" />
                    <asp:HiddenField ID="hfStatus" runat="server" />
                    <asp:GridView ID="grdAdvertisment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" CssClass="grid"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" ShowHeader="true"
                        DataKeyNames="Id,CategoryId" OnRowCommand="grdAdvertisment_RowCommand" OnPageIndexChanging="grdAdvertisment_PageIndexChanging"
                        PagerSettings-PageButtonCount="10" PageSize="20" CellPadding="4" ForeColor="#333333" GridLines="None">
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <Columns>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="وضعیت">
                                <ItemTemplate>
                                    <asp:Label runat="server" STYLE="float:right" ID="lblStatuseDesc" Text='<%# Eval("StatuseDesc") %>' />
                                    <asp:Image itemprop="image" title="منقضی شده" ImageUrl="~/Themes/Public/img/monghazi.png" Style="float:left" Width="88px"
                                        Visible='<%# !Convert.ToBoolean(Eval("HasTime")) %>'  runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="عکس آگهی">
                                <ItemTemplate>
                                    <asp:HiddenField runat="server" ID="hfAdvertismentId" Visible="false" Value='<%# Eval("Id") %>' />
                                    <asp:Image ID="Img" ImageUrl='<%# (Eval("Image")!=null && Eval("Image").ToString()!=string.Empty)?("~/Upload/Image/Small/"+Eval("Image")):"~/Themes/Public/img/melk-default.jpg"   %>' Height="50" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ویژه">
                                <ItemTemplate>
                                    <asp:CheckBox OnCheckedChanged="chbSpecial_CheckedChanged" ID="chbSpecial" runat="server" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsSpecial")) ==true %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CheckBoxField DataField="Urgent" HeaderText="فوری" />
                            <asp:BoundField DataField="Title" HeaderText="نام آگهی" />
                            <asp:BoundField DataField="CreatorUserName" NullDisplayText="ناشناس" HeaderText="نام کاربری" />
                            <asp:TemplateField HeaderText="هزینه آگهی">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblprice" Text='<%# Eval("price") + " " + Eval("PriceUnit") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />
                            <asp:BoundField DataField="RefreshDate" HeaderText="تاریخ بروزرسانی" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnKeywordAdd" PostBackUrl='<%# "~/Admin/Keyword.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.Advertisment %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Keyword.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کلمات کلیدی " ToolTip="کلمات کلیدی " />
                                    <asp:ImageButton ID="btnAddImage" PostBackUrl='<%# "~/Admin/Image.aspx?Advertisment="+Eval("Id")+"&Name="+Eval("Title") %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/picture.png" Visible='<%#(bool)Check(52, Convert.ToInt32(Eval("CategoryId"))) %>'
                                        Width="15px" Height="15px" ToolTip="تصاویر آگهی" />
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="ویرایش آگهی" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>'
                                        Visible='<%#(bool)Check(35, Convert.ToInt32(Eval("CategoryId"))) %>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(34, Convert.ToInt32(Eval("CategoryId"))) %>'
                                        ToolTip="حذف آگهی" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' Width="15px" runat="server" />
                                    <asp:ImageButton ID="imgCopy" CommandName="CopyAdvertisment" ImageUrl="~/Themes/Admintheme/Image/Grid/Copy.png"
                                        Visible='<%#(bool)Check(89, Convert.ToInt32(Eval("CategoryId"))) %>' Width="15px" runat="server"
                                        ToolTip="کپی آگهی" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' />
                                    <asp:ImageButton ID="imgRefresh" runat="server" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>'
                                         ImageUrl="~/Themes/Public/img/refresh.png" Width="15px" Height="15px" ToolTip="بروزرسانی آگهی" CommandName="RefreshRow"  />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />

                        <PagerSettings Position="TopAndBottom" />
                        <PagerStyle BackColor="#284775" CssClass="FooterGrid" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                    </asp:GridView>
                    <asp:HiddenField runat="server" ID="hfPageIndex" />
                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" Visible="false" />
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
    </script>
</asp:content>



