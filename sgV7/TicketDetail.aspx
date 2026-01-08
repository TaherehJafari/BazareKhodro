<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TicketDetail.aspx.cs" Inherits="TicketDetail" %>

<%@ Register Src="~/Module/Ticket.ascx" TagPrefix="uc1" TagName="Ticket" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
  <link href='<%=ResolveUrl("Themes/Public/Paging/TicketFrequently.css")%>' rel="stylesheet" />
</asp:content>

<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="TicketDetail-pg container fullPage">
        <div runat="server" id="DivTicket">
<uc1:Ticket runat="server" id="ucTicket" />
        </div>

    </div>
</asp:content>
