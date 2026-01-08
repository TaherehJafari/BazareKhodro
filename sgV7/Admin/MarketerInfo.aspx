<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true"
    CodeFile="MarketerInfo.aspx.cs" Inherits="Admin_MarketerInfo" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <style type="text/css">
        .dataListCSS {
            width: 100%;
        }

        .item-table div {
            /*display: inline-block;
            width: 76%;
            background-color: #FFFFE8 !important;*/
        }

        .item-table {
            padding-top: 5px
        }

        .table-data {
            padding: 10px;
            background: #ffffe8;
        }

        .AddBtn {
            vertical-align: top;
            float: left;
            margin-left: 15px;
        }

        .SpanGroupNam {
            vertical-align: top;
            float: right;
            padding-left: 15px;
        }
    </style>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function OpenMarketer(Id, CatId, ProductId) {
            var strParams = '';
            if (Id != 0)
                strParams += 'Id=' + Id;
            if (ProductId != 0)
                strParams = (strParams == '' ? strParams : (strParams + '&')) + 'ProductId=' + ProductId;
            if (CatId != 0)
                strParams = (strParams == '' ? strParams : (strParams + '&')) + 'CatId=' + CatId;
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload = "setIframeHeight(this.id)" style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=MarketerAdd.aspx?' + strParams + '></iframe>');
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
    <asp:Panel ID="Panel3" GroupingText="بازاریاب" Style="direction: rtl" runat="server">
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
        </div>
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">

            <div class="DivFieldSection">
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
                    <%--  <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="BtnEditCategory" EventName="Click" />--%>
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
                    <table style="width: 100%">
                        <tr class="titrt">
                            <td style="width: 10%">عنوان گروه</td>
                            <td style="width: 85%">اطلاعات مربوط به بازاریاب</td>
                            <td style="width: 11%;">عملیات</td>
                        </tr>
                        <tr>
                            <td style="color: black" colspan="3">
                                <%--<asp:Repeater ID="rptCategories" DataMember="Id" runat="server" OnItemCommand="rptCategories_ItemCommand"
                                    OnItemDataBound="rptCategories_ItemDataBound">
                                    <ItemTemplate>
                                        <div class="item-table">
                                            <span style="width: 170px">
                                                <asp:ImageButton ID="imgLoadProduct" CommandArgument='<%# Eval("Id")%>' CommandName="LoadChild"
                                                    ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" runat="server" Width="15px" Height="15px" CssClass="pluss"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نمایش محصولات" ToolTip="نمایش محصولات" />
                                                <asp:ImageButton ID="imgUnloadProduct" CommandName="UnLoadProduct"
                                                    runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/mines.png" Width="15px" Height="15px" Visible="false" CssClass="pluss"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="عدم نمایش محصولات" ToolTip="عدم نمایش محصولات" />
                                                <span class="SpanGroupNam">
                                                    <span class="group">گروه</span>
                                                    <asp:Label runat="server" ID="categorynam" Text='<%#Eval("CategoryTitle") %>' CssClass="grouptitle"></asp:Label>
                                                </span>
                                            </span>--%>
                                            <%--<asp:GridView ID="grdMarketer" runat="server" CssClass="grid" Width="100%" HeaderStyle-CssClass="HeadGrid"
                                                AutoGenerateColumns="False" ShowHeader="true" OnRowCommand="grdMarketer_RowCommand" >
                                                <Columns>
                                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                                    <asp:BoundField DataField="UserTypeName" HeaderText="عنوان" />
                                                    <asp:BoundField DataField="SellBoundry" HeaderText="بازه فروش" />
                                                    <asp:BoundField DataField="Percentage" HeaderText="پورسانت (درصد)" />
                                                    <asp:BoundField DataField="Commission" HeaderText="پورسانت (مبلغ)" />
                                                    <asp:TemplateField HeaderText="عملیات">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgEditGroup" CommandName="EditGroup" Width="15px" Height="15px" ToolTip="ویرایش"
                                                                OnClientClick='<%#  "OpenMarketer("+Eval("Id")+",0,0);"  %>' runat="server"
                                                                ImageUrl="~/Themes/Admintheme/Image/Grid/Edit.png" />
                                                            <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                                CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" runat="server"
                                                                ToolTip="حذف" CommandArgument='<%# Eval("Id").ToString() %>' Width="15px" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <span style="width: 6%;">
                                                <asp:HiddenField runat="server" Visible="false" ID="hfcategoryId" Value='<%#Eval("Id") %>' />
                                                <asp:ImageButton ID="btnAdd" OnClientClick='<%# "OpenMarketer(0,"+Eval("Id")+",0);" %>'
                                                    Width="18px" Height="18px" runat="server" CssClass="AddBtn" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="اطلاعات بازاریابی جدید" ToolTip="اطلاعات بازاریابی جدید" />
                                            </span>--%>
                                            <div class="table-data" style="width: 100%; float: left">
                                                <asp:DataList ID="datalChilds" CssClass="dataListCSS" Style="border: 1px solid #ababab;" runat="server" OnItemCommand="datalChilds_ItemCommand" 
                                                    OnItemDataBound="datalChilds_ItemDataBound">
                                                    <ItemTemplate>
                                                        <div class="item-table" style="width: 100% !important; padding-bottom: 5px;">
                                                            <span>
                                                                <asp:ImageButton ID="imgLoadProduct" CommandArgument='<%# Eval("Id")%>' CommandName="LoadProduct"
                                                                    ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" runat="server" Width="15px" Height="15px" CssClass="pluss"
                                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نمایش محصولات" ToolTip="نمایش محصولات" />
                                                                <asp:ImageButton ID="imgUnloadProduct" CommandName="UnLoadProduct"
                                                                    runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/mines.png" Width="15px" Height="15px" Visible="false" CssClass="pluss"
                                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="عدم نمایش محصولات" ToolTip="عدم نمایش محصولات" />
                                                                <span class="SpanGroupNam">
                                                                    <span class="group">گروه</span>
                                                                    <asp:Label runat="server" ID="categorynam" Text='<%#Eval("CategoryTitle") %>' CssClass="grouptitle"></asp:Label>
                                                                </span>
                                                                <div style="width: 90%; display: inline-block">
                                                                    <asp:GridView ID="grdMarketer2" runat="server" CssClass="grid" Width="100%" HeaderStyle-CssClass="HeadGrid"
                                                                        AutoGenerateColumns="False" ShowHeader="true" OnRowCommand="grdMarketer2_RowCommand">
                                                                        <Columns>
                                                                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                                                            <asp:BoundField DataField="UserTypeName" HeaderText="عنوان" />
                                                                            <asp:BoundField DataField="SellBoundry" HeaderText="بازه فروش" />
                                                                            <asp:BoundField DataField="Percentage" HeaderText="پورسانت (درصد)" />
                                                                            <asp:BoundField DataField="Commission" HeaderText="پورسانت (مبلغ)" />
                                                                            <asp:TemplateField HeaderText="عملیات">
                                                                                <ItemTemplate>
                                                                                    <asp:ImageButton ID="imgEditGroup" CommandName="EditGroup" Style="top: 0 !important" Width="15px" Height="15px"
                                                                                        OnClientClick='<%#  "OpenMarketer("+Eval("Id")+",0,0);"  %>'
                                                                                        runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Edit.png" ToolTip="ویرایش گروه" />
                                                                                    <asp:ImageButton ID="imgBtnDelete" Style="top: 0 !important" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                                                        ToolTip="حذف محصول" CommandArgument='<%# Eval("Id").ToString()+"-"+ Eval("CategoryId").ToString()%>'
                                                                                        Width="15px" runat="server" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </div>
                                                                <asp:HiddenField runat="server" Visible="false" ID="hfcategoryId" Value='<%#Eval("Id") %>' />
                                                                <asp:ImageButton ID="btnAdd2" OnClientClick='<%#  "OpenMarketer(0,"+Eval("Id")+",0);"  %>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                                                    Width="18px" Height="18px" runat="server" CssClass="AddBtn"
                                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="اطلاعات بازاریابی جدید" ToolTip="اطلاعات بازاریابی جدید" />
                                                            </span>
                                                        </div>
                                                        <p style="background: #ffffe8; width: 100% !important">
                                                            <asp:GridView ID="grdProduct" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="grid"
                                                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" ShowHeader="true"
                                                                DataKeyNames="Id,CategoryId" OnPageIndexChanging="grdProduct_PageIndexChanging"
                                                                PagerSettings-PageButtonCount="10" PageSize="20" OnRowDataBound="grdProduct_RowDataBound">
                                                                <Columns>
                                                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" ItemStyle-Width="3%" />
                                                                    <asp:CheckBoxField DataField="IsActive" HeaderText="فعال" ItemStyle-Width="3%" />
                                                                    <asp:TemplateField HeaderText="عکس محصول" ItemStyle-Width="8%">
                                                                        <ItemTemplate>
                                                                            <asp:Image ID="Img" ImageUrl='<%# "~/Upload/Image/Small/"+Eval("Image")   %>' Height="50" runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="Title" HeaderText="نام محصول" ItemStyle-Width="8%" />
                                                                    <asp:TemplateField HeaderText="قیمت" ItemStyle-Width="8%">
                                                                        <ItemTemplate>
                                                                            <asp:Label runat="server" ID="lblprice" Text='<%# Eval("price") +" "+ Eval("priceType")%>' />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="اطلاعات مربوط به بازاریاب" ItemStyle-Width="60%">
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField runat="server" Visible="false" ID="hfProductId" Value='<%#Eval("Id") %>' />
                                                                            <asp:GridView ID="grdProductMarketer" runat="server" CssClass="grid" Width="100%" HeaderStyle-CssClass="HeadGrid"
                                                                                AutoGenerateColumns="False" ShowHeader="true" OnRowCommand="grdProductMarketer_RowCommand">
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" ItemStyle-Width="30px" />
                                                                                    <asp:BoundField DataField="UserTypeName" HeaderText="عنوان" />
                                                                                    <asp:BoundField DataField="SellBoundry" HeaderText="بازه فروش" />
                                                                                    <asp:BoundField DataField="Percentage" HeaderText="پورسانت (درصد)" />
                                                                                    <asp:BoundField DataField="Commission" HeaderText="پورسانت (مبلغ)" />
                                                                                    <asp:TemplateField HeaderText="عملیات" ItemStyle-Width="30px">
                                                                                        <ItemTemplate>
                                                                                            <asp:ImageButton ID="imgEditGroup" CommandName="EditGroup" Style="top: 0 !important" Width="15px" Height="15px"
                                                                                                OnClientClick='<%#  "OpenMarketer("+Eval("Id")+",0,0);"  %>'
                                                                                                runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Edit.png" ToolTip="ویرایش" />
                                                                                            <asp:ImageButton ID="imgBtnDelete" Style="top: 0 !important" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                                                                CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                                                                ToolTip="حذف" CommandArgument='<%# Eval("Id").ToString() %>'
                                                                                                Width="15px" runat="server" />
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                </Columns>
                                                                            </asp:GridView>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="عملیات" ItemStyle-Width="4%" HeaderStyle-Width="100px">
                                                                        <ItemTemplate>
                                                                            <asp:ImageButton ID="btnAddForProduct" OnClientClick='<%#  "OpenMarketer(0,"+Eval("CategoryId")+","+Eval("Id")+");"  %>'
                                                                                ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                                                                Width="18px" Height="18px" runat="server" CssClass="AddBtn" data-original-title="Default tooltip"
                                                                                data-toggle="tooltip" AlternateText="اطلاعات بازاریابی جدید" ToolTip="اطلاعات بازاریابی جدید" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <HeaderStyle CssClass="HeadGrid" />
                                                                <PagerSettings Position="TopAndBottom" />
                                                            </asp:GridView>
                                                            <asp:HiddenField ID="hfProductId" runat="server" />
                                                            <div class="footer-data">
                                                                <asp:PlaceHolder ID="Pg" runat="server">
                                                                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" Visible="false" />
                                                                </asp:PlaceHolder>
                                                            </div>
                                                        </p>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </div>
                                        </div>
                                    <%--</ItemTemplate>
                                </asp:Repeater>--%>
                            </td>
                        </tr>
                    </table>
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
</asp:Content>

