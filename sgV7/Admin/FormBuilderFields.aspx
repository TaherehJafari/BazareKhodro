<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="FormBuilderFields.aspx.cs" Inherits="Admin_FormBuilderFields" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>تعریف فیلد</title>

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

        .goback {
  background-color: rgba(185, 17, 24, 0.9) !important;

  background-position: left 4px center;
  background-repeat: no-repeat;
  border: 1px solid #044111 !important;
  border-radius: 5px;
  color: #fff;
  margin-right: 5px;
  padding: 5px 10px 5px 23px;
  margin:10px 0;
}

    </style>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">


        function SuccessSubmit(Msg) {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }


        function OnTreeViewNodeClick(s, e) {
           $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }



      
        function OpenValue(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderValuesAdd.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        } 
        function OpenDependence(Id, FieldId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderValuesAdd.aspx?Id=' + Id + '&FieldId=' + FieldId + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenDefaultval(Id, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderDefaultValue.aspx?Id=' + Id + '&Type=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }
        //function OpenParent(Id, FormId) {

        //    $("#Add").empty();
        //    $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderFieldsAdd.aspx?Id=' + Id + '&ParentId=0'+ '&Type=1&Form=' + FormId + '></iframe>');
        //   // $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderParentAdd.aspx?Id=' + Id + '></iframe>');
        //    $("#Add").dialog('open');
        //}
        function OpenShowStatus(Id, FieldId) { 
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderGroupShow.aspx?Id=' + Id + '&FieldId=' + FieldId + '></iframe>');
            $("#Add").dialog('open');
        }
        
        function OpenSubGroup(Id, ParentId) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderFieldsAdd.aspx?Id=' + Id + '&ParentId=' + ParentId + '&Form=' + '<%=Request.QueryString["Form"]%> '+ '></iframe>');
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

       <%-- function SelectAllCheckboxes(chk) {
            $('#<%=treeList.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                 if (this != chk) {
                     this.checked = chk.checked;
                 }
             });
         }--%>

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="تعریف فیلد" Style="direction: rtl; font-family: Tahoma"
        runat="server">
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


                   <%-- <asp:ImageButton ID="btnAdd" OnClientClick="OpenParent('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                        runat="server" />--%>
                    
                    <asp:ImageButton ID="btnAdd" OnClientClick="OpenSubGroup(0,0)" ImageUrl="~/Themes/Admintheme/Image/add.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                        runat="server" />

                    <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                        runat="server" />
                    <asp:ImageButton ID="btnUp" CommandName="1"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ترتیب نمایش" ToolTip="ترتیب نمایش"
                        OnClick="btnChangeNumber_Click" OnClientClick="javascript:return EditNumber(this)" ImageUrl="~/Themes/Admintheme/Image/Down.png" runat="server" />
                    <asp:ImageButton ID="btnDown"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ترتیب نمایش" ToolTip="ترتیب نمایش"
                        OnClick="btnChangeNumber_Click" CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Up.png" OnClientClick="javascript:return EditNumber(this)" runat="server" />

                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                        runat="server" />
                    <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                        data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />

                    <asp:ImageButton ID="btnback"  Style="float: left" ImageUrl="~/Themes/Admintheme/Image/back.png" 
                        runat="server" />
                     <asp:Button ID="btnoutput"  Style="float: left" Text="تنظیمات خروجی فرم"
                        runat="server" CssClass="goback"/>
                       <asp:Button ID="btnChangeOrder"   OnClick="btnChangeOrder_Click"   Style="float: left;background-color:#00c0ff99 !important" Text="اعمال ترتیب نمایش "  
                        runat="server" CssClass="goback"/>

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
                    <br />
                    <dx:ASPxTreeList ID="treeList" OnHtmlRowPrepared="treeList_HtmlRowPrepared" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True" 
                        RightToLeft="True" DataCacheMode="Enabled" SettingsPager-PageSize="30" 
                        CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" 
                        Theme="Aqua" SettingsPager-AlwaysShowPager="True"
                        SettingsPager-NumericButtonCount="30">
                        <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                            <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <SettingsLoadingPanel ImagePosition="Top" />
                        <Settings GridLines="Both" />
                        <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
                        <ClientSideEvents FocusedNodeChanged="OnTreeViewNodeClick" />
                        <Columns>

                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Label" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            
                            <dx:TreeListDataColumn VisibleIndex="2" FieldName="Row" Caption=" ترتیب نمایش">
                                <DataCellTemplate>
                                 <%--   <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>--%>
                                    <asp:TextBox Id="txtNumber" style="max-width:60px;text-align:center;" runat="server" Text='<%#Eval("Number")%>'></asp:TextBox>
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListDataColumn VisibleIndex="7">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnEdit"  Visible='<%#(bool)Check(2) %>'  CommandName="EditRow" OnClientClick='<%# "OpenSubGroup(" +Eval("Id") +","+Eval("ParentId") + ")"%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" />

                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListDataColumn VisibleIndex="8" FieldName="Add" Caption=" ">
                                <DataCellTemplate>
                                    <%--<asp:ImageButton ID="btbAdd" CommandName="AddRow" Style='<%# Convert.ToInt32( Eval("ParentId"))==0?"visibility:visible": "visibility:hidden" %>' runat="server" OnClientClick='<%# "OpenSubGroup(0,"+Eval("Id")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                                        Width="15px" Height="15px" />--%>
                                    <asp:ImageButton ID="btbAdd" CommandName="AddRow" Style='<%# Convert.ToInt32( Eval("Type"))==17?"visibility:visible": "visibility:hidden" %>' runat="server" OnClientClick='<%# "OpenSubGroup(0," +Eval("Id") +")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                                        Width="15px" Height="15px" />
                                    <asp:ImageButton ID="ImageButton2" CommandName="Addgroup" Style='<%# Convert.ToInt32( Eval("Type"))==17?"visibility:visible": "visibility:hidden" %>' runat="server"  OnClientClick='<%# "OpenShowStatus("+Eval("Id")+","+Eval("Value1")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/show.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تعیین وضعیت نمایش" ToolTip="تعیین وضعیت نمایش" Visible="false"
                                         />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListDataColumn VisibleIndex="8" FieldName="Add" Caption="مقدار فیلد">
                                <DataCellTemplate>

                                    <asp:ImageButton ID="btbAdd" CommandName="AddRow" Visible='<%#(bool)Check(33) %>' Style='<%#  Eval("Type").ToString()==""?"visibility:hidden": (( Convert.ToInt32( Eval("Type"))==12 ||  Convert.ToInt32( Eval("Type"))==13 || Convert.ToInt32( Eval("Type"))==14 || Convert.ToInt32( Eval("Type"))==15)  && Convert.ToBoolean( Eval("IsDependence"))==false?"visibility:visible": "visibility:hidden") %>' runat="server"
                                        OnClientClick='<%# "OpenValue("+Eval("Id")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                                        Width="15px" Height="15px" ToolTip="مقدار فیلد" />

                                    <asp:ImageButton ID="ImageButton1" Style='<%#  Eval("Type").ToString()==""?"visibility:hidden": (( Convert.ToInt32( Eval("Type"))==12 ||  Convert.ToInt32( Eval("Type"))==13|| Convert.ToInt32( Eval("Type"))==14|| Convert.ToInt32( Eval("Type"))==15||Convert.ToInt32( Eval("Type"))==30||Convert.ToInt32( Eval("Type"))==31) && Convert.ToBoolean( Eval("IsDependence"))==true ?"visibility:visible": "visibility:hidden") %>'
                                        runat="server" OnClientClick='<%# "OpenDependence("+Eval("Id")+","+Eval("Value1")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" Width="15px" Height="15px" ToolTip="تعریف وابستگی" />

                                     <asp:ImageButton ID="ImageButton3" Style='<%#  Eval("Type").ToString()==""?"visibility:hidden": (( Convert.ToInt32( Eval("Type"))==16 ||  Convert.ToInt32( Eval("Type"))==17|| Convert.ToInt32( Eval("Type"))==18|| Convert.ToInt32( Eval("Type"))==27) ?"visibility:hidden": "visibility:visible") %>'
                                        runat="server" OnClientClick='<%# "OpenDefaultval("+Eval("Id")+","+Eval("Type")+")"%>' ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" Width="15px" Height="15px" ToolTip="مقدار پیش فرض"  Visible='<%#(bool)Check(32) %>' />

                                   <%-- <asp:ImageButton ID="ImageButton2" Style='<%#  Eval("Type").ToString()==""?"visibility:hidden": (Convert.ToInt32( Eval("Type"))!=17 ?"visibility:visible": "visibility:hidden") %>'
                                        runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" OnClientClick='<%# "OpenGroup("+Eval("Id")+")"%>' Width="15px" Height="15px" ToolTip="تخصیص گروه" />--%>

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
                        <SettingsPager AlwaysShowPager="True" NumericButtonCount="30" Mode="ShowPager">
                        </SettingsPager>
                        <SettingsCustomizationWindow Enabled="True" />
                        <SettingsSelection Enabled="True" Recursive="true"  />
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
            , width: 800,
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
