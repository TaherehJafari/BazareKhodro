<%@ Control Language="C#" AutoEventWireup="true" CodeFile="News.ascx.cs" Inherits="Module_News" %>
 <script type="text/javascript">
  
     if (!$("link[href='/Themes/ModuleCss/News.css']").length)
         $('<link href="/Themes/ModuleCss/News.css" rel="stylesheet">').appendTo("head");
     //Portal.HelperCode.AddCss("~/Themes/ModuleCss/product.css", this.Page, "product.css");

    </script>

<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
           <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
                 <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>

        <div class="news ">
            <asp:HyperLink runat="server" ID="Url" CssClass="link-news">
                <div class="news-img col-md-1 col-xs-2 col-sm-1 noPad" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                    <asp:Image ID="Image1" runat="server" CssClass="img-responsive img-news" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Small/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                </div>
                <div class="news-content col-md-9 col-xs-10 col-sm-9">
                    <h3>
                         <asp:Label runat="server" ClientIDMode="Static" CssClass="lblNewsSummaryTitle" ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                     </h3>
                    <div><%#Eval("Summary")%> </div>
                </div>
                <div class="col-md-2 col-xs-12 col-sm-2 noPad pull-left">
                    <asp:Label runat="server" ClientIDMode="Static" ID="LblDate" CssClass="LblDate" Text='<%#Eval("CreatDate")%> '></asp:Label>
                </div>
            </asp:HyperLink>
        </div>
   </div>
   <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>

    </ItemTemplate>
</asp:Repeater>
