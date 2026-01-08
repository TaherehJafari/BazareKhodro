<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPost_LeftImage.ascx.cs" Inherits="BlogPost_LeftImage" %>

<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/slidorion.css']").length)
        $('<link href="/Themes/ModuleCss/slidorion.css" rel="stylesheet">').appendTo("head");

    if (!$("script[src='/Themes/ModuleJs/jquery.easing.js']").length)
        $('<script src="/Themes/ModuleJs/jquery.easing.js">').appendTo("head");

    if (!$("script[src='/Themes/ModuleJs/jquery.slidorion.js']").length)
        $('<script src="/Themes/ModuleJs/jquery.slidorion.js">').appendTo("head");

</script>

<div id="slidorion" class="slidorion col-md-12 col-sm-12 col-xs-12">
    <div class="accordion col-md-6 col-sm-6 col-xs-6 noPad">
        <asp:Repeater ID="RpBlogPost" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                <div class="header"><%#Eval("Title")%></div>
                <div class="content">
                    <p><%#Eval("Summary")%> </p>
                    <asp:HyperLink runat="server" ID="Url" CssClass="btn-continue1">ادامه مطلب</asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="slider col-md-6 col-sm-6 col-xs-6 noPad">
        <asp:Repeater ID="RpBlogPostImage" runat="server">
            <ItemTemplate>
                <div class="slide">
                    <asp:Image ID="Image1" runat="server" CssClass="img-responsive img-res-slide2" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/" + Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
<script>
    $(document).ready(function () {
        $('.slidorion').slidorion({
            speed: 1000,
            interval: 4000,

        });
    });
</script>
