<%@ Control Language="C#" AutoEventWireup="true" CodeFile="News_TitleAndImage.ascx.cs" Inherits="Module_News_TitleAndImage" %>
<style>
    .img-respnsive-news{
        width:100%;
    }
    .link-news1{
        margin-bottom:15px;
        width: 100%;
        float: right;
    }
    .news-block{
        margin-bottom:15px
    }
</style>

<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
            <asp:HyperLink runat="server" ID="Url" CssClass="link-news1">
                <section class="news-block" data-wow-duration="1s" data-wow-delay="0.1s">
                    <div class="service-box svbox_type1 custom_icon">
                        <figure class="icon">
                            <asp:Image ID="Image2" CssClass="img-responsive img-respnsive-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                        </figure>
                        <div class="service-box_body service-height">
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

    $(document).ready(function () { $(".service-height").responsiveEqualHeightGrid() });

  </script>