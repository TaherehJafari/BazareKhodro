<%@ Page Title="" Language="C#" MasterPageFile="~/Temp223Master.master" AutoEventWireup="true" CodeFile="Temp223Index.aspx.cs" Inherits="Temp223Index" %>

<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/ImageSmallTitle3.ascx" TagPrefix="ImageSmallTitle" TagName="ImageSmallTitle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .body .col-md-12.col-xs-12 {
            padding-left: 0px !important;
        }
        @media (min-width: 1024px) {
            .row {
                margin-left: 0px !important;
                margin-right: 0px !important;
            }
        }

        .col-xs-1, .col-sm-1, .col-md-1, .col-lg-1, .col-xs-2, .col-sm-2, .col-md-2, .col-lg-2, .col-xs-3, .col-sm-3, .col-md-3, .col-lg-3, .col-xs-4, .col-sm-4, .col-md-4, .col-lg-4, .col-xs-5, .col-sm-5, .col-md-5, .col-lg-5, .col-xs-6, .col-sm-6, .col-md-6, .col-lg-6, .col-xs-7, .col-sm-7, .col-md-7, .col-lg-7, .col-xs-8, .col-sm-8, .col-md-8, .col-lg-8, .col-xs-9, .col-sm-9, .col-md-9, .col-lg-9, .col-xs-10, .col-sm-10, .col-md-10, .col-lg-10, .col-xs-11, .col-sm-11, .col-md-11, .col-lg-11, .col-xs-12, .col-sm-12, .col-md-12, .col-lg-12 {
            position: relative;
            min-height: 1px;
            padding-left: 0px !important;
            padding-right: 0px !important;
        }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div style="width: 940px !important">
        <Box:Box runat="server" ID="Box1" PlaceId="3" />
        <div class="contact">
            <Info:Info runat="server" ID="Info2" PublicId="10" />
        </div>
        <div class="blog">
            <h4>From the Blog</h4>
            <Box:Box runat="server" ID="Box2" PlaceId="4" />
          <%--  <div>
                <img src="Themes/Temp223/images/carving-small.png" alt="Img">
                <span>April 16, 2023</span>
                <p>
                    CC's Carving
					
                </p>
                <a href="blog.html" class="more">Read More</a>
            </div>
            <div>
                <img src="Themes/Temp223/images/resort-small.png" alt="Img">
                <span>April 15, 2023</span>
                <p>
                    5 Star Resorts
					
                </p>
                <a href="blog.html" class="more">Read More</a>
            </div>--%>
        </div>
    </div>

</asp:Content>
