<%@ Page Title="" Language="C#" MasterPageFile="~/Temp174Master.master" AutoEventWireup="true" CodeFile="Temp174Index.aspx.cs" Inherits="Temp174Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-sm-12 col-xs-12 mtb-20 noPad">
        <Box:Box runat="server" ID="Box1" PlaceId="5" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad home-box">
        <Box:Box runat="server" ID="Box" PlaceId="3"/>
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <div class="col-md-4 col-sm-4 col-xs-12 pdr-0 img-responsive-index">
            <%-- <img src="Themes/Temp174/images/pic2.jpg"  />
            <img src="Themes/Temp174/images/pic3.jpg"  />--%>
            <Image:Image runat="server" ID="Image" PublicId="3" />
        </div>
        <div class="col-md-8 col-sm-8 col-xs-12 noPad img-responsive-index">
            <%-- <img src="Themes/Temp174/images/pic1.jpg" />--%>
            <Image:Image runat="server" ID="Image1" PublicId="17" />
        </div>
    </div>


    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>




    <script type="text/javascript">
        (new WOW).init();
    </script>

</asp:Content>

