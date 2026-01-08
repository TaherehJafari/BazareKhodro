<%@ Page Title="" Language="C#" EnableEventValidation="false"   AutoEventWireup="true" CodeFile="Province.aspx.cs" Inherits="Admin_ProvinceAdd" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register assembly="DevExpress.Web.ASPxTreeList.v15.2" namespace="DevExpress.Web.ASPxTreeList" tagprefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
   <script type="text/javascript">
       function OpenProvince(Id, Type) {
           $("#Add").empty();
           $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=ProvinceAdd.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
           $("#Add").dialog('open');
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
  
       <asp:HiddenField ID="hfId" runat="server" />

<div id="Add" style="overflow:none;display:none" >

</div>


    &nbsp;<asp:Panel ID="Panel1" GroupingText=""  style="direction:rtl"  runat="server">

        <div class="DivFieldSection">
       <%-- <input type="image" src="../Themes/Admin/Image/add.png" id="btnAdd" onclick="OpenAdd('','CustomerAdd.aspx');" name="btnAdd">--%>


                   <asp:ImageButton ID="btnAdd"  OnClientClick="OpenProvince(0,0);"  ImageUrl="~/Themes/Admintheme/Image/add.png"
                       data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
            runat="server" />

               <asp:ImageButton ID="imgBtnDelete"  OnClick="imgBtnDelete_Click"     OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow"   ImageUrl="~/Themes/Admintheme/Image/Delete.png" 
                   data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                       runat="server" />
         

                  <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"    ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                      data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
            runat="server"  />                                              </div>
    </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" "  style="direction:rtl"  runat="server">
         <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional" >
    <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnRefresh"   EventName="Click"/>
        <asp:AsyncPostBackTrigger ControlID="btnAdd"   EventName="Click"/>

    
    </Triggers>



        <contenttemplate>
       
         <asp:UpdateProgress id="updateProgress" runat="server">
         <ProgressTemplate>
            <div >
		<div class="raDiv">

		</div><div class="raTransp">

		</div>
	</div>
         </ProgressTemplate>
         </asp:UpdateProgress>


         <dx:ASPxTreeList ID="treeList"    runat="server" AutoGenerateColumns="False" Width="100%" 
            KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True" 
             RightToLeft="True" DataCacheMode="Enabled" SettingsPager-PageSize="50"
            CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" 
            Theme="Aqua" SettingsPager-AlwaysShowPager="True"  
                SettingsPager-NumericButtonCount="50" 
     
               >
            <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                <LoadingPanel Url="App_Themes/Aqua/TreeList/Loading.gif">
                </LoadingPanel>
            </Images>
            <SettingsLoadingPanel ImagePosition="Top" />
            <Settings GridLines="Both" />
            <SettingsBehavior AllowFocusedNode="True" FocusNodeOnLoad="false" />
            <ClientSideEvents  FocusedNodeChanged="OnTreeViewNodeClick" />
            <Columns>

                <dx:TreeListTextColumn Caption="نام " FieldName="Name" VisibleIndex="0"
                    HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                    <HeaderStyle HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                </dx:TreeListTextColumn>
       
     


             <dx:TreeListDataColumn VisibleIndex="1" FieldName="Add" Caption=" "  >
       <DataCellTemplate>
     <asp:ImageButton ID="btnAdd" CommandName="EditRow"  Visible='<%#(bool)Check(21) %>' OnClientClick='<%# "OpenProvince(0,"+Eval("Id")+")" %>'    runat="server"   ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png"
                             
         data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="زیر منو" ToolTip="زیر منو"
            Width="15px" Height="15px"     />



       </DataCellTemplate>
       </dx:TreeListDataColumn>

       <dx:TreeListDataColumn VisibleIndex="2">
       <DataCellTemplate>
     <asp:ImageButton ID="btnEdit" CommandName="EditRow" OnClientClick='<%# "OpenProvince("+Eval("Id")+",0)" %>'    runat="server"  ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"  Visible='<%#(bool)Check(2) %>'
                                Width="15px" Height="15px" 
         data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
            />

       </DataCellTemplate>
       </dx:TreeListDataColumn>
                
    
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
             <SettingsPager  NumericButtonCount="50" Mode="ShowPager" PageSize="20">
             </SettingsPager>
            <SettingsCustomizationWindow Enabled="True" />
        </dx:ASPxTreeList>

     

            


       </contenttemplate>
       </asp:UpdatePanel>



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
