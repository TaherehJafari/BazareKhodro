<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BannerFulWith.ascx.cs" Inherits="Module_BannerFulWith" %>


<link href="../Themes/Public/BannerFullWith/demoStyleSheet.css" rel="stylesheet" />

<script src="../Themes/Public/BannerFullWith/jquery.js"></script>

<script src="../Themes/Public/BannerFullWith/fadeSlideShow.js"></script>

<script type="text/javascript">
    jQuery(document).ready(function () {
        jQuery('.slideshow').fadeSlideShow();
    });
</script>

<ul id="slideshow" class="slideshow">
    <asp:Repeater ID="rptBanner" runat="server">
        <ItemTemplate>
            <li>
                <asp:HyperLink ID="HyperLink1" NavigateUrl='<%#Eval("Adress").ToString() %>' runat="server">
                    <asp:Image ID="img" ImageUrl='<%#"~/Upload/Image/Large/"+ Eval("Image") %>' AlternateText='<%#Eval("Title") %>' Style="width: 100%; height: 100%;" runat="server" />
                </asp:HyperLink>

            </li>
        </ItemTemplate>
    </asp:Repeater>
</ul>
