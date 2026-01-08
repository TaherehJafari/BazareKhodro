<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Films.ascx.cs" Inherits="Module_Films" %>
<link href='<%= ResolveUrl("~/Themes/Public/Paging/ListFilm.css")%>' rel="stylesheet" />
<script src='<%= ResolveUrl("/Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function (n) { n(".Film-H").responsiveEqualHeightGrid() });
    </script>

<asp:Repeater runat="server" ID="dataList"  OnItemCreated="dataList_ItemCreated"  >
    <ItemTemplate>
      <%--  <%# (Container.ItemIndex + 4) % 4 == 0 ? "<div class='row'>" : string.Empty %>--%>
         
                       

         <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
                 <div runat="server" class='<%# "film-h col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
              
          
                           <asp:HyperLink runat="server" ID="Url"  CssClass="link-film Film-H">
                
                <div class="prImgFilm">
                    <asp:Image ID="imgvideo" runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Film/Large/"+Eval("Image")) %>' CssClass="img-responsive center-block" />
                    <div id="imgFilm" class="imgFilm" runat="server">
                        <asp:Image ID="imgPlay" runat="server" ImageUrl="~/Themes/Public/Paging/images/Button_3-128.png" />
                    </div>
                </div>
                <div class="prTitleFilm">
                    <%#Eval("Title")%>
                </div>
                <div class="ListFilm_text">
                    <asp:Label runat="server" ID="lblFilmDesc"><%#Eval("Summery") %></asp:Label>
                </div>
          </asp:HyperLink>
    </div>
        
   <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1  ? "</div>" : string.Empty %>
     <%--   <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>--%>
    </ItemTemplate>
</asp:Repeater>

