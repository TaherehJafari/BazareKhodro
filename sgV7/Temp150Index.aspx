<%@ Page Title="" Language="C#" MasterPageFile="~/Temp150Master.master" AutoEventWireup="true" CodeFile="Temp150Index.aspx.cs" Inherits="Temp150Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="ImageSmallTitl" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="Image" TagName="ImageWithTimer" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <link href="Themes/Temp150/css/main.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="36" />
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-white noPad">
        <%--<div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
            <div class="col-md-2 col-sm-2 col-xs-4 pd-5">
                <div class="ih-item circle effect7 bottom_to_top">
                    <div class="link7">
                        <div class="img">
                            <img src="Themes/Temp150/images/02aa.png" alt="img" />
                        </div>
                        <div class="info">
                            <h3>تبلیغات در گوگل</h3>
                            <p>شروع قیمت از 130هزار تومان</p>
                            <a class="order" href="http://sepahangostar.com/">سفارش
                            </a>
                            <a class="view" href="#">مشاهده
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-2 col-xs-4 pd-5">
                <div class="ih-item circle effect7 bottom_to_top">
                    <div class="link7">
                        <div class="img">
                            <img src="Themes/Temp150/images/02aa.png" alt="img" />
                        </div>
                        <div class="info">
                            <h3>تبلیغات در گوگل</h3>
                            <p>شروع قیمت از 130هزار تومان</p>
                            <a class="order" href="http://sepahangostar.com/">سفارش
                            </a>
                            <a class="view" href="#">مشاهده
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-2 col-xs-4 pd-5">
                <div class="ih-item circle effect7 bottom_to_top">
                    <div class="link7">
                        <div class="img">
                            <img src="Themes/Temp150/images/02aa.png" alt="img" />
                        </div>
                        <div class="info">
                            <h3>تبلیغات در گوگل</h3>
                            <p>شروع قیمت از 130هزار تومان</p>
                            <a class="order" href="http://sepahangostar.com/">سفارش
                            </a>
                            <a class="view" href="#">مشاهده
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-2 col-xs-4 pd-5">
                <div class="ih-item circle effect7 bottom_to_top">
                    <div class="link7">
                        <div class="img">
                            <img src="Themes/Temp150/images/02aa.png" alt="img" />
                        </div>
                        <div class="info">
                            <h3>تبلیغات در گوگل</h3>
                            <p>شروع قیمت از 130هزار تومان</p>
                            <a class="order" href="http://sepahangostar.com/">سفارش
                            </a>
                            <a class="view" href="#">مشاهده
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-2 col-xs-4 pd-5">
                <div class="ih-item circle effect7 bottom_to_top">
                    <div class="link7">
                        <div class="img">
                            <img src="Themes/Temp150/images/02aa.png" alt="img" />
                        </div>
                        <div class="info">
                            <h3>تبلیغات در گوگل</h3>
                            <p>شروع قیمت از 130هزار تومان</p>
                            <a class="order" href="http://sepahangostar.com/">سفارش
                            </a>
                            <a class="view" href="#">مشاهده
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-2 col-xs-4 pd-5">
                <div class="ih-item circle effect7 bottom_to_top">
                    <div class="link7">
                        <div class="img">
                            <img src="Themes/Temp150/images/02aa.png" alt="img" />
                        </div>
                        <div class="info">
                            <h3>تبلیغات در گوگل</h3>
                            <p>شروع قیمت از 130هزار تومان</p>
                            <a class="order" href="http://sepahangostar.com/">سفارش
                            </a>
                            <a class="view" href="#">مشاهده
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </div>--%>
         <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout noPad">
       <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 gray noPad">
        <div class="col-md-5 col-md-offset-1 col-sm-6 col-xs-12 pd-15">
            <Info:Info runat="server" ID="Info2" PublicId="23" />
        </div>
        <div class="col-md-5 col-sm-6 col-xs-12 according pd-15">
            <%-- <div class="accordion"><span>ارسال پیامک به بانک اطلاعات اصناف کشور</span></div>
            <div class="panel">
                <p> شرکت سپاهان گستر به عنوان یکی از مراجع جمع آوری و به روز رسانی بانک اطلاعات مشاغل ایران ، تحت پرتال www.senf.ir امکان ارسال پیامک گروهی به اصناف کشور به تفکیک صنف، رسته، استان و شهر را فراهم نموده است. قطعا تبلیغات به صورت هدفمند و برای جامعه هدف مشخص تاثیر چشمگیری در جذب مخاطب خواهد داشت.</p>
            </div>

            <div class="accordion"><span>ارسال پیامک به BTS ایرانسل</span></div>
            <div class="panel">
                <p> شرکت سپاهان گستر به عنوان یکی از مراجع جمع آوری و به روز رسانی بانک اطلاعات مشاغل ایران ، تحت پرتال www.senf.ir امکان ارسال پیامک گروهی به اصناف کشور به تفکیک صنف، رسته، استان و شهر را فراهم نموده است. قطعا تبلیغات به صورت هدفمند و برای جامعه هدف مشخص تاثیر چشمگیری در جذب مخاطب خواهد داشت.</p>
            </div>

            <div class="accordion"><span>پنل های نمایندگی ویژه کانونهای آگهی و تبلیغات</span></div>
            <div class="panel">
                <p> اینترنت به عنوان محیطی همه گیر درسالیان اخیر فضائی شده درجهت ایجادموقعیت های پول ساز و درآمد زا.  یکی از این موقعیت ها و روش ها، پرتال های نمایندگی ارسال پیامک گروهی است.
این ابزار قدرتمند میتواند باعث تحول اساسی در تجارت شود به ویژه برای کسانی که در زمینه تبلیغات و اطلاع رسانی مشغول به فعالیت هستن </p>
            </div>--%>
            <Info:Info runat="server" ID="Info4" PublicId="24" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout1 noPad">
        <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 pd-15">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-2 col-sm-2 col-xs-4 text-center">
                        <asp:HyperLink ID="HyperLink2" runat="server" CssClass="img-bottom" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive center-block"></asp:Image>
                            <span><%#Eval("Title")%></span>
                        </asp:HyperLink>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-white  noPad">
         <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
             <Info:Info runat="server" ID="Info3" PublicId="25" />
         </div>
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 baner-bottom ">
            <Image:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>
    <script>
        var acc = document.getElementsByClassName("accordion");
        var i;

        for (i = 0; i < acc.length; i++) {
            acc[i].addEventListener("click", function () {
                this.classList.toggle("active");
                var panel = this.nextElementSibling;
                if (panel.style.maxHeight) {
                    panel.style.maxHeight = null;
                } else {
                    panel.style.maxHeight = panel.scrollHeight + "px";
                }
            });
        }
    </script>
    <script>
        (new WOW).init();
    </script>

</asp:Content>

