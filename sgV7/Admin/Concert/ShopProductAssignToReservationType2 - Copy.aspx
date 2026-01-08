<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ShopProductAssignToReservationType2 - Copy.aspx.cs" Inherits="Admin_Concert_ShopProductAssignToReservationType2" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
      <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        function fail(Msg) {
            alert(Msg);
        }
        //$("[src*=plus]").live("click", function () {
        //    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
        //    $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
        //});
        //$("[src*=minus]").live("click", function () {
        //    $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
        //    $(this).closest("tr").next().remove();
        //});

        $("[src*=plus]").live("click", function () {
            $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/minus.png");
            $("input", $(this).closest("tr").next()).each(function () {
                this.value = this.value.substring(',', '');
            });
        });
        $("[src*=minus]").live("click", function () {
            $(this).attr("src", "../../Themes/Admintheme/Image/Grid/plusa.png");
            $(this).closest("tr").next().remove();
        });

        //$("[id*=imgOrdersShow]").each(function () {
        //    if ($(this)[0].src.indexOf("minus") != -1) {
        //        $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");
        //        $(this).next().remove();
        //    }
        //});
        function SelectAllHallSansDateCheckboxes(chk) {
            $('#chHeaderHallSansDate').find("input:checkbox[Id*=chHallSansDate]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        ///////////////////////////////////////////////////////////////////
        $(function () {
            $("[id*=imgcategory]").each(function () {
                if ($(this)[0].src.indexOf("minus") != -1) {
                    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");
                    $(this).next().remove();
                }
            });
            
            $("[id*=imgOrdersShow]").each(function () {
                if ($(this)[0].src.indexOf("minus") != -1) {
                                        $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");
                                        $(this).next().remove();
                                }
            });
            $("[id*=imgcategory]").each(function () {
                if ($(this)[0].src.indexOf("minus") != -1) {
                    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");
                    $(this).next().remove();
                }
            });
            $("[id*=imgProductsShow]").each(function () {
                if ($(this)[0].src.indexOf("minus") != -1) {
                    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>");
                    $(this).next().remove();
                }
            });

            $("[id*=chkPreferred]").each(function () {
                CheckPreferred($(this)[0]);
            });

            $("[id*=chkExcluded]").each(function () {
                CheckExcluded($(this)[0]);
            });

            $("[id*=chkPreferred]").bind('change', function () {
                CheckPreferred($(this)[0]);
            });

            $("[id*=chkExcluded]").bind('change', function () {
                CheckExcluded($(this)[0]);
            });

            function CheckPreferred(chkPreferred) {
                var childGrid = $(chkPreferred).closest('tr').next();
                if (chkPreferred.checked) {
                    $(childGrid).find('[id*=chkAssoPreferred]').each(function () {
                        $(this).attr('checked', true);
                    });
                } else {
                    $(childGrid).find('[id*=chkAssoPreferred]').each(function () {
                        $(this).attr('checked', false);
                    });
                }
            }

            function CheckExcluded(chkExcluded) {
                var childGrid = $(chkExcluded).closest('tr').next();
                if (chkExcluded.checked) {
                    $(childGrid).find('[id*=chkAssoExcluded]').each(function () {
                        $(this).attr('checked', true);
                    });
                } else {
                    $(childGrid).find('[id*=chkAssoExcluded]').each(function () {
                        $(this).attr('checked', false);
                    });
                }
            }
        });
      ////////////////////////////////////////////////////////////////
</script>
    <style>
        label {
            margin-left: 12px;
        }
    </style>
    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <link href="/Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">



    <div dir="rtl" style="background-color: white; padding: 10px">
        <div align="left">
            <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/ShopCategory.aspx"
                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                runat="server" />
        </div>
         
        <asp:Panel ID="Panel1" GroupingText="انتصاب خدمات و امکانات به سیستم رزرواسیون" runat="server">
            
            <asp:Panel ID="pnlAssign" runat="server">
                <div style="text-align:right;">
                <h4>انتخاب نوع رزرواسیون</h4>
                  <asp:RadioButtonList ID="rblselectTypeHall" runat="server" RepeatDirection="Horizontal" style="margin-left:5px;" AutoPostBack="True" OnSelectedIndexChanged="rblselectTypeHall_SelectedIndexChanged" >
                      <asp:ListItem Value="0" Selected="True">کنسرت  و تئاتر</asp:ListItem>
                      <asp:ListItem Value="1">ورزشی</asp:ListItem>
                      <asp:ListItem Value="2">استخر</asp:ListItem>
                      <asp:ListItem Value="3">سالن اجتماعات</asp:ListItem>
                      <asp:ListItem Value="4">مشاوره</asp:ListItem>
                      <asp:ListItem Value="5">مکان های تفریحی</asp:ListItem>
                      <asp:ListItem Value="6">باغ های بانوان</asp:ListItem>
                   </asp:RadioButtonList>
                
          </div>
            
                <br />
                <br />
                <div style="overflow:auto;height:395px;width:500px;">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                           <ContentTemplate>
              <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%" OnHtmlDataCellPrepared="treeList_HtmlDataCellPrepared"
                        KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
                        RightToLeft="True" DataCacheMode="Enabled"
                        CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                        Theme="Aqua" SettingsPager-AlwaysShowPager="True"
                        SettingsPager-NumericButtonCount="50">
                        <Images SpriteCssFilePath="App_Themes/Aqua/{0}/sprite.css">
                            <LoadingPanel Url="~/Themes/Concert/images/Loading1.gif">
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
                          
                           <%-- <dx:TreeListDataColumn FieldName="Type" Caption="عنوان"  Visible="false" VisibleIndex="1">
                                <DataCellTemplate>
                                   
                                      
                                </DataCellTemplate>
                                 <CellStyle HorizontalAlign="Right" ></CellStyle>
                                 
                            </dx:TreeListDataColumn>--%>
                              <%-- <dx:TreeListDataColumn FieldName="CategoryId" Caption="دسته بندی" VisibleIndex="1">
                                <DataCellTemplate>
                                    
                                     <asp:Label runat="server" id="lblCat" text='<%#Eval("CategoryId").ToString() %>' ></asp:Label>
                                   
                                      
                                </DataCellTemplate>
                                 <CellStyle HorizontalAlign="Right" ></CellStyle>
                                 
                            </dx:TreeListDataColumn>--%>
                             <dx:TreeListDataColumn FieldName="Title" Caption="عنوان" VisibleIndex="1">
                                <DataCellTemplate>
                                    <asp:HiddenField id="hfProductId" value='<%#Eval("CategoryId").ToString() %>' runat="server"></asp:HiddenField>
                                     
                                    <asp:Label runat="server" id="Label1" text='<%#Eval("Title").ToString() %>' ></asp:Label>
                                      
                                </DataCellTemplate>
                                 <CellStyle HorizontalAlign="Right" ></CellStyle>
                                 
                            </dx:TreeListDataColumn>
                             <dx:TreeListDataColumn FieldName="Count" Caption="تعداد" VisibleIndex="2">
                                <DataCellTemplate>
                                    <asp:TextBox ID="txtCount" width="100px" placeholder="" Text='<%#Eval("Count").ToString() %>' runat="server"></asp:TextBox>
                                      
                                </DataCellTemplate>
                                 <CellStyle HorizontalAlign="Right" ></CellStyle>
                                 
                            </dx:TreeListDataColumn>
                             <dx:TreeListDataColumn FieldName="Price" Caption="مبلغ" VisibleIndex="3">
                                <DataCellTemplate>
                                    <asp:TextBox ID="txtPrice" width="100px" placeholder="" Text='<%#Eval("Price").ToString() %>' runat="server"></asp:TextBox>
                                      
                                </DataCellTemplate>
                                 <CellStyle HorizontalAlign="Right" ></CellStyle>
                                 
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
                        <SettingsPager AlwaysShowPager="True" NumericButtonCount="50">
                        </SettingsPager>
                        <SettingsCustomizationWindow Enabled="True" />
                        <SettingsSelection Enabled="True" Recursive="true" />

                    </dx:ASPxTreeList>
                               </ContentTemplate>
                        </asp:UpdatePanel>
        </div>
        
            </asp:Panel>
            
             <asp:Panel id="pnlGridAssign">
                   <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                           <ContentTemplate>
                 <div style="overflow:auto;height:395px;width:750px;">
                <asp:GridView ID="grdCategory" runat="server" AutoGenerateColumns="False" CssClass="grid" 
                        DataKeyNames="Id" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                        Width="100%" AllowPaging="false"  BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                        
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblId" runat="server" Text='<%# Eval("Id") %>' Visible="False"></asp:Label>
                                    <asp:Label ID="lblProductIdCat" runat="server" Text='<%# Eval("ProductId") %>' Visible="False"></asp:Label>
                                     <%--<img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />--%>
                                 <asp:ImageButton ID="imgcategory" runat="server" OnClick="Show_Hide_ShopCategory"   ImageUrl="../../Themes/Admintheme/Image/Grid/plusa.png" CommandArgument="Show" />
                                    <asp:Panel ID="pnlShopProduct" runat="server" Style="display: none">
                                        <asp:GridView ID="grdShopProduct" runat="server"  AutoGenerateColumns="False"  CssClass="grid" DataKeyNames="Id" Width="100%" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                                         AllowPaging="false"  BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                                            <Columns>
                                                <asp:TemplateField>
                                                     <ItemTemplate>
                                                            <asp:Label ID="lblshopId" runat="server" Text='<%# Eval("Id") %>' Visible="False"></asp:Label>
                                                         <asp:Label ID="lblProductIdShop" runat="server" Text='<%# Eval("ProductId") %>' Visible="False"></asp:Label>
                                                            <%--<img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />--%>
                                                         <asp:ImageButton ID="imgShopProduct" runat="server" OnClick="Show_Hide_HallGrid"   ImageUrl="../../Themes/Admintheme/Image/Grid/plusa.png" CommandArgument="Show" />
                                                          <asp:Panel ID="pnlHall" runat="server" Style="display: none">
                                                                  <asp:GridView ID="grdHall" runat="server"   AutoGenerateColumns="False"  CssClass="grid" DataKeyNames="Id" Width="100%" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                                                                         AllowPaging="false"  BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                                                                            <Columns>
                                                                                <asp:TemplateField>
                                                                                     <ItemTemplate>
                                                                                            <asp:Label ID="lblHallId" runat="server" Text='<%# Eval("Id") %>' Visible="False"></asp:Label>
                                                                                         <asp:Label ID="lblProductIdHall" runat="server" Text='<%# Eval("ProductId") %>' Visible="False"></asp:Label>
                                                                                            <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                                                                          <asp:Panel ID="pnlHallSportInfo" runat="server" Style="display: none">
                                                                                                <asp:GridView ID="grdHallSport" runat="server"  OnDataBound="grdHallSport_DataBound" AutoGenerateColumns="False"  CssClass="grid" DataKeyNames="Id" Width="100%" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                                                                                                         AllowPaging="false"  BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                                                                                                            <Columns>
                                                                                                                <asp:TemplateField>
                                                                                                                     <ItemTemplate>
                                                                                                                            <asp:Label ID="lblHallSportId" runat="server" Text='<%# Eval("Id") %>' Visible="False"></asp:Label>
                                                                                                                         <asp:Label ID="lblProductIdHallSport" runat="server" Text='<%# Eval("ProductId") %>' Visible="False"></asp:Label>
                                                                                                                            <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                                                                                                          <asp:Panel ID="pnlHallsans" runat="server" Style="display: none">
                                                                                                                                   <asp:GridView ID="grdHallSans" runat="server"  OnDataBound="grdHallSans_DataBound" AutoGenerateColumns="False"  CssClass="grid" DataKeyNames="Id" Width="100%" PagerStyle-CssClass="gridPager" PageSize="25" Style="width: 100%;"
                                                                                                                                         AllowPaging="false"  BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                                                                                                                                            <Columns>
                                                                                                                                                <asp:TemplateField>
                                                                                                                                                     <ItemTemplate>
                                                                                                                                                            <asp:Label ID="lblHallSansId" runat="server" Text='<%# Eval("Id") %>' Visible="False"></asp:Label>
                                                                                                                                                          <asp:Label ID="lblProductIdHallSans" runat="server" Text='<%# Eval("ProductId") %>' Visible="False"></asp:Label>
                                                                                                                                                            <img alt="" style="cursor: pointer" src="../../Themes/Admintheme/Image/Grid/plusa.png" />
                                                                                                                                                          <asp:Panel ID="pnlHallSansDate" runat="server" Style="display: none">
                                                                                                                                                                <asp:GridView ID="grdHallSansDate" runat="server"   AutoGenerateColumns="False"  CssClass="grid" DataKeyNames="Id" Width="100%" PagerStyle-CssClass="gridPager"  Style="width: 100%;"
                                                                                                                                                                             AllowPaging="false"  BackColor="White" BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" GridLines="None">
                                                                                                                                                                                <Columns>
                                                                                                                                                                                     <asp:TemplateField ItemStyle-Width="6%">
                                                                                                                                                                                         
                                                                                                                                                                                            <HeaderTemplate>
                                                                                                                                                                                                <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                                                                                                                    <tr>
                                                                                                                                                                                                        <td>
                                               
                                                                                                                                                                                                            <asp:CheckBox ID="chHeaderHallSansDate" ClientIDMode="Static"  class="parent"  runat="server" />
                                                                                                                                                                                                        </td>
                                                                                                                                                                                                        <td>
                                                                                                                                                                                                           
                                                                                                                                                                                                        </td>
                                                                                                                                                                                                    </tr>
                                                                                                                                                                                                </table>
                                                                                                                                                                                            </HeaderTemplate>
                                                                                                                                                                                            <ItemTemplate>
                                                                                                                                                                                                <asp:CheckBox ID="chHallSansDate" CssClass="child" runat="server" />
                                                                                                                                                                                            </ItemTemplate>
                                                                                                                                                                                            <HeaderStyle CssClass="gridHeader6" />
                                                                                                                                                                                            <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                                                        </asp:TemplateField>
                                                                                                                                                                                    <asp:TemplateField HeaderText="عنوان" >
                                                                                                                                                                                        <ItemTemplate>
                                                                                                                                                                                            <asp:Label ID="lblHallSansDateId" runat="server" Text='<%# Eval("Id") %>' Visible="False"></asp:Label>
                                                                                                                                                                                             <asp:Label ID="lblProductIdHallSansDate" runat="server" Text='<%# Eval("ProductId") %>' Visible="False"></asp:Label>
                                                                                                                                                                                            <asp:Label ID="lblHallSansDate" runat="server" Text='<%#Eval("Title").ToString()%>'></asp:Label>
                                                       
                                                                                                                                                                                        </ItemTemplate>
                                                                                                                                                                                        <HeaderStyle CssClass="gridHeader6" />
                                                                                                                                                                                            <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                                                    </asp:TemplateField>

                                                                                                                                                                                    <asp:TemplateField HeaderText="تعداد" ItemStyle-Width="10%" >
                                                                                                                                                                                    <ItemTemplate>
                                                                                                                                                                                        <asp:Textbox ID="txtHallSansDateCount" style="max-width:50px;"  runat="server" ></asp:Textbox>
                                                       
                                                                                                                                                                                    </ItemTemplate>
                                                                                                                                                                                       <HeaderStyle CssClass="gridHeader6" />
                                                                                                                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                                                </asp:TemplateField>
                                                                                                                                                                                <asp:TemplateField HeaderText="قیمت" ItemStyle-Width="10%" >
                                                                                                                                                                                    <ItemTemplate>
                                                                                                                                                                                        <asp:Textbox ID="txtHallSansDatePrice" style="max-width:70px;"  runat="server" ></asp:Textbox>
                                                       
                                                                                                                                                                                    </ItemTemplate>
                                                                                                                                                                                       <HeaderStyle CssClass="gridHeader6" />
                                                                                                                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                                                </asp:TemplateField>
                                                                                                                                                         
                                                                                                                                                                                  </Columns>
                                                                                                                                                                                <EmptyDataTemplate>
                                                                                                                                                                                    اطلاعاتی برای نمایش وجود ندارد
                                                                                                                                                                                </EmptyDataTemplate>
                                                                                                                                                                     </asp:GridView>         
                                                                                                                                                          </asp:Panel>
                                                                                                                                                        </ItemTemplate>
                                                                                                                                                        <HeaderStyle CssClass="gridHeader5" />
                                                                                                                                                        <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                  </asp:TemplateField>
                                                                                                                                                  <asp:TemplateField ItemStyle-Width="6%">
                                                                                                                                                    <HeaderTemplate>
                                                                                                                                                         <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                                                                             <tr>
                                                                                                                                                               <td>
                                                                                                                                                                  <%--<asp:CheckBox ID="chHeaderHall" ClientIDMode="Static"  class="parent" onclick="javascript:SelectAllHallSansDateCheckboxes(this);" runat="server" />--%>
                                                                                                                                                                </td>
                                                                                                                                                              <td>
                                                                                                                                                              </td>
                                                                                                                                                             </tr>
                                                                                                                                                          </table>
                                                                                                                                                     </HeaderTemplate>
                                                                                                                                                     <ItemTemplate>
                                                                                                                                                          <asp:CheckBox ID="chHalSans" CssClass="child" runat="server" />
                                                                                                                                                     </ItemTemplate>
                                                                                                                                                     <HeaderStyle CssClass="gridHeader5" />
                                                                                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                 </asp:TemplateField>
                                                                                                                                                
                                                                                                                                                 <asp:TemplateField HeaderText="عنوان" >
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Label ID="lblHallSans" runat="server" Text='<%#Eval("Title").ToString()%>'></asp:Label>
                                                                                                                                                     </ItemTemplate>
                                                                                                                                                      <HeaderStyle CssClass="gridHeader5" />
                                                                                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                </asp:TemplateField>
                                                                                                                                                <asp:TemplateField HeaderText="اعمال به کلیه زیر شاخه ها" ItemStyle-Width="10%">
                                                                                                                                                      <ItemTemplate>
                                                                                                                                                          <asp:CheckBox ID="chForAllHallSansDate" CssClass="child" runat="server" />
                                                                                                                                                     </ItemTemplate>
                                                                                                                                                     <HeaderStyle CssClass="gridHeader5" />
                                                                                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                 </asp:TemplateField>
                                                                                                                                                  <asp:TemplateField HeaderText="تعداد" ItemStyle-Width="10%" >
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Textbox ID="txtHallSansCount" style="max-width:50px;" Text="0" runat="server" ></asp:Textbox>
                                                       
                                                                                                                                                    </ItemTemplate>
                                                                                                                                                       <HeaderStyle CssClass="gridHeader5" />
                                                                                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                </asp:TemplateField>
                                                                                                                                                <asp:TemplateField HeaderText="قیمت" ItemStyle-Width="10%" >
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Textbox ID="txtHallSansPrice" style="max-width:70px;" Text="0" runat="server" ></asp:Textbox>
                                                       
                                                                                                                                                    </ItemTemplate>
                                                                                                                                                       <HeaderStyle CssClass="gridHeader5" />
                                                                                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                                                </asp:TemplateField>       
                                                                                                                                              </Columns>
                                                                                                                                            <EmptyDataTemplate>
                                                                                                                                                اطلاعاتی برای نمایش وجود ندارد
                                                                                                                                            </EmptyDataTemplate>
                                                                                                                                 </asp:GridView>         
                                                                                                                          </asp:Panel>
                                                                                                                        </ItemTemplate>
                                                                                                                        <HeaderStyle CssClass="gridHeader4" />
                                                                                                                        <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                  </asp:TemplateField>
                                                                                                                 <asp:TemplateField ItemStyle-Width="6%">
                                                                                                                <HeaderTemplate>
                                                                                                                     <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                                         <tr>
                                                                                                                           <td>
                                                                                                                              <%--<asp:CheckBox ID="chHeaderHall" ClientIDMode="Static"  class="parent" onclick="javascript:SelectAllHallSansDateCheckboxes(this);" runat="server" />--%>
                                                                                                                            </td>
                                                                                                                          <td>
                                                                                                                          </td>
                                                                                                                         </tr>
                                                                                                                      </table>
                                                                                                                 </HeaderTemplate>
                                                                                                                 <ItemTemplate>
                                                                                                                      <asp:CheckBox ID="chHallSport" CssClass="child" runat="server" />
                                                                                                                 </ItemTemplate>
                                                                                                                 <HeaderStyle CssClass="gridHeader4" />
                                                                                                                 <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                             </asp:TemplateField>
                                                                                                                 <asp:TemplateField HeaderText="عنوان" >
                                                                                                                    <ItemTemplate>
                                                                                                                        <asp:Label ID="lblHallSportTitle" runat="server" Text='<%#Eval("Title").ToString()%>'></asp:Label>
                                                       
                                                                                                                    </ItemTemplate>
                                                                                                                     <HeaderStyle CssClass="gridHeader4" />
                                                                                                                 <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                                </asp:TemplateField>
                                                                                                             <asp:TemplateField HeaderText="اعمال به کلیه زیر شاخه ها" ItemStyle-Width="10%">
                                                                                                                  <ItemTemplate>
                                                                                                                      <asp:CheckBox ID="chForAllHallSans" CssClass="child" runat="server" />
                                                                                                                 </ItemTemplate>
                                                                                                                 <HeaderStyle CssClass="gridHeader4" />
                                                                                                                 <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                             </asp:TemplateField>
                                                                                                                <asp:TemplateField HeaderText="تعداد" ItemStyle-Width="10%" >
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Textbox ID="txtHallSportCount" style="max-width:50px;" Text="0" runat="server" ></asp:Textbox>
                                                       
                                                                                                                </ItemTemplate>
                                                                                                                   <HeaderStyle CssClass="gridHeader4" />
                                                                                                                 <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="قیمت" ItemStyle-Width="10%" >
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Textbox ID="txtHallSportPrice" style="max-width:70px;" Text="0" runat="server" ></asp:Textbox>
                                                       
                                                                                                                </ItemTemplate>
                                                                                                                   <HeaderStyle CssClass="gridHeader4" />
                                                                                                                 <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                                            </asp:TemplateField>
                                                                                                                                                         
                                                                                                              </Columns>
                                                                                                            <EmptyDataTemplate>
                                                                                                                اطلاعاتی برای نمایش وجود ندارد
                                                                                                            </EmptyDataTemplate>
                                                                                                 </asp:GridView>
                                                                                          </asp:Panel>
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle CssClass="gridHeader3" />
                                                                                        <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                  </asp:TemplateField>
                                                                                <asp:TemplateField ItemStyle-Width="6%">
                                                                                    <HeaderTemplate>
                                                                                         <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                             <tr>
                                                                                               <td>
                                                                                                  <%--<asp:CheckBox ID="chHeaderHall" ClientIDMode="Static"  class="parent" onclick="javascript:SelectAllHallSansDateCheckboxes(this);" runat="server" />--%>
                                                                                                </td>
                                                                                              <td>
                                                                                              </td>
                                                                                             </tr>
                                                                                          </table>
                                                                                     </HeaderTemplate>
                                                                                     <ItemTemplate>
                                                                                          <asp:CheckBox ID="chHall" CssClass="child" runat="server" />
                                                                                     </ItemTemplate>
                                                                                     <HeaderStyle CssClass="gridHeader3" />
                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                 </asp:TemplateField>
                                                                                
                                                                                 <asp:TemplateField HeaderText="عنوان" >
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblHallTitle" runat="server" Text='<%#Eval("Title").ToString()%>'></asp:Label>
                                                       
                                                                                    </ItemTemplate>
                                                                                       <HeaderStyle CssClass="gridHeader3" />
                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                </asp:TemplateField>
                                                                                 <asp:TemplateField HeaderText="اعمال به کلیه زیر شاخه ها" ItemStyle-Width="10%">
                                                                                    <ItemTemplate>
                                                                                     <asp:CheckBox ID="chForAllHallSport" CssClass="child" runat="server" />
                                                                                      </ItemTemplate>
                                                                                      <HeaderStyle CssClass="gridHeader3" />
                                                                                      <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                    </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="تعداد" ItemStyle-Width="10%" >
                                                                                    <ItemTemplate>
                                                                                        <asp:Textbox ID="txtHallCount" style="max-width:50px;" Text='<%#Eval("Count").ToString()%>'  runat="server" ></asp:Textbox>
                                                       
                                                                                    </ItemTemplate>
                                                                                       <HeaderStyle CssClass="gridHeader3" />
                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="قیمت" ItemStyle-Width="10%" >
                                                                                    <ItemTemplate>
                                                                                        <asp:Textbox ID="txtHallPrice" style="max-width:70px;"  Text='<%#Eval("Price").ToString()%>'  runat="server" ></asp:Textbox>
                                                       
                                                                                    </ItemTemplate>
                                                                                       <HeaderStyle CssClass="gridHeader3" />
                                                                                     <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                                                </asp:TemplateField>
                                                                                                                                                         
                                                                              </Columns>
                                                                            <EmptyDataTemplate>
                                                                                اطلاعاتی برای نمایش وجود ندارد
                                                                            </EmptyDataTemplate>
                                                                        </asp:GridView>
                                                          </asp:Panel>
                                                        </ItemTemplate>
                                                        <HeaderStyle CssClass="gridHeader2" />
                                                        <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                  </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="6%">
                                                    <HeaderTemplate>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                              <tr>
                                                                <td>
                                                                    <%--<asp:CheckBox ID="chHeaderCategory" ClientIDMode="Static"  class="parent" onclick="javascript:SelectAllHallSansDateCheckboxes(this);" runat="server" />--%>
                                                                 </td>
                                                                  <td>
                                                                  </td>
                                                                </tr>
                                                                 </table>
                                                      </HeaderTemplate>
                                                                 <ItemTemplate>
                                                                 <asp:CheckBox ID="chShopProduct" CssClass="child" runat="server" />
                                                                 </ItemTemplate>
                                                                 <HeaderStyle CssClass="gridHeader2" />
                                                                  <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                  </asp:TemplateField>
                                                                                                             
                                                 <asp:TemplateField HeaderText="عنوان" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSans" runat="server" Text='<%#Eval("Title").ToString()%>'></asp:Label>
                                                       
                                                    </ItemTemplate>
                                                      <HeaderStyle CssClass="gridHeader2" />
                                                        <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                </asp:TemplateField>
                                                                                                                                                         
                                              </Columns>
                                            <EmptyDataTemplate>
                                                اطلاعاتی برای نمایش وجود ندارد
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                  </asp:Panel>
                                </ItemTemplate>
                                <HeaderStyle CssClass="gridHeader1" />
                                <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                            </asp:TemplateField>
                               <asp:TemplateField ItemStyle-Width="6%">
                                                    <HeaderTemplate>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                              <tr>
                                                                <td>
                                                                    <%--<asp:CheckBox ID="chHeaderCategory" ClientIDMode="Static"  class="parent" onclick="javascript:SelectAllHallSansDateCheckboxes(this);" runat="server" />--%>
                                                                 </td>
                                                                  <td>
                                                                  </td>
                                                                </tr>
                                                                 </table>
                                                      </HeaderTemplate>
                                                                 <ItemTemplate> 
                                                                 <asp:CheckBox ID="chShopCategory" CssClass="child" runat="server" />
                                                                 </ItemTemplate>
                                                                 <HeaderStyle CssClass="gridHeader1" />
                                                                  <ItemStyle CssClass="gridCell" BorderColor="#CCCCCC" />
                                                  </asp:TemplateField>
                              <asp:BoundField DataField="Title" HeaderText="عنوان" HeaderStyle-CssClass="gridHeader"
                                ItemStyle-CssClass="gridCell"  SortExpression="TypeName">
                                <HeaderStyle CssClass="gridHeader1" ></HeaderStyle>
                                <ControlStyle CssClass="textboxx" />
                                <ItemStyle CssClass="gridCell"></ItemStyle>
                            </asp:BoundField>
                                                    

                        </Columns>
                        <EmptyDataTemplate>
                            اطلاعاتی برای نمایش وجود ندارد
                        </EmptyDataTemplate>
                        <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                      
                      
                        <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#594B9C" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#33276A" />
                    </asp:GridView>
                     </div>
                               </ContentTemplate>
                       </asp:UpdatePanel>
            </asp:Panel>
                  
              <br />
                  <asp:LinkButton ID="btnInsAssign" CssClass="btn btn-success" runat="server" OnClick="btnInsAssign_Click">ثبت </asp:LinkButton>
        
        
            <div style="direction:rtl;">
                 <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                           <ContentTemplate>
                                 <asp:GridView ID="gvCustomers" runat="server" AutoGenerateColumns="false" CssClass="Grid"
        DataKeyNames="Id">
        <Columns>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:ImageButton ID="imgOrdersShow" runat="server" OnClick="Show_Hide_OrdersGrid"
                        ImageUrl="../../Themes/Admintheme/Image/Grid/plusa.png" CommandArgument="Show" />
                    <asp:Panel ID="pnlOrders" runat="server" Visible="false" Style="position: relative">
                        <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="false" PageSize="5"
                            AllowPaging="true" CssClass="ChildGrid"
                            DataKeyNames="Id">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgProductsShow" runat="server" OnClick="Show_Hide_ProductsGrid"
                                            ImageUrl="../../Themes/Admintheme/Image/Grid/plusa.png" CommandArgument="Show" />
                                        <asp:Panel ID="pnlProducts" runat="server" Visible="false" Style="position: relative">
                                            <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="false" PageSize="2"
                                                AllowPaging="true"  CssClass="">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-Width="150px" DataField="Id" HeaderText="Product Id" />
                                                    <asp:BoundField ItemStyle-Width="150px" DataField="Title" HeaderText="Product Name" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField ItemStyle-Width="150px" DataField="Id" HeaderText="Order Id" />
                                <asp:BoundField ItemStyle-Width="150px" DataField="Title" HeaderText="Date" />
                                <asp:TemplateField HeaderText="Referred">
                                    <ItemTemplate>
                                        <div style="text-align: center">
                                            <asp:CheckBox ID="chkAssoPreferred" runat="server" />
                                        </div>
                                    </ItemTemplate>
                                    <ItemStyle Width="50px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Excluded">
                                    <ItemTemplate>
                                        <div style="text-align: center">
                                            <asp:CheckBox ID="chkAssoExcluded" runat="server" />
                                        </div>
                                    </ItemTemplate>
                                    <ItemStyle Width="50px" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField ItemStyle-Width="150px" DataField="Title" HeaderText="Contact Name" />
           
            <asp:TemplateField HeaderText="Referred" SortExpression="PreferredInd">
                <ItemTemplate>
                    <div style="text-align: center">
                        <asp:CheckBox ID="chkPreferred" runat="server" />
                    </div>
                </ItemTemplate>
                <ItemStyle Width="50px" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Excluded" SortExpression="ExcludedInd">
                <ItemTemplate>
                    <div style="text-align: center">
                        <asp:CheckBox ID="chkExcluded" runat="server" />
                    </div>
                </ItemTemplate>
                <ItemStyle Width="50px" />
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</div>
                               </ContentTemplate>
                     </asp:UpdatePanel>
    </div>
        
        
        
        </asp:Panel>


    </div>
    

   
    
   
</asp:content>

