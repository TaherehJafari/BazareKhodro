<%@ Page Title="" Language="C#" EnableViewState="true" AutoEventWireup="true" CodeFile="RegistrationSetting.aspx.cs" Inherits="Admin_RegistrationSetting" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <style>
        .Search td{
            display:block;
            width: 48%;
            display: inline-block;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Panel ID="Panel3" GroupingText="لیست فیلدهای ثبت نام" Style="direction: rtl; float: right; width: 100%;"
        runat="server">
        <asp:Panel ID="pnlFileds" GroupingText="" Style="direction: rtl;" runat="server">
            <asp:UpdatePanel ID="UpdatePanel1" EnableViewState="true" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="grdRegSetting" EventName="RowCommand" />
                </Triggers>
                <ContentTemplate>
                    <table class="Search" style="width: 100%;text-align: right;">
                        <tr>
                            <td>
                                <%=Resources.Resource.FieldTitle %><br />
                                <asp:DropDownList ID="ddlFieldsName" runat="server" onchange="SetChanges();">
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkRequired" runat="server" />&nbsp<%=Resources.Resource.FieldRequeired %>
                            </td>
                            <td>
                                <%=Resources.Resource.UserTitle %><br />
                                <asp:TextBox ID="txtShowText" runat="server" style="width: 220px;"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvText" ControlToValidate="txtShowText" ForeColor="Red"
                                    runat="server" ErrorMessage="*" ValidationGroup="vgReg"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                <span>نوع ثبت نام</span><br />
                                <asp:DropDownList ID="ddlLevel" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td runat="server" id="tdUserType" style="display:none">
                                <span>نوع نام کاربری</span><br />
                                <asp:DropDownList ID="ddlUserType" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td runat="server" id="tdPassType" style="display:none">
                                <span>نوع رمزعبور</span><br />
                                <asp:DropDownList ID="ddlPassType" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td style="text-align:left;width: 100%;padding-bottom: 5px;">
                                <asp:ImageButton ID="btnAdd" ValidationGroup="vgReg" OnClick="btnSubmit_Click"
                                    ImageUrl="~/Themes/Admintheme/Image/add.png" runat="server" />
                                <asp:ImageButton ID="btnEditItem" ValidationGroup="vgReg" OnClick="btnEditItem_Click" Visible="false"
                                    ImageUrl="~/Themes/Admintheme/Image/RoundEdit.png" runat="server" />
                                <asp:ImageButton ID="btnCancel" ValidationGroup="vgReg" OnClick="btnCancel_Click" Visible="false"
                                    ImageUrl="~/Themes/Admintheme/Image/Delete.png" runat="server" />
                                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" Style="display: none"
                                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" 
                                    ToolTip="به روز رسانی" />
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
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
                    <asp:GridView ID="grdRegSetting" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdRegSetting_PageIndexChanging" OnRowCommand="grdRegSetting_RowCommand" OnRowDataBound="grdRegSetting_RowDataBound">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" ItemStyle-Width="60" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="نوع فیلد" ItemStyle-Width="250">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%# Eval("FieldId")%>' ID="lblField"></asp:Label>
                                    <asp:HiddenField ID="hfType" Value='<%# (Eval("PasswordType") != DBNull.Value  && Convert.ToInt32(Eval("PasswordType")) > 0) ? Eval("PasswordType") : Eval("UserType") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="زمان نمایش فیلد" ItemStyle-Width="150">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%# Eval("FieldLevel")%>' ID="lblFieldLevel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="UserShownText" HeaderText="عنوان قابل نمایش به کاربر" />
                            <asp:TemplateField HeaderText="فیلد اجباری" ItemStyle-Width="80">
                                <ItemTemplate>
                                    <i class='<%# Eval("MandatorySign")%>'></i>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" ToolTip="ویرایش" CommandArgument='<%# Eval("Id")%>' />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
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
                    </asp:GridView>
                    <div class="footer-data">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
        <asp:HiddenField ID="hfVis" runat="server" />
    </asp:Panel>

    <script type="text/javascript">
        function SelectAllCheckboxes(chk) {
            $('#<%=grdRegSetting.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function SetChanges() {
            $("#<%=txtShowText.ClientID %>").attr("placeholder", $("#<%=ddlFieldsName.ClientID %> :selected").text());
            $("#<%=tdUserType.ClientID %>").css("display", "none");
            $("#<%=tdPassType.ClientID %>").css("display", "none");
            $("#<%=hfVis.ClientID %>").val('');
            if ($("#<%=ddlFieldsName.ClientID %> :selected").attr('data-default') == 'UserName') {
                $("#<%=tdUserType.ClientID %>").css("display", "inline-block");
                $("#<%=hfVis.ClientID %>").val('UserName');
            }
            if ($("#<%=ddlFieldsName.ClientID %> :selected").attr('data-default') == 'Password') {
                $("#<%=tdPassType.ClientID %>").css("display", "inline-block");
                $("#<%=hfVis.ClientID %>").val('Password');
            }
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function fail(Msg) {
            alert(Msg);
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdRegSetting.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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

