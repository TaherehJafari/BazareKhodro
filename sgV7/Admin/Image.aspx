<%@ Page Title="" Language="C#"  EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Image.aspx.cs" Inherits="Admin_Image" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title></title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>


    <script type="text/javascript">
        function getParameterByName(name) {
            name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
            var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
                results = regex.exec(location.search);
            return results == null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
        }
        function OpenImage(Id, Page) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"  onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=' +
                Page + '?Id=' + Id + '&Product=' + getParameterByName("Product") + '&Categories=' + getParameterByName("Categories") + '&menu=' + getParameterByName("menu") +
                '&HallImage=' + getParameterByName("HallImage") + '&EventId=' + getParameterByName("EventId") + '&Advertisment=' + getParameterByName("Advertisment") + '&ShopProduct=' + getParameterByName("ShopProduct") + '></iframe>');
           $("#Add").dialog('open');
       }
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }
        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdImage.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
               }
            });
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdImage.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟') == true)
                    return true;
                else
                    return false;

            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
     <asp:Panel ID="Panel3" GroupingText="تصاویر" Style="direction: rtl; font-family: Tahoma ; float:right; width:100%;"
        runat="server">
    <asp:Panel ID="pnlSearch" GroupingText="جست و جو"   style="direction:rtl;display:none"     runat="server" CssClass="innerserchdiv" >
    <table class="Search"  >
    <tr>
    <td>نوع</td>
    <td>
        <asp:DropDownList ID="drpPosition" runat="server">
        </asp:DropDownList> </td>

    </tr>

    <tr>
    <td colspan="4">
    <asp:Button ID="btnSubmit" CssClass="Submit"   runat="server" Text="جست و جو" 
            onclick="btnSubmit_Click" />
    </td>
    </tr>
    </table>


    </asp:Panel>
   
        &nbsp;<asp:Panel ID="Panel1" GroupingText=" " Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenImage('','ImageAdd.aspx');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                     />
       <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
           data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" 
            />
     <asp:ImageButton ID="btnback" Visible="false" style="float:left"  ImageUrl="~/Themes/Admintheme/Image/back.png"
                    runat="server" />


            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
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
                    <asp:GridView ID="grdImage" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="True" PageSize="20"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,Image,PositionId" OnPageIndexChanging="grdImage_PageIndexChanging" OnRowCommand="grdImage_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" 
                                                    Visible='<%#(bool)Check(1) %>'

                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                                <ItemStyle Width="6%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                      
                      <asp:TemplateField HeaderText="ترتیب نمایش" SortExpression="Number">
                        <ItemTemplate>
                        <asp:ImageButton ID="btnUp" CommandName="0"   Visible='<%#(bool)Check(10) %>'  ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg"  CommandArgument='<%# Eval("Id")%>'  runat="server" />

                            <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                            <asp:ImageButton ID="btnDown"  Visible='<%#(bool)Check(11) %>'   CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg"        CommandArgument='<%# Eval("Id")%>'  runat="server" />
                       
                       
                        </ItemTemplate>
                        <ItemStyle ></ItemStyle>
                    </asp:TemplateField>

<asp:BoundField DataField="PublicName" HeaderText="نوع" />
<asp:BoundField DataField="Adress" HeaderText="آدرس" />
<asp:BoundField DataField="Title" HeaderText="عنوان" />
<asp:BoundField DataField="CreatBy" HeaderText="کاربر" />
<asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />
                          
                          
                            <asp:TemplateField HeaderText="عملیات">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' Visible='<%#(bool)Check(2) %>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" Visible='<%#(bool)Check(1) %>'
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                        <PagerStyle CssClass="FooterGrid" />

                    </asp:GridView>

                    <div class="footer-data">
                  <asp:PlaceHolder ID="Pg" runat="server">
                    <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                    </asp:PlaceHolder>

                    </div>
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