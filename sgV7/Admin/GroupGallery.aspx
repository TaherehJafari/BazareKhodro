<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="GroupGallery.aspx.cs" Inherits="Admin_GroupGallery" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">


        function OpenMenu(Id, Type, IsImage) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=GalleryImageAdd.aspx?Id=' + Id + '&IdParent=' + Type + '&IsImage=' + IsImage + '></iframe>');
            $("#Add").dialog('open');

        }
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

        function selectedRowInTree() {

            if ($('#<%= hfId.ClientID %>').val() != "")
                return confirm('آیا برای حذف مطمئن هستید؟');
            else
                alert("رکورد مورد نظر را برای حذف انتخاب کنید");

        }

    </script>






</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
        <table class="Search">
            <tr>
                <td>عنوان</td>
                <td>
                    <asp:TextBox ID="txtTitle" Style="width: 200px" runat="server"></asp:TextBox></td>

            </tr>

            <tr>
                <td colspan="4">
                    <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو"
                        OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>
        -


    </asp:Panel>

    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="گالری تصاویر" Style="direction: rtl" runat="server">
        <%--  <asp:UpdatePanel ID="UpSearch" runat="server" UpdateMode="Conditional" >
    <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch"   EventName="Click"/>
    
    
    </Triggers>



        <contenttemplate>--%>





        <%--    </contenttemplate>
    </asp:UpdatePanel>--%>


        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">

            <div class="DivFieldSection">
                <%-- <input type="image" src="../Themes/Admin/Image/add.png" id="btnAdd" onclick="OpenAdd('','CustomerAdd.aspx');" name="btnAdd">--%>


                <asp:ImageButton ID="btnAdd" OnClientClick="OpenMenu(0,0,0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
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

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" alternatetext="جستجو" title="جستجو" />

                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel4" GroupingText=" " Style="direction: rtl;" runat="server">
            <asp:RadioButtonList ID="rdPosition" RepeatColumns="3" RepeatLayout="Table"
                Width="300" runat="server" AutoPostBack="true">
            </asp:RadioButtonList>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />


                </Triggers>



                <ContentTemplate>
                    <asp:HiddenField ID="hfId" runat="server" />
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


                    <dx:ASPxTreeList ID="treeList" OnHtmlRowPrepared="treeList_HtmlRowPrepared" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="IdParent" AutoGenerateServiceColumns="True"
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
                            <dx:TreeListDataColumn VisibleIndex="1" FieldName="Img" Caption=" ">
                                <DataCellTemplate>

                                    <asp:Image ID="ImgImage" Width="50" Height="50" ImageUrl='<%#"~/Upload/Image/Small/"+Eval("Image") %>' runat="server" />

                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="0" FieldName="Row" Caption=" ترتیب نمایش">
                                <DataCellTemplate>


                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListCheckColumn Caption="ویژه" FieldName="Special" VisibleIndex="0"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListCheckColumn>


                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="2"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListDataColumn VisibleIndex="2" FieldName="Adress" Caption=" آدرس">
                                <DataCellTemplate>


                                    <asp:HyperLink ID="hfUrl" runat="server" Target="_blank" CssClass="urll"></asp:HyperLink>

                                    <asp:Button runat="server" ID="copylink" Visible='<%#(bool)Check(7) %>' Text="کپی لینک" />



                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            <dx:TreeListDataColumn VisibleIndex="5" FieldName="Keyword" Caption="کلمات کلیدی وابسته">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnKeywordAdd" Style='<%#Convert.ToBoolean(Eval("IsImage"))==false?"visibility:visible": "visibility:hidden" %>' PostBackUrl='<%# "~/Admin/Keyword.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.GalleryImage %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Keyword.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کلمات کلیدی وابسته" ToolTip="کلمات کلیدی وابسته" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>




                            <dx:TreeListDataColumn VisibleIndex="3" FieldName="Add" Caption="دسته جدید">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAdd" CommandName="EditRow" OnClientClick='<%# "OpenMenu(0,"+Eval("Id")+",0)" %>' Visible='<%#(bool)Check(5) %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/addfile.png"
                                        Width="20px" Height="20px" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="زیر گالری تصاویر" ToolTip="زیر گالری تصاویر" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListDataColumn VisibleIndex="3" FieldName="AddImage" Caption="تصاویر دسته">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddimage" CommandName="Editimage" Visible='<%#(bool)Check(19) %>' OnClientClick='<%# "OpenMenu(0,"+Eval("Id")+",1)" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/picture.png"
                                        Width="20px" Height="20px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="زیر گالری تصاویر" ToolTip="زیر گالری تصاویر" />


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                            <dx:TreeListDataColumn VisibleIndex="4">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" Visible='<%#(bool)Check(1) %>' OnClientClick='<%# "OpenMenu("+Eval("Id")+",0,"+(Convert.ToBoolean(Eval("IsImage"))==false?0:1)+")" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/editfile.png"
                                        Width="20px" Height="20px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" />

                                </DataCellTemplate>
                            </dx:TreeListDataColumn>



                            <dx:TreeListTextColumn Caption=" " FieldName="IsImage" Visible="false"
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
                        <SettingsPager AlwaysShowPager="True" NumericButtonCount="50" Mode="ShowPager">
                        </SettingsPager>
                        <SettingsCustomizationWindow Enabled="True" />
                    </dx:ASPxTreeList>

                </ContentTemplate>
            </asp:UpdatePanel>



        </asp:Panel>

    </asp:Panel>

    <script type="text/javascript">

        function copyToClipboard(value) {
            var aux = document.createElement("input");
            aux.setAttribute("value", value);
            document.body.appendChild(aux);
            aux.select();
            document.execCommand("copy");
            // Remove it from the body
            document.body.removeChild(aux);
        }
    </script>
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
