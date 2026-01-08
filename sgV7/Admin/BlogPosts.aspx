<%@ Page Title="" Language="C#"  EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="BlogPosts.aspx.cs" Inherits="Admin_BlogPostsAdd" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>پست مطالب</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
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

        function OpenPost(Id, PositionId) {

            $("#Add").empty();

            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=BlogPostsAdd.aspx?PositionId=' + $('#<%= rdPostPosition.ClientID %> input:checked').val() + '&IdParent=' + getParameterByName("Id") + '></iframe>');
            $("#Add").dialog('open');
        }

        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdBlogPosts.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdBlogPosts.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
    <asp:Panel ID="Panel3" GroupingText="پست مطالب" Style="direction: rtl; font-family: Tahoma; float: right; width: 100%;"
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
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenPost(0,0);" ImageUrl="~/Themes/Admintheme/Image/add.png" ToolTip="جدید" AlternateText="جدید" data-toggle="tooltip" data-original-title="Default tooltip"
                    runat="server" />
                <%-- <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','BlogPostsAdd.aspx');" ImageUrl="~/Themes/Admin/Image/add.png"
                    runat="server" />--%>
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" " title="جستجو" data-toggle="tooltip" data-original-title="Default tooltip" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel4" GroupingText=" " Style="direction: rtl;" runat="server">
            <asp:RadioButtonList ID="rdPostPosition" RepeatColumns="5" RepeatLayout="Table" CssClass="postt"
                runat="server" AutoPostBack="true" OnSelectedIndexChanged="rdPostPosition_SelectedIndexChanged">
            </asp:RadioButtonList>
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
                    <asp:GridView ID="grdBlogPosts" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true" CssClass="table-data"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdBlogPosts_PageIndexChanging" OnRowCommand="grdBlogPosts_RowCommand">
                        <Columns>
                            <asp:TemplateField ItemStyle-Width="6%">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admintheme/Image/Grid/deletet.png" Visible='<%#(bool)Check(1) %>'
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
                            <asp:TemplateField HeaderText="ترتیب نمایش" SortExpression="Number">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnUp" Visible='<%#(bool)Check(10) %>'  CommandName="0" ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />

                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                    <asp:ImageButton ID="btnDown" Visible='<%#(bool)Check(11) %>'  CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />


                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Subject" HeaderText="موضوع" />
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="Summary" HeaderText="متن" />
                            <asp:BoundField DataField="CreatBy" HeaderText="کاربر" />
                            <asp:BoundField DataField="CreatDate" HeaderText="تاریخ" />
                            <asp:TemplateField>
                                <ItemTemplate>


                                    <asp:ImageButton ID="btnKeywordAdd" PostBackUrl='<%# "~/Admin/Keyword.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.BlogPost%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/Keyword.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کلمات کلیدی " ToolTip="کلمات کلیدی " />




                                    
                                    <asp:ImageButton ID="ImageButton2" PostBackUrl='<%# "~/Admin/PageSetting.aspx?Id="+Eval("Id")+"&Type="+(int)Portal.EnumHelper.EnumTableType.BlogPost%>' runat="server" ImageUrl="~/Themes/Admintheme/Image/setting.png"
                                        Width="15px" Height="15px"
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="تنظیمات صفحه" ToolTip="تنظیمات صفحه" />


                                    <asp:ImageButton ID="ImageButton1" CommandName="Comment" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/user_blue_edit.png" Visible='<%#(bool)Check(14) %>'
                                        Width="15px" Height="15px" ToolTip="نظرات" AlternateText="نظرات" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />

                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        Width="15px" Height="15px" ToolTip="ویرایش" AlternateText="ویرایش" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png" Visible='<%#(bool)Check(1) %>'
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip" />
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
</asp:Content>
