<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FilmsList_Play.ascx.cs" Inherits="Module_FilmsList_Play" %>
<link href='<%= ResolveUrl("~/Themes/Public/Paging/ListFilm.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("/Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>

<script src="/Themes/Clips/JwPlayer/newJwPlayer/jwplayer-8.2.4.js"></script>
<script src="/Themes/Clips/JwPlayer/newJwPlayer/jwp.js"></script>
<link href='<%= ResolveUrl("~/Themes/Public/Paging/ListFilm.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("/Themes/Public/scripts-main/jquery.sticky-kit.min.js")%>' type="text/javascript"></script>


<div class="col-md-12 col-sm-12 col-xs-12 pd-15">
    <div class="col-md-12 col-sm-12 col-xs-12 noPad bg-whitee">
        <div class="col-md-4 col-sm-4 col-xs-12 noPad">
            <h3 class="title-listfilm">لیست فیلم ها</h3>
            <asp:Repeater runat="server" ID="dataList">
                <ItemTemplate>
                    <div runat="server" style="cursor: pointer" class='<%# "col-md-12 col-sm-12 col-xs-12 small-div-film" %>' onclick='<%# "getData(" + Eval("Id").ToString() + ");" %>'>
                        <asp:HyperLink runat="server" ID="Url">
                            <div class="prImgFilm col-md-4 col-sm-4 col-xs-4">
                                <asp:Image ID="imgvideo" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Film/Small/"+Eval("Image")) %>' CssClass="img-responsive center-block" />
                                <div class="imgFilm1">
                                    <img src="Themes/Public/Paging/images/Button_3-128.png" style="border-width: 0px;">
                                </div>
                            </div>
                            <div class="prTitleFilm col-md-8  col-sm-8 col-xs-8">
                                <%#Eval("Title")%>
                            </div>
                            <%--<div class="ListFilm_text">
                            <asp:Label runat="server" ID="lblFilmDesc"><%#Eval("Summery") %></asp:Label>
                        </div>--%>
                        </asp:HyperLink>
                    </div>

                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div class="col-md-8 col-sm-8 col-xs-12 play-film noPad">
            <div id="Play">
            </div>
        </div>
    </div>
</div>

<script type="text/javascript">
    function getData(Id) {
        $.ajax({
            type: "POST",
            dataType: "json",
            url: location.origin + "/WebMethods.aspx/GetFilmInfo",
            data: '{"Id":' + Id + '}',
            async: false,
            contentType: "application/json; charset=utf-8",
            success: function (data) {
                $("#Play").empty();
                $("#Play").append(data.d);
            },
            error: function (e) {
                alert("سیستم با خطا مواجه شد");
            }
        });
    }

</script>





