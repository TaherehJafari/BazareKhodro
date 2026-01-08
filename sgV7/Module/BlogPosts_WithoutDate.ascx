<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPosts_WithoutDate.ascx.cs" Inherits="Module_BlogPosts_WithoutDate" %>
<%--نمایش پست مطالب است.که در آن تصویر پست در طرف راست و عنوان ،خلاصه و تایخ ایجاد پست در طرف  دیگر آن قرار میگیرد.--%>
<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/BlogPosts.css']").length)
        $('<link href="/Themes/ModuleCss/BlogPosts.css" rel="stylesheet">').appendTo("head");
     //Portal.HelperCode.AddCss("~/Themes/ModuleCss/product.css", this.Page, "product.css");

</script>
<style>
.Post-link1 {
    color: #449d39;
    padding: 2px 8px;
    border: 1px solid;
    float: left;
    background: #fff;
    border-radius: 5px;
    font-size: 12px;
    line-height: 1.5;
}

.Post-link1:hover {
    text-decoration: none;
    color: #fff;
    background-color: #449d39;
}
</style>
<script src='<%= ResolveUrl("/Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        //jQuery(function (n) { n(".post-h").responsiveEqualHeightGrid() });
        jQuery(function ($) {
            $('.post-h').responsiveEqualHeightGrid();
        });    
    </script>
<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
            <div class="post-main col-md-12 col-xs-12 col-sm-12 noPad post-h">
                <asp:HyperLink runat="server" ID="Url" CssClass="link-post col-md-12 col-xs-12 col-sm-12 noPad">
                    <div class="post-image col-md-3 col-xs-3 col-sm-3 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                        <asp:Image ID="Image1" CssClass="img-responsive img-post" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                    </div>
                    <div class="news-content col-md-9 col-xs-9 col-sm-9">
                        <div class="post-title">
                            <h3>
                                <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                            </h3>
                        </div>
                        <div class="post-text">
                            <p class="descnews">
                                <div class="txt-over"><%#Eval("Summary")%> </div>
                            </p>
                        </div>
                        <span class="Post-link1"><%=Resources.Resource.ReadMore %></span>
                    </div>
                </asp:HyperLink>
            </div>
        </div>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>
<%--<script src='<%= ResolveUrl("../Themes/Public/scripts-main/grids.js?version=2")%>' type="text/javascript"></script>

<script type="text/javascript">
    $(document).ready(function () { $(".row .post-main").responsiveEqualHeightGrid() });
  </script>--%>