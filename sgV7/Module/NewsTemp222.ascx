<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewsTemp222.ascx.cs" Inherits="Module_NewsTemp222" %>
<link href='<%= ResolveUrl("~/Themes/Temp222/css/style.css")%>' rel="stylesheet" />
 
<div id="divNews" runat="server">
<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"row\">" : string.Empty %>
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>
      
            <asp:HyperLink runat="server"  ID="Url" CssClass="yazdrasa2-lead-desc-news cf news-block">
                <div class="img-lnk" runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                    <asp:Image ID="Image1" runat="server" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Small/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                </div>
                <div class="news-text-block">
                    <h4 class="hidden-xs"></h4>
                    <h3>  <asp:Label runat="server" ClientIDMode="Static"  ID="lblNewsSummary" Text='<%#Eval("Title")%> '></asp:Label>
                    </h3>
                    <p class="hidden-sm hidden-xs">
                        <asp:Label runat="server" ClientIDMode="Static"  ID="Label1" Text='<%#Eval("Summary")%> '></asp:Label>
                    </p>
                </div>
                
            </asp:HyperLink>
            
            <asp:HyperLink runat="server" Visible="false" ID="Url223" >
                <div  runat="server" visible='<%# Eval("Image").ToString()==""?false:true %>'>
                    <asp:Image ID="Image2" runat="server" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Small/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                </div>
                <div class="details">
                    
                    <h4>  <asp:Label runat="server" ClientIDMode="Static"  ID="Label2" Text='<%#Eval("Title")%> '></asp:Label>
                    </h4>
                    <p>
                        <asp:Label runat="server" ClientIDMode="Static"  ID="Label3" Text='<%#Eval("Summary")%> '></asp:Label>
                    </p>
                </div>
                
            </asp:HyperLink>
            
        </div>
        <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? "</div>" : string.Empty %>
    </ItemTemplate>
</asp:Repeater>
</div>