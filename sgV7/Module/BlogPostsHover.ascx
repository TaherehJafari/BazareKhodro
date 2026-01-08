<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPostsHover.ascx.cs" Inherits="Module_BlogPostsHover" %>

<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/BlogPostsHover.css']").length)
        $('<link href="/Themes/ModuleCss/BlogPostsHover.css" rel="stylesheet">').appendTo("head");

    </script>

<div class="grid">
    <ul class="grid cs-style-4">
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
                <li runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-6" %>'>
                    <figure>
                        <div>
                            <asp:Image ID="Image2" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                        </div>
                        <figcaption>
                            <h2>
                                <asp:Label runat="server" ClientIDMode="Static" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                            </h2>
                            <h3>
                                <asp:Label runat="server" ClientIDMode="Static" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                            </h3>
                            <i class="fas fa-tv blogposticon" aria-hidden="true"></i>
                            <asp:HyperLink runat="server" ID="Url" CssClass="linkfloat"> مشاهده</asp:HyperLink>
                        </figcaption>
                    </figure>
                </li>

                <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</div>


<%--<script src='<%= ResolveUrl("../Themes/Public/scripts-main/grids.js?version=2")%>' type="text/javascript"></script>

<script type="text/javascript">

    $(document).ready(function () { $(".row .service-box_body").responsiveEqualHeightGrid() });
        
  </script>--%>


