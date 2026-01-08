<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Ticket_OneSection.ascx.cs" Inherits="Module_Ticket_OneSection" %>

<h1>
    <asp:Label runat="server" ID="lblSectionTitle" Visible="false"></asp:Label>
</h1>
<div class="col-md-12 form-group">
    <span><%=Resources.Resource.TrackingCode %> </span>
    <asp:TextBox runat="server" ID="txtTrackCod" CssClass="form-control input-wrapper"></asp:TextBox>
    <span><%=Resources.Resource.Subject %>/<%=Resources.Resource.Text %> </span>
    <asp:TextBox runat="server" ID="TxtText" CssClass="form-control input-wrapper"></asp:TextBox>
    <asp:Button runat="server" ID="btnSearch" OnClick="btnSearch_Click" Text="<%$Resources:Resource, Search %>"  CssClass="btn btn-success" />
</div>
<div class="col-md-12">
    <asp:Repeater ID="repTicketDetail" runat="server" OnItemDataBound="repTicketDetail_ItemDataBound">
        <HeaderTemplate>
        </HeaderTemplate>
        <ItemTemplate>
            <div class="panel panel-info col-md-12 noPad">
                <div class="panel-heading col-md-12">
                    <div class="col-md-8 noPad">
                        <span><%=Resources.Resource.Creator %>:</span>
                        <span><%#Eval("Name")%></span>
                    </div>
                    <div class="col-md-4 text-left noPad">
                        <span><%=Resources.Resource.CreateDate %>: </span>
                        <span><%#Eval("CreateDate")%></span>
                    </div>
                </div>
                <div class="panel-body col-md-12"> 
                    <div class="col-md-12 noPad" runat="server" id="dvSection">
                        <span><%=Resources.Resource.Part %> :</span>
                        <span><%#Eval("sectionNam")%></span>
                    </div>
                    <div class="col-md-12 noPad">
                        <span><%=Resources.Resource.Subject %>:</span>
                        <span><%#Eval("Subject")%> </span>
                    </div>
                    <div id="TicketDetailMessage" class="col-md-12 noPad">
                        <span><%=Resources.Resource.Text %> :</span>
                        <span><%#Eval("TickContent")%> </span>
                    </div>
                    <div class="col-md-12 noPad">
                        <a runat="server" id="url" href='<%#"~/FAQDetail.aspx?fr=1&Tic=" +Eval("Id").ToString() %>' class="btn btn-primary pull-left"><%=Resources.Resource.ViewProfile %></a>
                        <asp:Button ID="btnDownload" Visible='<%# Eval("FileName").ToString() != ""?true:false %>' CommandArgument='<%#Eval("FileName") %>' 
                            CommandName='<%#Eval("FileName") %>' CssClass="TicketDetailbtn pull-left" runat="server" OnClick="btnDownload_Click" />
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
