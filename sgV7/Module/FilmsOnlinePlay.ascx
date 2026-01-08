<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FilmsOnlinePlay.ascx.cs" Inherits="Module_FilmsOnlinePlay" %>



<script src='<%= ResolveUrl("~/Themes/Clips/JwPlayer/newJwPlayer/jwplayer-8.2.4.js")%>'></script>
<script src='<%= ResolveUrl("~/Themes/Clips/JwPlayer/newJwPlayer/jwp.js")%>'></script>
<link href='<%= ResolveUrl("~/Themes/Public/Paging/ListFilm.css")%>' rel="stylesheet" />


<style>
    .DivFilmOnline .jwplayer {
        width: 100% !important;
     
    }


     @media(max-width:425px){
         .jwplayer{
            height:200px !important;
        }
    }
      /*@media(max-width:769px){
        .DivFilmOnline{
            height:300px !important;
        }
    }*/

</style>




<asp:Repeater runat="server" ID="RpFilm" OnItemCreated="RpFilm_ItemCreated">
    <ItemTemplate>


        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "film-h DivFilmOnline col-md-"+ColumCss+" col-sm-12 col-xs-12 mb-15 pdF-10" %>'>
            <div class="col-md-12 col-sm-12 col-xs-12 filmOnline">
            <asp:Literal ID="ltlScript" runat="server"></asp:Literal>
            </div>
        </div>

        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1  ? "</div>" : string.Empty %>
       
    </ItemTemplate>
</asp:Repeater>

