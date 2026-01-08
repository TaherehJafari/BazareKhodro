<%@ Page Title="" Language="C#" MasterPageFile="~/Temp152Master.master" AutoEventWireup="true" CodeFile="Temp152Index.aspx.cs" Inherits="Temp152Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/Temp152/css/main.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="col-md-12 col-sm-12 col-xs-12 bg-black noPad">

        <Info:Info runat="server" ID="Info" PublicId="3" />
        <%--<div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-4">
            <div class="col-md-3 col-sm-3 col-xs-12 pdr-0">
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/1.jpg" />
                        </div>
                        <div class="info">
                            <h3>پروژه های انجام شده</h3>
                            <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/2.jpg" />
                        </div>
                        <div class="info">
                            <h3>کاشی و سرامیک</h3>
                            <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-3 col-sm-3 col-xs-12 pdr-0">
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/3.jpg" />
                        </div>
                        <div class="info">
                            <h3>مبلمان</h3>
                            <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/4.jpg" />
                        </div>
                        <div class="info">
                            <h3>طراحی ساختمان</h3>
                            <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-3 col-sm-3 col-xs-12 pdr-0">
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/5.jpg" />
                        </div>
                        <div class="info">
                            <h3>پارکت و کفپوش</h3>
                           <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/6.jpg" />
                        </div>
                        <div class="info">
                            <h3>آشپزخانه</h3>
                            <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-3 col-sm-3 col-xs-12 pdr-0">
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/7.jpg" />
                        </div>
                        <div class="info">
                            <h3>لوازم جانبی دکوراسیون</h3>
                            <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/8.jpg" />
                        </div>
                        <div class="info">
                            <h3>شیرآلات</h3>
                            <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
                <div class="ih-item square colored effect6 from_top_and_bottom">
                    <div class="over">
                        <div class="img">
                            <img src="Themes/Temp152/images/9.jpg" />
                        </div>
                        <div class="info">
                            <h3>اجرای محوطه سازی</h3>
                           <a href="#">
                                برای مشاهده نمونه کارهای بیشتر کلیک کنید
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </div>--%>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>


    <script>(new WOW).init();</script>

</asp:Content>

