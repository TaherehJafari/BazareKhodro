<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CarousellBrands.ascx.cs" Inherits="Module_carousellBrands" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/carousellBrands.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("/Themes/ModuleJs/carousellBrands/jquery.easing-1.3.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("/Themes/ModuleJs/carousellBrands/jquery.mousewheel-3.1.12.js")%>' type="text/javascript"></script>
<script src='<%= ResolveUrl("/Themes/ModuleJs/carousellBrands/jquery.jcarousellite.js")%>' type="text/javascript"></script>

<div id="jcl-demo" style="direction: ltr">
    <div class="custom-container auto">
        <div class="carousel-b">
            <ul>
                <li>
                    <img src="Themes/Public/img/logo/download.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download1.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download2.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download3.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download4.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download5.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download1.png" /></li>
                <li>
                    <img src="Themes/Public/img/logo/download2.png" /></li>
            </ul>
        </div>
        <div class="clear"></div>
    </div>
</div>

<script type="text/javascript">
    $(function () {
        $(".auto .carousel-b").jCarouselLite({
            auto: 1000,
            speed: 2000,
            visible: 15,
        });
    });
</script>
