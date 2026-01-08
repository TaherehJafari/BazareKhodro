<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="EventPage.aspx.cs" Inherits="EventPage" %>

<%@ Register Src="~/Module/CinemaSans.ascx" TagPrefix="uc1" TagName="CinemaSans" %>
<%@ Register Src="~/Module/Concert_Pool.ascx" TagPrefix="uc1" TagName="Concert_Pool" %>
<%@ Register Src="~/Module/Concert_PoolV2.ascx" TagPrefix="uc12" TagName="Concert_PoolV2" %>
<%@ Register Src="~/Module/Onlinetheater.ascx" TagPrefix="uconline" TagName="Onlinetheater" %>
<%@ Register Src="~/Module/CinemaTemp.ascx" TagPrefix="cinema" TagName="CinemaTemp" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder4" runat="Server">

            <asp:PlaceHolder id="plcCinema" runat="server"></asp:PlaceHolder>
           <%-- <uc1:CinemaSans runat="server" ID="CinemaSans"  />
            <Image:CinemaSanswithCategory runat="server" ID="CinemaSanswithCategory" />--%>

</asp:Content>

