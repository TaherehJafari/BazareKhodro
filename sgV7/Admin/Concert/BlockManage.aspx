<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="BlockManage.aspx.cs" Inherits="Admin_Concert_BlockManage" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title></title>
    <script src="/Themes/Admin/Js/Grid.js"></script>

    <script type="text/javascript">

        function ShowPanelSearch() {
            if (document.getElementById("<%=pnlSearch.ClientID%>").style.display == "none")
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "Inline";
            else
                document.getElementById("<%=pnlSearch.ClientID%>").style.display = "none";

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

        function SelectAllCheckboxes(chk) {
            $('#<%=grdBlock.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            //success(Msg);
            alert(Msg);
        }


        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdBlock.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="Panel1" GroupingText="مدیریت بلوک های سالن" Style="direction: rtl" runat="server">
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

                <%-- OpenAddBlockwithHallType--%>

                <asp:ImageButton ID="btnAdd" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />

                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی" />
                               
                <asp:ImageButton ID="btnDownloadQR" Width="32px" Height="32px"   Visible='<%#(bool)Check(156) %>' ToolTip="دانلود QRCode" runat="server" ImageUrl="~/Themes/Admintheme/Image/Down.png" OnClick="btnDownloadQR_Click" />
                <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                    runat="server" />

            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                    <%--<asp:AsyncPostBackTrigger ControlID="btnDownloadQR" EventName="Click" />--%>
                    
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
                    <asp:GridView ID="grdBlock" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" PageSize="25"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="BlockId" OnPageIndexChanging="grdBlock_PageIndexChanging" OnRowCommand="grdBlock_RowCommand" OnRowDataBound="grdBlock_RowDataBound">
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
                                                    OnClientClick="javascript:return DeleteAll(this)" runat="server" Visible='<%#(bool)Check(1) %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chbDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="RowNumber" HeaderText="ردیف" SortExpression="RowNumber" />
                            <asp:TemplateField HeaderText="تصویر">
                                <ItemTemplate>
                                    <asp:Image ID="ImgImage" Width="50" Height="50" ImageUrl='<%#"~/Upload/Concert/Block/"+Eval("BlockImage") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="BlockName" HeaderText="عنوان بلاک" />
                            <asp:BoundField DataField="Name" HeaderText="سالن" />
                            <asp:BoundField DataField="PositionName" HeaderText="موقعیت" />
                            <asp:BoundField DataField="BlockOrder" HeaderText="ترتیب نمایش" />
                            <asp:BoundField DataField="DirectionName" HeaderText="جهت چیدمان" />
                            <asp:BoundField DataField="IsActive" HeaderText="وضعیت" />
                            <asp:TemplateField HeaderText="وضعیت چیدمان صندلی ها">
                                <ItemTemplate>
                                    <asp:Label ID="lbldirection" runat="server" ForeColor='<%#Eval("ChairHallStatus").ToString()=="0"?System.Drawing.Color.Red
                                    :System.Drawing.Color.Green%>'
                                        Text='<%# Eval("ChairHallStatus").ToString()=="0"?"تعیین نشده":"تعیین شده" %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnChair"
                                        CommandName="ChairOrder" ImageUrl="~/Themes/Admintheme/Image/Grid/group.png" Visible='<%#(bool)Check(61) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="چیدمان صندلی ها" ToolTip="چیدیمان صندلی ها"
                                        CommandArgument='<%# Eval("BlockId").ToString()+"~"+Eval("Direction").ToString()+"~"+Eval("BlockName").ToString() %>' Width="15px" runat="server" />

                                    <asp:ImageButton ID="imgbtnChangeOrder"
                                        CommandName="ChangeChairOrder" ImageUrl="~/Themes/Admintheme/Image/Grid/edit5.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="افزودن ردیف" ToolTip="افزودن ردیف"
                                        CommandArgument='<%#Eval("BlockId").ToString()+"~"+Eval("Direction").ToString()+"~"+Eval("BlockName").ToString() %>' Width="15px" runat="server" />

                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" ToolTip="ویرایش"
                                        Width="15px" Height="15px" CommandArgument='<%#Eval("BlockId")%>' Visible='<%#(bool)Check(2) %>' />

                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف"
                                        CommandArgument='<%# Eval("BlockId")%>' Width="15px" runat="server" />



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
                            <custom:Pager ID="custPager" NewPageSize="1" runat="server" OnPageChanged="custPager_PageChanged" />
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

