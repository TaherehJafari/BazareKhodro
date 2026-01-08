<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SliderWithDescription.ascx.cs" Inherits="Module_SliderWithDescription" %>

<div class="slider-container">
    <div class="slider-items">
        <asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
            <ItemTemplate>
                <div id="divstart" runat="server" class="slide active">
                    <div class="slide-background">
                        <span class="tiles-container" data-bg='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("/Upload/Image/Large/"+ Eval("Image")) %>'>

                        </span>
                    </div>

                    <div class="slide-description">
                        <%#Eval("Description")%>
                    </div>
                </div>






            </ItemTemplate>
        </asp:Repeater>
      <%--  <div class="slide active">
            <div class="slide-background">
                <span class="tiles-container" data-bg="Themes/Temp230/assets/images/main_page/slide2-0.jpg"
                    style="background-image: url(Themes/Temp230/assets/images/main_page/slide2-0.jpg);"></span>
            </div>

            <div class="slide-description">
                <h1 class="slide-description-header" data-text="به وبسایت ما خوش آمدید"></h1>
                <p class="slide-description-text"
                    data-text="امیدواریم بتونیم تجربه ی خوبی برای شما رقم بزنیم">
                </p>
            </div>
        </div>

        <div class="slide">
            <div class="slide-background">
                <span class="tiles-container" data-bg="Themes/Temp230/assets/images/main_page/slide5-scaled.jpg"
                    style="background-image: url(Themes/Temp230/assets/images/main_page/slide5-scaled.jpg);"></span>
            </div>

            <div class="slide-description">
                <h1 class="slide-description-header" data-text="به وبسایت ما خوش آمدید"></h1>
                <p class="slide-description-text"
                    data-text="امیدواریم بتونیم تجربه ی خوبی برای شما رقم بزنیم">
                </p>
            </div>
        </div>--%>
    </div>

    <div class="slider-buttons">
        <div class="slider-next">
            <span>
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 512" id="IconChangeColor"
                    height="50" width="50">
                    <!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. -->
                    <path
                        d="M64 448c-8.188 0-16.38-3.125-22.62-9.375c-12.5-12.5-12.5-32.75 0-45.25L178.8 256L41.38 118.6c-12.5-12.5-12.5-32.75 0-45.25s32.75-12.5 45.25 0l160 160c12.5 12.5 12.5 32.75 0 45.25l-160 160C80.38 444.9 72.19 448 64 448z"
                        id="mainIconPathAttribute">
                    </path>
                </svg>
            </span>
        </div>

        <div class="slider-prev">
            <span>
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 512" id="IconChangeColor"
                    height="50" width="50">
                    <!--! Font Awesome Free 6.1.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free (Icons: CC BY 4.0, Fonts: SIL OFL 1.1, Code: MIT License) Copyright 2022 Fonticons, Inc. -->
                    <path
                        d="M192 448c-8.188 0-16.38-3.125-22.62-9.375l-160-160c-12.5-12.5-12.5-32.75 0-45.25l160-160c12.5-12.5 32.75-12.5 45.25 0s12.5 32.75 0 45.25L77.25 256l137.4 137.4c12.5 12.5 12.5 32.75 0 45.25C208.4 444.9 200.2 448 192 448z"
                        id="mainIconPathAttribute">
                    </path>
                </svg>
            </span>
        </div>
    </div>
</div>




