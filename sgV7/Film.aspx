<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Film.aspx.cs" Inherits="Film" %>

<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>

<%@ Register Src="~/Module/ContentVisit.ascx" TagName="VisitCounter" TagPrefix="VisitCounter" %>
<%@ Register Src="~/Module/Like.ascx" TagName="Like" TagPrefix="Like" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <script src="/Themes/Clips/JwPlayer/newJwPlayer/jwplayer-8.2.4.js"></script>
    <script src="/Themes/Clips/JwPlayer/newJwPlayer/jwp.js"></script>
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ListFilm.css")%>' rel="stylesheet" />
    <script src='<%= ResolveUrl("/Themes/Public/scripts-main/jquery.sticky-kit.min.js")%>' type="text/javascript"></script>

    <script type="text/javascript">
        function GetScriptVideo() {
            var url = window.location.href;
            var id = url.substring(url.lastIndexOf('/') + 1);
            var i = { Id: id };

            $.ajax({
                type: "POST", url: "/WebService/WebService.asmx/GetVideoScript",
                data: JSON.stringify(i),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {
                    $('#txtScript').val(r.d)
                },
                error: function (e) {
                    alert("error");
                }
            });
        }
    </script>
</asp:content>

<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="Film-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 Top" id="Top" visible="false" runat="server">
        </div>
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
        <div id="MainBlogPost" runat="server" visible="false" class="row" data-sticky_parent>
            <div id="Right" runat="server" data-sticky_column visible="false">
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad main-film" data-sticky_column id="MainContent" runat="server">
                <h1 class="film-title col-md-12 col-sm-12 col-xs-12">
                    <asp:Label ID="LblTitle" ClientID="LblTitle" CssClass="LblTitleNews" ClientIDMode="Static" Text="" runat="server"></asp:Label>
                </h1>
                <asp:HiddenField ID="hfComment" runat="server" />
                <div class="mediaplayer col-md-12 col-sm-12 col-xs-12">
                    <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 film">
                        <div id="mediaplayer">
                        </div>
                        <asp:Literal ID="literalInfo" runat="server"></asp:Literal>
                        <div class="col-md-12 col-sm-12 col-xs-12 text-left pull-left noPad" style="margin: 10px 0;">
                            <div class="col-md-3 col-sm-4 col-xs-12 pull-left">
                                <asp:PlaceHolder ID="plcVisitCount" runat="server"></asp:PlaceHolder>
                                <asp:PlaceHolder ID="plcLike" runat="server"></asp:PlaceHolder>
                                <%-- <asp:PlaceHolder ID="PlcCopyScripy" runat="server">

                                <button type="button" id="btnScript" runat="server" onclick="return GetScriptVideo()" class="btn btn-primary" data-toggle="modal" data-target="#exampleModal">
                              دریافت کد نمایش
                                </button>
                               
                                <div class="modal fade" id="exampleModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLongTitle" aria-hidden="true">
                                  <div class="modal-dialog" role="document">
                                    <div class="modal-content">
                                      <div class="modal-header">
                                           <button type="button" class="close"  data-dismiss="modal" aria-label="Close">
                                          <span aria-hidden="true">&times;</span>
                                        </button>
                                        <h5 dir="rtl" style="text-align:right" class="modal-title" id="exampleModalLongTitle">ویدیو در سایت شما</h5>
                                       
                                      </div>
                                      <div class="modal-body">
                                      
                                        <input id="txtScript" dir="ltr" style="width:100%;font-size:12px" type="text" />
                                      </div>
                                    
                                    </div>
                                  </div>
                                </div>

                            </asp:PlaceHolder>     --%>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12" style="padding-top: 20px">
                        <asp:Label runat="server" CssClass="lblDes" ID="lblDes"></asp:Label>
                    </div>
                    <asp:PlaceHolder ID="plcKeyword" runat="server">
                        <div class="keyword col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top: 10px">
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
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <asp:Panel ID="pnlComment" runat="server">
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <div id="Left" runat="server" data-sticky_column visible="false">
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 Bottom" id="bottom" runat="server">
        </div>

    </div>

    <script>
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

    </script>
