<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPosts_TopImageDynamicClass.ascx.cs" Inherits="Module_BlogPosts_TopImageDynamicClass" %>


<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>
       
        <div runat="server" class='<%# "col-md-"+ColumCss+" col-sm-"+ColumCss+" col-xs-12 mb-15" %>'>

            <div>
                <div class="article-image-container">
                    <asp:Image ID="Image2" CssClass="width-full" Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                   
                </div>
                <div class="posts-text-container">
                    <h4 class="lalezar-font"><%#Eval("Title")%> </h4>
                    <p class="yekan-font"><%#Eval("Summary")%></p>
                    <asp:HyperLink class="<%#HyperlinkClass%>" runat="server" ID="Url"></asp:HyperLink>
                  
                </div>
            </div>

        </div>

     
    </ItemTemplate>
</asp:Repeater>



