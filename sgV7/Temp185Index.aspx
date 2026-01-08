<%@ Page Title="" Language="C#" MasterPageFile="~/Temp185Master.master" AutoEventWireup="true" CodeFile="Temp185Index.aspx.cs" Inherits="Temp185Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Image" TagName="Box" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <%-- <script src='<%= ResolveUrl("Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <link href="Themes/slider/nivo-slider/css/nivo-slider.css" rel="stylesheet" />
    <link href="Themes/slider/nivo-slider/default/default.css" rel="stylesheet" />--%>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 category-top">
        <h3>دسته بندی برنامه ها</h3>
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="parent-img">
                    <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%#Eval("Adress")  %>' CssClass="block1 col-md-12 col-sm-12 col-xs-12">
                        <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        <span><%#Eval("Title")%>
                        </span>
                    </asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 bg-black text-center load" style="padding: 15px">
        <img src="Themes/Concert/images/loading1.gif" width="100" height="100" alt="loading" />
    </div>
    <div class=" col-md-9 col-sm-9 col-xs-12 mainConcert content">
        <Image:Box runat="server" ID="Box" PlaceId="3" />
    </div>
    <div class="col-md-3 col-sm-3 col-xs-12 pdl-0">
        <div class="div-adv">
             <Image:Image runat="server" ID="Image" PublicId="4" />
        </div>       
    </div>
    <div class=" col-md-12 col-sm-12 col-xs-12 noPad block2">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script>
        loader = function () { $(".load").show(), $(".content").hide(), $(window).load(function () { $(".load").hide(), $(".content").show() }) }, loader();
    </script>

    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

