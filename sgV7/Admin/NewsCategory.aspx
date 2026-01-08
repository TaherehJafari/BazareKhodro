<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="NewsCategory.aspx.cs" Inherits="Admin_NewsCategory" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>عنوان خبر</title>
    <script src="../Themes/Admin/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }

        function OnTreeViewNodeClick(s, e) {


            $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }


        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function NewsCategory(Id, Type) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=NewsCategoryAdd.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="عنوان خبر" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"
            runat="server">
            <table class="Search">
                <tr>
                    <td>عنوان
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>

        <%--    </contenttemplate>
    </asp:UpdatePanel>--%>

        <div class="topmenu-head">
            &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl; float: left; width: 30%;" runat="server">

                <div class="DivFieldSection">
                    <%-- <input type="image" src="../Themes/Admin/Image/add.png" id="btnAdd" onclick="OpenAdd('','CustomerAdd.aspx');" name="btnAdd">--%>


                    <asp:ImageButton ID="btnAdd" OnClientClick="NewsCategory(0,0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                        runat="server" />

                    <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                        runat="server" />
                    <asp:ImageButton ID="btnUp" CommandName="1" OnClick="btnChangeNumber_Click" OnClientClick="javascript:return EditNumber(this)"
                        ImageUrl="~/Themes/Admintheme/Image/Up.png" runat="server"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ترتیب نمایش" ToolTip="ترتیب نمایش" />
                    <asp:ImageButton ID="btnDown" OnClick="btnChangeNumber_Click" CommandName="0"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ترتیب نمایش" ToolTip="ترتیب نمایش"
                        ImageUrl="~/Themes/Admintheme/Image/Down.png" OnClientClick="javascript:return EditNumber(this)" runat="server" />
                    <asp:ImageButton ID="btnAddCategory" runat="server"
                        ImageUrl="~/Themes/Admintheme/Image/RssIcon.png" PostBackUrl="~/Rss"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کپی آدرس  Rss " ToolTip="کپی آدرس  Rss " />



                    <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                        runat="server" />


                    <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                        data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                </div>
            </asp:Panel>
            <asp:Panel ID="Panel4" GroupingText=" " Style="direction: rtl; float: right; width: 69%;" CssClass="selectm" runat="server">
                <asp:RadioButtonList ID="rdPosition" RepeatColumns="3" RepeatLayout="Table"
                    Width="300" runat="server" AutoPostBack="true">
                </asp:RadioButtonList>
            </asp:Panel>

        </div>










        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; float: right; width: 100%;" runat="server">

            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">


                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />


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



                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
                        RightToLeft="True" DataCacheMode="Enabled" SettingsPager-PageSize="50"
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
                        <ClientSideEvents FocusedNodeChanged="OnTreeViewNodeClick" />
                        <ClientSideEvents />
                        <Columns>

                            <dx:TreeListDataColumn VisibleIndex="1" FieldName="Img" Caption="عکس">
                                <DataCellTemplate>
                                    <asp:Image ID="ImgImage" Width="50" Height="50" Visible='<%#Eval("Image")==""?false:true %>' ImageUrl='<%#"~/Upload/NewsCategory/"+Eval("Image") %>' runat="server" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>


                            <dx:TreeListTextColumn Caption="ترتیب نمایش " FieldName="Number" VisibleIndex="2"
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




                            <dx:TreeListTextColumn Caption="کاربر " FieldName="CreatBy" VisibleIndex="3"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListTextColumn Caption="تاریخ ایجاد " FieldName="CreatDate" VisibleIndex="4"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                            <dx:TreeListDataColumn VisibleIndex="6" FieldName="AddCategory" Caption="کپی آدرس">
                                <DataCellTemplate>
                                    <asp:HyperLink ID="hfUrl" runat="server" NavigateUrl='<%#GetUrl(Eval("Id").ToString()) %>' CssClass="urll" Text=""></asp:HyperLink>
                                    <asp:ImageButton ID="btnAddCategory" CommandName="EditRow" runat="server"  Visible='<%#(bool)Check(7) %>' 
                                        ImageUrl="~/Themes/Admintheme/Image/post.png" OnClientClick="copyToClipboard(this.id);"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کپی آدرس" ToolTip="کپی آدرس"
                                        Width="15px" Height="15px" />


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>



                            <dx:TreeListDataColumn VisibleIndex="6" FieldName="AddCategory" Caption="کپی آدرس  Rss ">
                                <DataCellTemplate>
                                    <asp:HyperLink ID="hfUrl" runat="server" NavigateUrl='<%#GetUrlRss(Eval("Id").ToString()) %>' CssClass="urll" Text=""></asp:HyperLink>
                                    <asp:ImageButton ID="btnAddCategory" runat="server" Visible='<%#(bool)Check(8) %>' 
                                        ImageUrl="~/Themes/Admintheme/Image/rss.png" OnClientClick="copyToClipboard(this.id);"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کپی آدرس  Rss " ToolTip="کپی آدرس  Rss "
                                        Width="15px" Height="15px" />


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListDataColumn VisibleIndex="6" FieldName="AddCategory" Caption="دسته بندی جدید">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddCategory" Visible='<%#(bool)Check(5) %>'   CommandName="EditRow" OnClientClick='<%# "NewsCategory(0,"+Eval("Id")+")" %>' runat="server"
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/addfile.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسته بندی جدید" ToolTip="دسته بندی جدید"
                                        Width="15px" Height="15px" />


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>




                            <dx:TreeListDataColumn VisibleIndex="7" FieldName="ListProduct" Caption="لیست اخبار">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddProduct"  Visible='<%#(bool)Check(9) %>'  PostBackUrl='<%# "~/Admin/News.aspx?Id="+Eval("Id") %>' runat="server"
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/listproduct.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده لیست  اخبار" ToolTip="مشاهده لیست   اخبار"
                                        Width="24px" Height="24px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListDataColumn VisibleIndex="8">
                                <DataCellTemplate>

                                    <asp:ImageButton ID="ImageButton1"  Visible='<%#(bool)Check(2) %>'  CommandName="EditRow" OnClientClick='<%#  "NewsCategory("+Eval("Id")+",0)" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/editfile.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText=" ویرایش دسته بندی اخبار" ToolTip="ویرایش دسته بندی اخبار"
                                        Width="15px" Height="15px" />

                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListTextColumn Caption=" 9" FieldName="Image" Visible="false"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>


                            <dx:TreeListTextColumn Caption=" 10" FieldName="Child" Visible="false"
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
                        <SettingsPager AlwaysShowPager="True" NumericButtonCount="50" Mode="ShowPager">
                        </SettingsPager>
                        <SettingsCustomizationWindow Enabled="True" />
                    </dx:ASPxTreeList>

                    <script type="text/javascript">


                        function copyToClipboard(Id) {
                            var aux = document.createElement("input");
                            aux.setAttribute("value", $("#" + Id).prev(".urll").attr('href'));
                            document.body.appendChild(aux);
                            aux.select();
                            document.execCommand("copy");

                            // Remove it from the body
                            document.body.removeChild(aux);

                        }
                    </script>
                </ContentTemplate>
            </asp:UpdatePanel>



        </asp:Panel>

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
