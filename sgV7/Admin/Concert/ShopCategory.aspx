<%@ Page Title="" Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ShopCategory.aspx.cs" Inherits="Admin_Concert_ShopCategory" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function OpenMenu(Id, Type, IsNew) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:400px; name="I1" src=ShopCategoryAdd.aspx?Id=' + Id + '&IdParent=' + Type + '&IsNew=' + IsNew + '></iframe>');
            $("#Add").dialog('open');
        }
        function OpenExtera(Id, Page, height) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:' + height + 'px; name="I1" src=' + Page + '?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }


        function OnTreeViewNodeClick(s, e) {
            $('#<%=hfId.ClientID %>').val(s.focusedKey);
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }

        function EditNumber() {
            if ($('#<%= hfId.ClientID %>').val() == "") {
                alert("جهت تغییر ترتیب نمایش رکورد را انتخاب کنید");
                return false;
            }
        }

        function selectedRowInTree() {
            if ($('#<%= hfId.ClientID %>').val() != "")
                return confirm(' با حذف گروه، تمامی زیرگروه ها و خدمات تعریف شده برای آنها حذف می شود .آیا برای حذف مطمئن هستید ؟');
            else
                alert("رکورد مورد نظر را برای حذف انتخاب کنید");
        }

        function openModal(Id) {
            //alert('fffff');
            $('#<%=hfId.ClientID %>').val(Id);
            $('#<%=hfSelected.ClientID %>').val(Id);
            $("[id*=CheckBoxList1] input").removeAttr("checked");
          //  $('[id*=AssignModal]').modal('show');

        }

        function success(msg) {
            alert(msg)
        }
    </script>
    <style>
        label {
            color: black !important;
            display: inline-block !important;
            padding-left: 10px;
            padding-right: 3px;
        }

        #AssignModal {
            width: 700px !important;
        }
    </style>
    <asp:Panel ID="Panel3" GroupingText="دسته بندی خدمات" Style="direction: rtl" runat="server">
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
        <div id="Add" style="overflow: none; display: none">
        </div>

        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                 <asp:ImageButton ID="btnAddReservation"  OnClick="btnAddReservation_Click" ImageUrl="~/Themes/Admintheme/Image/grid/addfile.png"
                     AlternateText="انتصاب به رزرواسیون" ToolTip="انتصاب به رزرواسیون"
                    runat="server" />
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenMenu(0,0,0);" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="imgBtnDelete" OnClick="imgBtnDelete_Click" OnClientClick="javascript:return selectedRowInTree(this)" CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Delete.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
            </div>
        </asp:Panel>
      
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            
                   
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="Button1" EventName="Click" />
                    <%--<asp:PostBackTrigger ControlID="CheckBoxList1" />--%>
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
                     <asp:HiddenField ID="hfSelected" runat="server" />
                      <asp:Panel ID="pnlassign" visible="false" GroupingText=" " Style="direction: rtl;background-color: white;padding: 15px;solid 6px #297395;" runat="server">
                          <h5 class="modal-title" >
                                 انتصاب گروه خدمات به رزرواسیون
                         </h5>
                          <hr />

                     <asp:CheckBoxList ID="CheckBoxList1" runat="server"   RepeatDirection="Horizontal">
                                     
                                    </asp:CheckBoxList>
                           <asp:Button ID="Button1" runat="server" Text="انتصاب" CssClass="btn btn-primary" OnClick="Button1_Click" />
                          </asp:Panel>
                   <br />
                    <dx:ASPxTreeList ID="treeList" runat="server" AutoGenerateColumns="False" Width="100%"
                        KeyFieldName="Id" ParentFieldName="IdParent" AutoGenerateServiceColumns="True" OnHtmlRowPrepared="treeList_HtmlRowPrepared"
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
                        <ClientSideEvents FocusedNodeChanged="OnTreeViewNodeClick" />
                        <ClientSideEvents />
                        <Columns>
                           
                            <dx:TreeListTextColumn Caption="عنوان " FieldName="Title" VisibleIndex="2"
                                HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Right">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:TreeListTextColumn>
                            <dx:TreeListTextColumn Caption="نوع رزرواسیون " FieldName="ReservationTypeTitle" VisibleIndex="2"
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
                            
                            <dx:TreeListDataColumn VisibleIndex="6" FieldName="AddCategory" Caption="دسته بندی جدید">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddCategory" Visible='<%#(bool)Check(5) %>' CommandName="EditRow" Style='<%#Eval("Child").ToString()=="0"?"visibility:visible": "visibility:hidden" %>' OnClientClick='<%# "OpenMenu("+Eval("Id")+","+Eval("Id")+",1)" %>' runat="server"
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/addfile.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="دسته بندی جدید" ToolTip="دسته بندی جدید"
                                        Width="15px" Height="15px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            
                            <dx:TreeListDataColumn VisibleIndex="7" FieldName="ListProduct" Caption="عملیات">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="btnAddProduct"  PostBackUrl='<%# "~/Admin/Concert/ShopProducts.aspx?Id="+Eval("Id") %>' runat="server"
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/listproduct.png" Visible='<%#(bool)Check(9) %>' 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده لیست خدمات" ToolTip="مشاهده لیست خدمات"
                                        Width="24px" Height="24px" />

                                    <asp:ImageButton ID="btnAsign"  runat="server" OnClick="btnAsign_Click" OnClientClick='<%# "openModal("+Eval("Id")+")" %>'
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/plus.png" Visible='<%#(bool)Check(9) %>' 
                                         AlternateText="انتصاب به سیستم رزرواسیون" ToolTip="انتصاب به سیستم رزرواسیون"
                                        Width="24px" Height="24px" />
                                </DataCellTemplate>
                            </dx:TreeListDataColumn>
                            
                            <dx:TreeListDataColumn VisibleIndex="9">
                                <DataCellTemplate>
                                    <asp:ImageButton ID="ImageButton1" CommandName="EditRow" data-toggle="tooltip" Visible='<%#(bool)Check(2) %>'  
                                        OnClientClick='<%# "OpenMenu("+Eval("Id")+","+Eval("IdParent")+","+"0)" %>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/editfile.png"
                                         data-original-title="Default tooltip" AlternateText=" ویرایش دسته محصولات" ToolTip="ویرایش دسته خدمات"
                                        Width="15px" Height="15px" />
                                 </DataCellTemplate>
                            </dx:TreeListDataColumn>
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
      <div class="modal fade" id="AssignModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
         <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
              <Triggers>
                    <%--<asp:AsyncPostBackTrigger ControlID="btnSaveAsign" EventName="Click" />--%>
                       <%--<asp:AsyncPostBackTrigger ControlID="chType" EventName="SelectedIndexChanged" />--%>               
                </Triggers>
				<ContentTemplate>
      <div class="modal-header">
           <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span aria-hidden="true">&times;</span>
        </button>
        <h5 class="modal-title" id="exampleModalLabel">
             انتصاب گروه خدمات به رزرواسیون
       
        </h5>
       
      </div>
      <div class="modal-body">
         <asp:HiddenField ID="hfId" runat="server" />
                        <div class="Clear" id="divType" runat="server">
                            <div class="divRight" style="width: 100%">
                                <div class="DivFieldSection">
                                    <div class="row" style="text-align:right;direction:rtl;">نوع رزرواسیون :</div>
                                    <asp:CheckBoxList ID="chType" runat="server"   RepeatDirection="Horizontal">
                                       <%-- <asp:ListItem Value="0">کنسرت</asp:ListItem>
                                        <asp:ListItem Value="1">سالن های ورزشی</asp:ListItem>
                                        <asp:ListItem Value="2">استخر</asp:ListItem>
                                        <asp:ListItem Value="3">سالن های اجتماعات</asp:ListItem>
                                        <asp:ListItem Value="4">مراکز مشاوره</asp:ListItem>
                                        <asp:ListItem Value="5">مکان های تفریحی</asp:ListItem>
                                        <asp:ListItem Value="6">باغ های بانوان</asp:ListItem>--%>
                                    </asp:CheckBoxList>
                                   
                                </div>
                               
                            </div>
                        </div>
                  
      </div>
      <div class="modal-footer">
           <asp:Button ID="btnSaveAsign" runat="server" Text="انتصاب" CssClass="btn btn-primary" OnClick="btnSaveAsign_Click" />
          
      </div>
        </ContentTemplate>
             </asp:UpdatePanel>
    </div>
  </div>
</div>

                    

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
</asp:content>
