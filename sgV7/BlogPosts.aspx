<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="BlogPosts.aspx.cs" Inherits="BlogPosts" %>

<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>

<%@ Register Src="~/Module/Favorites.ascx" TagPrefix="uc1" TagName="Favorites" %>

<%@ Register Src="~/Module/ContentVisit.ascx" TagName="VisitCounter" TagPrefix="VisitCounter" %>
<%@ Register Src="~/Module/ContentSharing.ascx" TagName="ShareContent" TagPrefix="ShareContent" %>
<%@ Register Src="~/Module/Like.ascx" TagPrefix="Like" TagName="Like" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%= ResolveUrl( "Themes/ModuleCss/BlogPosts.css")%>' rel="stylesheet" />
    <script src='<%= ResolveUrl("/Themes/Public/scripts-main/jquery.sticky-kit.min.js")%>' type="text/javascript"></script>

    <meta property="og:image:width" content="400" />
    <meta property="og:image:height" content="300" />
    <style>
        header {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 10;
  padding: 0 30px;
  background-color: #000 !important;
  border-bottom: 6px solid transparent;
  transition: .3s;
}
    </style>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">

    <div id="BlogPost" class="container BlogPost-pg blog100 fullPage">


        <div class="col-md-12 col-sm-12 col-xs-12 Top" id="Top" visible="false" runat="server">
        </div>

        <div id="MainBlogPost" class="row " data-sticky_parent>

            <div id="Right" runat="server" data-sticky_column visible="false">
            </div>

            <div class="BlogPost-main" id="Blogmain" data-sticky_column runat="server">
                <asp:HiddenField ID="hfComment" runat="server" />
                <asp:PlaceHolder ID="PlcBlogPost" Visible="false" runat="server">
                    <asp:PlaceHolder ID="plcMatn" runat="server">
                        <div class="col-md-12 col-sm-12 col-xs-12 mt-10" runat="server" id="Parent">
                            <asp:HyperLink ID="hfRoot" runat="server"></asp:HyperLink>
                        </div>
                        <h1 class="post-title col-md-10 col-sm-10 col-xs-10">
                            <asp:Label ID="LblTitle" ClientID="LblTitle" CssClass="LblTitleNews" ClientIDMode="Static" runat="server"></asp:Label>
                        </h1>
                        <div class="col-md-2 col-sm-2 col-xs-2 text-left">
                            <asp:PlaceHolder ID="plcFavorite" runat="server"></asp:PlaceHolder>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12">
                            <%--<asp:Image ID="ImgMenu" runat="server" CssClass="ImgMenu" />--%>
                            <asp:Label ID="LblDescription" ClientID="LblDescription" CssClass="LblDescription" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                        </div>
                        <asp:PlaceHolder ID="plcKeyword" runat="server">
                            <div class="keyword col-md-8 col-sm-8 col-xs-12 noPad">
                                <%=Resources.Resource.keywords %>:
                            <asp:Repeater ID="rpKeyword" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
                                <ItemTemplate>
                                    <asp:HyperLink ID="Url" runat="server">
                                        <h4>
                                            <%#Eval("Title")%>
                                        </h4>
                                    </asp:HyperLink>
                                </ItemTemplate>
                            </asp:Repeater>
                            </div>
                        </asp:PlaceHolder>
                        <div class="col-md-4 col-sm-4 col-xs-12 noPad pull-left text-left">
                            <asp:PlaceHolder ID="plcVisitCount" runat="server"></asp:PlaceHolder>
                            <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                            <div class="col-md-12 col-xs-12 noPad" style="background-color: #fff; border: 1px solid #E0E0E0; border-radius: 5px; padding: 5px 10px; margin: 6px 0;">
                                <i class="fa fa-copy" style="cursor: pointer" onclick="CopyLink();"></i>
                                <span>لینک کوتاه: </span>
                                <asp:Label ID="lblShortLink" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                    </asp:PlaceHolder>
                    <asp:Panel ID="pnlComment" runat="server">
                    </asp:Panel>
                </asp:PlaceHolder>

                <asp:Panel ID="pnlPass" runat="server" CssClass="col-md-12">
                    <div class="TB_overlayBG" id="TB_overlay"></div>
                    <div id="TB_window" class="col-md-6 col-md-offset-3 noPad">
                        <div id="TB_title" class="col-md-12 noPad">
                            <div id="TB_closeAjaxWindow" class="col-md-12 noPad">
                                <div class="closeWindowButton col-md-12 noPad text-left">
                                    <a href="#" id="TB_closeWindowButton" style="color: red">X</a>
                                </div>
                                <div class="col-md-12 noPad" style="float: left; text-align: center">
                                    <asp:Label ID="lblError" Style="color: red; text-align: center" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div id="TB_ajaxContent" class="col-md-12 noPad">
                            <div id="lblNews1">
                                <p>
                                    <%=Resources.Resource.GetPass %>
                                </p>
                                <div class="form-group col-sm-5">
                                    <asp:TextBox ID="txtPass" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ValidationGroup="CheckPass" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtPass" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group col-sm-12 col-xs-12">
                                    <asp:Button ID="btnCheckPassword" CssClass="btn btn-primary center-block" ClientIDMode="Static" runat="server" Text="<%$Resources:Resource, Save %>" class="btnSendModule" OnClick="btnCheckPassword_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <div id="Left" runat="server" data-sticky_column visible="false">
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 Bottom" id="bottom" runat="server">
        </div>
    </div>
    

    <script type="text/javascript">
        $(window).load(function () {
            'use strict';
            function activeStickyKit() {
                $('[data-sticky_column]').stick_in_parent({
                    parent: '[data-sticky_parent]'
                });

                // bootstrap col position
                $('[data-sticky_column]')
                    .on('sticky_kit:bottom', function (e) {
                        $(this).parent().css('position', 'static');
                    })
                    .on('sticky_kit:unbottom', function (e) {
                        $(this).parent().css('position', 'relative');
                    });
            };
            activeStickyKit();

            function detachStickyKit() {
                $('[data-sticky_column]').trigger("sticky_kit:detach");
            };
            var screen = 768;
            var windowHeight, windowWidth;
            windowWidth = $(window).width();
            if ((windowWidth < screen)) {
                detachStickyKit();
            } else {
                activeStickyKit();
            }

            // windowSize
            // window resize
            function windowSize() {
                windowHeight = window.innerHeight ? window.innerHeight : $(window).height();
                windowWidth = window.innerWidth ? window.innerWidth : $(window).width();

            }
            windowSize();

            // Returns a function, that, as long as it continues to be invoked, will not
            // be triggered. The function will be called after it stops being called for
            // N milliseconds. If `immediate` is passed, trigger the function on the
            // leading edge, instead of the trailing.
            function debounce(func, wait, immediate) {
                var timeout;
                return function () {
                    var context = this, args = arguments;
                    var later = function () {
                        timeout = null;
                        if (!immediate) func.apply(context, args);
                    };
                    var callNow = immediate && !timeout;
                    clearTimeout(timeout);
                    timeout = setTimeout(later, wait);
                    if (callNow) func.apply(context, args);
                };
            };

            $(window).resize(debounce(function () {
                windowSize();
                $(document.body).trigger("sticky_kit:recalc");
                if (windowWidth < screen) {
                    detachStickyKit();
                } else {
                    activeStickyKit();
                }
            }, 250));
        });

        function CopyLink() {
            var copyText = document.getElementById("<%=lblShortLink.ClientID %>");
            var $temp = $("<input>");
            $("body").append($temp);
            $temp.val(copyText.innerText).select();
            document.execCommand("copy");
            $temp.remove();
        }
    </script>
