<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPostsSlide.ascx.cs" Inherits="Module_BlogPostsSlide" %>

<script type="text/javascript">

    if (!$("link[href='/Themes/slider/owl-carousel/owl.carousel.min.css']").length)
        $('<link href="/Themes/slider/owl-carousel/owl.carousel.min.css" rel="stylesheet">').appendTo("head");

    if (!$("link[href='/Themes/slider/owl-carousel/owl.theme.min.css']").length)
        $('<link href="/Themes/slider/owl-carousel/owl.theme.min.css" rel="stylesheet">').appendTo("head");


    if (!$("script[src='/Themes/slider/owl-carousel/owl.carousel.min.js']").length)
        $('<script src="/Themes/slider/owl-carousel/owl.carousel.min.js">').appendTo("head");

</script>

<div id="news-slider" class="owl-carousel" style="direction: ltr !important;"  >
    <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
        <ItemTemplate>
            <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
            <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-12 col-xs-12 noPad" %>'>
                <div class="post-slide"> 
                     <div class="post-img" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                        <%--<span class="over-layer"></span>--%>
                        <asp:Image ID="Image1" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                    </div>
                    <div class="post-review">
                        <h3 class="post-title">
                            <asp:HyperLink runat="server" ID="Url">
                                <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '>
                                </asp:Label>
                            </asp:HyperLink>
                        </h3>
                        <span class="post-date">
                            <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" Text='<%#Eval("CreatDate")%> '></asp:Label></span>
                        <p class="post-description">
                            <%#Eval("Summary")%>
                        </p>
                    </div>
                    
                </div>
            </div>
            <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
        </ItemTemplate>
    </asp:Repeater>
</div>
<script>

    //$(window).load(function () {
  
        $(".owl-carousel").owlCarousel({
            items: 1,
            itemsDesktop: [1199, 1],
            itemsDesktopSmall: [980, 1],
            itemsTablet: [600, 1],
            itemsMobile: [550, 1],
            pagination: true,
            autoPlay: true
        });
    //});
</script>
