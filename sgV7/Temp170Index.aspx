<%@ Page Title="" Language="C#" MasterPageFile="~/Temp170Master.master" AutoEventWireup="true" CodeFile="Temp170Index.aspx.cs" Inherits="Temp170Index" %>

<%@ Register Src="~/Module/ProductOffTimer1.ascx" TagName="ProductOffTimer1" TagPrefix="ProductOffTimer1" %>
<%@ Register Src="~/Module/Image.ascx" TagPrefix="Image" TagName="Image" %>
<%@ Register Src="~/Module/Info.ascx" TagPrefix="Info" TagName="Info" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Themes/ModuleCss/MenuSidebarResponsive.css" rel="stylesheet" />
    <script src='<%= ResolveUrl("Themes/Public/animate/js/wow.min.js")%>' type="text/javascript"></script>
    <script src='<%= ResolveUrl("Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-8 col-md-offset-2 col-sm-10 col-sm-offset-1 col-xs-12 noPad T-50">
        <asp:Repeater ID="rpImage" runat="server">
            <ItemTemplate>
                <div class="col-md-3 col-sm-3 col-xs-6">
                    <asp:HyperLink ID="HyperLink2" CssClass="img-link" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                        <asp:Image ID="Image1" runat="server" CssClass="block-img img-responsive" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>'></asp:Image>
                        <div class="title-img-link">
                            <%#Eval("Title")%>
                        </div>
                    </asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="col-md-8 col-md-offset-2 col-sm-10 col-sm-offset-1 col-xs-12 noPad">
        <Info:Info runat="server" ID="Info" PublicId="3" />
    </div>
    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
        <asp:Panel runat="server" ID="pnlTimer"></asp:Panel>
    </div>
    <script type="text/javascript">
        (new WOW).init();
    </script>
     <script type="text/javascript">
         $(document).ready(function () { $(".img-link").responsiveEqualHeightGrid() });
    </script>
</asp:Content>

