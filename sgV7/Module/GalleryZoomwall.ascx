<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GalleryZoomwall.ascx.cs" Inherits="Module_GalleryZoomwall" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/GalleryZoomwall.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("~/Themes/ModuleJs/GalleryZoomwall.js")%>' type="text/javascript"></script>
<script>
    window.onload = function () {
        zoomwall.create(document.getElementById('gallery'), true);
    };
</script>
<div id="gallery" class="zoomwall">
    <asp:Repeater ID="RpImage" runat="server">
        <ItemTemplate>
            <img runat="server" src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' 
                data-highres='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("../Upload/Image/Large/"+ Eval("Image")) %>' 
                class= '<%#Function.GetBooleanValue(Eval("Special"))==true?"img-active":"" %>' />
        </ItemTemplate>
    </asp:Repeater>
</div>
