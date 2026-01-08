<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPosts100.ascx.cs" Inherits="Module_BlogPosts100" %>

<%--استفاده فقط برای سایت سپاهان گستر--%>
<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/BlogPostsHover.css']").length)
        $('<link href="/Themes/ModuleCss/BlogPostsHover.css" rel="stylesheet">').appendTo("head");

    </script>
<div class="content">
    <div class="grid">
       <%-- <h2 class="portfolio">برخی از نمونه کارهای طراحی سایت          
        </h2>
        <hr class="line1" />--%>
        <ul class="grid cs-style-4">
            <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
                <ItemTemplate>
                    <li class="col-md-4">
                        <figure>
                            <div>
                                <asp:Image ID="Image1" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                            </div>
                            <figcaption>
                                <h2 style="line-height: 2em;margin:20px 10px">
                                    <asp:Label runat="server" ClientIDMode="Static" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                                </h2>
                                <h3>
                                    <asp:Label runat="server" ClientIDMode="Static" ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                                </h3>
                                <i class="fas fa-tv blogposticon" aria-hidden="true"></i>
                                <asp:HyperLink runat="server" ID="Url" CssClass="linkfloat">مشاهده</asp:HyperLink>
                            </figcaption>
                        </figure>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
</div>
</div>
