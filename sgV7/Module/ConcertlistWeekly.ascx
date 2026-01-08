<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConcertlistWeekly.ascx.cs" Inherits="Module_ConcertlistWeekly" %>
<%@ Register Src="~/Module/Concert_Event.ascx" TagPrefix="uc1" TagName="Concert_Event" %>

<link href="Themes/Public/TabsSlider/owl.theme.default.min.css" rel="stylesheet" />
<link href="Themes/Public/TabsSlider/owl.carousel.min.css" rel="stylesheet" />
<script src="Themes/Public/TabsSlider/owl.carousel.min.js"></script>

  <asp:PlaceHolder ID="PlcEvent" runat="server"></asp:PlaceHolder>   



<script>
    $(' .owl_1').owlCarousel({
        loop: false,
        margin: 2,
        responsiveClass: true, autoplayHoverPause: true,
        autoplay: false,
        slideSpeed: 400,
        paginationSpeed: 400,
        autoplayTimeout: 3000,
        responsive: {
            0: {
                items: 3,
                nav: true,
                loop: false
            },
            600: {
                items: 5,
                nav: true,
                loop: false
            },
            1000: {
                items: 7,
                nav: true,
                loop: false
            }
        }
    })

    $(document).ready(function () {
        var li = $(".owl-item li ");
        $(".owl-item li").click(function () {
            li.removeClass('active');
        });
    });
</script>
