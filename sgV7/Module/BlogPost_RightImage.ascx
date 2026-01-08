<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPost_RightImage.ascx.cs" Inherits="Module_BlogPost_RightImage" %>

<script type="text/javascript">

    if (!$("link[href='/Themes/ModuleCss/slidorion.css']").length)
        $('<link href="/Themes/ModuleCss/slidorion.css" rel="stylesheet">').appendTo("head");

    if (!$("script[src='/Themes/ModuleJs/jquery.easing.js']").length)
        $('<script src="/Themes/ModuleJs/jquery.easing.js">').appendTo("head");

    if (!$("script[src='/Themes/ModuleJs/jquery.slidorion.js']").length)
        $('<script src="/Themes/ModuleJs/jquery.slidorion.js">').appendTo("head");

</script>


 
        <asp:Repeater ID="RpBlogPost" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
               <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
                    <asp:Image ID="Image1" CssClass="imgblog" runat="server" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/" + Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image> <span><%#Eval("CreatDate").ToString()%></span>
						<p>
						<%#Eval("Title")%>
						</p>
                     <asp:HyperLink runat="server" ID="Url" CssClass="more">Read More</asp:HyperLink>
						
					</div>
              
        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
            </ItemTemplate>
        </asp:Repeater>
 
<script>
    $(document).ready(function () {
        $('.slidorion').slidorion({
            speed: 1000,
            interval: 4000,

        });
    });
</script>
