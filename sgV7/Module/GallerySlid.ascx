<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GallerySlid.ascx.cs" Inherits="Module_GallerySlid" %>
<asp:PlaceHolder ID="PlcImage" runat="server">
    <div id="content">
        <div class="mygallery col-md-12">
            <asp:Repeater ID="RpImage" runat="server">
                <ItemTemplate>
                    <h4><%#Eval("Title")%></h4>
                    <div class="tn3 description"><%#Eval("Description")%></div>
                    <a runat="server" id="hhj" href='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>'>
                        <img runat="server" id="hh" title='<%#Eval("Title")%>' src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Small/"+ Eval("Image")) %>' />
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <script type="text/javascript" src='<%=ResolveUrl("~/Themes/Public/Gallery/js/jquery.min.js")%>'></script>
    <script type="text/javascript" src='<%=ResolveUrl("~/Themes/Public/Gallery/js/jquery.tn3lite.min.js")%>'></script>
    <script type="text/javascript">

        $(document).ready(function () {
            $('.tn3-gallery').css('float', 'none');
        });

        //Thumbnailer.config.shaderOpacity = 1;
        var tn1 = $('.mygallery').tn3({
            skinDir: "skins",
            imageClick: "fullscreen",
            image: {
                maxZoom: 1.5,
                crop: true,
                clickEvent: "dblclick",
                transitions: [{
                    type: "blinds"
                }, {
                    type: "grid"
                }, {
                    type: "grid",
                    duration: 360,
                    easing: "easeInQuad",
                    gridX: 1,
                    gridY: 8,
                    // flat, diagonal, circle, random
                    sort: "random",
                    sortReverse: false,
                    diagonalStart: "bl",
                    // fade, scale
                    method: "scale",
                    partDuration: 360,
                    partEasing: "easeOutSine",
                    partDirection: "right"
                }]
            }
        });

    </script>
</asp:PlaceHolder>








