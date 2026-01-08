<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PageIndexAdd.aspx.cs" Inherits="Admin_PageIndex" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register assembly="DevExpress.Web.ASPxTreeList.v15.2" namespace="DevExpress.Web.ASPxTreeList" tagprefix="dx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admin/Js/jquery.min.js"></script>
<script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>
        
    <script type="text/javascript" >
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        
        function fail(Msg) {
            success(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional"  >
        <contenttemplate>
   <div class="DivFieldsContainerSection">
               <div class="Clear">
               <div class="divRight" style="width:900px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نوع</div>
     <asp:RadioButtonList ID="rdType" RepeatLayout="Table" RepeatDirection="Vertical" RepeatColumns="5"   AutoPostBack="true" runat="server" OnSelectedIndexChanged="rdType_SelectedIndexChanged"></asp:RadioButtonList>
               <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqTypeId" Display="Dynamic" ControlToValidate="rdType" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">عنوان</div>
        <asp:TextBox runat="server" ID="txtTitle"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear" id="Count" runat="server">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">تعداد</div>
        <asp:TextBox runat="server" ID="txtCountProduct"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />

        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نمایش</div>
             <asp:CheckBox ID="ChbIsShow" Checked="true" runat="server" />
      </div>
            </div>
         </div>

      <br />
        <asp:Panel ID="PlcProduct" runat="server" style="display:none" >


            <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%"  
            KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True" 
             RightToLeft="True" DataCacheMode="Enabled" 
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
            <ClientSideEvents  />
            <Columns>

  

                  <dx:TreeListTextColumn Caption="Check " FieldName="Check" Visible="false" VisibleIndex="0"
                    HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                    <HeaderStyle HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                </dx:TreeListTextColumn>

                <dx:TreeListTextColumn Caption="نام " FieldName="Name" VisibleIndex="1"
                    HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                    <HeaderStyle HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                </dx:TreeListTextColumn>
       
         <dx:TreeListTextColumn Caption="ProductId " Visible="false" FieldName="ProductId" VisibleIndex="2"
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
             <SettingsPager AlwaysShowPager="True" NumericButtonCount="50">
             </SettingsPager>
            <SettingsCustomizationWindow Enabled="True" />
             <SettingsSelection Enabled="True" Recursive="true"/>
        </dx:ASPxTreeList>

      </asp:PlaceHolder>
      </asp:Panel>
          <div id="Div3" class="DivFieldSection">
<asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit"  onclick="btnSubmit_Click" />
          </div>
</contenttemplate>
          <Triggers>
        <asp:PostBackTrigger ControlID = "btnSubmit"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>