<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrderCart.aspx.cs" Inherits="Admin_OrderCart"
 EnableEventValidation="false" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<title>لیست کارت یا فرم</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">


        function RefreshPage() {
            var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdOrderCart.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function SelectAllIsShow(chk) {
            $('#<%=grdOrderCart.ClientID %>').find("input:checkbox[Id*=chbShow]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdOrderCart.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
            $('#<%=grdOrderCart.ClientID %>').find("input:checkbox[Id*=chbShow]").each(function () {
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

    <asp:Panel ID="Panel3" GroupingText="لیست کارت یا فرم" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenAdd('','CartAdd.aspx');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    ToolTip="جدید" AlternateText="جدید" data-toggle="tooltip" data-original-title="Default tooltip"
                    runat="server" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server"
                    ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip"
                     />
                <asp:ImageButton ID="btnback" CausesValidation="false" OnClick="btnback_Click"  Style="float: left"
                    ImageUrl="~/Themes/Admintheme/Image/back.png" runat="server"

                    ToolTip="بازگشت" AlternateText="بازگشت" data-toggle="tooltip" data-original-title="Default tooltip" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" class="table-data">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                          <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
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
                    <asp:GridView ID="grdOrderCart" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdOrderCart_PageIndexChanging" OnRowCommand="grdOrderCart_RowCommand">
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
                                                    ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip"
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
                            <asp:BoundField DataField="CartType"  HeaderText="نوع کارت یا فرم" />

                            <asp:TemplateField>
                                <ItemTemplate>
                                     <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' 
                                         ToolTip="ویرایش" AlternateText="ویرایش" data-toggle="tooltip" data-original-title="Default tooltip"
                                         />

                                    <asp:ImageButton ID="btnDimensions" CommandName="DimensionsRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/dimensions_icon.jpg"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' 
                                        ToolTip="ایجاد ابعاد" AlternateText="ایجاد ابعاد" data-toggle="tooltip" data-original-title="Default tooltip"
                                        />
                                     <asp:ImageButton ID="btnService" CommandName="ServiceRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/ServicesIcon.jpg"
                                        Width="15px" Height="15px" CommandArgument='<%# Eval("Id")%>' 
                                         ToolTip="خدمات ویژه" AlternateText="خدمات ویژه" data-toggle="tooltip" data-original-title="Default tooltip"
                                         />
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)"
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        ToolTip="حذف" AlternateText="حذف" data-toggle="tooltip" data-original-title="Default tooltip"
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
