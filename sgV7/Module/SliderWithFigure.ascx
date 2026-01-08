<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SliderWithFigure.ascx.cs" Inherits="Module_SliderWithFigure" %>

<%--ماژول نمایش تصویر است--%>
<div class="slider" data-touch-scroll="true">
    <div class="splide">
        <div class="splide__track">
            <ul class="splide__list">
                <asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
                    <ItemTemplate>
                        <li class="splide__slide">
                            <figure>
                                 <img src='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("../Upload/Image/Large/"+ Eval("Image")) %>' style="aspect-ratio: 1680 / 1120;" alt="" loading="lazy" width="1680" height="1120">
                            </figure>
                        </li>

                    </ItemTemplate>
                </asp:Repeater>
            </ul>
        </div>
    </div>
</div>
<div class="slider-navigation">
   <div id="divnavigation" runat="server" visible="false">
    <div class="slider-nav">
        <button type="button" class="btn-prev" aria-label="Previous image">
            <span aria-hidden="true" style="--icon-width: 22; --icon-width-px: 22px;">
                <svg data-name="Gruppe 5645" xmlns="http://www.w3.org/2000/svg" width="22" height="11" viewbox="0 0 21.865 10.822">
                    <path data-name="Pfad 13180" d="M21.865 6.112v-1.3H5.579L9.456 0a4.452 4.452 0 0 0-1.362.219C5.42 1.906 2.77 3.632 0 5.419c2.769 1.787 5.42 3.515 8.1 5.2a4.221 4.221 0 0 0 1.348.2l-3.8-4.71z"></path>
                </svg>
            </span>
        </button>
        <button type="button" class="btn-next" aria-label="Next image">
            <span aria-hidden="true" style="--icon-width: 22; --icon-width-px: 22px;">
                <svg data-name="Gruppe 5644" xmlns="http://www.w3.org/2000/svg" width="22" height="11" viewbox="0 0 21.865 10.822">
                    <path data-name="Pfad 13180" d="M0 6.112v-1.3h16.286L12.409 0a4.452 4.452 0 0 1 1.362.219c2.674 1.687 5.324 3.413 8.094 5.2-2.769 1.787-5.42 3.515-8.1 5.2a4.22 4.22 0 0 1-1.348.2l3.8-4.71z"></path>
                </svg>
            </span>
        </button>
    </div>
       </div>
    <ul class="slider-pages">
        <asp:Repeater ID="rpCounter" runat="server" >
            <ItemTemplate>
                <li>
                    <button type="button" class="btn-slide-page" ></button> 
                </li>
            </ItemTemplate>
        </asp:Repeater>

    </ul>
</div>


