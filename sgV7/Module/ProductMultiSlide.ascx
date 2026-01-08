<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductMultiSlide.ascx.cs" Inherits="Module_ProductMultiSlide" %>

<script type="text/javascript">

    if (!$("link[href='/Themes/slider/owl-carousel/owl.carousel.min.css']").length)
        $('<link href="/Themes/slider/owl-carousel/owl.carousel.min.css" rel="stylesheet">').appendTo("head");

    if (!$("link[href='/Themes/slider/owl-carousel/owl.theme.min.css']").length)
        $('<link href="/Themes/slider/owl-carousel/owl.theme.min.css" rel="stylesheet">').appendTo("head");


    if (!$("script[src='/Themes/slider/owl-carousel/owl.carousel.min.js']").length)
        $('<script src="/Themes/slider/owl-carousel/owl.carousel.min.js">').appendTo("head");

</script>
<style>
.post-slide .thumbnail img {
  border-radius: 8px 8px 0 0;
  max-height: 200px;
  width: 100%;
}
.middle-title {
        background-color: #0a6e6e !important;
    }
    .owl-carousel {
        border: unset !important;
        box-shadow: unset !important;
    }
    .post-slide {
  background: unset !important;
}
    .thumbnail {
  padding: 0px !important;
  line-height: 1.42857143;
  background-color: unset !important;
  border: 1px solid #ddd;
  border-radius: 4px;
  -webkit-transition: all .2s ease-in-out;
  transition: all .2s ease-in-out;
}
 
</style>
<div id="product-slider" class="owl-carousel BlogPostSlider1" style="direction: ltr !important;"  >
    <asp:Repeater ID="RpProduct" OnItemCreated="RpProduct_ItemCreated" runat="server">
        <ItemTemplate>
            <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
            <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-12 col-xs-12 noPad" %>'>
                <div class="post-slide col-md-12"> 
                     <%--<div class="post-img" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                        <%--<span class="over-layer"></span>--%>
                        <%--<asp:Image ID="Image1" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>--%>
                    <%--</div>--%>
                    <asp:HyperLink runat="server" ID="Url" CssClass="thumbnail post-slider-h">
                            <asp:Image ID="Image2" CssClass="img-responsive" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/large/"+ Eval("Image")) %>'></asp:Image>
                            <div class="middle-title">
                                <span class="title"><%#Eval("Title")%> </span>
                                <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="lbl-left" Text='<%#Eval("CreatDate")%> '></asp:Label>
                            </div>
                        </asp:HyperLink>
                    
                </div>
            </div>
            <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
        </ItemTemplate>
    </asp:Repeater>
</div>
<script>

    //$(window).load(function () {
  
        $(".owl-carousel").owlCarousel({
            items: 4,
            itemsDesktop: [1199, 4],
            itemsDesktopSmall: [980, 1],
            itemsTablet: [600, 1],
            itemsMobile: [550, 1],
            pagination: false,
            autoPlay: true,
            navText: [
                "<i class='fa fa-caret-left'></i>",
                "<i class='fa fa-caret-right'></i>"
            ],
        });
    //});
</script>
