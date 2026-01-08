<%@ Page Title="" Language="C#" MasterPageFile="~/Temp214Master.master" AutoEventWireup="true" CodeFile="Temp214Index.aspx.cs" Inherits="Temp214Index" %>
<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/MenuMultipurpose.ascx" TagPrefix="Image" TagName="MenuMultipurpose" %>
<%@ Register Src="~/Module/BlogPosts.ascx" TagPrefix="Box" TagName="BlogPosts" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

	   
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
	 <script src='<%= ResolveUrl("Themes/Temp214/scripts/jquery.easing.1.3.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp214/scripts/jquery.animate-enhanced.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp214/scripts/jquery.superslides.js")%>' type="text/javascript"></script>
	

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

  <Box:BlogPosts runat="server" ID="BlogPosts"  PublicId="4"/>      
    
     
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>


   
  
  

</asp:Content>
