<%@ Page Title="" Language="C#" MasterPageFile="~/Temp136Master.master" AutoEventWireup="true" CodeFile="Temp136Index.aspx.cs" Inherits="Temp136Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider sld">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
        <h1 class="h-title">
            <Info:Info runat="server" ID="Info1" PublicId="3" />
        </h1>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-15">
        <Info:Info runat="server" ID="Info" PublicId="8" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad text-center">
        <Info:Info runat="server" ID="Info3" PublicId="23" />
        <%--<div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnail">
                <img src="Themes/Temp136/images/ax.jpg" alt="" class="img-responsive"/>
                <div class="caption">
                    <a href="#" class="h4">کیفیت بانک اطلاعات ساختمان ما</a>
                    <div class="small">تضمین کارایی 90%</div>
                </div>
            </div>
        </div>
         <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnail">
                <img src="Themes/Temp136/images/ax2.jpg" alt="" class="img-responsive"/>
                <div class="caption">
                    <a href="#" class="h4">خدمات گسترده در زمینه تبلیغات</a>
                    <div class="small">تضمین کیفیت 90%</div>
                </div>
            </div>
        </div>
         <div class="col-md-4 overflow-hidden noPad">
            <div class="thumbnail">
                <img src="Themes/Temp136/images/ax3.jpg" alt="" class="img-responsive"/>
                <div class="caption">
                    <a href="#" class="h4">مشخصات اطلاعات ساختمان</a>
                    <div class="small">دقیق و صحیح بودن 95%</div>
                </div>
            </div>
        </div>--%>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12">
        <Box:Box runat="server" ID="Box" PlaceId="3" ColumCount="6" ColumCss="2" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout">
        <Info:Info runat="server" ID="Info2" PublicId="24" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Repeater ID="RpBlogpost" OnItemCreated="RpBlogpost_ItemCreated" runat="server">
            <ItemTemplate>
                 <asp:HyperLink runat="server" ID="Url" CssClass="col-md-4 col-sm-6 col-xs-12 noPad post-home">
                <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                    <asp:Image ID="Image1" CssClass="img-responsive-post" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%#"~/Upload/BlogPosts/large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title")%> ' ></asp:Image>
                </div>
                <div class="post-content-home col-md-12 col-sm-12 col-xs-12">
                    <div class="post-title-home text-center col-md-12 col-sm-12 col-xs-12 noPad">
                        <h4>
                            <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                        </h4>
                    </div>
                    <div class="post-text-home col-md-12 col-sm-12 col-xs-12 noPad">
                        <p class="descnews">
                         <div><%#Eval("Summary")%> </div>
                        </p>
                    </div>
                </div>               
            </asp:HyperLink>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>


    <script type="text/javascript">
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $(".sld").nivoSlider()
            }
        })
        ;
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

