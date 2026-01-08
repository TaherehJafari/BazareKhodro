<%@ Page Title="" Language="C#" MasterPageFile="~/Temp100Master.master" AutoEventWireup="true" CodeFile="Temp100Index.aspx.cs" Inherits="Temp100Index" %>

<%@ Register Src="~/Module/SpecialNews100.ascx" TagName="SpecialNews100" TagPrefix="SpecialNews100" %>
<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Register Src="~/Module/Menu.ascx" TagName="VMenu" TagPrefix="Menu" %>
<%@ Register Src="~/Module/BlogPosts100.ascx" TagName="BlogPosts100" TagPrefix="BlogPosts100" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Box100.ascx" TagPrefix="Box100" TagName="Box100" %>
<%@ Register Src="~/Module/ImageWithTimer.ascx" TagPrefix="ImageWithTimer" TagName="ImageWithTimer" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Template/3Dbook/src/jquery.booklet.latest.css" rel="stylesheet" />
    <script src="Themes/Template/3Dbook/src/jquery-2.1.0.min.js"></script>
   <%-- <link href="Themes/Public/animate/css/animate.css" rel="stylesheet" />--%>
    <link href="Themes/Public/bootsnav-master/css/animate.css" rel="stylesheet" />
    <script src="Themes/Template/3Dbook/src/jquery-ui-1.10.4.min.js"></script>
    <script src="Themes/Template/3Dbook/src/jquery.easing.1.3.js"></script>
    <script src="Themes/Template/3Dbook/src/jquery.booklet.latest.min.js"></script>
    <link href="Themes/Template/3Dbook/src/StyleBook.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="WrapperBottom" class="container-fluid">
        <section class="firstsection<%-- visible-desktop hidden-tablet hidden-phone--%>">
            <div class="backbg"></div>
            <div class="container-fluid">
                <div class="sliderinner col-md-6">
                    <Info:Info runat="server" PublicId="3" />
                </div>
                <div class="col-md-5">
                    <video src="https://webnab.ir/Upload/FileUpload/f65af504-8f9d-42cb-9d78-37977ea9f3de.mp4" preload="none" controls="controls" style="width: 100%; background: url(/Themes/Temp100/Images/film-new.jpg) center center; background-size: cover;">
                    </video>
                </div>
            </div>
        </section>
        <section class="section2">
            <div class="container">
                <div class="col-md-12">
                    <div class="articles">
                        <Info:Info runat="server" ID="Info1" PublicId="8" />
                    </div>
                </div>
            </div>
        </section>
        <%--<section class="backbook">
            <div class="container">
                <div class="col-md-12">
                    <Info:Info runat="server" ID="Info10" PublicId="34" />
                </div>
            </div>
        </section>--%>
        <section class="section4 col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad hidden-xs hidden-sm">
                <ImageWithTimer:ImageWithTimer runat="server" ID="ImageWithTimer" PublicId="1" />
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 slider-home1 noPad visible-xs visible-sm">
                <div class="slider-wrapper theme-default">
                    <div id="slider" class="nivoSlider sld">
                        <Image:Image runat="server" ID="Image" PublicId="29" />
                    </div>
                </div>
            </div>
        </section>

        <section class="section4 col-md-12 col-sm-12 col-xs-12 ">
            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
                <Info:Info runat="server" ID="Info7" PublicId="40" />
            </div>
        </section>
        <%--<section class="hidden-phone">
            <div class="container-fluid">
                <div class="col-md-12 noPad">
                    <div class="mycustombooks">
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/jeld.jpg" class="img-responsive" alt="webnab-29" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/sepahangostar.png" class="jeld wow bounceInRight" data-wow-duration="3s" alt="webnab-30" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/webdesign.png" class="webdesign wow bounceInLeft" data-wow-duration="3s" alt="webnab-31" />

                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/2.jpg" class="img-responsive" alt="webnab-32" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/circle.png" class="circle wow bounceInUp" data-wow-duration="2.5s" alt="webnab-33" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/webbb.png" class="webbb wow zoomIn" data-wow-duration="2.5s" alt="webnab-34" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/3.jpg" class="img-responsive" alt="webnab-35" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/tablet.png" class="tablet wow rotateIn" data-wow-duration="2s" alt="webnab-36" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/4.jpg" class="img-responsive" alt="webnab-37" />
                            <div class="matn4 wow flipInX" data-wow-duration="2.8s">
                                <span>طراحی سایت به طور یقین در گسترش کسب و کار شما تاثیر مثبتی خواهد داشت . سایت شما میتواند دریچه ای برای ورود مشتریان جدید در دنیای مجازی و آشنایی با کسب و کار شما باشند . هر چه زودتر نسبت به طراحی سایت خود اقدام نمایید نسبت به رقیبانتان پیشی گرفته اید و جایگاه مناسب تری را در موتور های جستجوگر به خود اختصاص می دهید . البته زمانی این فرآیند برای شما تاثیری شگرف دارد که کلیه اصول طراحی سایت در وبسایتتان به صورت کامل رعایت شده باشد .
                                </span>
                            </div>
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/5.jpg" class="img-responsive" alt="webnab-38" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/webbb.png" class="webbb2 wow zoomIn" data-wow-duration="2.5s" alt="webnab-39" />
                            <div class="matn5 wow fadeInDown" data-wow-duration="2.5s">
                                <span>سپاهان گستر با بیش از 10 سال سابقه در زمینه طراحی و توسعه سایت ،  آماده ارائه مشاوره رایگان در زمینه طراحی سایتی مناسب برای شما می باشد . </span>
                            </div>
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/6.jpg" class="img-responsive" alt="webnab-40" />
                            <div class="matn6 wow fadeInUp" data-wow-duration="2s">
                                <span>_ امکان تعریف فیلد های خاص برای هر گروه محصول در طراحی فروشگاه اینترنتی</span>
                                <br />
                                <span>_ امکان تعریف فیلد هایی که در قیمت تمام شده و تعداد استفاده از محصول تغییری ایجاد نمایند.</span>
                                <br />
                                <span>_ تعریف روش های ارسال کالا با قیمت دلخواه و افزودن به فاکتور خرید</span>
                                <br />
                                <span>_ امکان تعریف زمان برای تخفیف جهت استفاده در فروشهای تایمر دار</span>
                                <br />
                                <span>_ اتصال از کلیه سامانه های پیامکی کشور به روش استاندارد</span>
                                <br />
                                <span>_ استفاده از کد تخفیف جهت مشتری های خاص به هنگام خرید</span>
                                <br />
                                <a href="https://webnab.ir/Menu/12516/%D8%B7%D8%B1%D8%A7%D8%AD%DB%8C-%D8%B3%D8%A7%DB%8C%D8%AA-%D9%81%D8%B1%D9%88%D8%B4%DA%AF%D8%A7%D9%87%DB%8C" target="_blank">_ مشاهده سایر امکانات</a>
                            </div>
                            <div class="matn7 wow fadeInDown" data-wow-duration="2s">
                                طراحی فروشگاه اینترنتی بسیار مورد پسند کاربران در عرصه تجارت الکترونیک می باشد . راحتی و کاربر پسند بودن یک فروشگاه مهمترین عاملی است که باعت می شود مخاطب سایت شما همیشه به فروشگاهتان سر بزند . در حال حاضر سومین نسخه پرتال فروشگاه شرکت سپاهان گستر آماده استفاده می باشد که بسیار کاربردی و استاندارد طراحی شده است .
                            </div>
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/7.jpg" class="img-responsive" alt="webnab-41" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/shopping.png" class="shopping wow bounce" data-wow-duration="2s" alt="webnab-42" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/8.jpg" class="img-responsive" alt="webnab-43" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/design.png" class="design wow pulse" data-wow-duration="2s" alt="webnab-44" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/9.jpg" class="img-responsive" alt="webnab-45" />
                            <div class="matn8 wow zoomInDown" data-wow-duration="2s">
                                با توجه به خدمات الکترونیکی و تأثیر آن در زندگی مردم، امروزه  اغلب کارها به صورت آنلاین و غیر حضوری انجام میشود. از جمله خدماتی که طی سالهای اخیر به صورت کاملا آنلاین ارائه میشود فروش بلیت و رزرو صندلی کنسرت ها، سینماها  و... است. یکی از محصولات سپاهان گستر  سایت فروش بلیت کنسرت می باشد .
                            </div>
                            <img src="Themes/Template/3Dbook/src/Image/jeld/note.png" class="note wow swing" data-wow-duration="2s" alt="webnab-46" />
                            <div class="matn9 wow zoomInUp" data-wow-duration="2.5s">
                                <h4 style="color: #ffdd00">امکانات طراحی سایت فروش بلیت کنسرت</h4>
                                <span>_ تعریف سالن و جایگاه با اشکال مختلف به صورت کاملا داینامیک</span>
                                <br />
                                <span>_ تعریف تهیه کننده و مدیر فروش با تعیین سطوح دسترسی</span>
                                <br />
                                <span>_ امکان تعریف فروش بلیت به صورت هوشمند</span>
                                <br />
                                <span>_ به همراه نرم افزار چک بلیت</span>
                                <br />
                                <span>_ امکان خرید بلیت بدون داشتن سالن ، جایگاه و شماره صندلی</span>
                                <br />
                                <span>_ در نظر گرفتن تخفیف در هنگام صدور بلیت</span>
                                <br />
                                <a href="http://sepahangostar.com/Menu/12439/%d8%b7%d8%b1%d8%a7%d8%ad%db%8c-%d8%b3%d8%a7%db%8c%d8%aa-%d9%81%d8%b1%d9%88%d8%b4-%d8%a8%d9%84%db%8c%d8%b7-%da%a9%d9%86%d8%b3%d8%b1%d8%aa" rel="nofollow">_ مشاهده سایر امکانات</a>
                            </div>
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/10.jpg" class="img-responsive" alt="webnab-47" />
                            <div class="matn10">
                                سپاهان گستر با بیش از 10 سال سابقه طراحی سایت ، افتخار طراحی سایت های زیادی را برای برند های معتبر داشته است . در این میان سایت های معرفی شرکت ها و خدماتشات ، پرتال های کنسرت ، سایت های آگهی و تبلیغ ، سایت های خبری ، سایت های فروشگاهی ،  و ... وجود دارد .
                        <a href="https://webnab.ir/Post" target="_blank">سایر نمونه کارها</a>
                            </div>
                            <img src="Themes/Template/3Dbook/src/Image/jeld/web.png" class="web" alt="webnab" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/10-1.png" class="web10-1 wow fadeInDown" data-wow-duration="2s" alt="webnab-1" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/10-2.png" class="web10-2 wow fadeInDown" data-wow-duration="2s" alt="webnab-2" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/10-3.png" class="web10-3 wow fadeInDown" data-wow-duration="2s" alt="webnab-3" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/11.jpg" class="img-responsive" alt="webnab-4" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/baloon.png" class="baloon wow bounceInUp" data-wow-duration="4s" alt="webnab-5" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/seo.png" class="seo" alt="webnab-6" />
                            <div class="matn11">
                                یکی از اهداف عمده طراحی سایت برای هر شرکت ، جذب مشترکانی است که از طریق موتورهای جستجوگر به دنبال کالا و خدماتی هستند که توسط شرکت مذکور ارائه میشود. برای اینکه سایتی داشته باشید که مورد پسند موتورهای جستجوگر باشد و در گسترش کسب و کارتان نقش مثبتی ایفا کند با ما تماس بگیرید
                        <a href="https://webnab.ir/Menu/12652/%D8%B3%D8%A6%D9%88-%D8%B3%D8%A7%DB%8C%D8%AA-%D8%AF%D8%B1-%D8%A7%D8%B5%D9%81%D9%87%D8%A7%D9%86" target="_blank">اطلاعات بیشتر</a>
                            </div>
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/12.jpg" class="img-responsive" alt="webnab-7" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/androind.png" class="androind wow bounceIn" data-wow-duration="2s" alt="webnab-8" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/text-android.png" class="text-android wow rotateInDownRight" data-wow-duration="2s" alt="webnab-9" />
                            <div class="matn12 wow rotateInUpLeft" data-wow-duration="2.5s">
                                <p>
                                    نرم افزارهای اندروید نسبت به گذشته پیشرفت چشم گیری داشته اند .امروزه این نرم افزارها خیلی از امور و فعالیت ها را برای ما آسان کرده اند از یک ماشین حساب ساده گرفته تا نرم افزارهای حسابداری مالی . با فراگیر شدن و محبوبیت بالای سیستم عامل اندروید در بین کاربران شرکت ها و کمپانی های بزرگ را مجاب کرده است که برای معرفی کالا و خدمات خود را با طراحی نرم افزار اندروید در کنار وب سایت خود استفاده کنند .
                             <a href="https://webnab.ir/Menu/13074/%D8%B7%D8%B1%D8%A7%D8%AD%DB%8C-%D9%86%D8%B1%D9%85-%D8%A7%D9%81%D8%B2%D8%A7%D8%B1-%D8%A7%D9%86%D8%AF%D8%B1%D9%88%DB%8C%D8%AF" target="_blank">اطلاعات بیشتر
                             </a>
                                </p>
                            </div>
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/13.jpg" class="img-responsive" alt="webnab-10" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/14.jpg" class="img-responsive" alt="webnab-11" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/H.png" class="H wow rubberBand" data-wow-duration="2s" alt="webnab-12" />
                            <a href="http://sepahangostar.com/Menu/12444/%D9%87%D8%A7%D8%B3%D8%AA-%D9%88%DB%8C%D9%86%D8%AF%D9%88%D8%B2" target="_blank" rel="nofollow">
                                <img src="Themes/Template/3Dbook/src/Image/jeld/win.png" class="win" alt="webnab-13" />
                            </a>
                            <a href="http://sepahangostar.com/Menu/12445/%D9%87%D8%A7%D8%B3%D8%AA-%D9%84%DB%8C%D9%86%D9%88%DA%A9%D8%B3" target="_blank" rel="nofollow">
                                <img src="Themes/Template/3Dbook/src/Image/jeld/linox.png" class="linox" alt="webnab-14" />
                            </a>
                            <div class="matn14">
                                برای داشتن سایتی با سرعت و امنیت خوب به غیر از طراحی سایت می بایست هاست خوبی میزبان سایت شما باشد . در حال حاظر سرورهای سپاهان گستر در دیتا سنترهای افرانت و پارس آن لاین قرار دارد و آماده همکاری با شرکت ها در جهت سرویس های میزبانی با کیفیت می باشد.
                            </div>
                            <img src="Themes/Template/3Dbook/src/Image/jeld/host.png" class="host" alt="webnab-15" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/abr.png" class="abr wow flip" data-wow-duration="2s" alt="webnab-16" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/15.jpg" class="img-responsive" alt="webnab-17" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/damaneh.png" class="damaneh" alt="webnab-18" />
                            <div class="matn15 wow zoomIn" data-wow-duration="2s">
                                Domain یا دامنه نام منحصر به فردی است برای شناسایی یک وب سایت در دنیای مجازی . در واقع Domain همان نام وب سایت شما است.
