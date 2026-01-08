<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPosts.ascx.cs" Inherits="Module_BlogPosts" %>
<%--نمایش پست مطالب است.که در آن تصویر پست در طرف راست و عنوان ،خلاصه و تایخ ایجاد پست در طرف  دیگر آن قرار میگیرد.--%>
 <script type="text/javascript">
  
     if (!$("link[href='/Themes/ModuleCss/BlogPosts.css']").length)
         $('<link href="/Themes/ModuleCss/BlogPosts.css" rel="stylesheet">').appendTo("head");
     //Portal.HelperCode.AddCss("~/Themes/ModuleCss/product.css", this.Page, "product.css");

    </script>
<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
          <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
                 <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
        <div class="post-main">
            <asp:HyperLink runat="server" ID="Url" CssClass="link-post">
                <div class="post-image col-md-2 col-xs-2 col-sm-2" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                    <asp:Image ID="Image1" CssClass="img-responsive img-post" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Small/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> ' ></asp:Image>
                </div>
                <div class="news-content col-md-8 col-xs-10 col-sm-8" style="padding:0 5px 0 0">
                    <div class="post-title">
                        <h3>
                            <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-title" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                        </h3>
                    </div>
                    <div class="post-text">
                        <p class="descnews">
                         <div><%#Eval("Summary")%> </div>
                        </p>
                    </div>
                </div>
                <div class="col-md-2 col-xs-12 col-sm-2 noPad pull-left">
                    <asp:Label runat="server" ClientIDMode="Static" CssClass="lbl-date" ID="LblDate" Text='<%#Eval("CreatDate")%> '></asp:Label>
                </div>
            </asp:HyperLink>
        </div>
                      </div>
                    <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>
