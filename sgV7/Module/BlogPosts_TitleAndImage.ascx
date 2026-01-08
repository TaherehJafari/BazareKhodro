<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPosts_TitleAndImage.ascx.cs" Inherits="Module_BlogPosts_TitleAndImage" %>
<style>
    .img-respnsive-blog{
        width:100%;
    }
    .link-post{
        margin-bottom:15px;
        width: 100%;
        float: right;
    }
    .listPost{
        padding:50px 0;
    }
    .post-block{
        margin-bottom:15px
    }
</style>

<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
            <asp:HyperLink runat="server" ID="Url" CssClass="link-post">
                <section class="post-block" data-wow-duration="1s" data-wow-delay="0.1s">
                    <div class="service-box svbox_type1 custom_icon">
                        <figure class="icon">
                            <asp:Image ID="Image2" CssClass="img-responsive img-respnsive-blog" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                        </figure>
                        <div class="service-box_body">
                            <div class="service-box_txt link-yellow">
                                <h5 style="font-size:12px">
                                    <%#Eval("Title")%>
                                </h5>
                            </div>
                        </div>
                    </div>
                </section>
            </asp:HyperLink>
        </div>

        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>

<script src='<%= ResolveUrl("../Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>

<script type="text/javascript">

    $(document).ready(function () { $(".service-box_body").responsiveEqualHeightGrid() });

  </script>