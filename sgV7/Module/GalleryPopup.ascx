<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GalleryPopup.ascx.cs" Inherits="Module_GalleryPopup" %>

<%--نمایش گالری تصاویر است به صورتی که با کلیک بر روی تصاویر کوچک،تصویر بزرگ آن را نمایش می دهد--%>
<link href='<%=ResolveUrl("../Themes/Public/Gallery/fancy/jquery.fancybox.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("~/Themes/Public/Gallery/fancy/jquery.fancybox.pack.js")%>' type="text/javascript"></script>

<asp:PlaceHolder ID="PlcImage" runat="server">
    <div class="tn3 album col-md-12">
        <asp:Repeater ID="RpImage" runat="server">
            <ItemTemplate>
                         <%# (Container.ItemIndex + 4) % 4 == 0 ? "<div class='row'>" : string.Empty %>
                <div class="col-md-3 col-md-offset-0 col-xs-8 col-xs-offset-2 img-gallery-h">
               
                    <div class='<%# "img-gallery"+(Function.GetBooleanValue(Eval("Special"))==true?" sp-img":"") %>' runat="server" >
                        <a runat="server" id='ex1' class="fancybox Imagediv " href='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' data-fancybox-group="gallery">
                            <img runat="server" id="hh" title='<%#Eval("Title")%>' src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Small/"+ Eval("Image")) %>' class="img-responsive center-block" />
                        </a>
                        <div class="prTitle">
                            <%#Eval("Title")%>
                        </div>
                        <div class="prDescription">
                            <%#Eval("Description")%>
                        </div>
                    </div>
                </div>
                                    <%# (Container.ItemIndex + 4) % 4 == 3 ? "</div>" : string.Empty %>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <script type="text/javascript">

        $('.fancybox').fancybox();

    </script>

</asp:PlaceHolder>