</asp:content>
<%--<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <div class="Film-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 Top" id="TopHolder3" visible="false" runat="server">
        </div>
        <asp:Panel ID="pnlPassHolder3" runat="server" CssClass="col-md-12">
            <div class="TB_overlayBG" id="TB_overlayHolder3"></div>
            <div id="TB_windowHolder3" class="col-md-6 col-md-offset-3 noPad">
                <div id="TB_titleHolder3" class="col-md-12 noPad">
                    <div id="TB_closeAjaxWindowHolder3" class="col-md-12 noPad">
                        <div class="closeWindowButton col-md-12 noPad text-left">
                            <a href="#" id="TB_closeWindowButtonHolder3" style="color: red">X</a>
                        </div>
                        <div class="col-md-12 noPad" style="float: left; text-align: center">
                            <asp:Label ID="lblErrorHolder3" Style="color: red; text-align: center" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                </div>
                <div id="TB_ajaxContentHolder3" class="col-md-12 noPad">
                    <div id="lblNews1Holder3">
                        <p>
                            <%=Resources.Resource.GetPass %>
                        </p>
                        <div class="form-group col-sm-5">
                            <asp:TextBox ID="txtPassHolder3" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ValidationGroup="CheckPass" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1Holder3" Display="Dynamic" ControlToValidate="txtPassHolder3" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </div>
                        <div class="form-group col-sm-12 col-xs-12">
                            <asp:Button ID="btnCheckPasswordHolder3" CssClass="btn btn-primary center-block" ClientIDMode="Static" runat="server" Text="<%$Resources:Resource, Save %>" class="btnSendModule" OnClick="btnCheckPassword_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <div id="MainBlogPostHolder3" runat="server" visible="false" class="row" data-sticky_parent>
            <div id="RightHolder3" runat="server" data-sticky_column visible="false">
            </div>
            <div class="col-md-12 col-sm-12 col-xs-12 noPad main-film" data-sticky_column id="MainContentHolder3" runat="server">
                <h1 class="film-title col-md-12 col-sm-12 col-xs-12">
                    <asp:Label ID="LblTitleHolder3" ClientID="LblTitleHolder3" CssClass="LblTitleNews" ClientIDMode="Static" Text="" runat="server"></asp:Label>
                </h1>
                <asp:HiddenField ID="hfCommentHolder3" runat="server" />
                <div class="mediaplayer col-md-12 col-sm-12 col-xs-12">
                    <div class="col-md-8 col-md-offset-2 col-sm-12 col-xs-12 film">
                        <div id="mediaplayerHolder3">
                        </div>
                        <asp:Literal ID="literalInfoHolder3" runat="server"></asp:Literal>
                        <div class="col-md-12 col-sm-12 col-xs-12 text-left pull-left noPad" style="margin: 10px 0;">
                            <div class="col-md-3 col-sm-4 col-xs-12 pull-left">
                                <asp:PlaceHolder ID="plcVisitCountHolder3" runat="server"></asp:PlaceHolder>
                                <asp:PlaceHolder ID="plcLikeHolder3" runat="server"></asp:PlaceHolder>
                               
                            </div>
                        </div>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12" style="padding-top: 20px">
                        <asp:Label runat="server" ID="lblDesHolder3"></asp:Label>
                    </div>
                    <asp:PlaceHolder ID="plcKeywordHolder3" runat="server" visible="false">
                        <div class="keyword col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top: 10px">
                            <%=Resources.Resource.keywords %>:
                      <asp:Repeater ID="rpKeywordHolder3" OnItemDataBound="rpKeywordHolder3_ItemDataBound" runat="server">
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
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <asp:Panel ID="pnlCommentHolder3" runat="server">
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <div id="LeftHolder3" runat="server" data-sticky_column visible="false">
            </div>
        </div>
        <div class="col-md-12 col-sm-12 col-xs-12 Bottom" id="bottomHolder3" runat="server">
        </div>

    </div>
</asp:content>--%>

