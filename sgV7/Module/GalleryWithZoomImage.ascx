<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GalleryWithZoomImage.ascx.cs" Inherits="Module_GalleryWithZoomImage" %>

<link rel="Stylesheet" type="text/css" href="<%= ResolveUrl("~/Themes/ModuleCss/jquery.pan.css") %>" />
<script src='<%= ResolveUrl("~/Themes/ModuleJs/jquery-1.10.2.min.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("~/Themes/ModuleJs/jquery.pan.js")%>' type="text/javascript"></script>
<link href='<%=ResolveUrl("~/Themes/Public/Gallery/skins/tn3/tn3.css")%>' rel="stylesheet" />

<script type="text/javascript">

    $(document).ready(function () {
        $(".pan").pan();
    })
</script>

<div id="content">
    <div class="mygallery" style="direction: ltr">
        <div class="tn3 album">
            <ol>
                <asp:Repeater ID="RpImage" runat="server">
                    <ItemTemplate>
                        <%# (Container.ItemIndex + 4) % 4 == 0 ? "<div class='row' style='margin:0'>" : string.Empty %>
                        <li>
                            <a runat="server" class="pan" data-big='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("../Upload/Image/Large/"+ Eval("Image")) %>'>
                                <img runat="server" title='<%#Eval("Title")%>' src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Small/"+ Eval("Image")) %>' />
                            </a>
                            <h4><%#Eval("Title")%></h4>
                            <div class="tn3 description"><%#Eval("Description")%></div>
                        </li>
                        <%# (Container.ItemIndex + 4) % 4 == 3 ? "</div>" : string.Empty %>
                    </ItemTemplate>

                </asp:Repeater>
            </ol>
        </div>
    </div>
</div>

