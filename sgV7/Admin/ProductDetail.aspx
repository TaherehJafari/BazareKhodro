<%@ Page Title="" Language="C#"  EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="ProductDetail.aspx.cs" Inherits="Admin_ProductDetailAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>جزئیات محصولات</title>

    <style>
        .undersearch td {
            padding: 0 !important;
            color: #333;
            border: 0;
        }

        .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
            outline: 0 none;
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border: solid 0 !important;
        }

        .dx {
            float: right;
            width: auto;
            min-width: 30px;
        }

        .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
            border-radius: 4px;
            -o-border-radius: 4px;
            -ms-border-radius: 4px;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
        }

        .dxtl.dxtl__B6 {
            width: 120px;
            text-align: center !important;
        }
    </style>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">

        function OnTreeViewNodeClick(s, e) {


            $('#<%=hfId.ClientID %>').val(s.focusedKey);
   }

   function OpenValue(Id) {

       $("#Add").empty();
       $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=DetailValuesAdd.aspx?Id=' + Id +'></iframe>');
       $("#Add").dialog('open');

   }
   function OpenDependence(Id, FieldId) {

       $("#Add").empty();
       $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=DetailValuesAdd.aspx?Id=' + Id + '&FieldId=' + FieldId + '></iframe>');
       $("#Add").dialog('open');

   }
   function OpenProductDetail(Id) {

       $("#Add").empty();
       $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=ProductDetailAdd.aspx?Id=' + Id + '></iframe>');
       $("#Add").dialog('open');

   }

   function OpenSubGroup(Id,ParentId) {

       $("#Add").empty();
       $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=ProductDetailSubGroupAdd.aspx?Id=' + Id + '&ParentId=' + ParentId + '></iframe>');
       $("#Add").dialog('open');

   }

   function ShowPanelSearch() {
       if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

 
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="مشخصات محصولات" Style="direction: rtl; font-family: Tahoma"  runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
            runat="server">
            <table class="Search">
                <tr>
                    <td>عنوان
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 310px" runat="server"></asp:TextBox>
                    </td>
                </tr>


                <tr>
                    <td>دسته بندی محصول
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

        <div class="topmenu-head">
            &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl; float: left; width: 30%;" runat="server">

                <div class="DivFieldSection">
                    <%-- <input type="image" src="../Themes/Admin/Image/add.png" id="btnAdd" onclick="OpenAdd('','CustomerAdd.aspx');" name="btnAdd">--%>


                    <asp:ImageButton ID="btnAdd" OnClientClick="OpenProductDetail('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                        runat="server" />

                    <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                        runat="server" />
                    <asp:ImageButton ID="btnUp" CommandName="1"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزایش شماره ترتیب نمایش" ToolTip="افزایش شماره ترتیب نمایش"
                        OnClick="btnChangeNumber_Click" OnClientClick="javascript:return EditNumber(this)" ImageUrl="~/Themes/Admintheme/Image/Up.png" runat="server" />
                    <asp:ImageButton ID="btnDown"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کاهش شماره ترتیب نمایش" ToolTip="کاهش شماره ترتیب نمایش"
                        OnClick="btnChangeNumber_Click" CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Down.png" OnClientClick="javascript:return EditNumber(this)" runat="server" />


                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                        runat="server" />
                    <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                        data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                </div>
            </asp:Panel>


        </div>

        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; float: right; width: 100%;" runat="server">

            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    <asp:HiddenField ID="hfId" runat="server" />

                    <dx:ASPxTreeList ID="treeList" OnHtmlRowPrepared="treeList_HtmlRowPrepared" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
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

                            <dx:TreeListTextColumn Caption="عنوان "  FieldName="Title" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right" >
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListDataColumn VisibleIndex="2" FieldName="Row" Caption=" ترتیب نمایش">
                                <DataCellTemplate>
                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListCheckColumn Caption="نمایش به عنوان فیلد مختصر" FieldName="ShowTopPage" VisibleIndex="6"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListCheckColumn>


                            <dx:TreeListDataColumn VisibleIndex="7">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" OnClientClick='<%# Convert.ToInt32( Eval("ParentId"))==0? ("OpenProductDetail("+Eval("Id")+")"):"OpenSubGroup("+Eval("Id")+","+Eval("ParentId")+")"%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"  Visible='<%#(bool)Check(2) %>' 
                                        Width="15px" Height="15px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>


                            <dx:TreeListDataColumn VisibleIndex="8" FieldName="Add" Caption=" ">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btbAdd" CommandName="AddRow" Style='<%# Convert.ToInt32( Eval("ParentId"))==0?"visibility:visible": "visibility:hidden" %>' runat="server" OnClientClick='<%# "OpenSubGroup(0,"+Eval("Id")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" Visible='<%#(bool)Check(3) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                                        Width="15px" Height="15px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>


                            <dx:TreeListDataColumn VisibleIndex="8" FieldName="Add" Caption="مقدار فیلد">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btbAdd" CommandName="AddRow" Style='<%#  Eval("Type").ToString()==""?"visibility:hidden": (   (Convert.ToInt32( Eval("Type"))==3 || Convert.ToInt32( Eval("Type"))==5 ) && Convert.ToBoolean( Eval("IsDependence"))==false?"visibility:visible": "visibility:hidden") %>' runat="server"
                                        OnClientClick='<%# "OpenValue("+Eval("Id")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        Width="15px" Height="15px" ToolTip="مقدار فیلد"  Visible='<%#(bool)Check(45) %>' />
                                    <asp:ImageButton ID="btnDependence" Style='<%# Eval("Type").ToString()==""?"visibility:hidden": ( (Convert.ToInt32( Eval("Type"))==5 || Convert.ToInt32( Eval("Type"))==3) && Convert.ToBoolean( Eval("IsDependence"))==true ?"visibility:visible": "visibility:hidden") %>'
                                        runat="server" OnClientClick='<%# "OpenDependence("+Eval("Id")+","+Eval("TextType")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" Width="15px" Height="15px" ToolTip="تعریف وابستگی"  Visible='<%#(bool)Check(44) %>' />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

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
                    <asp:PlaceHolder ID="Pg" runat="server"></asp:PlaceHolder>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>


    </asp:Panel>
    <script type="text/javascript">
$(document).ready(function () {
    $("#Add").dialog({
        autoOpen: false
    ,width: 800,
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
