<%@ Page Title="" Language="C#" MasterPageFile="~/Temp132Master.master" AutoEventWireup="true" CodeFile="Temp132Index.aspx.cs" Inherits="Temp132Index" %>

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

    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 mt-25">
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-2 col-sm-3 col-xs-6">
                    <div class="col-md-12 col-sm-12 noPad block1">
                        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                            <asp:Image ID="Image1" runat="server" CssClass="block-img" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                            <div class="title">
                                <%#Eval("Title")%>
                            </div>
                        </asp:HyperLink>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <Info:Info runat="server" ID="Info" PublicId="23" />
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 product-main">
        <Box:Box runat="server" ID="Box" PlaceId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 callout noPad">
        <h2>
            <Info:Info runat="server" ID="Info2" PublicId="3" />
        </h2>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 mtb-25">
         <Info:Info runat="server" ID="Info1" PublicId="8" />    
          <%--
            <div class="col-md-12 col-sm-12 col-xs-12">
            <div class="col-md-4 col-sm-4 col-xs-12 dist">
                <div class="block2 box-sh">
                    <div class="col-md-6">
                        <h3><a href="#">بابک جهانبخش</a></h3>
                        <p>به زودی</p>
                    </div>
                    <div class="col-md-6 pd-4">
                        <img src="Themes/Temp132/images/Babak-Jahanbakhsh.jpg" class="img-block2" />
                    </div>
                </div>
            </div>
            <div class="col-md-8 col-sm-8 col-xs-12 dist">
                <a href="#" class="box-sh">
                    <img src="Themes/Temp132/images/pix.jpg" class="img-block3" />
                </a>
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12">
            <div class="col-md-4 col-sm-4 col-xs-12 dist">
                <div class="block2 box-sh">
                    <div class="col-md-6">
                        <h3><a href="#">بابک جهانبخش</a></h3>
                        <p>به زودی</p>
                    </div>
                    <div class="col-md-6 pd-4">
                        <img src="Themes/Temp132/images/Babak-Jahanbakhsh.jpg" class="img-block2" />
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 dist">
                <div class="block2 box-sh">
                    <div class="col-md-6">
                        <h3><a href="#">بابک جهانبخش</a></h3>
                        <p>به زودی</p>
                    </div>
                    <div class="col-md-6 pd-4">
                        <img src="Themes/Temp132/images/Babak-Jahanbakhsh.jpg" class="img-block2" />
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 dist">
                <div class="block2 box-sh">
                    <div class="col-md-6">
                        <h3><a href="#">بابک جهانبخش</a></h3>
                        <p>به زودی</p>
                    </div>
                    <div class="col-md-6 pd-4">
                        <img src="Themes/Temp132/images/Babak-Jahanbakhsh.jpg" class="img-block2" />
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12">
            <div class="col-md-8 col-sm-8 col-xs-12 dist">
                <a href="#" class="box-sh">
                    <img src="Themes/Temp132/images/pix.jpg" class="img-block3" />
                </a>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12 dist">
                <div class="block2 box-sh">
                    <div class="col-md-6">
                        <h3><a href="#">بابک جهانبخش</a></h3>
                        <p>به زودی</p>
                    </div>
                    <div class="col-md-6 pd-4">
                        <img src="Themes/Temp132/images/Babak-Jahanbakhsh.jpg" class="img-block2" />
                    </div>
                </div>
            </div>
        </div>--%>
    </div>



    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>

    <script type="text/javascript">
        $(window).load(function () { $("#slider").nivoSlider() });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

