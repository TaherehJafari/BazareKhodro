<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AccessToManager.aspx.cs" Inherits="Admin_Concert_AccessToManager" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script>
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                  document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
            document.getElementById("txtManager").focus(); 
          }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
      <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                       <td>تهیه کننده
                        </td>
                        <td>
                            <asp:TextBox id="txtManager"  runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>

      <div style="text-align:left;">
           <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
            <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
      <asp:ImageButton ID="btnBack"  ImageUrl="~/Themes/Admintheme/Image/back.png" 
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />
        </div>

    <asp:Panel ID="Panel3" GroupingText="منو" Style="direction: rtl; width: 100%; float: right;" runat="server">
          <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
        MessageType="Submit" Visible="False" />
    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%"
        KeyFieldName="Id" ParentFieldName="" AutoGenerateServiceColumns="True"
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
        <ClientSideEvents />
        <Columns>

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






            <dx:TreeListTextColumn Caption=" " FieldName="Id" VisibleIndex="3" Visible="false"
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
        <SettingsSelection Enabled="True" Recursive="False" />
    </dx:ASPxTreeList>
    <br />
        <div align="right" dir="rtl">
    <asp:LinkButton ID="btnSave" CssClass="btn btn-success " runat="server" OnClick="btnSave_Click">ذخیره اطلاعات</asp:LinkButton>
            <br />
            </div>
        </asp:Panel>
</asp:Content>

