<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="FAQ.aspx.cs" Inherits="FAQ" %>

<%@ Register Src="~/Module/Ticket_sectionShow.ascx" TagName="sectionShow" TagPrefix="Ticket" %>
<%@ Register Src="~/Module/Ticket_Onesection.ascx" TagPrefix="Ticket" TagName="Onesection" %>
<%@ Register Src="~/Module/PagingQuerystring.ascx" TagName="Paging" TagPrefix="Paging" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/TicketFrequently.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="FAQ-pg container fullPage">
        <div class="col-md-12 noPad ticket-main">
            <div class="col-md-12 noPad">
                <h3 class="title-FAQ titr-pg"><%=Resources.Resource.ActiveQuestions %></h3>
            </div>
            <div runat="server" id="DivTicket"></div>
            <div class="col-md-12">
                <Paging:Paging runat="server" ID="PageId" />
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

