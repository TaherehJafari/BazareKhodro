<%@ Control Language="C#" AutoEventWireup="true" CodeFile="multipleSlider.ascx.cs" Inherits="Module_multipleSlider" %>

<link href='<%=ResolveUrl("../Themes/ModuleCss/multipleSlider.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("~/Themes/ModuleJs/multipleSlider.js")%>'></script>
    <div class="slides" id="slides">
        <img src="../Upload/img/example-slide-1.jpg" alt="">
        <img src="../Upload/img/example-slide-2.jpg" alt="">
        <img src="../Upload/img/example-slide-3.jpg" alt="">
        <img src="../Upload/img/example-slide-4.jpg" alt="">
        <a href="#" class="slidesjs-previous slidesjs-navigation"><i class="glyphicon glyphicon-chevron-right"></i></a>
        <a href="#" class="slidesjs-next slidesjs-navigation"><i class="glyphicon glyphicon-chevron-left"></i></a>
    </div>
    <div class="slides2" id="slides2">
        <img src="../Upload/img/example-slide-1.jpg" alt="">
        <img src="../Upload/img/example-slide-2.jpg" alt="">
        <img src="../Upload/img/example-slide-3.jpg" alt="">
        <img src="../Upload/img/example-slide-4.jpg" alt="">
        <a href="#" class="slidesjs-previous slidesjs-navigation"><i class="glyphicon glyphicon-chevron-right"></i></a>
        <a href="#" class="slidesjs-next slidesjs-navigation"><i class="glyphicon glyphicon-chevron-left"></i></a>
    </div>
<script>
    $(function () {
        $('#slides').slidesjs({
            width: 940,
            height: 528,
            navigation: false
        });

        /*
          To have multiple slideshows on the same page
          they just need to have separate IDs
        */
        $('#slides2').slidesjs({
            width: 940,
            height: 528,
            navigation: false,
            //start: 3,
            //play: {
            //    auto: true
            //}
        });

    });
  </script>
