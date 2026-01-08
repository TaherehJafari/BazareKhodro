<%@ Page Title="" Language="C#" MasterPageFile="~/Temp191Master.master" AutoEventWireup="true" CodeFile="Temp191Index.aspx.cs" Inherits="Temp191Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/News_WithoutDate.ascx" TagPrefix="News_WithoutDate" TagName="News_WithoutDate" %>
<%@ Register Src="~/Module/FilmsOnlinePlay.ascx" TagPrefix="Image" TagName="FilmsOnlinePlay" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>






<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 
    <div class="col-md-12 col-sm-12 col-xs-12 bg-black color-gray" style="padding: 0px !important;">
	
        <div class="col-md-12 col-sm-12 col-xs-12 noPad" >
		<div class="slider-home" style="margin-top: -7%;padding: 0px!important;">
                <div class="slider-wrapper theme-default" >
                    <div id="slider" class="nivoSlider sld">
                        <Image:Image runat="server" ID="Image1" PublicId="1" />
                    </div>
                </div>
            </div>
           
            <div class="col-md-12 col-sm-12 col-xs-12">
                <div class="col-md-12 col-sm-12 col-xs-12" style="background: linear-gradient(#242424,#020202); ">
                    <asp:Repeater ID="rpImage" runat="server">
                        <ItemTemplate>
                            <div class="col-md-2 col-sm-2 col-xs-6">
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                                    <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive-block1"></asp:Image>
                                    <%-- <span class="text-img">
                                        <%#Eval("Title")%>
                                    </span>--%>
                                </asp:HyperLink>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-4 col-sm-4 col-xs-12 mb-15  mt-10">
                <strong class="trainers">مربیان ما</strong>
                <asp:Repeater ID="rpImage1" runat="server">
                    <ItemTemplate>
                        <div class="col-md-4 col-sm-4 col-xs-4 pdrl-5">
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>' CssClass="link-trainers">
                                <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' class="img-responsive-block2"></asp:Image>
                                <span class="text-img">
                                    <%#Eval("Title")%>
                                </span>
                            </asp:HyperLink>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 news-mainpage mb-15 mt-10">
                <strong>آخرین اخبار</strong>
                <News_WithoutDate:News_WithoutDate runat="server" ID="News_WithoutDate" Top="3" />
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 mb-15  mt-10">
                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <hr />
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-8 col-sm-8 col-xs-12 film-mainpage mb-15">
                <Box:Box runat="server" ID="Box" PlaceId="3" />
              </div> 
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 mb-15  mt-10">
                <strong class="trainers">کلاس های ما</strong>
                 <Info:Info runat="server" ID="Info1" PublicId="8" />
            </div>
        </div>





        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
        </div>

    </div>
   <!-- <script type="text/javascript">
        $(document).ready(function () { $(".film-mainpage .film-h .filmOnline").responsiveEqualHeightGrid() });
    </script>  -->
	
    <script>(new WOW).init();</script>
    <script>
        $(window).load(function () {
            if ($('.sld img').length > 0) {
                $('.sld').nivoSlider();
            }
        });
    </script>



</asp:Content>