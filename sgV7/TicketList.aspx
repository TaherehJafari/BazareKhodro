<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="TicketList.aspx.cs" Inherits="TicketList" %>

<%@ Register Src="~/Module/MainTicketInfo.ascx" TagPrefix="uc1" TagName="MainTicketInfo" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="MainTicketInfo-pg container fullPage">
        <div class="col-md-12 noPad">
            <h3 class="col-md-11"><asp:Label ID="lblTitle" runat="server" Text="لیست تیکت ها"></asp:Label> </h3>
            <asp:HyperLink runat="server" ID="btnNewQuestion" CssClass="btn btn-success btnAdvertis" NavigateUrl="~/TicketAdd.aspx">طرح سوال</asp:HyperLink>
              <asp:Button ID="btnback" style="width: 83px; margin-top: 4px;" CssClass="btn btn-primary" runat="server" Text="داشبورد" OnClick="btnback_Click" />
        </div>
        <uc1:MainTicketInfo runat="server" ID="ucMainTicketInfo" />
    </div>
</asp:content>
