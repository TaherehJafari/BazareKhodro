<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Concert-Sport.ascx.cs" Inherits="Module_Concert_Sport" %>

<script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
<link href="/Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
<link href="/Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />


<link href='<%= ResolveUrl("~/Themes/ModuleCss/Concert_Sport.css")%>' rel="stylesheet" />
<div class="EventPage-pg container fullPage">
    <div class="EventPage col-md-12 col-sm-12 col-xs-12">

    </div>
</div>
<script type="text/javascript">
        $(window).load(function () {
            if ($('#slider img').length > 0) {
                $('#slider').nivoSlider();
            }
        });
    </script>
