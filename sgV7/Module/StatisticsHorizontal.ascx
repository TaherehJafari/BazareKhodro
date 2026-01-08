<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StatisticsHorizontal.ascx.cs" Inherits="Module_StatisticsHorizontal" %>
<style>
    .Statistic {
        font-size: 15px;
        color: #fff;
    }

    .Statistic_title {
        padding: 5px;
    }

    .Statistic_contain {
        padding: 2px 5px;
    }
    .Statistic_value {
    padding: 2px;
    background-color:#297395;
    border-radius: 5px;
    margin-left:10px;
    }

</style>
<div class="Statistic" style="direction:rtl">
  <%--  <div class="Statistic_title">--%>
        <b><%=Resources.Resource.SummaryStatistics %> : </b>
    <%--</div>--%>
    <%--class="Statistic_contain"--%>
     <%--   <%=Resources.Resource.VisitorsToday %>--%>
        بازید امروز 
        <asp:Label ID="lblToday" CssClass="Statistic_value Statistic_lbl" runat="server" Text="Label"></asp:Label>
        
       <%-- <%=Resources.Resource.VisitorsYesterday %>--%>
        بازید دیروز 
        <asp:Label ID="lblYesterday" CssClass="Statistic_value Statistic_lbl" runat="server" Text="Label"></asp:Label>
       
     <%--   <%=Resources.Resource.Online %>--%>
        افراد آنلاین  
        <asp:Label ID="lblOnline" CssClass="Statistic_value Statistic_lbl" runat="server">1</asp:Label>
        
     <%--   <%=Resources.Resource.TotalVisitor %>--%>
        بازید کل 
        <asp:Label ID="lblAll" CssClass="Statistic_value Statistic_lbl" runat="server" Text="Label"></asp:Label>
        تعداد افراد در درگاه بانکی :
      <asp:Label ID="lblCountPortal" CssClass="Statistic_value Statistic_lbl" runat="server" Text="0"></asp:Label>
          
</div>
