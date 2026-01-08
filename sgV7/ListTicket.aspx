<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListTicket.aspx.cs" Inherits="ListTicket" %>

<%@ Register Src="~/Module/Pager.ascx" TagPrefix="Pager" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ListTicket.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    <script type="text/javascript">
        function OpenAdd(Id) { 

            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=TicketAdd.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');

        }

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
    <div class="ListTicket-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 ListTicket noPad">
            <div id="Add">
            </div>
            <asp:Label runat="server" ID="lblmsg" Style="color: green; font: 16px tahoma bold; float: right; margin: 40px;"></asp:Label>
            <div runat="server" id="dvlist">
                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <asp:Button ID="btnsendTicket" runat="server" Text="<%$Resources:Resource, PostComment %>" OnClick="btnsendTicket_Click" CssClass="btn btn-primary mb-15" />
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <asp:Panel ID="PanelGrid" runat="server">
                      <%--  <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>--%>
                        <asp:Panel ID="Panel2" GroupingText=" " runat="server">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                <Triggers>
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
                                    <div class="scroll-wrapper">
                                        <asp:GridView ID="grdTicket" CssClass="GridStyle" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                                            PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False" DataKeyNames="Id"
                                            OnPageIndexChanging="grdTicket_PageIndexChanging" OnRowCommand="grdTicket_RowCommand" OnRowDataBound="grdTicket_RowDataBound1">
                                            <Columns>
                                                <asp:TemplateField ItemStyle-Width="6%">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:CheckBox ID="chbSelectAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:ImageButton ID="imgBtnDelete" CommandName="DeleteAllRow" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"
                                                                        OnClientClick="javascript:return DeleteAll(this)" runat="server" cssClass="ticket-BtnDelete" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chbDelete" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Subject" HeaderText="<%$Resources:Resource, Subject %>"  />
                                                <asp:BoundField DataField="TitleName" HeaderText="<%$Resources:Resource, Part %>" />
                                                <asp:BoundField DataField="PriorityName" HeaderText="<%$Resources:Resource, Priority %>"/>
                                                <asp:TemplateField HeaderText="<%$Resources:Resource, Creator %>" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="hdSender" runat="server" Value='<%#Eval("SenderUserId")%>' />
                                                        <asp:Label ID="lblUser" runat="server" Font-Names="Tahoma" ViewStateMode="Enabled" EnableViewState="true"
                                                            Text='<%#Eval("Name")%>'></asp:Label>
                                                        <%--    Text='<%#Eval("Name").ToString()!="" ? Eval("Name")+" "+Eval("LastName"):"مدیریت" %>'--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="CreateDate" HeaderText="<%$Resources:Resource, CreateDate %>" />
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="hdId" runat="server" Value='<%# Eval("Id")%>' />
                                                        <asp:HiddenField ID="hdvisible" runat="server" Value='<%#Eval("TickStatus")%>' />
                                                        <asp:ImageButton ID="btnEdit" CommandName="EditRow" runat="server" ImageUrl="~/Themes/Admin/Image/Grid/mail_reply_all.png"
                                                            Width="21px" Height="21px" ToolTip="<%$Resources:Resource, Response %>" CommandArgument='<%# Eval("Id")%>' />

                                                        <asp:ImageButton ID="ImageButton1" OnClientClick="javascript:return selectedRowInGridView(this)"
                                                            CommandName="DeleteRow" ImageUrl="~/Themes/Admin/Image/Grid/delete.png"
                                                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" cssClass="ticket-BtnDelete" />

                                                        <asp:ImageButton ID="ImageButton2"
                                                            Visible='<%# Eval("TickStatus").ToString()=="0" && Convert.ToInt32(Eval("replyCount"))==0%>' CommandName="EditTicket" ImageUrl="~/Themes/Admin/Image/Grid/edit.png"
                                                            CommandArgument='<%# Eval("Id")%>' Width="15px" runat="server" />
                                                    </ItemTemplate>
                                                    <ItemStyle></ItemStyle>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                               <%=Resources.Resource.NoInformation %>
                                            </EmptyDataTemplate>
                                            <HeaderStyle CssClass="HeadGrid" />
                                            <PagerSettings Position="TopAndBottom" />
                                        </asp:GridView>
                                    </div>
                                    <div class="footer-data col-md-12 col-sm-12 col-xs-12 noPad">
                                        <asp:PlaceHolder ID="Pg" runat="server">
                                            <Pager:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" float="right" />
                                        </asp:PlaceHolder>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </asp:Panel>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
