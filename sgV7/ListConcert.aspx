<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ListConcert.aspx.cs" Inherits="ListConcert" %>

<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="uc1" TagName="Concert_Event" %>
<%@ Register Src="~/Module/ConcertEventWithEventDay.ascx" TagPrefix="uc1" TagName="ConcertEventWithEventDay" %>
<%@ Register Src="~/Module/Concert_Event_ByCat.ascx" TagPrefix="uc1" TagName="Concert_Event_ByCat" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<%@ Register Src="~/Module/Concert_Event_EventDay.ascx" TagPrefix="Paging2" TagName="Concert_Event_EventDay" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate.ascx" TagPrefix="TicketRate" TagName="Concert_Event_TicketRate" %>
<%@ Register Src="~/Module/Concert_Event_TicketRate_TopImage.ascx" TagPrefix="TicketRateTopImage" TagName="Concert_Event_TicketRate_TopImage" %>
<%@ Register Src="~/Module/ConcertEventShareItem.ascx" TagPrefix="Paging" TagName="ConcertEventShareItem" %>
<%@ Register Src="~/Module/ConcertEventWithEventDayWithCat.ascx" TagPrefix="Paging" TagName="ConcertEventWithEventDayWithCat" %>
<%@ Register Src="~/Module/ConcertEventRow.ascx" TagPrefix="Paging" TagName="ConcertEventRow" %>
<%@ Register Src="~/Module/Concert_Event_v2.ascx" TagPrefix="Paging" TagName="Concert_Event_v2" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
   

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">


    <div class="ListConcert-pg container fullPage">
        
        <div class="col-md-12 col-sm-12 col-xs-12  ListConcert">  
            <div id="Events" runat="server">   
           
                       <asp:PlaceHolder ID="PlcEvent" runat="server"></asp:PlaceHolder>   
              <%--  <Paging2:Concert_Event_EventDay runat="server" ID="Concert_Event_EventDay" />   --%>   
                    <Paging:Paging runat="server" ID="PageId" />                              
            </div>
         <%--   <Paging:Concert_Event_EventDay runat="server" ID="Concert_Event_EventDay" />--%>
        </div>
    </div>

    <%--<div class="ListConcert-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12  ListConcert">
            <%--<h2 class="concert-cat">لیست کنسرت ها</h2>
            <%--<uc1:Concert_Event runat="server" ID="Concert_Event" />
                    <uc1:Concert_Event_ByCat runat="server" ID="Concert_Event_ByCat" />
            <%--<uc1:ConcertEventWithEventDay runat="server" ID="ConcertEventWithEventDay" />
            <%--<uc1:News runat="server" ID="News" />
        </div>
    </div>--%>
</asp:content>

