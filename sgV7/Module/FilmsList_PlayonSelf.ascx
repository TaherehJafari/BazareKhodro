<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FilmsList_PlayonSelf.ascx.cs" Inherits="Module_FilmsList_PlayonSelf" %>


<%--<section class="video-area section-padding" id="video">--%>
    <div class="owl-video owl-carousel">
        <asp:Repeater runat="server" ID="dataList">
            <ItemTemplate>
                <div class="item" style="position: relative;">
                    <img src="Themes/Temp225/icons/Layer-19-copy-2.png" alt="" class="openvideo"
                        onclick='<%# "getData(" + Eval("Id").ToString() + ");" %>'
                        style="position: absolute; left: 50%; top: 50%; transform: translate(-50%, -50%); width: 80px; z-index: 2; cursor: pointer;">
                    <p class="videodesc"> <%#Eval("Title")%></p>
                   
                    <asp:Image ID="imgvideo" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Film/Small/"+Eval("Image")) %>'  />
                </div>

            </ItemTemplate>
        </asp:Repeater>
       
        
        
    </div>
<%--</section>--%>

<div id="videoplayer" style="display: none;">
    <div>
        <div style="left:60%">
        <button type="button" class="closevideo">×</button>
            </div>
        <div id="Play" style="left:54%;">
            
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






