<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FormBuilder.aspx.cs" Inherits="Admin_FormBuilder" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>فرم ساز</title>

    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function OpenOrder() {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderAdd.aspx ></iframe>');
            $("#Add").dialog('open');
        }


        function OpenPrice(Id, Type) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=FormBuilderPrice.aspx?Id=' + Id + '&Type=' + Type + '></iframe>');
            $("#Add").dialog('open');
        }


        function ChangeCategory() {
            var dlg = $('#ChangeGroup').dialog({
                modal: true,
                height: 300,
                width: 600,
                resizable: false,
                show: 'fold',
                hide: 'fold',
            });
            dlg.parent().appendTo(jQuery("form:first"));
            $("#ChangeGroup").dialog('open');
        }
        function CloseChange() {
            $("#ChangeGroup").dialog('close');


        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdOrderForm.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdOrderForm.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }
            else {
                if (confirm('آیا برای حذف مطمئن هستید؟ اگر برای فرم اطلاعات ثبت شده باشد تمامی اطلاعات نیز حذف می گردد') == true)
                    return true;
                else
                    return false;

            }
        }


        function selectedRowInGridView() {

            return confirm('آیا برای حذف مطمئن هستید؟ اگر برای فرم اطلاعات ثبت شده باشد تمامی اطلاعات نیز حذف می گردد');

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>






    <asp:Panel ID="Panel3" GroupingText="لیست فرم ها" Style="direction: rtl; font-family: Tahoma; float: right; width: 100%;"
        runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none"
            runat="server" CssClass="innerserchdiv">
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

        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl; width: 30%; float: left;" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenOrder();" ImageUrl="~/Themes/Admintheme/Image/add.png" ToolTip="جدید" AlternateText="جدید" data-toggle="tooltip" data-original-title="Default tooltip"
                    runat="server" />



                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " title="جستجو" data-toggle="tooltip" data-original-title="Default tooltip" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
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
                    <asp:GridView ID="grdOrderForm" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,Title,FormType,Formul" OnPageIndexChanging="grdOrderForm_PageIndexChanging" OnRowCommand="grdOrderForm_RowCommand" OnRowDataBound="grdOrderForm_RowDataBound">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" Visible='<%#(bool)Check(1) %>' CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" ToolTip="حذف" data-toggle="tooltip" data-original-title="Default tooltip" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:CheckBoxField DataField="IsShow" HeaderText="نمایش" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />
                            <asp:TemplateField HeaderText="مسیر">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hfUrl" runat="server" CssClass="urll" Text=""></asp:HyperLink>
                                    <asp:HiddenField id="hfHassInfo" value='<%# Eval("HasInfo") %>' runat="server"></asp:HiddenField>
                                    <asp:Button runat="server" ID="copylink" Text="کپی لینک" OnClientClick="copyToClipboard(this.id);" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="فیلدها">
                                <ItemTemplate>
                                    <asp:ImageButton ID="ImageButton1" CommandName="FormFields" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/formfield.png" Visible='<%#(bool)Check(31) %>'
                                        Width="15px" Height="15px" ToolTip="فیلدهای فرم" AlternateText="فیلدهای فرم" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />

                                    <asp:ImageButton ID="ImageButton2" CommandName="FormPrice" runat="server" ImageUrl="~/Themes/Admintheme/Image/pic.png"
                                        Width="15px" Height="15px" ToolTip="قیمت فرم" Visible='<%# ((Convert.ToInt32(Eval("FormType"))==2 )  ?true:false)&& ((bool)Check(58)) %>' AlternateText="قیمت فرم" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />


                                    <asp:ImageButton ID="ImageButton3" CommandName="AddFieldGroup" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/group.png"
                                        Width="15px" Height="15px" ToolTip="اضافه کردن فیلد های گروه دیگر" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />



                                    <asp:ImageButton ID="ImageButtonv" CommandName="FormButton" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/formsetting.png" Visible='<%#(bool)Check(13) %>'
                                        Width="15px" Height="15px" ToolTip="تنظیمات خروجی" AlternateText="تنظیمات خروجی" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField ItemStyle-Width="10%" HeaderText="خروجی اکسل اطلاعات فرم"  >
                                <ItemTemplate>
                                      <asp:ImageButton ID="imgExcel" CommandName="ExportToExcel" ClientIDMode="AutoID"  runat="server" ImageUrl="~/Themes/Admintheme/Image/excel.png" Visible='<%#(bool)Check(13) %>'
                                        Width="15px" Height="15px" ToolTip="خروجی اکسل" AlternateText="خروجی اکسل" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>

                                    <asp:ImageButton ID="ImageButton11" CommandName="Info" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/listicon.png"
                                        Width="15px" Height="15px" ToolTip="لیست اطلاعات ثبت شده" AlternateText="لیست اطلاعات ثبت شده" CommandArgument='<%# Eval("Id")%>' Visible='<%#(bool)Check(59) %>' data-toggle="tooltip" data-original-title="Default tooltip" />

                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="ویرایش" AlternateText="ویرایش" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" Visible='<%#(bool)Check(2) %>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip" Visible='<%#(bool)Check(1) %>' />
                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                           
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                    <div id="ChangeGroup" style="display: none">

                        <table style="background-color: white">
                            <tr>
                                <td>فرم
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="drpCahngeCategory" RightToLeft="True" Height="20px" ValueType="System.Int32" Width="300px" IncrementalFilteringMode="Contains" runat="server"></dx:ASPxComboBox>

                                </td>
                            </tr>
                            <tr>
                                <td colspan="2"></td>
                            </tr>

                        </table>
                        <asp:Button ID="BtnEditCategory" CssClass="Submit" runat="server" Text="ثبت" OnClick="BtnEditCategory_Click" />

                    </div>


                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </asp:Panel>




    <script type="text/javascript">

        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false
                , width: 800,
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
</asp:Content>



