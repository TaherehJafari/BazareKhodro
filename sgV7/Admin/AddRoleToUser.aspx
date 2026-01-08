<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddRoleToUser.aspx.cs" Inherits="Admin_AddRoleToUser" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>


    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
    <title></title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

        }
        function ShowPanelAdd() {
            if (document.getElementById("<%=pnlAdd.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlAdd.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlAdd.ClientID%>").style.display = "none";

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



        function SelectAllCheckboxes(chk) {
            $('#<%=grdRole.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function OpenAddNews(Id) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=RoleAdd.aspx?Id=' + Id + ' ></iframe>');
            $("#Add").dialog('open');
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdRole.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div id="Add" style="overflow: none; display: none">
        </div>

        <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: BYekan;"
            runat="server">
            <asp:Panel ID="Panel1" GroupingText="نقش های کاربری" Style="direction: rtl" runat="server">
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
                            <td colspan="2">
                                <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                &nbsp;
                <asp:Panel ID="pnlAdd" GroupingText="درج نقش کاربری جدید" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                    runat="server">
                    <table class="addRole">
                        <tr>
                            <td>عنوان :
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlRole" runat="server"></asp:DropDownList>

                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Button ID="btnInsRole" CssClass="Submit" runat="server" Text=" ثبت" OnClick="btnInsRole_Click" />
                            </td>
                        </tr>
                    </table>

                </asp:Panel>
                &nbsp;
              
            <div class="DivFieldSection" style="padding-bottom: 15px;width: 100%;float: right;">


                <input id="btnAddRole" type="button" onclick="ShowPanelAdd();" class="Addcss" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="نقش کاربری جدید" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />

            </div>
                
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl;float:right !important;width:100%" runat="server" CssClass="table-data">
                    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnInsRole" EventName="Click" />
                        </Triggers>
                        <ContentTemplate>
                            <%--                 <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div>
                                    <div class="raDiv">
                                    </div>
                                    <div class="raTransp">
                                    </div>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>--%>

                            <asp:GridView ID="grdRole" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                                PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                DataKeyNames="UserId,RoleId" OnPageIndexChanging="grdRole_PageIndexChanging" OnRowCommand="grdRole_RowCommand">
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
                                    <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                                    <asp:BoundField DataField="RoleName" HeaderText="عنوان" />
                                    <asp:TemplateField>
                                        <ItemTemplate>

                                            <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                CommandArgument='<%# Eval("RoleId")%>' Width="15px" runat="server" />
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
               
            </asp:Panel>
        </asp:Panel>

    </form>
</body>
</html>
