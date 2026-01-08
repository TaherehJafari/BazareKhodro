<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SiteMap.aspx.cs" Inherits="SiteMap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--    <script src='<%= ResolveUrl("Themes/Public/SiteMap/js/jquery.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/SiteMap/js/main.js")%>' type="text/javascript"></script>--%>

    <script type="text/javascript">
        $(document).ready(function () {

            $(".sitemap ul:first").addClass("tree");

            $(".sitemap li").find("ul").before('<div class="expander"></div>');
        });

    </script>
    <link href='<%=ResolveUrl("Themes/Public/Paging/SiteMap.css")%>' rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="SiteMap-pg container fullPage">
        <div class="sitemap col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-12 noPad">
                <h3 class="titr-pg"><%=Resources.Resource.SiteMap %></h3>
            </div>
            <div class="col-md-12 noPad">
                <asp:PlaceHolder ID="VMenu" runat="server"></asp:PlaceHolder>
            </div>
        </div>
    </div>
</asp:Content>
<%--<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder3" runat="Server">
     <div class="SiteMap-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="col-md-12 noPad">
                <h3 class="titr-pg">نقشه سایت</h3>
            </div>
            <div class="col-md-12 noPad">
                <asp:PlaceHolder ID="VMenuHolder3" runat="server"></asp:PlaceHolder>
            </div>
        </div>
    </div>
</asp:content>--%>
