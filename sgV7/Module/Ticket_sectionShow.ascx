<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Ticket_sectionShow.ascx.cs" Inherits="Module_Ticket_sectionShow" %>

<asp:Repeater ID="repsection" runat="server" OnItemDataBound="repsection_ItemDataBound">
    <HeaderTemplate>
    </HeaderTemplate>
    <ItemTemplate>
        <div class="col-md-12">
            <h3 style="margin-top: 0;">
                <span class="TicketDetailMainLable sectiontitr"><%=Resources.Resource.Subject %>  </span>
                <span class="TicketDetailMainValue sectiontitr"><%#Eval("Title")%> </span>
                <asp:HiddenField runat="server" ID="hfId" Value='<%#Eval("Id")%>' />
            </h3>
        </div>
        <div class="col-md-12">
            <asp:Repeater ID="repTicketDetail" runat="server">
                <HeaderTemplate>
                </HeaderTemplate>
                <ItemTemplate>
                    <div class="panel panel-info col-md-12 noPad">
                        <div class="panel-heading col-md-12">
                            <div class="col-md-8 noPad">
                                <span><%=Resources.Resource.Creator %> </span>
                                <span><%#Eval("Name")%></span>
                            </div>
                            <div class="col-md-4 text-left noPad">
                                <span><%=Resources.Resource.CreateDate %> </span>
                                <span><%#Eval("CreateDate")%></span>
                            </div> 
                        </div>
                        <div class="panel-body col-md-12">
                            <div class="col-md-12 noPad">
                                <span><%=Resources.Resource.Subject %> </span>
                                <span><%#Eval("Subject")%></span>
                            </div>
                            <div class="col-md-12 noPad">
                                <span><%=Resources.Resource.Text %> </span>
                                <span><%#Eval("TickContent")%></span>
                            </div>
                            <div class="col-md-12 noPad">
                                <a runat="server" id="url" href='<%#"~/FAQDetail.aspx?fr=1&Tic=" +Eval("Id").ToString() %>' class="btn btn-primary pull-left"><%=Resources.Resource.ViewProfile %></a>
                                <asp:Button ID="btnDownload" Visible='<%# Eval("FileName").ToString() != ""?true:false %>' CommandArgument='<%#Eval("FileName") %>' CommandName='<%#Eval("FileName") %>' CssClass="TicketDetailbtn pull-left" runat="server" OnClick="btnDownload_Click" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </ItemTemplate>
</asp:Repeater>
