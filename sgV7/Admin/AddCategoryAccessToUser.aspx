<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddCategoryAccessToUser.aspx.cs" Inherits="Admin_AddCategoryAccessToUser" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <link href="../Themes/Public/font-awesome-4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
     <link href="../Themes/Admintheme/Styles/bootstrap.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }

        function CheckAccess() {
            $("#<%=hfAccessIds.ClientID %>").val("");
            $("input:checkbox").each(function () {
                if (this.checked) {
                    $("#<%=hfAccessIds.ClientID %>").val($("#<%=hfAccessIds.ClientID %>").val() + this.value + ",");
                };
            });
            if ($("#<%=hfAccessIds.ClientID %>").val() == "") {
                alert("لطفا حداقل یک مورد از سطوح دسترسی را انتخاب نمایید");
                return false;
            }
            else
                return true;
        }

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
            $('#<%=grdCategory.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function OpenAddNews(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:1024px;min-height:300px; name="I1" src=RoleAdd.aspx?Id=' + Id + ' ></iframe>');
            $("#Add").dialog('open');
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdCategory.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    <style>
        fieldset {
            min-inline-size: auto !important;
            overflow: auto;
            font-family: BYekan;
        }
        legend {
        color:#000;
        }
        .Addcss {
            width: 32px !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div id="Add" style="overflow: none; display: none">
        </div>
        <asp:HiddenField ID="hfAccessIds" runat="server" />
        <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl;"
            runat="server">
            <asp:Panel ID="Panel1" GroupingText="گروه محصولات" Style="direction: rtl" runat="server">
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
                <asp:Panel ID="pnlAdd" GroupingText="درج گروه محصول جدید" Style="direction: rtl; display: none" CssClass="innerserchdiv"
                    runat="server">
                    <asp:UpdatePanel ID="upButtons" runat="server">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlCategory" EventName="SelectedIndexChanged" />
                        </Triggers>
                        <ContentTemplate>
                            <table class="addRole">
                                <tr>
                                    <td>عنوان :
                                    </td>
                                    <td colspan="1">
                                        <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="true" EnableViewState="true"
                                            OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">سطوح دسترسی: </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:DataList ID="dListButtonIds" ClientIDMode="Static" runat="server" RepeatColumns="4"
                                            CellPadding="2" CellSpacing="2">
                                            <ItemTemplate>
                                                <input type="checkbox" id="chbAccBtns" value='<%# DataBinder.Eval(Container.DataItem, "ButtonId") %>' />
                                                <%# DataBinder.Eval(Container.DataItem, "Title") %>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:Button ID="btnInsRole" CssClass="Submit" runat="server" Text=" ثبت" OnClientClick="return CheckAccess();" OnClick="btnInsRole_Click" />
                                    </td>
                                </tr>
                            </table> <asp:HiddenField ID="hfMode" runat="server" Value="0" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
                &nbsp;
                <br />
                <div class="DivFieldSection" style="float: right; margin-top: 10px; margin-bottom: 10px">
                    <input id="btnAddRole" type="button" onclick="ShowPanelAdd();" class="Addcss" value=" "
                        data-toggle="tooltip" data-original-title="Default tooltip" title="گروه محصول جدید" />
                    <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                        data-toggle="tooltip" data-original-title="Default tooltip" style="visibility: hidden" title="جستجو" />
                </div>
                <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl; float: right; width: 100%" runat="server" CssClass="table-data">
                    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnInsRole" EventName="Click" />
                        </Triggers>
                        <ContentTemplate>
                            <asp:GridView ID="grdCategory" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                                PagerSettings-Visible="false" Width="600px" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                                DataKeyNames="CategoryId" OnPageIndexChanging="grdCategory_PageIndexChanging" OnRowCommand="grdCategory_RowCommand"
                                OnRowCreated="grdCategory_RowCreated" OnRowDataBound="grdCategory_RowDataBound">
                                <Columns>
                                    <asp:TemplateField ItemStyle-Width="70px">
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
                                                    <td></td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chbDelete" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-Width="40px" HeaderStyle-Width="40px">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                                CommandArgument='<%# Eval("CategoryId")%>' Width="15px" runat="server" />
                                        </ItemTemplate>
                                        <ItemStyle></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-Width="40px" HeaderStyle-Width="40px">
                                        <ItemTemplate>
                                            <input id="imgBtnEdit" type="button" title="ویرایش" onclick='<%# "EditRow( " + Eval("CategoryId") + ");" %>'
                                                style="width: 15px; background-size:95% 95%; background-color: transparent; background-repeat:no-repeat; background-image: url('../Themes/Admintheme/Image/Grid/Edit.png'); border-color: transparent" />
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
    <script type="text/javascript">
        function EditRow(CatId)
        {
            var Idquery = (window.location.href.split('/')[window.location.href.split('/').length - 1]).split("&")[0].split("=")[1];
            document.getElementById("<%=pnlAdd.ClientID%>").style.display = "Inline";
            $("#<%=ddlCategory.ClientID %>").val(CatId);
            $.ajax({
                type: "POST",
                url: "/WebMethods.aspx/LoadUserAccessLevel",
                data: '{"Url" : "/Admin/Products.aspx", "CatId" : "' + CatId + '", "UserId":"' + Idquery + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: true,
                cache: false,
                success: function (data) {
                    $("#dListButtonIds").empty();
                    if (data.d.length > 0) {
                        $("#<%=hfMode.ClientID %>").val("1");

                        for (var i = 0; i < data.d.length; i++)
                            $("#dListButtonIds").append("<div class='span3'><input type='checkbox' id='chbAccBtns' " + (data.d[i].Checked ? " checked='checked' " : "") + " value='" + data.d[i].ButtonId + "' />" + data.d[i].Title + "</div>");
                    }
                }
            });
        }
    </script>
</body>
</html>
