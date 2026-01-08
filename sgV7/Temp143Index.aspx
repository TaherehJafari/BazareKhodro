<%@ Page Title="" Language="C#" MasterPageFile="~/Temp143Master.master" AutoEventWireup="true" CodeFile="Temp143Index.aspx.cs" Inherits="Temp143Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <%-- <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/meyer-reset/2.0/reset.min.css"/>--%>
    <link href="Themes/Temp143/scripts/canvas/style.css" rel="stylesheet" />
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad paralax-me">
        <%--<section class="canvas-wrap">
            <div class="canvas-content">
                <Info:Info runat="server" ID="Info" PublicId="3" />
            </div>
            <div id="canvas" class="gradient"></div>
           
        </section>--%>
        <div id="parallax">
            <div class="layer" data-depth="0.6">
                <div class="some-space">
                    <h1><Info:Info runat="server" ID="Info" PublicId="3" /></h1>
                </div>
            </div>
            <div class="layer" data-depth="0.4">
                <div id="particles-js"></div>
            </div>
            <div class="layer" data-depth="0.3">
                <div class="some-more-space">
                    <a href="http://romax-tech.com/ListProduct/95" target="_blank">اطلاعات بیشتر
                    </a>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <Box:Box runat="server" ID="Box" PlaceId="3" ColumCount="6" ColumCss="2" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-4 col-sm-4 col-xs-12 pdr-0 img-responsive-index">
            <%-- <img src="Themes/Temp143/images/pic2.jpg"  />
            <img src="Themes/Temp143/images/pic3.jpg"  />--%>
            <Image:Image runat="server" ID="Image" PublicId="3" />
        </div>
        <div class="col-md-8 col-sm-8 col-xs-12 noPad img-responsive-index">
            <%-- <img src="Themes/Temp143/images/pic1.jpg" />--%>
            <Image:Image runat="server" ID="Image1" PublicId="17" />
        </div>
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <%--<script src='<%= ResolveUrl("Themes/Temp143/scripts/canvas/three.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp143/scripts/canvas/projector.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp143/scripts/canvas/canvas-renderer.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp143/scripts/canvas/3d-lines-animation.js")%>' type="text/javascript"></script>--%>


    <script src='<%= ResolveUrl("Themes/Temp143/scripts/canvas/particles.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp143/scripts/canvas/jquery.parallax.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Temp143/scripts/canvas/index.js")%>' type="text/javascript"></script>




    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

