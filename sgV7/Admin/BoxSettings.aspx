<%@ Page Title="" Language="C#"  EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="BoxSettings.aspx.cs" Inherits="Admin_BoxSettingsAdd" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>تابلو اعلانات</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">


        function OpenBoxSetting(Id, TypeBox) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=BoxSettingsAdd.aspx?Id=' + Id + '&PlaceId=' + $('#<%= rdPosition.ClientID %> input:checked').val() + '&TypeBox=' + TypeBox + '></iframe>');
           $("#Add").dialog('open');
        }


        function OpenShowScript(Id, TypeBox) {

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=BoxSettingsAdd.aspx?Id=' + Id + '&PlaceId=' + $('#<%= rdPosition.ClientID %> input:checked').val() + '&TypeBox=' + TypeBox + '&ShowScript=1></iframe>');
            $("#Add").dialog('open');
        }


       function RefreshPage() {
           var button = document.getElementById("<%= btnRefresh.ClientID %>");

            __doPostBack(button.name, "OnClick");

            $("#Add").dialog('close');
        }

        function SelectAllCheckboxes(chk) {
            $('#<%=grdBoxSettings.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {

                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function DeleteAll(chk) {
            var isSelected = 0;
            $('#<%=grdBoxSettings.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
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
        label {
            color: #fff;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>

    <asp:Panel ID="Panel3" GroupingText="تابلو اعلانات" Style="direction: rtl; font-family: Tahoma"
        runat="server">
        <asp:Panel ID="Panel4" GroupingText=" " Style="direction: rtl;" runat="server">
            <asp:RadioButtonList ID="rdPosition" RepeatColumns="5" RepeatLayout="Table"
                Width="100%" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rdPosition_SelectedIndexChanged" CssClass="postt">
            </asp:RadioButtonList>
        </asp:Panel>

        &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenBoxSetting('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    runat="server" data-toggle="tooltip" data-original-title="Default tooltip" ToolTip="جدید" AlternateText="جدید" />
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click"
                    ImageUrl="~/Themes/Admintheme/Image/Refresh.png" runat="server" ToolTip="به روز رسانی" AlternateText="به روز رسانی" data-toggle="tooltip" data-original-title="Default tooltip" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" CssClass="table-data">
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
                    <asp:GridView ID="grdBoxSettings" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id,TypeBoxId" OnPageIndexChanging="grdBoxSettings_PageIndexChanging" OnRowCommand="grdBoxSettings_RowCommand">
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

                            <asp:TemplateField HeaderText="ترتیب نمایش" SortExpression="Number">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnUp" CommandName="0" Visible='<%#(bool)Check(10) %>' ImageUrl="~/Themes/Admintheme/Image/Grid/icon2.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />

                                    <asp:Label ID="lblNumber" runat="server" Text='<%#Eval("Number")%>'></asp:Label>
                                    <asp:ImageButton ID="btnDown" Visible='<%#(bool)Check(11) %>' CommandName="1" ImageUrl="~/Themes/Admintheme/Image/Grid/icon1.jpg" CommandArgument='<%# Eval("Id")%>' runat="server" />


                                </ItemTemplate>
                                <ItemStyle></ItemStyle>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Title" HeaderText="عنوان" />
                            <asp:BoundField DataField="TypeBox" HeaderText="موضوع" />

                            <asp:BoundField DataField="TypeModule" HeaderText="نمایش به صورت" />
                            <asp:BoundField DataField="DisplayId" HeaderText="نحوه ی نمایش" />
                            <asp:BoundField DataField="CountModule" HeaderText="تعداد" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/edit.png" Visible='<%#(bool)Check(2) %>'
                                        Width="15px" Height="15px" ToolTip="ویرایش" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="ویرایش" />
                                    

                                      <asp:ImageButton ID="ImageButton1"  Visible='<%# rdPosition.SelectedValue=="0"?true:false %>'  CommandName="ShowScript" runat="server" ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png" 
                                        Width="15px" Height="15px" ToolTip="کد اسکریپت" CommandArgument='<%# Eval("Id")%>' data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="کد اسکریپت" />
                                 
                                    
                                    <asp:ImageButton ID="imgBtnDelete" OnClientClick="javascript:return selectedRowInGridView(this)" Visible='<%#(bool)Check(1) %>'
                                        CommandName="DeleteRow" ImageUrl="~/Themes/Admintheme/Image/Grid/delete.png"
                                        CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="حذف" ToolTip="حذف" />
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
            modal: true,
            close: function (event, ui) {
            
                var button = document.getElementById("<%= btnRefresh.ClientID %>");

                        __doPostBack(button.name, "OnClick");

                    },
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 800,
                    modal: true,
                    close: function (event, ui) {

                        var button = document.getElementById("<%= btnRefresh.ClientID %>");

                __doPostBack(button.name, "OnClick");

            },
                });
            }
        }
    </script>
</asp:Content>
