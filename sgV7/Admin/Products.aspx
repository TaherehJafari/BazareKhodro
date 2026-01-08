<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Products.aspx.cs" Inherits="Admin_Products" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <style>
        .ui-dialog.ui-widget.ui-widget-content.ui-corner-all.ui-draggable.ui-resizable {
            width: 900px !important;
        }

        .productspage {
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
        function OpenProduct(Id, Type, Page, Opration, CatIndex, dIndex) {
            if (Page == 0)
                Page = 'ProductAdd';
            var OpParam = '';
            if (Page == 'ProductAdd' && Opration == "Copy")
                OpParam = "&opr=Copy";
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=' +
                Page + '.aspx?Id=' + (Id == 0 ? '' : Id) + OpParam + '&IdParent=' + ($('#<%= drpCategory.ClientID %>').val() != "" ? $('#<%= drpCategory.ClientID %>').val() : Type) +
                '&CIndex=' + CatIndex + '&dIndex=' + dIndex + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenDesignerPercentage(ProductId, CategoryId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:840px;min-height:300px; name="I1" src=DesignerPercentage.aspx?ProductId=' + ProductId + '&CategoryId=' + CategoryId + '></iframe>');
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
        function RefreshPage(catId) {
            $("#<%=hfCInf.ClientID %>").val(catId);
            var button = document.getElementById("<%= btnReload.ClientID %>");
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
            return confirm(' اگر برای این گروه زیر گروه تعریف شده باشد و محصولات تمامی ان ها حذف می گردد آیا برای حذف مطمئن هستید ؟');
        }
    </script>
    <style>
        .grid {
            border-bottom: 1px gray !important;
            border-left: hidden !important;
        }

            .grid td {
                /*  border-left: hidden !important;
                border-right: hidden !important;*/
                border-color: #eee !important;
            }
    </style>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="Panel3" GroupingText="محصولات" Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td>عنوان محصول 
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 310px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>دسته بندی
                    </td>
                    <td class="undersearch">
                        <dx:ASPxComboBox ID="drpCategory" Width="310px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String"></dx:ASPxComboBox>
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
        </div><asp:HiddenField id="hfCInf" runat="server"></asp:HiddenField>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" PostBackUrl="~/Admin/category.aspx" ImageUrl="~/Themes/Admintheme/Image/listt.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="لیست گروه محصولات" ToolTip="لیست گروه محصولات"
                    runat="server" />
                <asp:ImageButton ID="btnProductShowNumber" ImageUrl="~/Themes/Admintheme/Image/sort.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ترتیب نمایش محصولات" ToolTip="ترتیب نمایش محصولات"
                    runat="server" />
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
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="BtnEditCategory" EventName="Click" />

                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <%--OnLoad ="updateProgress_Load"--%>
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
                    <table class="titrt">
                        <tr>
                            <td class="first-td">ردیف</td>
                            <td class="second-td">فعال</td>
                            <td class="Third-td">تصویر</td>
                            <td class="Fourth-td">ویژه</td>
                            <td class="Fifth-td">خدماتی</td>
                            <td class="Sixth-td">مالیات</td>
                            <td class="Seventh-td">نام محصول</td>
                            <%--<td>تعداد</td>--%><td class="Eighth-td">قیمت</td>
                            <td class="Ninth-td">تعداد بازدید</td>
                            <td class="Eleventh-td">تاریخ</td>
                            <td class="towel-td">عملیات</td>
                        </tr>
                    </table>
                    <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand" OnItemDataBound="rptCategories_ItemDataBound">
                        <ItemTemplate>
                            <div class="item-table">
                                <asp:ImageButton ID="imgLoadProduct" CommandArgument='<%# Eval("Id")%>' CommandName="LoadProduct" Visible='<%#(bool)Check(55, Convert.ToInt32(Eval("Id"))) %>'
                                    ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" runat="server" Width="15px" Height="15px" CssClass="pluss"
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نمایش محصولات" ToolTip="نمایش محصولات" />
                                <%-- Visible='<%#Convert.ToInt32(Eval("Child"))>0 %>'--%>
                                <asp:ImageButton ID="imgUnloadProduct" CommandName="UnLoadProduct"
                                    runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/mines.png" Width="15px" Height="15px" Visible="false" CssClass="pluss"
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="عدم نمایش محصولات" ToolTip="عدم نمایش محصولات" />
                                <p class="titlegroups">
                                    <span class="group">گروه</span>
                                    <asp:Label runat="server" ID="categorynam" Text='<%#Eval("CategoryTitle") %>' CssClass="grouptitle"></asp:Label>
                                </p>
                                <asp:HiddenField runat="server" Visible="false" ID="hfcategoryId" Value='<%#Eval("Id") %>' />
                                <asp:HiddenField runat="server" ID="hfCIndex" Value='<%# Container.ItemIndex + 1 %>' />
                                <p class="itemsss">
                                    <asp:ImageButton ID="btnAdd" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" 
                                        CommandName="AddProduct" CommandArgument='<%# Eval("Id") + "-" + (Container.ItemIndex + 1) %>'
                                        Width="18px" Height="18px" runat="server" Visible='<%#(bool)Check(3, Convert.ToInt32(Eval("Id"))) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="محصول جدید" ToolTip="محصول جدید" />
                                    <asp:ImageButton ID="btnDesignerPercentageCategoty" CommandName="DesignerPercentageCategoty" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/user.png"
                                        Visible='<%#(bool)Check(24, Convert.ToInt32(Eval("Id"))) %>'
                                        Width="15px" Height="15px" ToolTip="تعریف طراح" CommandArgument='<%# Eval("Id").ToString()%>' />
                                    <input type="button" id="btnEditCategories" onclick='<%#  "OpenCategories("+Eval("Id")+",0,0)" %>' visible='<%#(bool)Check(2, Convert.ToInt32(Eval("Id"))) %>'
                                        style="background-image: url(../Themes/Admintheme/Image/Grid/edit2.png); text-align: center; width: 18px; height: 18px; border: none !important; background-color: none !important;"
                                        data-toggle="tooltip" data-original-title="Default tooltip" title="ویرایش گروه" />
                                    <asp:ImageButton ID="btnDeletCategories" CommandName="Factor" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                        Width="18px" Height="18px" OnClick="btnDeletCategories_Click" OnClientClick="javascript:return selectedRowInGridViewGroup(this)" 
                                        CommandArgument='<%# Eval("Id")%>' Visible='<%#(bool)Check(1, Convert.ToInt32(Eval("Id"))) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف گروه" ToolTip="حذف گروه" />
                                </p>
                            </div>
                            <div class="table-data">
                                <asp:GridView ID="grdProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="grid"
                                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" ShowHeader="false"
                                    DataKeyNames="Id,CategoryId" OnRowCommand="grdProduct_RowCommand" OnPageIndexChanging="grdProduct_PageIndexChanging">
                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                        <asp:CheckBoxField DataField="IsActive" HeaderText="فعال" />
                                        <asp:TemplateField HeaderText="عکس محصول">
                                            <ItemTemplate>
                                                <asp:Image ID="Img" ImageUrl='<%# "~/Upload/Image/Small/"+Eval("Image")   %>' Height="50" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:CheckBox OnCheckedChanged="chbSpecial_CheckedChanged" ID="chbSpecial" runat="server" Text="ویژه" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsSpecial")) ==true %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:CheckBox OnCheckedChanged="chbServices_CheckedChanged" ID="chbServices" runat="server" Text="خدماتی" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("IsServices")) ==true %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:CheckBox OnCheckedChanged="chbgild_CheckedChanged" ID="chbgild" runat="server" Text="مالیات" AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("Isgild")) ==true %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Title" HeaderText="نام محصول" />
                                        <asp:TemplateField HeaderText="قیمت">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblprice" Text='<%# Eval("price") + " " + Eval("priceType") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="VisitProduct" HeaderText="تعداد بازدید" />

                                        <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />
                                        <asp:TemplateField Visible="false" HeaderText="تصاویر">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfCategoryId" Visible="false" Value='<%# Eval("CategoryId") %>' />
                                                <asp:HiddenField runat="server" ID="hfproductId" Visible="false" Value='<%# Eval("Id") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnKeywordAdd" CommandName="KeywordAdd" Width="15px" Height="15px" 
                                                    CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()+"-&Type="+(int)Portal.EnumHelper.EnumTableType.Product %>' 
                                                    runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Keyword.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کلمات کلیدی " ToolTip="کلمات کلیدی " />
                                                <asp:ImageButton ID="imgEditGroup" CommandName="EditGroup" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' 
                                                    runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/group.png"
                                                    Width="15px" Height="15px" ToolTip="ویرایش گروه" Visible='<%#(bool)Check(40, Convert.ToInt32(Eval("Id"))) %>' />
                                                <asp:ImageButton ID="btnAddImage" Width="15px" Height="15px" ToolTip="تصاویر محصول" runat="server" CommandName="ProImages"
                                                    CommandArgument='<%# Eval("Id")+"-"+Eval("CategoryId")+"-&Name="+Eval("Title") %>'
                                                    ImageUrl="~/Themes/Admintheme/Image/Grid/picture.png" Visible='<%#(bool)Check(52, Convert.ToInt32(Eval("CategoryId"))) %>' />
                                                <asp:ImageButton ID="btnAddFile" CommandArgument='<%# Eval("Id")+"-"+Eval("CategoryId")+"-&Type=1&Name="+Eval("Title") %>' 
                                                    runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/file.png" CommandName="Attachment" 
                                                    Width="15px" Height="15px" ToolTip="فایل ضمیمه" Visible='<%#(bool)Check(39, Convert.ToInt32(Eval("Id"))) %>' />
                                                <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/file.png" CommandName="FileDownload" 
                                                    CommandArgument='<%# Eval("Id")+"-"+Eval("CategoryId")+"-&Type=2&Name="+Eval("Title") %>'
                                                    Width="15px" Height="15px" ToolTip="دانلود فایل" Visible='<%#(bool)Check(38, Convert.ToInt32(Eval("Id"))) %>' />
                                                <asp:ImageButton ID="btnRel" CommandName="RelRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/related.png"
                                                    Width="15px" Height="15px" ToolTip="محصولات مرتبط" 
                                                    CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' 
                                                    Visible='<%#(bool)Check(37, Convert.ToInt32(Eval("CategoryId"))) %>' />
                                                <asp:ImageButton ID="btnDesignerPercentage" CommandName="DesignerPercentage" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/user.png"
                                                    Width="15px" Height="15px" ToolTip="تعریف طراح" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' 
                                                    Visible='<%#(bool)Check(36, Convert.ToInt32(Eval("CategoryId"))) %>' />
                                                <asp:ImageButton ID="ImageButton1" CommandName="Comment" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/user_blue_edit.png"
                                                    Width="15px" Height="15px" ToolTip="نظرات" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>'
                                                    Visible='<%# (Eval("ComentId").ToString()=="1"?false:true)&&((bool)Check(14, Convert.ToInt32(Eval("CategoryId"))))   %>' />
                                                <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                                    Width="15px" Height="15px" ToolTip="ویرایش محصول" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' 
                                                    Visible='<%#(bool)Check(35, Convert.ToInt32(Eval("CategoryId"))) %>' />
                                                <asp:ImageButton ID="btnCustomizeInfo" CommandName="CustomizeInfoRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/CustomizeInfo.png"
                                                    Width="15px" Height="15px" ToolTip="تنظیم اطلاعات کالا مربوط به تامین کننده" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' 
                                                    Visible='<%#(bool)Check(81, Convert.ToInt32(Eval("CategoryId")), Function.GetIntegerValue(Eval("CreatBy"))) %>' />
                                                <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                    CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(34, Convert.ToInt32(Eval("CategoryId"))) %>'
                                                    ToolTip="حذف محصول" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' Width="15px" runat="server" />
                                                <asp:ImageButton ID="imgCopy" CommandName="CopyProduct" ImageUrl="~/Themes/Admintheme/Image/Grid/Copy.png" 
                                                    Visible='<%#(bool)Check(89, Convert.ToInt32(Eval("CategoryId"))) %>' Width="15px" runat="server"
                                                    ToolTip="کپی محصول" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>' />
                                            </ItemTemplate>
                                            <ItemStyle></ItemStyle>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="HeadGrid" />
                                    <PagerSettings Position="TopAndBottom" />
                                </asp:GridView>
                                <asp:HiddenField runat="server" ID="hfPageIndex" />
                                <div class="footer-data">
                                    <asp:PlaceHolder ID="Pg" runat="server">
                                        <custom:Pager runat="server" id="custPager" OnPageChanged="custPager_PageChanged" Visible="false" />
                                    </asp:PlaceHolder>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:HiddenField ID="hfProductId" runat="server" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
        <asp:Button runat="server" ID="btnReload" style="display:none" Text="" OnClick="btnReload_Click"></asp:Button>
        <div id="ChangeGroup" style="display: none">
            <table style="background-color: white">
                <tr>
                    <td>دسته بندی
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="drpCahngeCategory" RightToLeft="True" Height="20px" ValueType="System.Int32" Width="300px" IncrementalFilteringMode="Contains" runat="server"></dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2"></td>
                </tr>
            </table>
            <asp:Button ID="BtnEditCategory" CssClass="Submit" runat="server" Text="ثبت" OnClick="BtnEditCategory_Click" />
        </div>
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

