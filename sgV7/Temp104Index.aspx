<%@ Page Title="" Language="C#" MasterPageFile="~/Temp104Master.master" AutoEventWireup="true" CodeFile="Temp104Index.aspx.cs" Inherits="Temp104Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/BannerFulWith.ascx" TagName="BannerFulWith" TagPrefix="BannerFulWith" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">

    <link href="Themes/Temp104/css/lightslider1.css" rel="stylesheet" />

    <!--index start1-->
    <div class="large-device" oncontextmenu="return false;">
        <BannerFulWith:BannerFulWith runat="server" PublicId="1" />
    </div>
    <div class="small-device">
        <BannerFulWith:BannerFulWith runat="server" ID="BannerFulWith" PublicId="3"/>
    </div>
    <%--main slider end--%>
    <div class="row">
        <div class="col-md-12">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    </div>
</asp:Content>

