<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="BlockOfEventDay.aspx.cs" Inherits="Admin_Concert_BlockOfEventDayaspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="../../Themes/Admin/Js/Grid.js"></script>
    <link href="../../Themes/Admin/Styles/FullStyle.css" rel="stylesheet" />
    <link href="../../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <link href="../../Themes/Concert/css/ChairAdmin.css" rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit() {

            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
        function RefreshPage() {

            $("#Add").dialog('close');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <div style="direction: rtl">
        <div class="DivFieldSection">
            <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png" 
                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                runat="server" />
        </div>
        <asp:Panel ID="pnlShowBlock" runat="server">
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">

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
                    <asp:GridView ID="grvSelectBlock" CssClass="grdblock" runat="server" EmptyDataText="جایگاهی برای نمایش وجود ندارد" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" OnRowCommand="grvSelectBlock_RowCommand">
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        <Columns>

                            <asp:BoundField DataField="BlockName" HeaderText="عنوان جایگاه" SortExpression="BlockName">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PositionName" HeaderText="موقعیت جایگاه" SortExpression="PositionName">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="DirectionName" ItemStyle-Width="25%" HeaderText="جهت چیدمان غرفه ها" SortExpression="DirectionName">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="ChairTypeName" ItemStyle-Width="25%" HeaderText="نوع غرفه های بلوک" SortExpression="ChairTypeName">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField  HeaderText="وضعیت جایگاه" >
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnShowInList" runat="server" CommandArgument='<%#Eval("edbId").ToString()+"~"+Eval("Enable").ToString() %>'
                                        CommandName="ShowInList" CssClass='<%#FindCssClass(Eval("Enable")) %>' ToolTip='<%#FindShowButtonText(Eval("Enable"))%>'
                                        Style="margin-top: 4px;"></asp:LinkButton>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                            
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnblock" CommandName="PriceManage" CommandArgument='<%# Eval("BlockID").ToString()+"~"+Eval("BlockName").ToString()+"~"+Eval("EventId").ToString()+"~"+Eval("EventDayId").ToString()+"~"+Eval("ColorNumber").ToString()+"~"+Eval("ChairTypeId").ToString() %>' runat="server" CssClass="btn b4">
                                                قیمت گذاری و بلاک کردن غرفه ها</asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <EmptyDataTemplate>هیچ جایگاهی انتخاب نشده است</EmptyDataTemplate>
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                        <SortedAscendingCellStyle BackColor="#E9E7E2" />
                        <SortedAscendingHeaderStyle BackColor="#506C8C" />
                        <SortedDescendingCellStyle BackColor="#FFFDF8" />
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false,
                width: 1000,
                modal: true


            });
        });

        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    width: 1000,
                    modal: true


                });
            }
        }
    </script>
</asp:Content>

