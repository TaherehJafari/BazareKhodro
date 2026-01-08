<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Menu.aspx.cs" Inherits="Menu" %>

<%@ Register Src="~/Module/Box.ascx" TagPrefix="Box" TagName="Box" %>
<%@ Register Src="~/Module/Image.ascx" TagName="Image" TagPrefix="Image" %>
<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="uc1" TagName="CategoryWithSubCategory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/slider/nivo-slider/css/nivo-slider.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("Themes/slider/nivo-slider/default/default.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("Themes/Public/Paging/Menu.css")%>' rel="stylesheet" />
    <script src="Themes/Temp230/assets/scripts/jquery.min.js"></script>
    <script src="Themes/Temp230/assets/scripts/script.js"></script>
    <style>
      /*  .hideslider {
            margin-top: -100px !important;
            margin-bottom: 10px !important;
            display: none !important;
        }*/
            .btn-c {
        border-color: #8d8d8d;
        color: var(--base-color-off-black);
      }

      .self-logo {
        fill: var(--base-color-off-black) !important;
      }

      .site-title--header svg {
        width: 200px;
      }

      .site-title--header {
        --offset-top: none;
        --transform-y: none;
        --scale: none;
        position: static;
      }

      header.main > .inner {
        justify-content: space-between;
        align-items: center;
      }

      header.main .reserve-button {
        margin: 0;
      }

      header.main {
        background-color: white;
      }

      .burger:after,
      .burger:before {
        background-color: black;
      }

      .select-navi {
        color: black;
      }

      header.main .select-navi::after {
        background-image: url("data:image/svg+xml;charset=utf-8,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 4.827 3.121'%3E%3Cpath fill='%231a1a1a' d='M2.414 3.121 0 .707.707 0l1.707 1.706L4.121 0l.707.707z'/%3E%3C/svg%3E") !important;
      }

      header.main {
        padding: 0.7rem;
      }

      .mykonos,
      .bodrum {
        color: black;
      }

      .showSpaces .main {
        padding-bottom: 3.5rem;
      }

      @media only screen and (max-width: 700px) {
        header.main > .inner {
          padding-left: 0.7rem;
          padding-right: 0.7rem;
        }

        .site-title--header {
          position: fixed;
          left: calc(50%);
          transform: translateX(-50%);
          top: 7px;
        }
      }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolderHeader" runat="Server">
    <div class="site-title site-title--header">
                <a href="/" aria-label="">
                  <span class="svg-wrap  show-bsm">
                     
                    <img src="/Themes/Temp232/images/h-logo-b.png" alt="" class="black" style="display: block; width: 192px;">
                  </span>
                  <svg
                    class="hidden-bsm hidden"
                    id="Ebene_2"
                    xmlns="http://www.w3.org/2000/svg"
                    viewBox="0 0 149.11 232.17"
                  >
                    <defs>
                      <style>
                        .cls-1
                      </style>
                    </defs>
                    <g id="Ebene_1-2">
                      <path
                        id="final_Scorpion"
                        class="cls-1"
                        d="M76.04,75.58c-2.81-1.63-3.77-.05-3.47,1.9.18,1.23,1.63,1.87,2.73,1.2,1.18-.71,2.09-2.32.74-3.1ZM149.11,143.41c.06-1.04-.61-2-1.59-2.38-3.13-1.22-6.54-2.1-9.73-2.8-.51-.11-1.03-.13-1.54-.05-3.15.51-6.56,2.76-9.63,2.27-.77-.12-1.45-.58-1.86-1.24-2.87-4.63-8.67-5.63-13.31-7.7.37-1.84.46-3.76.12-5.61-1.88-6.93-6.54-14.31-13.04-17.65-1.12-.58-1.93-1.6-2.24-2.82-.37-1.47-1.6-2.5-2.7-3.56-.5-.48-.69-1.21-.47-1.87,1.95-5.93,8.3,2.72,12.38,3.38,4.31,1.6,8.87,1.7,13.19,3.27,2.31.49,4.41-.47,6.2-1.74,8.14,2.37,15.66-3.19,20.95-8.85,2.95-3.48.47-2.59-.06-2.47-1.15.26-5.28,4.43-9.22,4.27-4.38.88-8.86.27-12.7,2.84-2.77-.32-5.47-.82-8.2-.27-.88.18-1.79.02-2.55-.45-4.84-3.01-9.28-5.01-14.21-7.36-.49-.23-.89-.61-1.14-1.08-2.02-3.9-11.43-5.64-2.45-7.76l3.93-.68c7.84-1.08,14.1,6.24,23.82-.09,8.09-5.26,10.97-14.12,14.68-22.08,9.07-7.43,10.14-20.55,7.33-31.17-3.11-10.42-7.71-23.4-16.93-29.65-.64-.43-1.45.27-1.11.96,4.01,8.27,7.47,18.64,1.06,26.63-5.11,6.07-8.47,15.71-6.19,2.16.08-.48-.48-.81-.85-.5-8.34,6.93-5.81,20.27-1.21,29.06-1.32,5.02-6.19,8.5-8.24,13.66-.18.46-.69.66-1.12.49,0-.02,0-.05,0-.07-.08,0-.15-.02-.23-.04-.11-.06-.27-.13-.49-.22-.04-.03-.08-.05-.12-.08-1.12-.89-2.99-2.13-4.97-3-3.92-1.73-10.52.68-15.09-2.21-.81-.51-2-1.55-2.91-1.86-4.12-1.39-4.96,1.93-6.75,1.82,0,0-.01,0-.02,0-1.13-.5-2.16-1.14-3.01-1.96-.38-.37-1.02.02-1.02.41,0,2.44-2.97,3.02-3.08.1-.02-.42-.38-.73-.77-.58-.28.1-.5.36-.72.66-.49.68-.91,1.62-1.68,1.67-1.78.11-3.05-3.4-7.17-2.01-.91.31-2.23,1.18-2.91,1.86-3.2,3.18-12.44.58-16.35,2.31-1.98.87-2.98,2.01-4.09,2.9-.25.2-.54.31-.83.34-.65.07-1.31-.28-1.62-.93-2.24-4.7-6.57-8.55-7.81-13.24,4.6-8.78,7.13-22.12-1.21-29.06-.37-.31-.93.03-.85.5,2.28,13.55-1.08,3.92-6.19-2.16-6.42-7.99-2.95-18.35,1.06-26.63.34-.7-.47-1.4-1.11-.96C11.34,6.38,6.74,19.36,3.64,29.78c-2.81,10.62-1.74,23.74,7.33,31.17,3.71,7.95,6.59,16.81,14.68,22.08,9.72,6.33,15.99-.99,23.83.09l4.32.68c8.76,2.07.01,3.78-2.3,7.48-.42.67-1,1.22-1.71,1.55-4.85,2.3-9.26,4.31-14.06,7.33-.61.38-1.34.49-2.04.34-2.82-.63-5.59-.11-8.44.22-3.84-2.57-8.32-1.96-12.7-2.84-3.95.16-8.18-4.02-9.33-4.27-.52-.12-2.91-1.01.05,2.47,5.3,5.66,12.81,11.22,20.96,8.85,1.78,1.26,3.89,2.23,6.19,1.74,4.32-1.58,8.88-1.68,13.19-3.27,4.01-.65,10.19-8.99,12.26-3.71.32.81.12,1.74-.51,2.33-1.07,1.02-2.22,2.04-2.56,3.47-.28,1.19-1.08,2.18-2.17,2.74-6.53,3.33-11.2,10.73-13.09,17.68-.33,1.85-.25,3.77.12,5.61-4.64,2.08-10.44,3.07-13.31,7.7-.41.67-1.09,1.12-1.86,1.24-3.07.48-6.48-1.77-9.63-2.27-.51-.08-1.03-.06-1.54.05-3.2.7-6.61,1.58-9.73,2.8-.97.38-1.65,1.33-1.59,2.38.06,1.1-.66,2.12,4.32.25,7.63-2.87,15.87,2.39,23.92,0,6.82-1.11,11.68-6.64,17.12-10.5,1.82-1.29,3.2-3.14,3.82-5.29.81-2.77,1.14-5.73,1.83-8.51.09-.35.13-.7.17-1.06.21-2.29,1.4-4.77,3.05-3.32.64.57.78,1.52.35,2.26-1.15,1.96-1.66,2.73-.83,6.27,1.23,4.23-.87,8.9-.26,13.4.07.55.13,1.1.16,1.65.3,5.15,3.09,10.19.82,15.25-1.72,4.34-2.76,9.03-4.39,13.34-2.65.26-5.32.26-7.92.87-2.69.68-6.33,2.07-6.23,5.39-3.32,2.37-6.91,6.02-5.58,10.56.55,1.75,8.1-4.19,8.7-6.38.44-.79.48-.61,1.35-.51,5.95.16,11.85-3.76,16.3-7.24,1.68-2.01,1.43-6.24,3.3-7.96.6-.55,1.52-.53,2.1.04,1.64,1.57,2.5,4.43,3.16,6.81.29,1.04.31,2.14.05,3.2-.75,2.99-1.63,6.03-.69,9.09.05,1.12.95,2.01,1.77,2.8.49.47.64,1.35.33,1.95-1.98,3.63.16,8.24,1.23,9.64.25.47.53.93.83,1.38.5.75.4,1.75-.29,2.33-4.49,3.76-8.93,5.29-5.59,13.13-7.57,2.51-10.45,4.27-11.76,11.38-8.95-7.26-16.45-2.51-16.45-2.51-11.2-6.19-.64-11.85,1.89-11.01,4.25,1.41,7.98.72,12.02-6.25,1.12-2.33,1.03-3.38-.3-2.51-1.82,1.19-5.02,1.87-7.14,1.39-11.92-2.72-14.56-23-28.15-18.18-17.07,6.7-.82,29.32,8.13,37.93,2.05,1.82,4.64,5.26,7.52,5.04.88-.07,1.75.22,2.39.84,3.11,3.01,8.39,3.49,12.38,3.77l1.96.06c3.5-.13,6.89-1.41,9.72-3.37,6.39,2.05,15.34-5.9,13.82-13.16.08-.09.1-.13.18-.22,6.49.06,13.4-10.33,10.63-16.83-.13-.3-.11-.64.07-.91,0,0,0,0,0-.01.1-.12.19-.24.29-.36.84-.94,3.36-2.77,2.97-6.8.05-.71.01-1.39-.14-2.06-.07-.52-.15-1.05-.24-1.57-.06-.34-.18-.66-.36-.94-.39-.64-.33-1.46.22-1.97.87-.82,1.88-1.75,1.93-2.95.86-2.8.19-5.59-.5-8.33-.39-1.55-.37-3.18.07-4.71.65-2.26,1.52-4.76,3.06-6.15.51-.46,1.3-.5,1.84-.07,2.04,1.62,1.73,6.04,3.46,8.1,4.45,3.48,10.35,7.4,16.3,7.24.87-.1.91-.28,1.35.51.61,2.19,8.15,8.13,8.7,6.38,1.33-4.54-2.26-8.18-5.58-10.56.1-3.32-3.54-4.71-6.23-5.39-2.6-.61-5.28-.61-7.92-.87-1.63-4.31-2.67-9-4.39-13.34-2.18-4.87.24-9.72.68-14.67.07-.82.14-1.65.23-2.47.51-4.43-1.4-9-.2-13.15.83-3.55-1.1-7.96-.52-8.49,1.65-1.51,2.84.89,3.08,3.17.06.52.15,1.04.27,1.55.63,2.66.97,5.48,1.74,8.11.62,2.14,2,3.99,3.82,5.29,5.43,3.86,10.3,9.39,17.12,10.5,8.05,2.4,16.29-2.87,23.92,0,4.97,1.87,4.25.85,4.32-.25ZM60.71,73.92c-.08-1.58,2.57-3.97,3.33-1.72.18,2.7,1.09,5.16,2.22,7.88.31.75-.72,1.4-1.5,1.11-2.47-.92-4.3-5.02-4.05-7.27ZM68.12,118.84s0-.04,0-.06c0,.02.02.05.03.07,0,0-.02,0-.03-.02ZM82.87,100.63c-.51,4.51-3.22,25.43-5.75,33.61-.7,2.27-4.06,2.25-4.74-.02-2.73-9.1-6.64-31.38-7.08-34.39-.15-1.04.59-2.01,1.12-2.4,2.87-1.75,6.64-2.43,6.69-6.49.08-6.01-5.27-13.68-3.67-19.62.1-.39,1.17-1.07,2.17-.7,2.31.86,3.16,1.27,5.43.11.88-.45,2.41.43,2.53.97,1.48,6.16-4.43,13.04-4.51,19.31-.03,2.95,2.69,4.92,5.85,6.31,1.32.58,2.11,1.91,1.96,3.3ZM88.58,74.41c0,5.69-9.17,11.07-4.4,1.71.78-1.98.22-5.49,2.72-4.77,1.15.71,1.75,2.24,1.68,3.06Z"
                      />
                    </g>
                  </svg>
                </a>
              </div>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">



    <div class="Menu-pg container fullPage">




        <div class="hideslider col-md-12 col-sm-12 col-xs-12">
            <div class="slider-wrapper theme-default">
                <div runat="server" id="bannerDiv" class="menuslider nivoSlider">
                </div>
            </div>
        </div>

        <div class="col-md-12 col-sm-12 col-xs-12 Top" id="Top" visible="false" runat="server">
        </div>

        <div class="row">
            <div id="Right" runat="server" visible="false">
            </div>


            <div id="Menumain" class="main-menu" runat="server">
                <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                    <div runat="server" id="plcifram"></div>
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad" runat="server" id="menuouter">
                        <div class="menu_cont col-md-12 col-sm-12 col-xs-12 noPad">

                            <div id="menuContent" class="cssmenu1" runat="server">
                                <p class="submenutitle">
                                    <asp:Label ID="lblTitle2" runat="server" Text="Labe2"></asp:Label>
                                </p>

                            </div>

                            <div class=" col-md-12 col-sm-12 col-xs-12 noPad">
                                <div class="title-Menu titr-pg col-md-12 col-sm-12 col-xs-12 noPad">
                                    <h1>
                                        <asp:Label ID="lblTitle" runat="server" Text="Label"></asp:Label>
                                    </h1>
                                </div>
                                <div class="col-md-12 col-sm-12 col-xs-12 onvan noPad">
                                    <asp:PlaceHolder ID="LblSiteMap" runat="server" ClientIDMode="Static"></asp:PlaceHolder>
                                </div>
                                <div class="desc-menu col-md-12 col-sm-12 col-xs-12 noPad" runat="server" id="divSubcategory">

                                    <ul>
                                        <asp:Repeater ID="repListCategory" runat="server">
                                            <ItemTemplate>
                                                <div>
                                                    <li>
                                                        <asp:HyperLink ID="HyperLink1" NavigateUrl='<%#GetUrlRss()+"/Menu/"+Eval("Id").ToString()+"/"+Eval("Title").ToString()  %>' runat="server">  <%#Eval("Title")%>   </asp:HyperLink>
                                                    </li>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </ul>

                                </div>
                                <div class="desc-menu col-md-12 col-sm-12 col-xs-12 noPad">
                                    <asp:Label ID="LblDescription" runat="server" Text="" ClientIDMode="Static" ClientID="LblDescription" CssClass="menucontet"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>


                        <asp:PlaceHolder ID="plcKeyword" runat="server">

                            <div class="keyword col-md-12 col-sm-12 col-xs-12 noPad">
                                <%=Resources.Resource.keywords %>:

                                <asp:Repeater ID="rpKeyword" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="Url" runat="server">
            <%#Eval("Title")%>
                                        </asp:HyperLink>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </asp:PlaceHolder>



                    </div>
                </div>
            </div>

            <div id="Left" runat="server" visible="false">
            </div>

        </div>


        <div class="col-md-12 col-sm-12 col-xs-12 Bottom" id="bottom" runat="server">
        </div>
    </div>


    <script src='<%= ResolveUrl("~/Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        $(window).load(function () {

            if ($('.menuslider img').length > 0) {
                $('.menuslider').nivoSlider();

            }
        });
    </script>
</asp:Content>



