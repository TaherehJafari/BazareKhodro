<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="User.aspx.cs" Inherits="Admin_User" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function OpenUserAdd(Id, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:350px; name="I1" src=UserAdd.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenAddRole(Id, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:400px; name="I1" src=AddRoleToUser.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenAddAccess(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:550px; name="I1" src=AddCategoryAccessToUser.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }

        function OpenUser(Id, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=UserEdit.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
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
     <script type="text/javascript">
         function SuccessSubmit() {
             window.top.window.RefreshPage();
         }

         function fail(Msg) {
             //success(Msg);
             alert(Msg);
         }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="Panel3" GroupingText="کاربر" Style="direction: rtl" runat="server">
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


        <%--  <asp:UpdatePanel ID="UpSearch" runat="server" UpdateMode="Conditional" >
    <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch"   EventName="Click"/>
    
    
    </Triggers>



        <contenttemplate>--%>





        <%--    </contenttemplate>
    </asp:UpdatePanel>--%>


        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">

            <div class="DivFieldSection">
                <%--   <input type="image" src="../Themes/Admin/Image/add.png" id="btnAdd" onclick="OpenAdd('','CustomerAdd.aspx');" name="btnAdd">--%>


                <%--<asp:ImageButton ID="btnAdd" OnClientClick="OpenUserAdd(0,0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    runat="server" />--%>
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

                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="IdParent" AutoGenerateServiceColumns="True"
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
                            <dx:TreeListCheckColumn Caption="فعال" FieldName="Active" VisibleIndex="0"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListCheckColumn>
                            <dx:TreeListTextColumn Caption="نام کاربری " FieldName="UserName" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTextColumn Caption="نوع کاربر " FieldName="UserTypeName" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTokenBoxColumn Caption="نام" VisibleIndex="2" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <DataCellTemplate>
                                    <asp:Label ID="lblName" runat="server" Text='<%# Eval("Name").ToString()+" "+Eval("LastName").ToString() %>'></asp:Label>
                                </DataCellTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTokenBoxColumn>
                            <dx:TreeListTextColumn Caption="تلفن" FieldName="Mobile" VisibleIndex="3"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTextColumn Caption="تاریخ ایجاد کاربر" FieldName="CreateDate1" VisibleIndex="3"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListDataColumn VisibleIndex="4" FieldName="Add" Caption=" ">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAdd" CommandName="EditRow" Visible='<%#((bool)Check(3)) %>' OnClientClick='<%# "OpenUserAdd(0,"+Eval("Id")+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزودن کاربر" ToolTip="افزودن کاربر" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="5" FieldName="Add2" Caption=" ">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddRole" CommandName="AddRole" OnClientClick='<%# "OpenAddRole("+Eval("Id")+","+Eval("IdParent")+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/user.png" Visible='<%#((bool)Check(26))&&(Eval("IdParent").ToString()=="0"?false :true) %>'
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="نقش کاربری" ToolTip="نقش کاربری" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="6" FieldName="CatAccess" Caption=" ">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddAccess" CommandName="AddAccess" OnClientClick='<%# "OpenAddAccess("+Eval("Id")+","+Eval("Id")+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/listicon.png" Visible='<%#((bool)Check(26))&&(Eval("IdParent").ToString()=="0"?false :true) %>'
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسترسی گروه محصولات" ToolTip="دسترسی گروه محصولات" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="7">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" OnClientClick='<%# "OpenUser("+Eval("Id")+","+Eval("IdParent")+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListTextColumn Caption="  " FieldName="Image" VisibleIndex="8" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <%-- دکمه های موجود در درخت --%>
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
                width: 1000,
                modal: true


            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 1000,
                    modal: true


                });
            }
        }
    </script>

</asp:Content>