سپاهان گستر نماینده مستقیم nic و جوکر آلمان خدمات ثبت و مدیریت دامنه را به صورت آنلاین برای شما فراهم نموده است
                        <a href="http://sepahangostar.com/Menu/12450/%D8%AC%D8%B3%D8%AA%D8%AC%D9%88-%D9%88-%D8%AB%D8%A8%D8%AA-%D8%AF%D8%A7%D9%85%D9%86%D9%87" target="_blank" rel="nofollow">اطلاعات بیشتر
                        </a>
                            </div>
                            <img src="Themes/Template/3Dbook/src/Image/jeld/domain.png" class="domain" alt="webnab-19" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/16.jpg" class="img-responsive" alt="webnab-20" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/A.png" class="A wow fadeInDown" data-wow-duration="2s" alt="webnab-21" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/ads.png" class="ads wow zoomInRight" data-wow-duration="2s" alt="webnab-22" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/tabligh.png" class="tabligh" alt="webnab-23" />
                            <div class="matn16">
                                گوگل ادورز یک سرویس آنلاین تبلیغاتی ست که به شما اجازه می دهد تا تبلیغات تجاری خود را بالاتر از سایر رقبا در نتایج گوگل، نشان دهید. این تبلیغات بر اساس کلمات کلیدی که برای آن ها تعریف می کنید عمل می کنند و مخاطبان شما را در دنیای مجازی به سریعترین شکل ممکن به شما پیوند میدهد.
                        <a href="http://sepahangostar.com/Menu/24531/%D8%AA%D8%A8%D9%84%DB%8C%D8%BA%D8%A7%D8%AA-%D8%AF%D8%B1-%DA%AF%D9%88%DA%AF%D9%84" target="_blank" rel="nofollow">اطلاعات بیشتر
                        </a>
                            </div>
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/17.jpg" class="img-responsive" alt="webnab-24" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/payamak.png" class="payamak" alt="webnab-25" />
                            <div class="matn17 wow flipInY" data-wow-duration="2s">
                                شرکت سپاهان گستر همزمان با برون سپاری خدمات پیام کوتاه توسط ارتباطات سیار، فعالیت خود را در حوزه ارائه خدمات IT مرتبط با ارتباطات و اطلاع رسانی آغاز نموده و در سالهای گذشته با سرویس دهی به بیش از    ۲۰۰۰۰  مشترک توانسته است به یکی از شرکتهای برتر کشور در این حوزه تبدیل شود.
                        <a href="http://sepahangostar.com/Menu/12399/%d9%be%d9%86%d9%84-%da%a9%d8%a7%d8%b1%d8%a8%d8%b1%db%8c-%d8%a7%d8%b3-%d8%a7%d9%85-%d8%a7%d8%b3" target="_blank" rel="nofollow">اطلاعات بیشتر
                        </a>
                            </div>
                            <img src="Themes/Template/3Dbook/src/Image/jeld/sms.png" class="sms" alt="webnab-26" />
                        </div>
                        <div class="bk">
                            <img src="Themes/Template/3Dbook/src/Image/jeld/18end.jpg" class="img-responsive" alt="webnab-27" />
                            <img src="Themes/Template/3Dbook/src/Image/jeld/end.png" class="end wow zoomInLeft" data-wow-duration="2s" alt="webnab-28" />
                        </div>

                    </div>

                </div>
            </div>
        </section>--%>

        <section class="section3 col-md-12 col-sm-12 col-xs-12">
            <div class="container">
                <div class="col-md-12">
                    <Info:Info runat="server" ID="Info2" PublicId="23" />
                </div>
            </div>
        </section>
        <section class="section4 col-md-12 col-sm-12 col-xs-12 no-touch">
            <div class="col-md-12 col-sm-12 col-xs-12">
                <%-- <BlogPosts100:BlogPosts100 runat="server" PublicId="2" ID="Info8" Start="1" Top="6" />--%>
                <Info:Info runat="server" ID="Info6" PublicId="39" />
            </div>

        </section>
        <section class="section4fix col-md-12 col-sm-12 col-xs-12 ">
            <div class="backbg"></div>
            <div class="container">
                <div class="col-md-12">
                    <Info:Info runat="server" ID="Info5" PublicId="26" />
                </div>
            </div>
        </section>
        <section class="section5 col-md-12 col-sm-12 col-xs-12 ">
            <div class="container">
                <div class="col-md-12">
                    <Info:Info runat="server" ID="Info3" PublicId="24" />
                </div>
            </div>
        </section>
        <section class="section6 col-md-12 col-sm-12 col-xs-12 ">
            <div class="backbg"></div>
            <div class="container">
                <div class="col-md-12">
                    <Info:Info runat="server" ID="Info4" PublicId="25" />
                </div>
            </div>
        </section>
        <section class="section7 col-md-12 col-sm-12 col-xs-12 ">
            <div class="container">
                  <h2 class="portfolio">جدیدترین مقالات</h2>
                <hr class="line1" />
                <div class="col-md-12">
                    <Box100:Box100 runat="server" ID="Box100" PlaceId="4" />
                </div>
               <%-- <Info:Info runat="server" ID="Info8" PublicId="41" />--%>
            </div>
        </section>
    </div>

     <script src='<%= ResolveUrl("~/Themes/Temp100/js/wow.min.js")%>'></script>
    <script>new WOW().init();</script>
    <%--<script src='<%= ResolveUrl("~/Themes/Temp100/js/wow.min.js")%>'></script>--%>
    <%--<script>
        var windowWidth = $(window).width(); $(function () { $(".mycustombooks").booklet({ closed: !0, width: "65%", height: 560, direction: "RTL", arrows: !0, pagePadding: 0, autoCenter: !0, pageNumbers: !1 }) }), windowWidth < 1025 && $(function () { $(".mycustombooks").booklet({ closed: !0, width: "93%", height: 500, direction: "RTL", arrows: !0, pagePadding: 0, autoCenter: !0, pageNumbers: !1 }) }), windowWidth < 769 && $(function () { $(".mycustombooks").booklet({ closed: !0, width: "93%", height: 400, direction: "RTL", arrows: !0, pagePadding: 0, autoCenter: !0, pageNumbers: !1 }) }), windowWidth < 426 && $(function () { $(".mycustombooks").booklet({ closed: !0, width: "93%", height: 250, direction: "RTL", arrows: !0, pagePadding: 0, autoCenter: !0, pageNumbers: !1 }) });
    </script>--%>
    <%-- <script>
        $(window).resize(function () { location.reload(); });
    </script>--%>
    <%--<script>
        (new WOW).init();
    </script>
    <script>
        $(document).ready(function () { $(".b-arrow,.b-grab").click(function () { (new WOW).init() }) });
    </script>--%>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="Server">
</asp:Content>
