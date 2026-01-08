<%@ Page Title="" Language="C#" MasterPageFile="~/Temp145Master.master" AutoEventWireup="true" CodeFile="Temp145Index.aspx.cs" Inherits="Temp145Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/ModuleCss/MenuSidebarResponsive.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp145/scripts/jquery.imagemapster.min.js")%>' type="text/javascript"></script>

    <style>
        .mapster_tooltip {
            border: 0px solid !important;
            background: none !important;
            padding: 41px 7px 0 !important;
            color: #26204e !important;
            animation: ease-in fadeInDown 0.5s;
            background-image: url(Themes/Temp145/images/55.png) !important;
            background-repeat: no-repeat;
            background-size: contain !important;
            height: 113px;
            width: 100px !important;
            box-shadow: rgb(83, 83, 83) 0px 0px 0px !important;
            text-align: center;
            opacity: 1 !important;
            font-size: 12px;
            font-weight: bold;
            
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="col-md-12 col-sm-12 col-xs-12 noPad hidden-xs">
        <img src="Themes/Temp145/images/tarik.gif" class="imgBody" alt="" usemap="#planetmap" hidefocus="true" id="vegetables" />
        <map id="veg_map" name="planetmap">
            <area name="lahaf" title="" href="http://carenkhab.com/ListProduct/97" shape="poly" coords="608,641,626,650,635,663,650,670,662,674,682,672,694,670,706,668,727,667,744,668,764,667,784,663,804,657,819,655,830,663,852,662,862,658,876,653,884,663,900,661,908,657,916,669,926,686,936,698,944,710,946,723,948,734,959,749,977,759,992,759,1012,740,1020,719,1028,708,1032,694,1038,680,1042,667,1044,659,1059,651,1072,635,1074,623,1088,615,1094,605,1101,598,1112,589,1126,589,1141,587,1153,583,1164,584,1166,595,1164,606,1164,611,1167,622,1167,628,1170,630,1173,620,1177,608,1177,599,1179,589,1176,582,1175,571,1167,564,1156,553,1143,544,1132,536,1080,531,1014,527,951,524,923,520,931,511,935,507,935,489,931,485,917,482,911,482,894,482,879,484,869,491,860,493,846,495,830,498,820,502,809,503,784,513,764,518,755,519,741,522,729,524,713,526,697,530,688,536,677,538,654,543,644,546,632,550,626,559,616,568" />
            <area name="cusan" title="" href="http://carenkhab.com/ListProduct/103" shape="poly" coords="710,525,694,510,686,501,680,491,676,482,683,480,694,480,703,480,717,479,733,480,744,479,753,477,766,475,772,485,778,494,786,500,792,507,795,509" />
            <area href="ListProduct" name="lamp" coords="415,555,95" shape="circle">
            <area href="http://carenkhab.com/ListProduct/95?search=گروه-بندی-محصول-تشک_128&cn=1" name="toshak" shape="poly" coords="622,593,613,582,612,573,615,564,621,558,625,552,612,555,604,558,594,559,582,556,569,555,565,548,552,550,534,552,527,551,510,556,504,556,502,565,501,572,501,578,501,582" />
        </map>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad h-100 visible-xs hidden-md hidden-sm back-mobile">
        
    </div>
    <a class="CatalogBtn" href="http://carenkhab.com/Menu/13772/%DA%A9%D8%A7%D8%AA%D8%A7%D9%84%D9%88%DA%AF">
        <img src="Themes/Temp145/images/catalog.png" />
    </a>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <%-- <script src='<%= ResolveUrl("Themes/Concert/script/jquery.jmap.min.js")%>' type="text/javascript"></script>
    <script>

        $(window).load(function () {
            $("img[usemap]").jMap();
        });

            </script>--%>
    <%--    <script src='<%= ResolveUrl("Themes/ModuleJs/MenuSidebarResponsive.js")%>' type="text/javascript"></script>--%>
    <script>
        var image = $('#vegetables');
        image.mapster(
        {
            render_highlight: {
                altImage: 'Themes/Temp145/images/roshan.jpg'
            },
            fadeInterval: 50,
            singleSelect: true,
            mapKey: 'name',
            listKey: 'name',
            showToolTip: true,
            clickNavigate: true,
            areas: [
                {
                    key: "lahaf",
                    toolTip: "لحاف روتختی"
                },
                 {
                     key: "cusan",
                     toolTip: "<span class='test'>کوسن</span>"
                 },
                  {
                      key: "lamp",
                      toolTip: "لیست محصولات"
                  },
                   {
                       key: "toshak",
                       toolTip: "تشک"
                   }
            ]
        });
    </script>
    <script>
        jQuery(document).ready(function ($) {
            if ($('img[usemap]').length) {

                $(window).resize(function () {
                    //alert($(window).height());
                    $('img[usemap]').each(function () {

                        $(this).mapster('resize', $(window).width(), $(window).height());

                    });
                });
            }
        });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>
    <script type="text/javascript">
        $(window).resize(function () { location.reload(); });
	 </script> 
</asp:Content>

