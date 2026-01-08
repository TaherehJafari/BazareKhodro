<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SellerManage.aspx.cs" Inherits="Admin_Concert_SellerManage" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdEvent.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>
    
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">


    <%-- دکمه های موجود در درخت --%>

    <div dir="rtl" style="background-color: white; padding: 10px">
        <div align="left">
            <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/EventManage.aspx"
                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                runat="server" />
        </div>
         
        <asp:Panel ID="Panel1" runat="server">
            <asp:Panel ID="Panel2" GroupingText="جست و جو" Style="direction: rtl;" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">
                    <tr>
                        <td>نام نماینده :
                        </td>
                        <td>
                            <asp:TextBox ID="txtTitle" Style="width: 200px"  runat="server" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Button ID="btnSearch" CssClass="Submit" runat="server" Text="جست و جو"   OnClick="btnSearch_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
           
            <asp:GridView ID="grdSeller" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" DataKeyNames="Id"  PageSize="25"
                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                OnPageIndexChanging="grdSeller_PageIndexChanging" OnSelectedIndexChanged="grdSeller_SelectedIndexChanged" OnRowCommand="grdSeller_RowCommand">
                <Columns>

                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                    <asp:BoundField DataField="Name" HeaderText="نام" />
                    <asp:BoundField DataField="LastName" HeaderText="نام خانوادگی" />
                    <asp:BoundField DataField="Mobile" HeaderText="موبایل" />
                   
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:ImageButton ID="imgbtnCredit" CommandArgument='<%#Eval("Id").ToString() %>' CommandName="BuyType" 
                                ImageUrl="~/Themes/Admintheme/Image/Grid/Reduce_Cost_Low_Price-32.png"
                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسترسی خرید " ToolTip="دسترسی خرید "
                                Width="15px" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ButtonType="Image"  SelectImageUrl="~/Themes/Admintheme/Image/Grid/formsetting.png" SelectText="تعیین دسترسی" ShowSelectButton="True" />

                </Columns>
                <EmptyDataTemplate>
               هیچ نماینده فروشی برای شما ثبت نشده است
                       
                </EmptyDataTemplate>
                <HeaderStyle CssClass="HeadGrid" />
                <PagerSettings Position="TopAndBottom" />
                <PagerStyle CssClass="FooterGrid" />
            </asp:GridView>
            <div class="footer-data">
                <asp:PlaceHolder ID="Pg" runat="server">
                    <custom:Pager ID="custPager" runat="server" NewPageSize="1" OnPageChanged="custPager_PageChanged" />
                </asp:PlaceHolder>
            </div>
            <asp:HiddenField ID="hfUserId" runat="server" />
            <br />
            <br />
            <div id="divshowAccess" runat="server" visible="false">
                <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
                    <table class="Search">
                        <tr>
                            <td>عنوان</td>
                            <td>

                                <asp:DropDownList ID="drpListConcert" runat="server"></asp:DropDownList>
                            </td>

                        </tr>

                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو"
                                    OnClick="btnSubmit_Click" />
                            </td>
                        </tr>
                    </table>


                </asp:Panel>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />

                <asp:Panel ID="pnlAccess" style="width:60%;" GroupingText="تعیین دسترسی نمایندگان" runat="server">

                    
                    <br />
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="50%" OnHtmlDataCellPrepared="treeList_HtmlDataCellPrepared"
                        KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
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
                            <dx:TreeListTextColumn Caption="Check " FieldName="Check" Visible="false" VisibleIndex="0"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            

                             <dx:TreeListDataColumn FieldName="Title" Caption="عنوان" VisibleIndex="1">
                                <DataCellTemplate>
                                    <asp:Label runat="server" id="txtTitle00" text='<%#Eval("Title").ToString() %>' width="120px"></asp:Label>
                                      
                                </DataCellTemplate>
                                 <CellStyle HorizontalAlign="Right" ></CellStyle>
                                 
                            </dx:TreeListDataColumn>
                           
                       
                             <dx:TreeListTextColumn Caption="سالن اجرا " FieldName="HallName" VisibleIndex="2"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListDataColumn FieldName="ListOff" Caption="درصد تخفیف">
                                <DataCellTemplate>
                                    <asp:TextBox ID="txtoff" width="100px" Text="0" runat="server"></asp:TextBox>
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn FieldName="CountTicket" Caption="تعداد بلیت مجاز برای فروش ">
                                <DataCellTemplate>
                                    <asp:TextBox ID="txtCount" width="100px" placeholder="0=بی نهایت" Text='<%#Eval("Count").ToString() %>' runat="server"></asp:TextBox>
                                    <br />
                                    <%--<asp:Label ID="lblMaxCount" runat="server" Text='<%#"تعداد بلیت باقی مانده :"+Eval("Count").ToString()  %>'></asp:Label>--%>
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            
                              <dx:TreeListDataColumn FieldName="AllowBuyBeforeStarting" Caption=" خرید بلیت قبل از شروع بلیت فروشی " >
                                <DataCellTemplate>
                                    <asp:CheckBox id="chAllow" checked='<%#bool.Parse(Eval("AllowBuyBeforeStarting").ToString()) %>'  runat="server"></asp:CheckBox>
                                    <br />
                                    
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            
                         <%--   <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="1"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>--%>
                              
                            



                            <dx:TreeListTextColumn Caption=" " FieldName="ProductId" VisibleIndex="3" Visible="false"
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
                        <SettingsSelection Enabled="True" Recursive="true" />

                    </dx:ASPxTreeList>
                    <br />
                    <asp:LinkButton ID="btnInsPermission" CssClass="btn btn-success" runat="server" OnClick="btnInsPermission_Click">ثبت دسترسی</asp:LinkButton>
                    <asp:LinkButton ID="btnCancel" CssClass="btn btn-danger" runat="server" OnClick="btnCancel_Click">انصراف</asp:LinkButton>
                </asp:Panel>
                <br />

            </div>
            <asp:Panel ID="pnlBuyType" runat="server" Visible="false">
               <%-- <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="conditional">
                    <ContentTemplate>--%>
                        <div class="col-xs-12">
                            <h4>تعیین روشهای پرداخت نماینده فروش  <asp:Label ID="lblManagerName" runat="server"  Text=""></asp:Label>   </h4>
                            <hr />
                            <div class="col-xs-7">
                                <h4>انتخاب برنامه ها</h4>
                                <hr />
                                <asp:GridView ID="grdEvent" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"  PageSize="25"
                                    PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                    DataKeyNames="EventId" OnPageIndexChanging="grdEvent_PageIndexChanging">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="6%">
                                            <HeaderTemplate>
                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                        </td>

                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbselect" runat="server" />
                                                <asp:Label ID="lblEventId" runat="server" Visible="false" Text='<%# Eval("EventId").ToString() %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                        <asp:BoundField DataField="EventName" HeaderText="عنوان" />
                                        <asp:BoundField DataField="CatName" HeaderText="نوع برنامه" />
                                        <asp:BoundField DataField="HallName" HeaderText="سالن برگزاری" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        برنامه ای که شما برگزارکننده آن باشید وجود ندارد
                                    </EmptyDataTemplate>
                                    <HeaderStyle CssClass="HeadGrid" />
                                    <PagerSettings Position="TopAndBottom" />
                                </asp:GridView>
                                <div class="footer-data">
                                    <asp:PlaceHolder ID="Pg2" runat="server">
                                        <custom:Pager ID="custPager2" runat="server" NewPageSize="1" OnPageChanged="custPager2_PageChanged" />
                                    </asp:PlaceHolder>
                                    <br />
                                    <br />
                                    <asp:LinkButton ID="btnChangeAccess" CssClass="btn btn-success" runat="server" OnClick="btnChangeAccess_Click">ثبت </asp:LinkButton>
                                </div>
                            </div>
                            <div class="col-xs-5">
                                <h4>انتخاب روش پرداخت</h4>
                                <hr />
                                <asp:CheckBoxList ID="CheckBoxListType" runat="server">
                                </asp:CheckBoxList>
                            </div>

                        </div>
               <%--     </ContentTemplate>
                </asp:UpdatePanel>--%>
            </asp:Panel>
            <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                MessageType="Submit" Visible="False" />
        </asp:Panel>
    </div>

    <%--   </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnInsPermission" />
        </Triggers>
    </asp:UpdatePanel>--%>
</asp:content>

