<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductDetailShow.aspx.cs" Inherits="Admin_ProductDetailShow" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register assembly="DevExpress.Web.ASPxTreeList.v15.2" namespace="DevExpress.Web.ASPxTreeList" tagprefix="dx" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
<script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
        
    <%--<script type="text/javascript" >
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>--%>
</head>
<body>
 <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional"  >
        <contenttemplate>
   <div class="DivFieldsContainerSection">
               <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نوع</div>
<asp:DropDownList ID="drpType" Width="135px" runat="server" Enabled="false"></asp:DropDownList>
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">




               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">عنوان خصوصیت</div>
        <asp:Label runat="server" ID="txtTitle"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>

           
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
    <!--  <div class="DivFieldSection"  >
        <div  class="Label">مقدار</div>
        <asp:TextBox runat="server" ID="txtValue" Rows="2" TextMode="MultiLine"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div> -->
                   برای نوع گزینه ای و کشویی پر کردن این فیلد اجباری می باشد پارامتر ها را به صورت (بلی،خیر) با کاما جدا کنید
            </div>
         </div>
         <br />

        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">اجباری بودن فیلد</div>
             <asp:CheckBox ID="ChbRequiredField" Checked="true" runat="server" Enabled="false"/>
      </div>
            </div>
         </div>
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">نمایش در لیست جستجو</div>
             <asp:CheckBox ID="chShowSearch" runat="server" Enabled="false"/>
      </div>
            </div>
         </div>
               <asp:Panel ID="Panel2" GroupingText=" "  style="direction:rtl"  runat="server">


        <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%"  
            KeyFieldName="Id" ParentFieldName="IdParent" AutoGenerateServiceColumns="True" 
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

                <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="2"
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
                <SettingsPager AlwaysShowPager="True" NumericButtonCount="50">
             </SettingsPager>
            <SettingsCustomizationWindow Enabled="True" />
             <SettingsSelection Enabled="True" Recursive="true"/>
        </dx:ASPxTreeList>


    </asp:Panel>
         <br />
      
</contenttemplate>
          <Triggers>
        <%--<asp:PostBackTrigger ControlID = "btnSubmit"/>--%>
    </Triggers>
       </asp:UpdatePanel>
    </form>
</body>
</html>
