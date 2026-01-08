<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewsSlide_LeftImage.ascx.cs" Inherits="NewsSlide_LeftImage" %>

<%--<link href="../Themes/ModuleCss/slidorion.css" rel="stylesheet" />
<script src="../Themes/ModuleJs/jquery.easing.js"></script>
<script src="../Themes/ModuleJs/jquery.slidorion.js"></script>--%>

<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/slidorion.css']").length)
        $('<link href="/Themes/ModuleCss/slidorion.css" rel="stylesheet">').appendTo("head");

    if (!$("script[src='/Themes/ModuleJs/jquery.easing.js']").length)
        $('<script src="/Themes/ModuleJs/jquery.easing.js">').appendTo("head");

    if (!$("script[src='/Themes/ModuleJs/jquery.slidorion.js']").length)
        $('<script src="/Themes/ModuleJs/jquery.slidorion.js">').appendTo("head");

</script>

<div id="slidorion" class="slidorion col-md-12 col-sm-12 col-xs-12 slidorionNews">
    <div class="accordion col-md-6 col-sm-6 col-xs-6 noPad">
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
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
        <asp:Repeater ID="RpNewsImage" runat="server">
            <ItemTemplate>
                <div class="slide">
                    <asp:Image ID="Image1" runat="server" CssClass="img-responsive img-res-slide2" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
<script>
    $(document).ready(function () {
        $('.slidorionNews').slidorion({
            speed: 1000,
            interval: 4000,

        });
    });
</script>
