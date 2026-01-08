<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPostsTitle.ascx.cs" Inherits="Module_BlogPostsTitle" %>
<%--نمایش پست مطالب است.که در آن تصویر پست در طرف راست و عنوان ،خلاصه و تایخ ایجاد پست در طرف  دیگر آن قرار میگیرد.--%>
<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/BlogPosts.css']").length)
        $('<link href="/Themes/ModuleCss/BlogPosts.css" rel="stylesheet">').appendTo("head");
     //Portal.HelperCode.AddCss("~/Themes/ModuleCss/product.css", this.Page, "product.css");

</script>
<style>
 .h5-title {      
        padding-bottom: 5px;
        margin: 7px 0px;
        line-height: 1.5em;
    }
    .br-bottom{
         border-bottom: 1px dotted #ccc;         
    }
</style>
<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12" %>'>
                <asp:HyperLink runat="server" ID="Url" CssClass="post-title-link">
                    <div class="post-title col-md-12 col-sm-12 col-xs-12 noPad br-bottom">
                        <h5 class="h5-title">
			                <i class="far fa-file" aria-hidden="true"></i>
                            <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                        </h5>
                    </div>
                </asp:HyperLink>
        </div>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>