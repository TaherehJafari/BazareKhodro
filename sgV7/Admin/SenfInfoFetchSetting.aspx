<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfInfoFetchSetting.aspx.cs" Inherits="Admin_SenfInfoFetchSetting" %>

<!DOCTYPE html>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <style>
        #treeList {
            display: block;
            overflow-x: auto;
        }
    </style>
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="col-md-12 col-sm-12 col-xs-12" style="direction: rtl">
                    <span style="width: 100px; display: inline-block;">آدرس سایت :</span>
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <asp:TextBox ID="txtUrl" runat="server" class="form-control" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv" ControlToValidate="txtUrl" ForeColor="Red" ValidationGroup="vgCheck" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                    <br />
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <span style="width: 100px; display: inline-block;">مسیر نود :</span>
                        <asp:TextBox ID="txtNode" runat="server" class="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv2" ControlToValidate="txtNode" ForeColor="Red" ValidationGroup="vgCheck" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>
                    <br />
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <asp:Button ID="btnCheckNode" runat="server" CommandName="Node" Text="چک" ValidationGroup="vgCheck" OnClick="btnCheckNode_Click" Width="10%" CssClass="btn btn-primary" /><br />
                    </div>
                    <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                        <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                    </div>
                    <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                        <dx:ASPxTreeList Visible="false" ID="treeList" runat="server" AutoGenerateColumns="False"
                            KeyFieldName="Id" ParentFieldName="IdParnet" AutoGenerateServiceColumns="True"
                            RightToLeft="True" DataCacheMode="Enabled" SettingsPager-PageSize="50"
                            CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                            Styles-AlternatingNode-Wrap="true"
                            Theme="Aqua" SettingsPager-AlwaysShowPager="True" SettingsBehavior-AutoExpandAllNodes="true"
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
                                <dx:TreeListTextColumn Caption="نام " FieldName="Name" VisibleIndex="0"
                                    HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Right">
                                    </CellStyle>
                                </dx:TreeListTextColumn>
                                <dx:TreeListDataColumn VisibleIndex="1" Width="40%" FieldName="Row" Caption="توضیحات">
                                    <DataCellTemplate>
                                        <asp:Label ID="lblNumber" runat="server" Style="width: 600px; overflow: scroll; float: right" Text='<%#Eval("Matn")%>'></asp:Label>
                                    </DataCellTemplate>
                                </dx:TreeListDataColumn>
                                <dx:TreeListDataColumn VisibleIndex="2" FieldName="Row" Caption="آدرس">
                                    <DataCellTemplate>
                                        <dx:ASPxLabel ID="ASPxLabel1" Style="width: 600px; overflow: scroll; float: right" runat="server" EncodeHtml="False"
                                            Text='<%#Eval("Adress")%>'>
                                        </dx:ASPxLabel>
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
                            <SettingsPager AlwaysShowPager="True" NumericButtonCount="50" Mode="ShowPager">
                            </SettingsPager>
                            <SettingsCustomizationWindow Enabled="True" />
                        </dx:ASPxTreeList>
                    </div>
                </div>
                <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                    <asp:Panel GroupingText="لینک صفحه داخلی" Direction="RightToLeft" ID="Panel3" runat="server">
                        <div class="">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                مسیر نود لینک  
                            <asp:TextBox ID="txtLink" Width="100%" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="txtLink" runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static"
                                    ID="RequiredFieldValidator2" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                                مشخصه  
                            <asp:TextBox ID="txtLinkAttr" runat="server" CssClass="form-control"></asp:TextBox>


                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-6 form-group " style="margin-top: 20px;">
                                <asp:Button ID="btnCheckAtrr" CommandName="Link" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="26%" />
                            </div>
                            <div style="" class="col-md-6 col-sm-6 col-xs-6 form-group ">
                                <asp:HyperLink ID="lblLink" Target="_blank" runat="server"></asp:HyperLink>
                            </div>

                        </div>
                    </asp:Panel>
                </div>
                <div style="" class="col-md-12 col-sm-12 col-xs-12 ">
                    <asp:Panel GroupingText="عنوان" Direction="RightToLeft" ID="Panel21" runat="server">
                        <div class="">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                مسیر نود عنوان  
                            <asp:TextBox ID="txtTitle" Width="100%" TextMode="MultiLine" runat="server" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="txtTitle" runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static"
                                    ID="rfvTitle" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-md-4 col-sm-4 col-xs-4 form-group ">
                                مشخصه  
                            <asp:TextBox ID="txtTitleAttr" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group  " style="margin-top: 21px;">
                                <asp:DropDownList ID="drpTitle" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="از آدرس سایت" Value="url"></asp:ListItem>
                                    <asp:ListItem Text="از آدرس لینک" Value="thisurl"></asp:ListItem>
                                </asp:DropDownList>

                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group  " style="margin-top: 21px;">
                                <asp:Button ID="btnCheckTitle" CommandName="Title" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="43%" />
                            </div>
                        </div>
                        <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                            <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label>
                        </div>

                    </asp:Panel>
                </div>
                <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                    <asp:Panel GroupingText="قیمت" Direction="RightToLeft" ID="Panelpr" runat="server">
                        <div class="">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                مسیر نود قیمت  
                            <asp:TextBox ID="txtPrice" Width="100%" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="txtPrice" runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static"
                                    ID="rfvPrice" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-md-4 col-sm-4 col-xs-4 form-group ">
                                مشخصه  
                            <asp:TextBox ID="txtPriceAttr" Width="100%" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group " style="margin-top: 21px;">
                                <asp:DropDownList ID="drpPrice" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="از آدرس سایت" Value="url"></asp:ListItem>
                                    <asp:ListItem Text="از آدرس لینک" Value="thisurl"></asp:ListItem>
                                </asp:DropDownList>

                            </div>

                            <div class="col-md-4 col-sm-4 col-xs-4" style="margin-top: 20px;">
                                <asp:Button ID="btnCheckPrice" CommandName="Price" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="43%" />

                            </div>
                        </div>
                        <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                            <asp:Label ID="lblPrice" runat="server" Text=""></asp:Label>
                        </div>

                    </asp:Panel>
                </div>
                <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                    <asp:Panel GroupingText="موجود بودن کالا" Direction="RightToLeft" ID="PanelHas" runat="server">
                        <div class="">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                مسیر نود موجود بودن کالا  
                            <asp:TextBox ID="txtHasProduct" Width="100%" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="txtHasProduct" runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static"
                                    ID="rfvHasProduct" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-md-4 col-sm-4 col-xs-4 form-group ">
                                مشخصه  
                            <asp:TextBox ID="txtHasProductAttr" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group " style="margin-top: 21px;">
                                <asp:DropDownList ID="drpHasProduct" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="از آدرس سایت" Value="url"></asp:ListItem>
                                    <asp:ListItem Text="از آدرس لینک" Value="thisurl"></asp:ListItem>
                                </asp:DropDownList>

                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4" style="margin-top: 20px;">
                                <asp:Button ID="btnCheckExists" CommandName="HasProduct" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="43%" />
                            </div>
                            <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                <asp:Label ID="lblHasProduct" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                    <asp:Panel GroupingText="تاریخ" Direction="RightToLeft" ID="Panel7" runat="server">
                        <div class="">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                مسیر نود تاریخ  
                            <asp:TextBox ID="txtDate" Width="100%" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group ">
                                مشخصه  
                            <asp:TextBox ID="txtDateAttr" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group " style="margin-top: 20px;">
                                <asp:DropDownList ID="drpDate" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="از آدرس سایت" Value="url"></asp:ListItem>
                                    <asp:ListItem Text="از آدرس لینک" Value="thisurl"></asp:ListItem>
                                </asp:DropDownList>

                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group " style="margin-top: 20px;">
                                <asp:Button ID="btnDate" CommandName="Date" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="43%" />
                            </div>

                            <div style="color: brown" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                y:year;&nbsp&nbsp&nbsp m=month;&nbsp&nbsp&nbsp d:day;&nbsp&nbsp&nbsp h:hour;&nbsp&nbsp&nbsp mi:minute;&nbsp&nbsp&nbsp s:second;
     <p></p>
                                w:هر چیزی  مثل کلمه یا اگر سال به صورت دو رقمی باشد
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                                فرمت تاریخ 
                                <asp:TextBox ID="txtFormatDate" Width="100%" runat="server" CssClass="form-control"></asp:TextBox>

                                <asp:Label ID="LblFormatCheck" runat="server" Width="150px" Text=""></asp:Label>
                            </div>
                            <div class="col-md-6 col-sm-6 col-xs-6 form-group " style="margin-top: 20px;">
                                <asp:Button ID="ChFormatCheck" runat="server" CommandName="CheckFormatdate" OnClick="btnCheckNode_Click" Text="چک فرمت" CssClass="btn btn-primary" Width="31%" />
                            </div>
                            <div style="" class="col-md-6 col-sm-6 col-xs-6 form-group ">
                                <asp:Label ID="lblDate" runat="server" Width="150px" Text=""></asp:Label>
                            </div>


                        </div>
                    </asp:Panel>
                </div>
                <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                    <asp:Panel GroupingText="تصویر" Direction="RightToLeft" ID="Panel6" runat="server">
                        <div class="">
                            <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                مسیر نود تصویر  
                            <asp:TextBox ID="txtImage" Width="100%" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="txtImage" runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static" ID="rfvPic" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group ">
                                مشخصه  
                            <asp:TextBox ID="drpImageAtrr" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group " style="margin-top: 21px;">
                                <asp:DropDownList ID="drpImage" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="از آدرس سایت" Value="Url"></asp:ListItem>
                                    <asp:ListItem Text="از آدرس لینک" Value="thisurl"></asp:ListItem>
                                </asp:DropDownList>

                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-4 form-group " style="margin-top: 20px;">
                                <asp:Button ID="btnImage" CommandName="Image" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="43%" />
                            </div>
                            <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                <asp:HyperLink ID="lblImage" Target="_blank" runat="server"></asp:HyperLink>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12">
                    <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                        آدرس ذخیره عکس
                        <asp:TextBox ID="txtPathImage" Width="100%" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                        D:\HostingSpaces\backlink\zibabook.ir\wwwroot\Upload\Image\Small
                    </div>
                    <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                        مسیر ذخیره عکس
                        <asp:TextBox ID="txtUrlImage" Width="100%" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                        http://zibabook.ir/upload/Image/Small/
                          
                    </div>
                </div>
                <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                    <asp:Panel GroupingText="صفحه بندی " Direction="RightToLeft" ID="Panel8" runat="server">
                        <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                            نوع صفحه بندی
                    <asp:DropDownList ID="drpTypePage" OnSelectedIndexChanged="drpTypePage_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control">
                        <asp:ListItem Text="صفحه بندی با استفاده از کلید بعدی" Value="1"></asp:ListItem>
                        <asp:ListItem Text="آدرس صفحه با پارامتر" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                            <asp:Label ID="lblPagedesc" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="">
                            <div class="">
                                <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                    صفحه بندی  
                            <asp:TextBox ID="txtPage" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4 col-sm-4 col-xs-4 form-group ">
                                    مشخصه  
                            <asp:TextBox ID="txtPageatrr" runat="server" CssClass="form-control"></asp:TextBox>

                                </div>
                                <div class="col-md-4 col-sm-4 col-xs-4 form-group ">
                                    تعداد صفحه ای که اطلاعات بخواند
                           <asp:TextBox ID="txtCountPage" runat="server" CssClass="form-control"></asp:TextBox>

                                </div>
                                <div class="col-md-4 col-sm-4 col-xs-4 form-group " style="margin-top: 20px;">
                                    <asp:Button ID="btnCheckPage" CommandName="Page" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="43%" />
                                </div>
                            </div>


                            <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                                <asp:HyperLink ID="lblPage" Target="_blank" runat="server"></asp:HyperLink>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12">
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <asp:Button ID="btnOk" runat="server" Text="ثبت" OnClick="btnOk_Click" CssClass="btn btn-success" Width="14%" />
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
