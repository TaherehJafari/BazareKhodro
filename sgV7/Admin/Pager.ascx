<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Pager.ascx.cs" Inherits="Pager" %>
<div style="font-size:8pt; font-family:Tahoma;  background: none repeat scroll 0 0 #EFF7FC;
      border-color: #AEC5D1 #FFFFFF #FFFFFF;width:100%;overflow: hidden;float:right;" >
    <div  style="float:left;">
        <span><%=Resources.Resource.Showpage %>&nbsp;</span>
        <asp:DropDownList ID="ddlPageNumber"   runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPageNumber_SelectedIndexChanged"></asp:DropDownList>
        <span  class="pagertext">&nbsp;<%=Resources.Resource.From %></span>
        <asp:Label ID="lblShowRecords" runat="server" CssClass="pagertext"></asp:Label>
        <span class="pagertext"><%=Resources.Resource.Page %>&nbsp;</span>
    </div>
    <div  style="float:right;">
        <span><%=Resources.Resource.Show %>&nbsp;</span>
        <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true"   OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">
            <asp:ListItem Text="1" Value="1"></asp:ListItem>
            <asp:ListItem Text="5" Value="5"></asp:ListItem>
            <asp:ListItem Text="10" Value="10"  ></asp:ListItem>
            <asp:ListItem Text="20" Value="20" ></asp:ListItem>
            <asp:ListItem Text="25" Value="25"></asp:ListItem>
            <asp:ListItem Text="50" Value="50"></asp:ListItem>
            <asp:ListItem Text="100" Value="100"></asp:ListItem>
            <asp:ListItem Text="500" Value="500"></asp:ListItem>
            <asp:ListItem Text="800" Value="800"></asp:ListItem>
            <asp:ListItem Text="1200" Value="1200"></asp:ListItem>
        </asp:DropDownList>
        <span class="pagertext">&nbsp;<%=Resources.Resource.Recordonthepage %></span>
    </div>
</div>