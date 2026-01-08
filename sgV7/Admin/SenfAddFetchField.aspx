<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SenfAddFetchField.aspx.cs" Inherits="Admin_SenfAddFetchField" %>

<!DOCTYPE html>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .HeadGrid th {
            text-align: center
        }

        td {
            text-align: center;
            font-size: 12px;
            padding-top: 0px !important;
            padding-bottom: 0px !important;
        }

        .table tr td {
            width: auto !important;
        }
    </style>
    <link href="../Themes/Public/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        function RefreshPage() {
            __doPostBack(button.name, "OnClick");
            $("#Add").dialog('close');
        }
        function SelectAllCheckboxes(chk) {
            $('#<%=grdExteraFields.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdExteraFields.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }

    </script>
</head>
<body dir="rtl">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <Triggers>
            </Triggers>
            <ContentTemplate>
                <div dir="rtl">
                    <div class="Clear col-md-12 col-sm-12 col-xs-12">
                        <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                            <span style="width: 100px; display: inline-block;">آدرس سایت :</span>
                            <asp:Label ID="txtUrl" Width="100%" runat="server" class="form-control" disabled=""></asp:Label>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                            <span style="width: 100px; display: inline-block;">مسیر نود :</span>
                            <asp:Label ID="txtNode" Width="100%" runat="server" class="form-control" disabled=""></asp:Label>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                            مسیر نود لینک  
                            <asp:Label ID="txtLink" Width="100%" runat="server" class="form-control" disabled=""></asp:Label>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 form-group ">
                            مشخصه  
                            <asp:Label ID="txtLinkAttr" Width="100px" runat="server"></asp:Label>
                            <br />
                            <asp:HyperLink ID="lblLink" Target="_blank" runat="server" class="form-control" disabled=""></asp:HyperLink>
                        </div>
                        <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                            عنوان فیلد
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-6 col-sm-6 col-xs-6 form-group">
                            نوع فیلد
                        <asp:DropDownList ID="drpType" runat="server" OnSelectedIndexChanged="drpType_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>
                        </div>
                        <div class="divRight col-md-6 col-sm-6 col-xs-6">
                            <div runat="server" id="divSeprator" visible="false">
                                کاراکتر جدا کننده
                                <asp:TextBox ID="txtSeperator" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="divRight col-md-6 col-sm-6 col-xs-6">
                            <asp:CheckBox ID="chkSearch" runat="server" Text="استفاده در پارامترهای جستجو"></asp:CheckBox>
                        </div>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                            مسیر نود فیلد جدید: 
                            <br />
                            <asp:TextBox ID="txtFieldNode" TextMode="MultiLine" runat="server" Width="100%" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ControlToValidate="txtFieldNode" runat="server" ForeColor="Red" ValidationGroup="Save" ClientIDMode="Static"
                                ID="rfvPrice" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                            مشخصه  
                            <asp:TextBox ID="txtFieldAttr" Width="100%" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 ">
                        <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                            <asp:DropDownList ID="drpField" runat="server" CssClass="form-control">
                                <asp:ListItem Text="از آدرس سایت" Value="url"></asp:ListItem>
                                <asp:ListItem Text="از آدرس لینک" Value="thisurl"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                            <asp:Button ID="btnCheckPrice" CommandName="Field" runat="server" OnClick="btnCheckNode_Click" Text="چک" CssClass="btn btn-primary" Width="26%" />
                        </div>
                    </div>
                    <div style="" class="col-md-12 col-sm-12 col-xs-12 form-group ">
                        <asp:Label ID="lblField" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12">
                    <div class="col-md-6 col-sm-6 col-xs-6 form-group ">
                        <asp:Button ID="btnOk" runat="server" Text="ثبت" OnClick="btnOk_Click" CssClass="btn btn-success" Width="26%" />
                    </div>
                </div>
                </div>
                <div id="divList">
                    <asp:GridView ID="grdExteraFields" runat="server" PagerStyle-CssClass="FooterGrid" CssClass="table table-responsive" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid " AutoGenerateColumns="False"
                        DataKeyNames="Id" OnRowCommand="grdExteraFields_RowCommand">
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
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" />
                            <asp:CheckBoxField DataField="AllowSearching" HeaderText="پارامتر جستجو" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="FieldDataTypeName" HeaderText="نوع فیلد" ControlStyle-CssClass="c" />
                            <asp:BoundField DataField="FieldNode" HeaderText="مسیر نود" />
                            <asp:TemplateField HeaderText="تاریخ ثبت">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCrDate" Text='<%# Function.ConvertToShamsi(Convert.ToDateTime(Eval("CreateDate").ToString())) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' />
                                    <asp:ImageButton ID="ibtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <%--تاکنون هیچ اطلاعاتی ثبت نشده است--%>
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>
                    <div class="footer-data" id="divPage" runat="server">
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
