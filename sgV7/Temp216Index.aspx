<%@ Page Title="" Language="C#" MasterPageFile="~/Temp216Master.master" AutoEventWireup="true" CodeFile="Temp216Index.aspx.cs" Inherits="Temp216Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/BannerFulWith.ascx" TagName="BannerFulWith" TagPrefix="BannerFulWith" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
<link href="Themes/Temp216/css/lightslider1.css" rel="stylesheet" />

    <!--index start1-->
	<div class=" ">
    <div class="large-device" oncontextmenu="return false;">
        <BannerFulWith:BannerFulWith runat="server" PublicId="1" />
    </div>
    <div class="small-device" style="height:auto!important">
        <BannerFulWith:BannerFulWith runat="server" ID="BannerFulWith" PublicId="84" />
    </div>
    </div>
	
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder4" runat="Server">
   <div class="container cs">
       <div class="col-lg-4 col-sm-4 col-xs-4">
    <Info:Info runat="server" ID="Info6" PublicId="3" />
           <Info:Info runat="server" ID="Info2" PublicId="8" />
       </div>
      <div class="col-lg-8 col-sm-8 col-xs-8" style="margin-top: 28px;">
    <Info:Info runat="server" ID="Info1" PublicId="23" />
       </div></div>
    <%--main slider end--%>
    <div class="col-lg-12 col-xs-12 col-sm-12">
        <div class="col-md-12">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>
    </div>
    
    
</asp:Content>
