<%@ Page Title="" Language="C#"  EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Comment.aspx.cs" Inherits="Admin_CommentAdd" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>نظرات</title>
    <script src="../Themes/Admin/Js/Grid.js" type="text/javascript"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />

    <script type="text/javascript">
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
            $('#<%=grdComment.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function SelectAllIsShow(chk) {
            $('#<%=grdComment.ClientID %>').find("input:checkbox[Id*=chbShow]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function ResponseComment() {
            var dlg = $('#DivResponse').dialog({
                modal: true,
                height: 300,
                width: 600,
                resizable: false,

            });
            dlg.parent().appendTo(jQuery("form:first"));
            $("#DivResponse").dialog('open');
        }
        function CloseChange() {
            $("#DivResponse").dialog('close');


        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdComment.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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

        function ShowAll(chk) {
            var isSelected = 0;
            $('#<%=grdComment.ClientID %>').find("input:checkbox[Id*=chbShow]").each(function () {
                if (this.checked == true) {
                    isSelected = 1;
                }
            });
            if (isSelected == 0) {
                alert('هیچ سطری انتخاب نشده است ');
                return false;
            }

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="نظرات" Style="direction: rtl; font-family: Tahoma"
        runat="server">
       
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                runat="server">
                <table class="Search">

                    <tr>
                        <td>نظرات
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlType" runat="server"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>انتخاب 
                        </td>
                        <td style="text-align: right;">
                            <asp:RadioButtonList ID="rbStatusComment" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Selected="True" Value="-1">همه نظرات</asp:ListItem>
                                <asp:ListItem Value="1">تائید شده</asp:ListItem>
                                <asp:ListItem Value="0">تائید نشده</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Button ID="btnSubmitSearch" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmitSearch_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <div class="DivFieldSection">
                <%--   <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','CommentAdd.aspx');" ImageUrl="~/Themes/Admin/Image/add.png"
                    runat="server" />--%>
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" AlternateText="به روز رسانی" ToolTip="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip" />
                <asp:ImageButton ID="btnback" CausesValidation="false" OnClick="btnback_Click" Style="float: left"
                    ImageUrl="~/Themes/Admintheme/Image/back.png" runat="server" AlternateText="بازگشت" ToolTip="بازگشت" data-toggle="tooltip" data-original-title="Default tooltip" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>

                <asp:AsyncPostBackTrigger ControlID="btnSubmitSearch" EventName="Click" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">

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
                    <asp:GridView ID="grdComment" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdComment_PageIndexChanging" OnRowCommand="grdComment_RowCommand">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible='<%#(bool)Check(1) %>'
                                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>



                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAllShow" onclick="javascript:SelectAllIsShow(this);" runat="server" />
                                            </td>
                                            <td>نمایش
                                                <asp:ImageButton ID="imgBtnShow" CommandName="EditShow" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" Visible='<%#(bool)Check(48) %>'
                                                    OnClientClick="javascript:return ShowAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>

                                    <asp:CheckBox ID="chbShow" Checked='<%#Eval("IsShow") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />--%>
                            <asp:TemplateField HeaderText="بخش" ItemStyle-Width="100px">
                                <ItemTemplate>
                                    <asp:Label ID="lblPart" runat="server" Text='<%#GetPartDescription(Eval("Type").ToString()) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="Name" HeaderText="نام" />
                            <asp:TemplateField HeaderText="متن" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:Label ID="lblText" runat="server" Text='<%# Eval("Text") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="عنوان" ItemStyle-Width="100px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTitle" runat="server" Text='<%# Eval("Title") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CreateDate" HeaderText="تاریخ" />



                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnResponse" CommandName="ResponseRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/editfile.png"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id").ToString()+"~"+Eval("TableId").ToString()+"~"+Eval("Type").ToString()%>' data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="پاسخ به نظر" ToolTip="پاسخ به نظر" />
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش" />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" />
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

                    <div id="DivResponse" style="display: none">
                        <h4>پاسخ مدیریت به نظر ثبت شده</h4>
                        <table style="width:100%">
                            <tr>
                                <td style="width:22%;text-align:right;">پاسخ شما به نظر فوق :
                                </td>
                                <td style="text-align:right">
                                    <asp:TextBox ID="txtResponse" style="width:90%" TextMode="MultiLine" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtResponse" ValidationGroup="btnResponse"  runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2"></td>
                            </tr>

                        </table>
                        <asp:Button ID="btnResponse" CssClass="Submit" ValidationGroup="btnResponse" runat="server" Text="ثبت" OnClick="btnResponse_Click" />

                    </div>



                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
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
