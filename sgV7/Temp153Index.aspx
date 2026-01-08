<%@ Page Title="" Language="C#" MasterPageFile="~/Temp153Master.master" AutoEventWireup="true" CodeFile="Temp153Index.aspx.cs" Inherits="Temp153Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/BlogPosts-TopImage.ascx" TagPrefix="BlogPostsTopImage" TagName="BlogPostsTopImage" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' async></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' async></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image1" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 title-img">
            <img src="http://atarirani.com/Upload/FileUpload/dca69ecd-0543-497f-b308-52be3134e93e.png" class="img-responsive-title" />
            <Box:Box runat="server" ID="Box" PlaceId="5" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12  bg-gray">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 title-img">
            <img src="http://atarirani.com/Upload/FileUpload/6e2c1704-7918-4280-8536-3eaa875b866d.png" class="img-responsive-title" />
            <Box:Box runat="server" ID="Box1" PlaceId="6" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 title-img">
            <img src="http://atarirani.com/Upload/FileUpload/a66e57f5-b248-4113-bf10-046edee01a40.png" class="img-responsive-title" />
            <Box:Box runat="server" ID="Box2" PlaceId="4" />
        </div>
    </div>
    <%--<Info:Info runat="server" ID="Info2" PublicId="23" />--%>


    <div class="col-md-12 col-sm-12 col-xs-12 bg-film noPad">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
            <Info:Info runat="server" ID="Info" PublicId="3" />
            <%-- <div class="row pd-15">
                <span class="f-20">نمایش فیلم</span>
                <span class="pull-left">
                    <a href="#" class="link-green">مشاهده همه فیلم ها></a>
                </span>
            </div>
            <div class="row">
                <div class="col-md-4 mb-15">
                   <a href="#">
                        <img src="Themes/Temp153/images/axfilm-min.jpg" class="img-responsive" />
                   </a>
                </div>
                <div class="col-md-4 mb-15">
                     <a href="#">
                        <img src="Themes/Temp153/images/axfilm-min.jpg" class="img-responsive" />
                   </a>
                </div>
                <div class="col-md-4 mb-15">
                     <a href="#">
                        <img src="Themes/Temp153/images/axfilm-min.jpg" class="img-responsive" />
                   </a>
                </div>
            </div>--%>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad home-post">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15 ">
            <Info:Info runat="server" ID="Info1" PublicId="8" />
            <BlogPostsTopImage:BlogPostsTopImage runat="server" ID="BlogPostsTopImage" Top="6" />
            <%-- <div class="row pd-15">
                <span class="f-20">مقالات آموزشی</span>
                <span class="pull-left">
                    <a href="#" class="link-green">مشاهده همه مقالات&gt;</a>
                </span>
            </div>

           <div class="row flex-container">
                <div class="flex1">
                    <div class="flex2">
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad small-post">
                            <div class="col-md-5 col-sm-4 col-xs-5 noPad">
                                <img src="Themes/Temp153/images/1-min.jpg" class="img-responsive" />
                            </div>
                            <div class="col-md-7 col-sm-8 col-xs-7 pd-15">
                                <h5><b>نکاتی جالب درباره لیفت گردن و کشیدن پوست گردن</b></h5>
                                <a href="#" class="mainPost-link">ادامه مطلب
                                </a>
                            </div>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad small-post">
                            <div class="col-md-5 col-sm-4 col-xs-5 noPad">
                                <img src="Themes/Temp153/images/1-min.jpg" class="img-responsive" />
                            </div>
                            <div class="col-md-7 col-sm-8 col-xs-7 pd-15">
                                <h5><b>نکاتی جالب درباره لیفت گردن و کشیدن پوست گردن</b></h5>
                                <a href="#" class="mainPost-link">ادامه مطلب
                                </a>
                            </div>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad small-post">
                            <div class="col-md-5 col-sm-4 col-xs-5 noPad">
                                <img src="Themes/Temp153/images/1-min.jpg" class="img-responsive" />
                            </div>
                            <div class="col-md-7 col-sm-8 col-xs-7 pd-15">
                                <h5><b>نکاتی جالب درباره لیفت گردن و کشیدن پوست گردن</b></h5>
                                <a href="#" class="mainPost-link">ادامه مطلب
                                </a>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="flex1 large-post">
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                            <img src="Themes/Temp153/images/4-min.jpg" class="img-responsive" />
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 pd-15">
                            <h5><b>نکاتی جالب درباره لیفت گردن و کشیدن پوست گردن</b></h5>
                            <p>هیچ چیز ناراحت کننده تر از نصیحت شنیدن ار افراد سالخورده نیست،اما حقیقت این است که ...</p>
                            <a href="#" class="mainPost-link">ادامه مطلب
                            </a>
                        </div>
                    </div>
                </div>
                <div class="flex1 large-post">
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <div class="col-md-12 noPad">
                            <img src="Themes/Temp153/images/4-min.jpg" class="img-responsive" />
                        </div>
                        <div class="col-md-12 pd-15">
                            <h5><b>نکاتی جالب درباره لیفت گردن و کشیدن پوست گردن</b></h5>
                            <p>هیچ چیز ناراحت کننده تر از نصیحت شنیدن ار افراد سالخورده نیست،اما حقیقت این است که ...</p>
                            <a href="#" class="mainPost-link">ادامه مطلب
                            </a>
                        </div>
                    </div>
                </div>
            </div>--%>
        </div>
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>


    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () { $(".sld img").length > 0 && $(".sld").nivoSlider({ pauseTime: 10e3 }) });

    </script>
</asp:Content>

