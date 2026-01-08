<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Statistics.ascx.cs" Inherits="Module_Statistics" %>
<style>
    .Statistic {
        min-height: 85px;
        font-size: 15px;
        color: #fff;
    }

    .Statistic_title {
        padding: 5px;
    }

    .Statistic_contain {
        padding: 2px 5px;
    }
</style>
<div class="Statistic">
    <div class="Statistic_title">
        <b><%=Resources.Resource.SummaryStatistics %></b>
    </div>
    <div class="Statistic_contain">
        <%=Resources.Resource.VisitorsToday %>
        <asp:Label ID="lblToday" CssClass="Statistic_lbl" runat="server" Text="Label"></asp:Label>
        <br />
        <%=Resources.Resource.VisitorsYesterday %>
        <asp:Label ID="lblYesterday" CssClass="Statistic_lbl" runat="server" Text="Label"></asp:Label>
        <br />
        <%=Resources.Resource.Online %>
        <asp:Label ID="lblOnline" CssClass="Statistic_lbl" runat="server">1</asp:Label>
        <br />
        <%=Resources.Resource.TotalVisitor %>
        <asp:Label ID="lblAll" CssClass="Statistic_lbl" runat="server" Text="Label"></asp:Label>
    </div>
</div>
