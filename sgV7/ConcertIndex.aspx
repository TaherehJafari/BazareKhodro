<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ConcertIndex.aspx.cs" Inherits="ConcertIndex" %>


<%@ Register Src="~/Module/Image.ascx" TagName="Image" TagPrefix="Image" %>


<%--<%@ Register Src="~/Module/ListConcert.ascx" TagName="ListConcert" TagPrefix="ListConcert" %>--%>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='/Themes/TempConcert/slider/jquery.js' type="text/javascript"></script>
    <script src='/Themes/TempConcert/js/jquery.nivo.slider.js' type="text/javascript"></script>
    <script src='/Themes/TempConcert/js/jquery.nivo.slider.pack.js' type="text/javascript"></script>
    <link href="Themes/TempConcert/js/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/TempConcert/Js/default.css" rel="stylesheet" />
    <script type="text/javascript">



        $(document).ready(function () {




            $(window).load(function () {

                $('#slider img').show();
                $(".loadslider").hide();
            });

        });
        $(document).ready(function () {
            $(".loadslider").hide();
            //$('#slider').nivoSlider();

            $('#slider').nivoSlider({
                effect: 'random',
                directionNav: false
            });


        });




    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div class="container-fluid noPad" id="mainstart">
        <div class="col-md-12 slider-home noPad">
            <div class="slider-wrapper theme-default">
                <div id="slider" class="nivoSlider">
                    <Image:Image runat="server" ID="Image" PublicId="1" />
                </div>
            </div>
        </div>
        <div class="col-md-10 col-md-offset-1">
         <%--   <ListConcert:ListConcert runat="server" ID="ListConcert" />--%>
  <%--          <ListConcert:ListConcert runat="server" ID="ListConcert" />--%>
            <div class="col-md-3 adv-img">
                 <Image:Image ID="Image1" runat="server" PublicId="4" />
            </div>
        </div>
    </div>


</asp:Content>