</asp:content>
<%--<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <div id="BlogPostHolder3" class="container BlogPost-pg blog100 fullPage">

         <div id="MainBlogPostHolder3" class="row " data-sticky_parent>
            <div id="BlogmainHolder3" data-sticky_column runat="server">
                <asp:HiddenField ID="hfCommentHolder3" runat="server" />
                <asp:PlaceHolder ID="PlcBlogPostHolder3" Visible="false" runat="server">
                    <asp:PlaceHolder ID="plcMatnHolder3" runat="server">
                        <div class="col-md-12 col-sm-12 col-xs-12 mt-10" runat="server" id="ParentHolder3">
                            <asp:HyperLink ID="hfRootHolder3" runat="server"></asp:HyperLink>
                        </div>
                        <h1 class="post-title col-md-10 col-sm-10 col-xs-10">
                            <asp:Label ID="LblTitleHolder3" ClientID="LblTitle" CssClass="LblTitleNews" ClientIDMode="Static" runat="server"></asp:Label>
                        </h1>
                        <div class="col-md-2 col-sm-2 col-xs-2 text-left" style="display:none;">
                            <asp:PlaceHolder ID="plcFavoriteHolder3" runat="server"></asp:PlaceHolder>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12">
                           
                            <asp:Label ID="LblDescriptionHolder3" ClientID="LblDescription" CssClass="LblDescription" ClientIDMode="Static" runat="server" Text=""></asp:Label>
                        </div>
                        <asp:PlaceHolder ID="plcKeywordHolder3" runat="server">
                            <div class="keyword col-md-8 col-sm-8 col-xs-12 noPad">
                                <%=Resources.Resource.keywords %>:
                            <asp:Repeater ID="rpKeywordHolder3" OnItemDataBound="rpKeywordHolder3_ItemDataBound" runat="server">
                                <ItemTemplate>
                                    <asp:HyperLink ID="UrlHolder3" runat="server">
                                        <h4>
                                            <%#Eval("Title")%>
                                        </h4>
                                    </asp:HyperLink>
                                </ItemTemplate>
                            </asp:Repeater>
                            </div>
                        </asp:PlaceHolder>
                        <div class="col-md-4 col-sm-4 col-xs-12 noPad pull-left text-left">
                            <asp:PlaceHolder ID="plcVisitCountHolder3" runat="server"></asp:PlaceHolder>
                            <asp:PlaceHolder ID="plcLikeHolder3" runat="server"></asp:PlaceHolder>
                            <div class="col-md-12 col-xs-12 noPad" style="background-color: #fff; border: 1px solid #E0E0E0; border-radius: 5px; padding: 5px 10px; margin: 6px 0;">
                                <i class="fa fa-copy" style="cursor: pointer" onclick="CopyLinkHolder3();"></i>
                                <span>لینک کوتاه: </span>
                                <asp:Label ID="lblShortLinkHolder3" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                    </asp:PlaceHolder>
                    <asp:Panel ID="pnlCommentHolder3" runat="server">
                    </asp:Panel>
                </asp:PlaceHolder>
          
            </div>
           
        </div>
       
    </div>
    <script>
        function CopyLinkHolder3() {
            var copyText = document.getElementById("<%=lblShortLinkHolder3.ClientID %>");
            var $temp = $("<input>");
            $("body").append($temp);
            $temp.val(copyText.innerText).select();
            document.execCommand("copy");
            $temp.remove();
        }
    </script>
</asp:content>--%>
