<%@ Page Title="" Language="C#" MasterPageFile="~/Temp141Master.master"  AutoEventWireup="true" CodeFile="Temp141Index.aspx.cs" Inherits="Temp141Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 slider-home noPad">
        <div class="slider-wrapper theme-default">
            <div id="slider" class="nivoSlider">
                <Image:Image runat="server" ID="Image" PublicId="1" />
            </div>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 main-txt">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-blue">
        <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12">
            <asp:Repeater ID="rpImage" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-3 col-xs-6 hover08">
                        <figure>
                            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                                <asp:Image ID="Image1"  runat="server" CssClass="block-img" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                                <p class="img-txt">
                                    <%#Eval("Title")%>
                                </p>
                            </asp:HyperLink>
                        </figure>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="col-md-10 col-md-offset-1 col-sm-12 col-xs-12 pd-30">
       <%-- <div class="col-md-6 col-sm-12 col-xs-12">
            <div class="col-md-12 col-sm-12 col-xs-12">
                <img src="Themes/Temp141/images/post.jpg" class="img-responsive" />
            </div>
             <div class="col-md-12 col-sm-12 col-xs-12">
                 <p>این یک متن تست است</p>
            </div>
        </div>
        <div class="col-md-6 col-sm-12 col-xs-12">
             <div class="col-md-12 col-sm-12 col-xs-12">
                <img src="Themes/Temp141/images/post.jpg" class="img-responsive"  />
            </div>
             <div class="col-md-12 col-sm-12 col-xs-12">
                 <p>این یک متن تست است</p>
            </div>
        </div>--%>
        <Info:Info runat="server" ID="Info1" PublicId="8" />
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
     <script type="text/javascript">
         $(window).load(function () {
             if ($('#slider img').length > 0) {
                 $('#slider').nivoSlider();
             }
         });
    </script>
    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

