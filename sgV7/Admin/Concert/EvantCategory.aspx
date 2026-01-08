<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EvantCategory.aspx.cs" Inherits="Admin_Concert_EvantCategory" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <title></title>
   
      <script src="../../Themes/Admin/Js/Grid.js"></script>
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
        function OpenEventCatAdd(Id) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=AddEventCat.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');


        }

        function getParameterByName(name, url) {
            if (!url) {
                url = window.location.href;
            }
            name = name.replace(/[\[\]]/g, "\\$&");
            var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
                results = regex.exec(url);
            if (!results) return null;
            if (!results[2]) return '';
            return decodeURIComponent(results[2].replace(/\+/g, " "));
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }
        function EventCategory(Id, Type) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=AddEventCat.aspx?Id=' + Id + '&IdParent=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }
        function selectedRowInTree() {

            if ($('#<%= hfId.ClientID %>').val() != "")
                return confirm(' اگر برای این گروه زیر گروه تعریف شده باشد ، تمامی ان ها حذف می گردد آیا برای حذف مطمئن هستید ؟');
            else
                alert("رکورد مورد نظر را برای حذف انتخاب کنید");

        }
       


        
    </script>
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
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="Panel1" GroupingText=" دسته بندی برنامه ها" Style="direction: rtl" runat="server">
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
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
            &nbsp;
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnBack" Visible="false" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/NewsCategory.aspx"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />


                <asp:ImageButton ID="btnAdd" OnClientClick="OpenEventCatAdd('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                  <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                        runat="server" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="imgBtnDelete" EventName="Click" />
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
                    
                    <br />
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="EventCatID" ParentFieldName="ParentId" AutoGenerateServiceColumns="True"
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

                            <dx:TreeListDataColumn VisibleIndex="1" FieldName="Img" Caption="تصویر">
                                <DataCellTemplate>
                                    <asp:Image ID="ImgImage" Width="50" Height="50" Visible='<%#Eval("Pic")==""?false:true %>' ImageUrl='<%#"~/Upload/Concert/EventCat/"+Eval("Pic") %>' runat="server" />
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

                             <dx:TreeListTextColumn Caption="نحوه نمایش " FieldName="Name" VisibleIndex="2"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>

                             <dx:TreeListDataColumn VisibleIndex="6" FieldName="AddCategory" Caption="کپی آدرس">
                                <DataCellTemplate>
                                    <asp:HyperLink ID="hfUrl" runat="server" NavigateUrl='<%#GetUrl(Eval("EventCatID").ToString()) %>' CssClass="urll" Text=""></asp:HyperLink>
                                    <asp:ImageButton ID="btnAddCategory" CommandName="EditRow" runat="server" Visible='<%#(bool)Check(7) %>'
                                        ImageUrl="~/Themes/Admintheme/Image/post.png" OnClientClick="copyToClipboard(this.id);"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کپی آدرس" ToolTip="کپی آدرس"
                                        Width="15px" Height="15px" />


                                </DataCellTemplate>
                            </dx:TreeListDataColumn>                       

                            <dx:TreeListDataColumn VisibleIndex="6" FieldName="AddCategory" Caption="دسته بندی جدید">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddCategory" CommandName="EditRow" OnClientClick='<%# "EventCategory(0,"+Eval("EventCatID")+")" %>' runat="server" 
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/addfile.png" Visible='<%#(bool)Check(5) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسته بندی جدید" ToolTip="دسته بندی جدید"
                                        Width="15px" Height="15px" />
                                      

                                </DataCellTemplate>
                            </dx:TreeListDataColumn>

                             <dx:TreeListDataColumn VisibleIndex="6">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" OnClientClick='<%# "EventCategory("+Eval("EventCatID")+",0)" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        Width="15px" Height="15px" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" />

                                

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

