<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithCarouselbtn.ascx.cs" Inherits="Module_ImageWithCarouselbtn" %>

<%--ماژول نمایش تصویر است--%>
<%--<div class="owl-1-product owl-carousel">
<asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
    <ItemTemplate>
        <div class="item">
            <div class="pattern-cont">
                <img src="../Themes/Temp226/assets/product-images/pattern-copy-4.png" alt="">

              
                <button class="btnnext" type="button">
                    <span>
                        <svg xmlns='http://www.w3.org/2000/svg'
                            viewBox='0 0 256 512' id='IconChangeColor' height='40' width='40'
                            style='fill: white;'>
                            <!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. -->
                            <path
                                d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z'
                                id='mainIconPathAttribute'>
                            </path>
                        </svg></span></button>
            </div>
            <div class="product-img-container">
             <asp:Image ID="Image2" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' ></asp:Image>
            </div>
            <div class="nav-prev-cont">
                <button class="btnprev" type="button">
                    <span>
                        <svg xmlns='http://www.w3.org/2000/svg'
                            viewBox='0 0 256 512' id='IconChangeColor' height='40'
                            width='40'>
                            <!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. -->
                            <path
                                d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z'
                                id='mainIconPathAttribute'>
                            </path>
                        </svg></span></button>
            </div>
        </div>
        
    </ItemTemplate>
</asp:Repeater>
      </div>--%>

<div class="owl-1-product owl-carousel">
    <asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
        <ItemTemplate>
            <div class="item">
                <div class="pattern-cont">
                    <img src="/Themes/Temp226/assets/product-images/pattern-copy-4.png" alt="">
                    <button class="btnnext" type="button">
                        <span>
                            <svg xmlns='http://www.w3.org/2000/svg'
                                viewBox='0 0 256 512' id='IconChangeColor' height='40' width='40'
                                style='fill: white;'>
                                <!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. -->
                                <path
                                    d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z'
                                    id='mainIconPathAttribute'>
                                </path>
                            </svg></span></button>
                </div>
                <div class="product-img-container">
                   <asp:Image ID="Image2" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' ></asp:Image>
                </div>
                <div class="nav-prev-cont">
                    <button class="btnprev" type="button">
                        <span>
                            <svg xmlns='http://www.w3.org/2000/svg'
                                viewBox='0 0 256 512' id='IconChangeColor' height='40'
                                width='40'>
                                <!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. -->
                                <path
                                    d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z'
                                    id='mainIconPathAttribute'>
                                </path>
                            </svg></span></button>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

<div class="zoomin-product-imgs">
    <div>
        <button class="close-zoomin" type="button">⨉</button>
    </div>
    <div class="owl-4-product owl-carousel">
        <asp:Repeater ID="rpZoomImage" runat="server" >
            <ItemTemplate>
                <div class="item">
                    <asp:Image ID="Image2" runat="server" ToolTip=' <%#Eval("Title")%>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' ></asp:Image>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
<%--<div class="item">
            <img src="/Themes/Temp226/assets/product-images/reily.png" alt="">
        </div>--%>
<script>
        $(document).ready(function () {

            $(".owl-1-product").owlCarousel({
                rtl: true,
                loop: true,
                margin: 10,
                nav: false,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 1
                    },
                    1000: {
                        items: 1
                    }
                }
            });

            var owl = $('.owl-1-product');
            owl.owlCarousel();
            // Go to the next item
            $('.btnprev').click(function () {
                owl.trigger('next.owl.carousel');
            })
            // Go to the previous item
            $('.btnnext').click(function () {
                // With optional speed parameter
                // Parameters has to be in square bracket '[]'
                owl.trigger('prev.owl.carousel', [300]);
            })

            $(".owl-2-product").owlCarousel({
                rtl: true,
                loop: false,
                margin: 50,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 1
                    },
                    1000: {
                        items: 3
                    }
                }
            });

            $(".owl-2-product .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-2-product .owl-next span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z' id='mainIconPathAttribute'></path></svg>");

            $(".owl-3-product").owlCarousel({
                rtl: true,
                loop: false,
                margin: 40,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 1
                    },
                    1000: {
                        items: 4
                    }
                }
            });

            $(".owl-3-product .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-3-product .owl-next span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z' id='mainIconPathAttribute'></path></svg>");

            $(".owl-4-product").owlCarousel({
                rtl: true,
                loop: false,
                margin: 40,
                nav: true,
                responsive: {
                    0: {
                        items: 1
                    },
                    600: {
                        items: 1
                    },
                    1000: {
                        items: 1
                    }
                }
            });

            $(".owl-4-product .owl-prev span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z' id='mainIconPathAttribute'></path></svg>");
            $(".owl-4-product .owl-next span").html("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 256 512' id='IconChangeColor' height='45' width='45'><!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. --><path d='M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z' id='mainIconPathAttribute'></path></svg>");

            $(".product-img-container img").click(() => {
                $(".zoomin-product-imgs").css("display", "block");
                $("body").css("overflow", "hidden");
            })

            $(".close-zoomin").click(() => {
                $(".zoomin-product-imgs").css("display", "none");
                $("body").css("overflow", "auto");
            })
        });
    </script>