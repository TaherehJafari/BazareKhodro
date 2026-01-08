<%@ Control Language="C#" AutoEventWireup="true" CodeFile="News_WithoutDate.ascx.cs" Inherits="Module_News_WithoutDate" %>
<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/News.css']").length)
        $('<link href="/Themes/ModuleCss/News.css" rel="stylesheet">').appendTo("head");
</script>
<script src='<%= ResolveUrl("/Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function ($) {
            $('.news-h').responsiveEqualHeightGrid();
        }); 
    </script>

<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
            <div class="news col-md-12 col-xs-12 col-sm-12 noPad news-h">
                <asp:HyperLink runat="server" ID="Url" CssClass="link-news col-md-12 col-xs-12 col-sm-12 noPad">
                    <div class="news-img col-md-3 col-xs-3 col-sm-3 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                        <asp:Image ID="Image1" CssClass="img-responsive img-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                    </div>
                    <div class="news-content col-md-9 col-xs-9 col-sm-9">
                        <div class="news-title">
                            <h3>
                                <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                            </h3>
                        </div>
                        <div class="news-text">
                            <p class="descnews">
                                <div class="txt-over"><%#Eval("Summary")%> </div>
                            </p>
                        </div>
                        <span class="news-link1"><%=Resources.Resource.ReadMore %></span>
                    </div>
                </asp:HyperLink>
            </div>
        </div>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>
