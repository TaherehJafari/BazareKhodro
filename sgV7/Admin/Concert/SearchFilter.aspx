<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SearchFilter.aspx.cs" Inherits="Admin_Concert_SearchFilter" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>




<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">


    <link href="../../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
    <script src="../../Themes/Admintheme/Module/jquery-ui_1.9.1.js"></script>
    <link href="../../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet" type="text/css" />
    <script src="../../Themes/Template/Js/InsertTemplateForm.js"></script>
    <link href="../../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <title></title>
    <style>
        .content {
            height: 150px;
            padding-top: 75px;
            text-align: center;
            background-color: #F9F9F9;
            font-size: 48px;
        }

        .Label {
            float: right;
            font-family: 'B Yekan';
            font-size: 13px;
            direction: rtl;
            width: 158px !important;
  
        }
    </style>
    <script type="text/javascript">
        function SuccessSubmit() {
           window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

        function OpenValue(Id, PositionId, FieldId) {

            var p = $("#" + PositionId);
            var position = p.offset();

            $('#AddProduct').dialog({
                position: ['top', position.top]
            });

            $("#AddProduct").empty();
            $("#AddProduct").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=DetailValuesAdd.aspx?Id=' + Id + '&FieldId=' + FieldId + '></iframe>');
            $("#AddProduct").dialog('open');
        }

        function isNumber(e) {
            if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                //display error message
                return false;
            }
        }
    
    </script>
    <script type="text/javascript">


        $(document).ready(function () {
            $("#AddProduct").dialog({
                autoOpen: false,
                close: function (event, ui) {
                    RefreshPage();
                },
                width: 800,
                modal: true
            });
        });

        function ShowMsg(Msg) {
            alert("safd");
            alert(Msg);
        }



        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#AddProduct").dialog({
                    autoOpen: false,
                    close: function (event, ui) {
                        RefreshPage();
                    },
                    width: 800,
                    modal: true
                });
            }
        }

       

    </script>

</head>
<body>
    <form id="form1" runat="server">
         <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <asp:Panel ID="Panel3" GroupingText="اعمال فیلترهای جستجو" Style="direction: rtl;" runat="server">
       
        
       
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSave" EventName="Click" />
                   <%--<asp:AsyncPostBackTrigger ControlID="rbType" EventName="SelectedIndexChanged" />--%>
                </Triggers>
                <ContentTemplate>
                 <%--   <asp:RadioButtonList ID="rbType" runat="server" OnSelectedIndexChanged="rbType_SelectedIndexChanged" AutoPostBack="True">
                        <asp:ListItem Value="0">سالن های کنسرت،تئاتر و استخر</asp:ListItem>
                        <asp:ListItem Value="1" Selected="True">سالن های ورزشی و اجتماعات</asp:ListItem>
                      
                    </asp:RadioButtonList>--%>
                     <%--<div style="height:400px;overflow:auto;width:50%">
                    <dx:ASPxTreeList ID="treeviewList" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="HallId" ParentFieldName="IdParent" AutoGenerateServiceColumns="True"
                        RightToLeft="True" DataCacheMode="Enabled"
                        CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                        Theme="Aqua" SettingsPager-AlwaysShowPager="True"
                        SettingsPager-NumericButtonCount="50">
                        <images spritecssfilepath="App_Themes/Aqua/{0}/sprite.css">
                            <LoadingPanel Url="~/Themes/Concert/images/Loading1.gif">
                            </LoadingPanel>
                        </images>
                        <settingsloadingpanel imageposition="Top" />
                        <settings gridlines="Both" />
                        <settingsbehavior allowfocusednode="True" focusnodeonload="false" />
                        <clientsideevents />
                        <columns>
                            <dx:TreeListTextColumn Caption="Check " FieldName="Check" Visible="false" VisibleIndex="0"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                                                     
                            

                             <dx:TreeListDataColumn FieldName="Title" Caption="عنوان" VisibleIndex="1">
                                <DataCellTemplate>
                                    <asp:Label runat="server" id="Label2" text='<%#Eval("Name").ToString() %>' ></asp:Label>
                                      
                                </DataCellTemplate>
                                 <CellStyle HorizontalAlign="Right" ></CellStyle>
                                 
                            </dx:TreeListDataColumn>
                
                        </columns>

                        <styles cssfilepath="~/App_Themes/Aqua/{0}/styles.css" csspostfix="Aqua">
                            <Node Font-Size="9pt">
                            </Node>
                            <CustomizationWindowContent VerticalAlign="Top">
                            </CustomizationWindowContent>
                        </styles>
                        <imageseditors>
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
                        </imageseditors>
                        <settingspager alwaysshowpager="True" numericbuttoncount="50">
                        </settingspager>
                        <settingscustomizationwindow enabled="True" />
                        <settingsselection enabled="true" recursive="true" />

                    </dx:ASPxTreeList>
                </div>--%>
                    <div style="direction:rtl;width:50%" >
                    <asp:Repeater ID="rpParent" runat="server" OnItemDataBound="rpParent_ItemDataBound">
                        <ItemTemplate>
                            <div class="Clear" id="Parent" style="background-color: #3289a7  !important;">
                                <div class="divRight" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label" style="font-size: 14pt; color: white"><%#Eval("Title")%></div>
                                    </div>
                                </div>
                            </div>
                            <div class="Clear" id="Chield" style="background-color: #EEF4F4 !important;">
                                <div class="divRight">
                                    <div style="text-align:right;padding:10px;">
                                        <asp:Repeater ID="rpPChield" runat="server" OnItemDataBound="rpPChield_ItemDataBound">
                                            <ItemTemplate>
                                                <div class="Clear" style="border-bottom-width: medium; border-bottom-style: ridge; margin-top: 10px; padding-bottom: 10px" runat="server" id="dvMain" visible="true">
                                                    <div class="divRight" style="width: 600px">
                                                        <div class="DivFieldSection">

                                                            <asp:HiddenField ID="hfId" Value='<%#Eval("SearchParamId")%>' runat="server" />
                                                            <asp:HiddenField ID="hfType" Value='<%#Eval("Type")%>' runat="server" />

                                                            <asp:Label ID="Label1" runat="server" Style="color: #43778f; float: right; font-size: 12pt; font-weight: bold;"
                                                                Text='<%# Container.ItemIndex + 1 +")"+Eval("Title")%>'></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="Clear" id="Value">
                                                        <asp:Repeater ID="rpValue" runat="server">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hfIdDetail" Value='<%#Eval("SearchParamValueId")%>' runat="server" />
                                                                <asp:CheckBox ID="chbSelect" runat="server" Checked='<%#((Eval("spvr").ToString()==""?false:true))%>'  />
                                                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("Title")%>'></asp:Label>



                                                                <br />
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                        </div>
                    <br />
                    <div style="text-align:right">
                    <asp:LinkButton id="btnSave" cssClass="btn btn-info" runat="server" OnClick="btnSave_Click">ثبت اطلاعات</asp:LinkButton>
                        </div>
                </ContentTemplate>
            </asp:UpdatePanel>
      
        <div id="AddProduct" style="overflow: none; display: none">
        </div>
        </asp:Panel>
     </form>
</body>
</html>
    

