<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BrandsSlider.ascx.cs" Inherits="Module_BrandsSlider" %>


<link href='<%=ResolveUrl("../Themes/ModuleCss/carousellBrands.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("/Themes/ModuleJs/carousellBrands/jquery.easing-1.3.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("/Themes/ModuleJs/carousellBrands/jquery.mousewheel-3.1.12.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("/Themes/ModuleJs/carousellBrands/jquery.jcarousellite.js")%>' type="text/javascript"></script>

<%--<script type="text/javascript">
    $(window).load(function () {
        $(".auto .carousel-b").jCarouselLite({
            auto: 1000,
            speed: 2000,
            visible: 15,
        });
    });
</script>--%>

<div id="jcl-demo" style="direction: ltr">
    <div class="custom-container auto">
        <div class="carousel-b">
            <ul>
                <asp:Repeater ID="rpImage" runat="server">
                    <ItemTemplate>
                        <li>
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Small/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class="img-responsive"></asp:Image>
                                 <span class="text-img">
                                    <%#Eval("Title")%>
                                </span>
                            </asp:HyperLink>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </div>
        <div class="clear"></div>
    </div>
</div>
<script type="text/javascript">
 
        $(".auto .carousel-b").jCarouselLite({
            auto: 1000,
            speed: 2000,
            visible: 15,
    });
   </script>



