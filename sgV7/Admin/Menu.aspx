<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile=" Menu.aspx.cs" Inherits="Admin_Menu" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function OpenMenu(Id, Type, PositionId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=MenuAdd.aspx?Id=' + Id + '&IdParent=' + Type + '&PositionId=' + $('#<%= rdPosition.ClientID %> input:checked').val() + '></iframe>');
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

        function EditNumber() {
            if ($('#<%= hfId.ClientID %>').val() == "") {
                alert("جهت تغییر ترتیب نمایش رکورد را انتخاب کنید");
                return false;
            }
        }

        function selectedRowInTree() {
            if ($('#<%= hfId.ClientID %>').val() != "")
                return confirm('آیا برای حذف مطمئن هستید؟');
            else
                alert("رکورد مورد نظر را برای حذف انتخاب کنید");
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
        <table class="Search">
            <tr>
                <td>عنوان</td>
                <td>
                    <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو"
                        OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="منو" Style="direction: rtl; width: 100%; float: right;" runat="server">
        <%--  <asp:UpdatePanel ID="UpSearch" runat="server" UpdateMode="Conditional" >
    <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch"   EventName="Click"/>
    </Triggers>
        <contenttemplate>--%>
        <%--    </contenttemplate>
    </asp:UpdatePanel>--%>
        <div class="topmenu-head">
            &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl; float: left; width: 30%;" runat="server">
                <div class="DivFieldSection">
                    <%-- <input type="image" src="../Themes/Admin/Image/add.png" id="btnAdd" onclick="OpenAdd('','CustomerAdd.aspx');" name="btnAdd">--%>
                    <asp:ImageButton ID="btnAdd" OnClientClick="OpenMenu(0,0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                        runat="server" />
                    <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                        runat="server" />
                    <asp:ImageButton ID="btnUp" CommandName="1" OnClick="btnChangeNumber_Click" OnClientClick="javascript:return EditNumber(this)"
                        ImageUrl="~/Themes/Admintheme/Image/Up.png" runat="server"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ترتیب نمایش" ToolTip="ترتیب نمایش" />
                    <asp:ImageButton ID="btnDown" OnClick="btnChangeNumber_Click" CommandName="0"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ترتیب نمایش" ToolTip="ترتیب نمایش"
                        ImageUrl="~/Themes/Admintheme/Image/Down.png" OnClientClick="javascript:return EditNumber(this)" runat="server" />
                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                        runat="server" />
                    <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                        data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                </div>
            </asp:Panel>
            <asp:Panel ID="Panel4" GroupingText=" " Style="direction: rtl; float: right; width: 69%;" CssClass="selectm" runat="server">
                <asp:RadioButtonList ID="rdPosition" RepeatColumns="3" RepeatLayout="Table"
                    Width="450" runat="server" AutoPostBack="true">
                </asp:RadioButtonList>
            </asp:Panel>
        </div>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; float: right; width: 100%;" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="IdParent" AutoGenerateServiceColumns="True"
                        RightToLeft="True" DataCacheMode="Enabled" SettingsPager-PageSize="50"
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
                        <Columns>
                            <dx:TreeListCheckColumn Caption="نمایش" FieldName="IsShow" VisibleIndex="0"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListCheckColumn>
                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListDataColumn VisibleIndex="2" FieldName="Row" Caption=" ترتیب نمایش">
                                <DataCellTemplate>
                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListTextColumn Caption="نوع " FieldName="TypeName" VisibleIndex="3"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTextColumn Caption="توضیحات " FieldName="Sumery" VisibleIndex="4"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListDataColumn VisibleIndex="5" FieldName="Add" Caption=" ">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAdd" Visible='<%#(bool)Check(21) %>' Style='<%#"visibility:"+Eval("Type").ToString()=="4?false:true" %>' CommandName="EditRow" OnClientClick='<%# "OpenMenu(0,"+Eval("Id")+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="زیر منو" ToolTip="زیر منو" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="6">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnKeywordAdd" Visible='<%#(bool)Check(72) %>' Style='<%#Eval("Type").ToString()=="1"?"visibility:visible": "visibility:hidden" %>' PostBackUrl='<%# "~/Admin/Keyword.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.Menu %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Keyword.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کلمات کلیدی وابسته" ToolTip="کلمات کلیدی وابسته" />
                                    <asp:ImageButton ID="btn" Visible='<%#(bool)Check(72) %>' Style='<%#Eval("Type").ToString()=="1"?"visibility:visible": "visibility:hidden" %>' PostBackUrl='<%# "~/Admin/PageSetting.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.Menu %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/setting.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تنظیمات صفحات" ToolTip="تنظیمات صفحات" />
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" OnClientClick='<%# "OpenMenu("+Eval("Id")+",0)" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" Visible='<%#(bool)Check(2) %>' />
                                    <asp:ImageButton ID="btnAddImage" PostBackUrl='<%# "~/Admin/Image.aspx?menu="+Eval("Id")+"&Name="+Eval("Title") %>' runat="server"
                                        ImageUrl="~/Themes/Admin/Image/Grid/plus.png"
                                        Width="15px" Height="15px" ToolTip="تصاویر منو" Visible='<%# (bool)Check(22) &&( Eval("Type").ToString()=="1"|| (Eval("Type").ToString()=="3" && Convert.ToBoolean(Eval("OpenIframe"))))%>' />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListTextColumn Caption="  " FieldName="Image" VisibleIndex="8" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <%-- دکمه های موجود در درخت --%>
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

</asp:Content>
