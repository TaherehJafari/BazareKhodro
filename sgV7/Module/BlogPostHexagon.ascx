<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPostHexagon.ascx.cs" Inherits="Module_BlogPostHexagon" %>

 <script type="text/javascript">
     

     if (!$("link[href='/Themes/ModuleCss/hexagon.css']").length)
         $('<link href="/Themes/ModuleCss/hexagon.css" rel="stylesheet">').appendTo("head");
     //Portal.HelperCode.AddCss("~/Themes/ModuleCss/product.css", this.Page, "product.css");

 </script>

<div class="col-md-12 content_box_hexagon">    
    <asp:PlaceHolder ID="PlcContact" runat="server"></asp:PlaceHolder>
</div>
