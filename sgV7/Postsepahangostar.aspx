<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="Postsepahangostar.aspx.cs" Inherits="Postsepahangostar" %>
<%@ Register Src="~/Module/BlogPosts.ascx" TagName="BlogPosts100" TagPrefix="BlogPosts100" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<%@ Register Src="~/Module/BlogPosts.ascx" TagPrefix="BlogPosts100" TagName="BlogPosts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">

    <style type="text/css">   
     .menuinner {
    padding:1px !important;

    }
    .portfolio , .line1 {
    display:none !important;
    }
    .section4 {
    padding:25px 0 !important;
    }</style>



 
<section class="section4 js no-touch" >
   
    <BlogPosts100:BlogPosts100 runat="server"  ID="Blog" PublicId="4" />    
    <Paging:Paging runat="server"  ID="PageId"/>
  </section>

      
</asp:Content>

