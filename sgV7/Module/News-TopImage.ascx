<%@ Control Language="C#" AutoEventWireup="true" CodeFile="News-TopImage.ascx.cs" Inherits="Module_News_TopImage" %>


<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/BlogPosts-TopImage.css']").length)
        $('<link href="/Themes/ModuleCss/BlogPosts-TopImage.css" rel="stylesheet">').appendTo("head");

    </script>
<script src='<%= ResolveUrl("/Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function (n) { n(".newsHeight").responsiveEqualHeightGrid() });
    </script>

<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15 topPost" %>'>
            <asp:HyperLink runat="server" ID="Url" CssClass="link-post newsHeight mmm">
                <section class="post-block" data-wow-duration="1s" data-wow-delay="0.1s">
                    <div class="service-box svbox_type1 custom_icon">
                        <figure class="icon">
                            <asp:Image ID="Image2" CssClass="img-responsive img-respnsive-blog" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                        </figure>
                        <div class="service-box_body">
                            <div class="service-box_txt link-yellow">
                                <h3>
                                    <%#Eval("Title")%>
                                </h3>
                                <p>
                                    <%#Eval("Summary")%>
                                </p>
                                <div class="btn btn-sm btn-continue">خواندن مطلب</div>
                            </div>
                        </div>
                    </div>
                </section>
            </asp:HyperLink>
        </div>

        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>


