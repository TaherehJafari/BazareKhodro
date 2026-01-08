<%@ Control Language="C#" AutoEventWireup="true" CodeFile="InsertTemplateForm.ascx.cs" Inherits="Admin_InsertTemplateForm" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<style>
    .dxpcLite{
        top:0 !important
    }
    .dxhe-unselectablePopup{
        height:600px;
        overflow:scroll;
    }
</style>
<dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="loadingPanel">
</dx:ASPxLoadingPanel>
<dx:ASPxGridView ID="ASPxGridView1" runat="server" 
    AutoGenerateColumns="False" Width="400px" ClientInstanceName="templatesGrid"
    KeyFieldName="Id" KeyboardSupport="True">
    <Columns>

      
<dx:GridViewDataColumn VisibleIndex="0">
    <DataItemTemplate>
        <asp:Image ID="Img" runat="server"   ImageUrl='<%#"~/Themes/Template/Image/"+ Eval("Image") %>' />
    </DataItemTemplate>

</dx:GridViewDataColumn>

        <dx:GridViewDataTextColumn FieldName="Name" VisibleIndex="1">
        </dx:GridViewDataTextColumn>






<dx:GridViewDataColumn VisibleIndex="3">
    <DataItemTemplate>
        <asp:HyperLink ID="HyperLink1" NavigateUrl='<%#"~/SampleCode.aspx?Id="+ Eval("Id") %>' runat="server" Target="_blank">
        <asp:Image ID="Img" runat="server"  ImageUrl="~/Themes/Admintheme/Image/Search.png" />

        </asp:HyperLink>
    </DataItemTemplate>

</dx:GridViewDataColumn>

        <dx:GridViewDataTextColumn FieldName="Html" Visible="False" VisibleIndex="3">
        </dx:GridViewDataTextColumn>
    </Columns>
    <SettingsBehavior AllowFocusedRow="True" />
    <SettingsPager Mode="ShowAllRecords">
    </SettingsPager>
    <Settings ShowColumnHeaders="False" />
    <ClientSideEvents RowDblClick="OnGridRowDblClick" />
</dx:ASPxGridView>

<div style="margin-top: 10px">
    <dx:ASPxCheckBox ID="OverwriteCheckBox" runat="server" Checked="True" Text="محتوای جایگزین متن داخل ویرایشگر شود "
        ClientInstanceName="overwriteCheckBox">
    </dx:ASPxCheckBox>
</div>
