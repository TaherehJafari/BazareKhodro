<%@ Page Title="" Language="C#" MasterPageFile="~/Temp110Master.master" AutoEventWireup="true" CodeFile="Temp110Index.aspx.cs" Inherits="Temp110Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/MenuMultiColum.ascx" TagPrefix="Image" TagName="MenuMultiColum" %>
<%@ Register Src="~/Module/imageWithHover.ascx" TagPrefix="Box" TagName="imageWithHover" %>
<%@ Register Src="~/Module/ImageSmallTitl2.ascx" TagPrefix="Box" TagName="ImageSmallTitl2" %>
<%@ Register Src="~/Module/BrandsSlider.ascx" TagPrefix="BrandsSlider" TagName="BrandsSlider" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
	 <script src='<%= ResolveUrl("Themes/Temp110/scripts/slick.js")%>' type="text/javascript"></script>
	  <script src='<%= ResolveUrl("Themes/Temp110/scripts/jquery-migrate-1.2.1.min.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
	<link href="Themes/Temp110/css/slick.css" rel="stylesheet" />
	<link href="Themes/Temp110/css/slick-theme.css" rel="stylesheet" />
		<style> 
  .slick-dots{dispaly:none !important}
    .h{display: block;
margin: auto;}
    .carousel-inner {

        box-shadow: unset!important;}
    .Blog1 .carousel {
    margin-bottom: 0;
    padding: 0 40px 0px 40px;
}
    .Blog1 .carousel-control {
    top: 106%;
    width: 4%;
    font-size: 35px;
    color: #333;
    height: 0;
}
 .slick-carousel {
  margin: 0 auto;
  width: auro;
}

/* The width of each slide */
.slick-slide {
  width: 350px;
}

/* Color of the arrows */
.slick-next::before, .slick-prev::before {
  color: blue;
}
.slick-slide img{
width:50%;}
.slick-carousel{
    position: relative;
   
    display: block;
  
  
}

.border-brandslider {
  border: 2px solid #ecc165;
  padding: 10px 25px;
  border-radius: 25px;
  background-color: white;
}

#jcl-demo .carousel-b > ul > li > a > img {
  width: 100px !important;
  height: 100px !important;
  margin: 10px 40px !important
  
}
.carousel-b{
width:auto!important}
@media(max-width:992px){
.Blog1{padding-top:0px!important;}
.border-brandslider {

  margin-bottom: 15px;
}
}
  </style>
</asp:Content>
		
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="col-md-12 noPad part1">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </section>
    <section class="col-md-12 noPad part2">
         <%--<Image:MenuMultiColum runat="server" ID="MenuMultiColum" PublicId="5" HaveParent="false" RepeatCount="4" />--%>
		  <Info:Info runat="server" ID="Info3" PublicId="24" />
    </section>
    <section class="col-md-12 noPad part3">
        <div class="col-md-5 col-md-offset-1">
            <div class="col-md-12 panel panel-default noPad">
                <div class="panel-heading">
                    <h3>فیلم آموزشی دامپروری</h3>
                </div>
                <div class="panel-body film-h">
                    <Info:Info runat="server" ID="Info" PublicId="3" />
                </div>
            </div>
        </div>
        <div class="col-md-5">
            <div class="col-md-12 panel panel-default noPad">
                <div class="panel-heading">
                    <h3>مقالات دامپروری</h3>
                </div>
                <div class="panel-body film-h">
                    <%--<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                        <ItemTemplate>
                            <div class="news1 col-md-12 col-sm-12 col-xs-12 noPad">
                                <asp:HyperLink runat="server" ID="Url" CssClass="link-news1">
                                    <div class="news-img col-md-2 col-xs-2 col-sm-1 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                                        <asp:Image ID="Image1" runat="server" CssClass="img-responsive img-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%#"~/Upload/News/Small/"+ Eval("Image") %>' AlternateText="تصویر خبر "></asp:Image>
                                    </div>
                                    <div class="news-content col-md-10 col-xs-10 col-sm-9">
                                        <h4>
                                            <asp:Label runat="server" ClientIDMode="Static" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                        </h4>
                                        <div class="post-text">
                                            <p class="descnews">
                                                <asp:Label runat="server" ClientIDMode="Static" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                                            </p>
                                        </div>
                                    </div>
                                </asp:HyperLink>
                                <div class="Spliter col-md-12 col-sm-12 col-xs-12"></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>--%>
                    <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                        <ItemTemplate>
                            <div class="post-main col-md-12 col-sm-12 col-xs-12 noPad">
                                <asp:HyperLink runat="server" ID="Url" CssClass="link-post">
                                    <div class="news-img col-md-2 col-xs-2 col-sm-2 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                                        <asp:Image ID="Image1" CssClass="img-responsive img-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%#"~/Upload/BlogPosts/Small/"+ Eval("Image") %>' AlternateText="تصویر پست "></asp:Image>
                                    </div>
                                    <div class="news-content col-md-10 col-xs-10 col-sm-9">
                                        <div class="post-title">
                                            <h4>
                                                <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                            </h4>
                                        </div>
                                        <div class="post-text">
                                            <p class="descnews">
                                                <asp:Label runat="server" ClientIDMode="Static" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                                            </p>
                                        </div>
                                    </div>
                                </asp:HyperLink>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>
	<div class="col-lg-12 col-md-12 col-sm-12 col-xs-12" style="   width: 100%;
    height: 39px;
    background-image: url(/Themes/Temp110/images/navar_talaiy3.png);
    background-repeat: no-repeat;
    background-size: 100% auto;

    left: 0;
    right: 0;
  "></div>
 <div class="Blog1  col-lg-12" id="foot1" style="
border-radius: 5px;
padding-bottom: 10px;
padding-top: 12px;

">
    

            <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 border-brandslider">
                <BrandsSlider:BrandsSlider runat="server" ID="BrandsSlider" PublicId="3" />
     
  <div class="slick-carousel" style="dispaly:none">
<asp:Repeater ID="rpImageSmall"  runat="server" visible="false">
<ItemTemplate>
    
 
    <div>       
   <asp:HyperLink ID="HyperLink2"  runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
      <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' >
      </asp:Image>
	
	 
	  
   </asp:HyperLink>

</div>

</ItemTemplate>

</asp:Repeater>
         
  
   </div>
    
           
                </div>

</div>
    <div class="col-md-12  noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(window).load(function () {
            $('#slider').nivoSlider();

        });
        $(document).ready(function () {

            $('.slick-carousel').slick({

                autoplaySpeed: 1000,
                speed: 1000,
                slidesToShow: 6,
                slidesToScroll: 1,
                infinite: false,
                arrows: true,
                pauseOnHover: true,

                responsive: [
                    {
                        breakpoint: 1024,
                        settings: {
                            slidesToShow: 5,
                            slidesToScroll: 5,
                        }
                    },
                    {
                        breakpoint: 600,
                        settings: {
                            slidesToShow: 3,
                            slidesToScroll: 3
                        }
                    },
                    {
                        breakpoint: 480,
                        settings: {
                            slidesToShow: 2,
                            slidesToScroll: 2
                        }
                    }

                ]


            });
        });
    </script>
</asp:Content>
