<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithDescription_swiper.ascx.cs" Inherits="Module_ImageWithDescription_swiper" %>

<%--ماژول نمایش تصویر است--%>
<div class="slider-container0">
    <!-- Slider main container -->
    <div class="swiper">
        <!-- Additional required wrapper -->
        <div class="swiper-wrapper">
            <asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
                <ItemTemplate>
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress") %>'>
                        <div class="swiper-slide">
                            <asp:Image ID="Image1" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' class='<%#Cssclass %>'></asp:Image>
                        </div>
                    </asp:HyperLink>
                </ItemTemplate>
            </asp:Repeater>


        </div>
        <!-- If we need pagination -->
        <div class="swiper-pagination"></div>

        <!-- If we need navigation buttons -->
        <div class="swiper-button-prev"></div>
        <div class="swiper-button-next"></div>
    </div>
</div>
<script>
    const swiper = new Swiper('.swiper', {
        // Optional parameters
        direction: 'horizontal',
        loop: true,

        // Navigation arrows
        navigation: {
            nextEl: '.swiper-button-next',
            prevEl: '.swiper-button-prev',
        }
    });
</script>


