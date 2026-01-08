<%@ Page Title="" Language="C#" MasterPageFile="~/Temp172Master.master" AutoEventWireup="true" CodeFile="Temp172Index.aspx.cs" Inherits="Temp172Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/jquery.sticky-kit.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <%-- <div class="row slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>--%>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <div class="row" data-sticky_parent>
            <div class="col-md-3 col-sm-3 col-xs-12 right-box" data-sticky_column>
                <Box:Box runat="server" ID="Box" PlaceId="2" />
            </div>
            <div class="col-md-6 col-sm-6 col-xs-12 home-box" data-sticky_column>
                <Box:Box runat="server" ID="Box1" PlaceId="3" />
                <div class="col-md-12 col-sm-12 col-xs-12 noPad text-center">
                    <ul class="pagination pagination-sm">
                        <li class="active"><a href="http://sepahandecor.com/">1</a></li>
                        <li><a href="http://sepahandecor.com/post/1">2</a></li>
                        <li><a href="http://sepahandecor.com/post/2">3</a></li>
                    </ul>
                </div>
            </div>
            <div class="col-md-3 col-sm-3 col-xs-12 left-box" data-sticky_column>
                <Box:Box runat="server" ID="Box2" PlaceId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>



    <%--<script type="text/javascript">
        $(window).load(function () {

            'use strict';

            function activeStickyKit() {
                $('[data-sticky_column]').stick_in_parent({
                    parent: '[data-sticky_parent]'
                });

                // bootstrap col position
                $('[data-sticky_column]')
                    .on('sticky_kit:bottom', function (e) {
                        $(this).parent().css('position', 'static');
                    })
                    .on('sticky_kit:unbottom', function (e) {
                        $(this).parent().css('position', 'relative');
                    });
            };
            activeStickyKit();

            function detachStickyKit() {
                $('[data-sticky_column]').trigger("sticky_kit:detach");
            };


            var screen = 768;

            var windowHeight, windowWidth;
            windowWidth = $(window).width();
            if ((windowWidth < screen)) {
                detachStickyKit();
            } else {
                activeStickyKit();
            }

            // windowSize
            // window resize
            function windowSize() {
                windowHeight = window.innerHeight ? window.innerHeight : $(window).height();
                windowWidth = window.innerWidth ? window.innerWidth : $(window).width();

            }
            windowSize();

            // Returns a function, that, as long as it continues to be invoked, will not
            // be triggered. The function will be called after it stops being called for
            // N milliseconds. If `immediate` is passed, trigger the function on the
            // leading edge, instead of the trailing.
            function debounce(func, wait, immediate) {
                var timeout;
                return function () {
                    var context = this, args = arguments;
                    var later = function () {
                        timeout = null;
                        if (!immediate) func.apply(context, args);
                    };
                    var callNow = immediate && !timeout;
                    clearTimeout(timeout);
                    timeout = setTimeout(later, wait);
                    if (callNow) func.apply(context, args);
                };
            };

            $(window).resize(debounce(function () {
                windowSize();
                $(document.body).trigger("sticky_kit:recalc");
                if (windowWidth < screen) {
                    detachStickyKit();
                } else {
                    activeStickyKit();
                }
            }, 250));

        });



    </script>--%>
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
</asp:Content>

