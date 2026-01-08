<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="Category.aspx.cs" Inherits="Admin_CategoryAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function OpenMenu(Id, Type, IsImage) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=CategoryAdd.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenExtera(Id, Page, height) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:' + height + 'px; name="I1" src=' + Page + '?Id=' + Id + '></iframe>');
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
        function OnTreeViewNodeClick(s, e) {
            $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }

        function EditNumber() {
            if ($('#<%= hfId.ClientID %>').val() == "") {
                  alert("جهت تغییر ترتیب نمایش رکورد را انتخاب کنید");
                  return false;
              }
          }

          function selectedRowInTree() {
              if ($('#<%= hfId.ClientID %>').val() != "")
                  return confirm(' اگر برای این گروه زیر گروه تعریف شده باشد و محصولات تمامی ان ها حذف می گردد آیا برای حذف مطمئن هستید ؟');
              else
                  alert("رکورد مورد نظر را برای حذف انتخاب کنید");
          }

          function success(msg) {
              alert(msg)
          }
    </script>
    <asp:Panel ID="Panel3" GroupingText="دسته بندی محصولات" Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>عنوان
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox>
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
        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenMenu(0,0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel4" GroupingText=" " Style="direction: rtl;" runat="server">
            <asp:RadioButtonList ID="rdPosition" RepeatColumns="3" RepeatLayout="Table"
                Width="300" runat="server" AutoPostBack="true">
            </asp:RadioButtonList>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                </Triggers>
                <ContentTemplate>
                    <asp:HiddenField ID="hfId" runat="server" />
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
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="IdParent" AutoGenerateServiceColumns="True" OnHtmlRowPrepared="treeList_HtmlRowPrepared"
                        RightToLeft="True" DataCacheMode="Enabled"
                        CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                        Theme="Aqua" SettingsPager-AlwaysShowPager="True"
                        SettingsPager-NumericButtonCount="50">
                        <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                            <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <SettingsLoadingPanel ImagePosition="Top" />
                        <Settings GridLines="Both" />
                        <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
                        <ClientSideEvents FocusedNodeChanged="OnTreeViewNodeClick" />
                        <ClientSideEvents />
                        <Columns>
                            <dx:TreeListDataColumn VisibleIndex="1" FieldName="Img" Caption=" ">
                                <DataCellTemplate>
                                    <asp:Image ID="ImgImage" Width="50" Height="50" ImageUrl='<%#"~/Upload/Category/Small/"+Eval("Image") %>' runat="server" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="2"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTextColumn Caption="کاربر " FieldName="CreatBy" VisibleIndex="3"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTextColumn Caption="تاریخ ایجاد " FieldName="CreatDate" VisibleIndex="4"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListDataColumn VisibleIndex="5" FieldName="Add" Caption="کلمات کلیدی وابسته">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnKeywordAdd" Visible='<%#(bool)Check(72) %>' PostBackUrl='<%# "~/Admin/Keyword.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.Category %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Keyword.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کلمات کلیدی وابسته" ToolTip="کلمات کلیدی وابسته" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="6" FieldName="AddCategory" Caption="دسته بندی جدید">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddCategory" Visible='<%#(bool)Check(5) %>' CommandName="EditRow" Style='<%#Eval("Child").ToString()=="0"?"visibility:visible": "visibility:hidden" %>' OnClientClick='<%# "OpenMenu(0,"+Eval("Id")+")" %>' runat="server"
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/addfile.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسته بندی جدید" ToolTip="دسته بندی جدید"
                                        Width="15px" Height="15px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="7" FieldName="btnAddImage" Caption="تصاویر گروه">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddImage" PostBackUrl='<%# "~/Admin/Image.aspx?Categories="+Eval("Id")+"&Name="+Eval("Title") %>' runat="server"
                                        ImageUrl="~/Themes/Admin/Image/Grid/plus.png" Visible='<%#(bool)Check(53) %>' 
                                        Width="15px" Height="15px" ToolTip="تصاویر گروه" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="7" FieldName="ListProduct" Caption="لیست محصولات">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddProduct" PostBackUrl='<%# "~/Admin/Products.aspx?Id="+Eval("Id") %>' runat="server"
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/listproduct.png" Visible='<%#(bool)Check(9) %>' 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده لیست محصولات" ToolTip="مشاهده لیست محصولات"
                                        Width="24px" Height="24px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="8">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="ImageButton1" CommandName="EditRow" data-toggle="tooltip" Visible='<%#(bool)Check(2) %>'  
                                        OnClientClick='<%# "OpenMenu("+Eval("Id")+",0)" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/editfile.png"
                                         data-original-title="Default tooltip" AlternateText=" ویرایش دسته محصولات" ToolTip="ویرایش دسته محصولات"
                                        Width="15px" Height="15px" />
                                    <asp:ImageButton ID="iBtnSetting" CommandName="SenfSetting" data-toggle="tooltip"  Visible='<%#(bool)ShowSenfSetting() %>'  
                                        OnClientClick='<%# "OpenExtera("+Eval("Id")+", \"Category_SenfExtera.aspx\", 300)" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/settingIcon.png"
                                        data-original-title="Default tooltip" AlternateText="تنظیمات مربوط به صنف" ToolTip="تنظیمات مربوط به صنف"
                                        Width="15px" Height="15px" />
                                   <asp:ImageButton ID="btnRel" CommandName="RelRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/related.png"
                                        Width="15px" Height="15px" ToolTip="محصولات مرتبط" OnClientClick='<%# "OpenExtera("+Eval("Id")+", \"RelatedProductsForCategory.aspx\", 750)" %>' />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListTextColumn Caption=" 9" FieldName="Image" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTextColumn Caption=" 10" FieldName="Child" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                        </Columns>
                        <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
                            <Node Font-Size="9pt">
                            </Node>
                            <CustomizationWindowContent VerticalAlign="Top">
                            </CustomizationWindowContent>
                        </Styles>
                        <ImagesEditors>
                            <DropDownEditDropDown>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                            </DropDownEditDropDown>
                            <SpinEditIncrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditIncrementImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditIncrementImagePressed_Aqua" />
                            </SpinEditIncrement>
                            <SpinEditDecrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditDecrementImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditDecrementImagePressed_Aqua" />
                            </SpinEditDecrement>
                            <SpinEditLargeIncrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeIncImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditLargeIncImagePressed_Aqua" />
                            </SpinEditLargeIncrement>
                            <SpinEditLargeDecrement>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtSpinEditLargeDecImageHover_Aqua"
                                    PressedCssClass="dxEditors_edtSpinEditLargeDecImagePressed_Aqua" />
                            </SpinEditLargeDecrement>
                        </ImagesEditors>
                        <SettingsPager AlwaysShowPager="True" NumericButtonCount="50" Mode="ShowPager">
                        </SettingsPager>
                        <SettingsCustomizationWindow Enabled="True" />
                    </dx:ASPxTreeList>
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
