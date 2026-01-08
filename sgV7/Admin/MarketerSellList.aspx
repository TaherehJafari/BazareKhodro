<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="MarketerSellList.aspx.cs" Inherits="Admin_MarketerSellList" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>
    <script type="text/javascript">
        function SelectAllCheckboxes(chk) {
            $('#<%=grdSell.ClientID %>').find("input:checkbox[Id*=chbDelete]").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function OpenPage(Id) {
            $("#Add").empty();
            $("#Add").append('<iframe id="I1" onload="setIframeHeight( this.id )" style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name=" I1" src=MarketerProductSell.aspx?PId=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel3" GroupingText="جدول فروش" Style="direction: rtl" runat="server">
        <asp:Panel ID="pnlSearch" GroupingText="جست و جو" Style="direction: rtl; display: none" CssClass="innerserchdiv" runat="server">
            <table class="Search">
                <tr>
                    <td>عنوان محصول 
                    </td>
                    <td>
                        <asp:TextBox ID="txtTitle" Style="width: 310px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnSubmit" CssClass="Submit" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <div id="Add" style="overflow: none; display: none">
        </div>
        <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnRefresh" CausesValidation="false" OnClick="btnRefresh_Click" ImageUrl="~/Themes/Admintheme/Image/Refresh.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="به روز رسانی" ToolTip="به روز رسانی"
                    runat="server" />
                <input id="btnSearch" type="button" onclick="ShowPanelSearch();" class="Add" value=" "
                    data-toggle="tooltip" data-original-title="Default tooltip" title="جستجو" />
            </div>
        </asp:Panel>
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl;background-color:white" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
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
                    <asp:GridView ID="grdSell" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="false"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" OnPageIndexChanging="grdSell_PageIndexChanging" OnRowCommand="grdSell_RowCommand" >
                        <Columns>
                            <asp:TemplateField HeaderText="تاریخ">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text=<%#Helper.GetFarsiDate(DateTime.Parse(Eval("CreatDate").ToString()),true) %>></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Title" ItemStyle-Width="40%" HeaderText="عنوان محصول" />
                            <asp:BoundField DataField="Quantity" HeaderText="تعداد" />
                            <asp:BoundField DataField="Price" HeaderText="مبلغ" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgDetail" CommandName="EditRow" OnClientClick='<%#  "OpenPage("+Eval("ProId")+")" %>' runat="server" 
                                        ImageUrl="~/Themes/Admintheme/Image/Grid/detail.png" Width="15px" Height="15px" 
                                        data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="مشاهده جزییات" ToolTip="مشاهده جزییات" />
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

</asp:content>

