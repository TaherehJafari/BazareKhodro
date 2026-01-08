


<%@ Page Title="" Language="C#" MasterPageFile="~/Temp227Master.master" AutoEventWireup="true" CodeFile="Temp227Index.aspx.cs" Inherits="Temp227Index" %>

<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitl.ascx" TagPrefix="Box" TagName="ImageSmallTitl" %>
<%@ Register Src="~/Module/ImageSmallTitle.ascx" TagPrefix="Box" TagName="ImageSmallTitle" %>
<%@ Register Src="~/Module/FilmsWithowlCarousel.ascx" TagPrefix="Box" TagName="FilmsWithowlCarousel" %>
<%@ Register Src="~/Module/ImageWithDescription.ascx" TagPrefix="Imagedes" TagName="ImageWithDescription" %>
<%@ Register Src="~/Module/ContactUs.ascx" TagPrefix="BlogPostSlider" TagName="ContactUs" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/SliderFullPage.ascx" TagPrefix="BlogPostSlider" TagName="SliderFullPage" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
  
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder4" runat="Server">
   
   <BlogPostSlider:SliderFullPage runat="server" id="SliderFullPage"  PublicId="1"/>
  
 </asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

  

    <Info:Info runat="server" ID="Info1" PublicId="3" />
    <%--متن صفحه اصلی --%>
    <div class="vc_row-full-width vc_clearfix"></div>
    <Info:Info runat="server" ID="Info4" PublicId="8" />
      <%--متن صفحه اصلی 1 --%>


    <div class="vc_row-full-width vc_clearfix"></div>


    <div data-vc-full-width="true" data-vc-full-width-init="false" data-vc-stretch-content="true"
        class="vc_row wpb_row vc_row-fluid wpb_animate_when_almost_visible wpb_fadeInUp fadeInUp vc_column-gap-10 vc_row-no-padding nopad">

        <Imagedes:ImageWithDescription runat="server" PublicId="3" ID="ImageWithDescription"
            div1class="wpb_column vc_column_container vc_col-sm-3"
            div2class="vc_column-inner"
            div3class="wpb_wrapper"
            TagaClass="marvelous-link noHover"
            figureclass="marvelous-hover effect-hover effect-sarah ratio34   marvelous_custom_class_85ff56b96b107f"
            figcaption1class="effect-caption"
            figcaption2class="effect-heading"
            divDescriptionClass="effect-description"
            pDescriptionClass="description" />


    </div>
    <div class="vc_row-full-width vc_clearfix"></div>


    <div class="vc_row-full-width vc_clearfix"></div>
    <Info:Info runat="server" ID="Info5" PublicId="23" />

    <div class="vc_row-full-width vc_clearfix"></div>

    <div data-vc-full-width="true" data-vc-full-width-init="false" class="vc_custom_1589858689444 nopad">
        <div class="container">
            <div
                class="vc_row wpb_row vc_row-fluid  wpb_animate_when_almost_visible wpb_fadeInUp fadeInUp vc_row-has-fill">
                <div class="wpb_column vc_column_container vc_col-sm-12">
                    <div class="vc_column-inner ">
                        <div class="wpb_wrapper">
                            <div data-color="#ffffff" class="gt3_custom_text"
                                style="color: #0f7ec2; font-family: Montserrat; font-weight: 700; font-style: normal; font-size: 46px; line-height: 140%;">
                                <h2 style="text-align: center;">OUR VALUED CLIENTS</h2>
                            </div>
                            <div
                                class="vc_separator wpb_content_element vc_separator_align_center vc_sep_width_10 vc_sep_border_width_10 vc_sep_pos_align_center vc_separator_no_text vc_custom_1564530681193  vc_custom_1564530681193">
                                <span class="vc_sep_holder vc_sep_holder_l"><span style="border-color: #0f7ec2;"
                                    class="vc_sep_line"></span></span><span class="vc_sep_holder vc_sep_holder_r"><span
                                        style="border-color: #0f7ec2;" class="vc_sep_line"></span></span>
                            </div>
                            <div class="wpb_text_column wpb_content_element ">
                                <div class="wpb_wrapper">
                                    <p style="text-align: center;"></p>
                                    <div class="smls-main-logo-outer-180221862 smls-main-logo-wrapper">
                                        <div class="smls-grid-container-template-1 smls-grid smls-grid-column-6 smls-tablet-column-2 smls-mobile-column-1  smls-hover-type-1 clearfix">

                                            <Image:Image runat="server" ID="Image" PublicId="17" Cssclass="smls-grid-image-wrap  main-div-1 smls-grid-pad-container" />

                                        </div>

                                    </div>
                                    <style>
                                        .smls-main-logo-outer-180221862.smls-main-logo-wrapper {
                                            width: 100%;
                                            margin: 0 auto;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-1 .smls-grid-each-item:before,
                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-1 .smls-grid-image-wrap:before,
                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-2 .smls-grid-each-item:before,
                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-2 .smls-grid-image-wrap:before {
                                            border-left: 1px solid #e9e9e9;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-1 .smls-grid-each-item:after,
                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-1 .smls-grid-image-wrap:after,
                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-2 .smls-grid-each-item:after,
                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-2 .smls-grid-image-wrap:after {
                                            border-bottom: 1px solid #e9e9e9;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-grid-container-template-2 {
                                            border: 1px solid #e9e9e9;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-pager-template-2.owl-theme .owl-dots .owl-dot span:before {
                                            background-color: #0d98dc;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-pager-template-2.owl-theme .owl-dots .owl-dot span {
                                            background: #7c7c7c;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-1.owl-theme .owl-controls .owl-nav [class*=owl-]:hover {
                                            background-color: rgba(71, 71, 71, 0.7);
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-1.owl-theme .owl-controls .owl-nav [class*=owl-] {
                                            background-color: #474747;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-2.owl-theme .owl-controls .owl-nav [class*=owl-] {
                                            background-color: #474747;
                                        }

                                            .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-2.owl-theme .owl-controls .owl-nav [class*=owl-]:hover {
                                                background-color: rgba(71, 71, 71, 0.7);
                                            }

                                        .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-3.owl-theme .owl-controls .owl-nav [class*=owl-] {
                                            border: 2px solid #474747;
                                        }

                                            .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-3.owl-theme .owl-controls .owl-nav [class*=owl-]:before {
                                                background-color: rgba(71, 71, 71, 0.7);
                                            }

                                            .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-3.owl-theme .owl-controls .owl-nav [class*=owl-]:hover {
                                                border-color: rgba(71, 71, 71, 0.7);
                                            }

                                        .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-4.owl-theme .owl-controls .owl-nav [class*=owl-] {
                                            border: 2px solid #474747;
                                            color: #474747;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-4.owl-carousel .owl-controls .owl-nav [class*=owl-]:hover {
                                            background-color: rgba(71, 71, 71, 0.7);
                                            color: #333333;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-arrow-type-5.owl-theme .owl-controls .owl-nav [class*=owl-] {
                                            background-color: #474747;
                                        }

                                        .smls-main-logo-outer-180221862 .smls-carousel-template-2.owl-carousel .smls-carousel-four-items {
                                            border: 1px solid #eee;
                                        }
                                    </style>
                                    <p></p>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="vc_row-full-width vc_clearfix"></div>

    <div data-vc-full-width="true" data-vc-full-width-init="false" data-vc-stretch-content="true"
        class="vc_row wpb_row vc_row-fluid vc_custom_1484731748576 vc_row-o-equal-height vc_row-o-content-middle vc_row-flex nopad">
        <div
            class="wpb_animate_when_almost_visible wpb_fadeInUp fadeInUp wpb_column vc_column_container vc_col-sm-6 vc_col-has-fill">
            <div class="vc_column-inner vc_custom_1564524406002">
                <div class="wpb_wrapper">
                    <div class="vc_row wpb_row vc_inner vc_row-fluid">
                        <div class="wpb_column vc_column_container vc_col-sm-3 vc_hidden-md vc_hidden-sm vc_hidden-xs">
                            <div class="vc_column-inner ">
                                <div class="wpb_wrapper"></div>
                            </div>
                        </div>
                        <div class="wpb_column vc_column_container vc_col-sm-12 vc_col-lg-9 vc_col-md-12">
                            <div class="vc_column-inner ">
                                <div class="wpb_wrapper">
                                    <div class="wpb_text_column wpb_content_element ">
                                        <div class="wpb_wrapper">
                                            <h2><span style="color: #ffffff;">GET IN TOUCH.</span></h2>

                                        </div>
                                    </div>


                                    <div class="vc_empty_space" style="height: 25px">
                                        <span
                                            class="vc_empty_space_inner"></span>
                                    </div>
                                    <BlogPostSlider:ContactUs runat="server" ID="ContactUs" />

                                    <div class="vc_empty_space" style="height: 75px">
                                        <span
                                            class="vc_empty_space_inner"></span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div
            class="wpb_animate_when_almost_visible wpb_fadeInDown fadeInDown wpb_column vc_column_container vc_col-sm-6 vc_col-has-fill">
            <div class="vc_column-inner vc_custom_1564537666904">
                <div class="wpb_wrapper">
                    <div class="vc_row wpb_row vc_inner vc_row-fluid vc_custom_1485416907818">
                        <div class="wpb_column vc_column_container vc_col-sm-12 vc_col-lg-10">
                            <Info:Info runat="server" ID="Info7" PublicId="55" />
                        </div>
                        <div class="wpb_column vc_column_container vc_col-sm-2 vc_hidden-md vc_hidden-sm vc_hidden-xs">
                            <div class="vc_column-inner ">
                                <div class="wpb_wrapper"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="vc_row-full-width vc_clearfix"></div>
   
</asp:Content>
