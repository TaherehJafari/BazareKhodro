<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BlogPosts-TopImageV2.ascx.cs" Inherits="Module_BlogPosts_TopImageV2" %>


<asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
    <ItemTemplate>

        <div class="feed-card">
            <div class="feed-cover">
                <asp:Image ID="Image2"  Visible='<%# Eval("Image").ToString()==""?false:true %>' runat="server" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/BlogPosts/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
            </div>

            <div class="feed-body">
                <div class="feed-title">
                    <h2> <%#Eval("Title")%>
                    </h2>
                </div>

                <div class="feed-description">
                    <p>
                       <%#Eval("Summary")%>
                    </p>
                </div>

                <div class="feed-url">
                    <asp:HyperLink runat="server" ID="Url" CssClass="link-post blog-height"> ادامه مطلب <i class="fa fa-arrow-left"></i></asp:HyperLink>
                   
                </div>
            </div>
        </div>

        
    </ItemTemplate>
</asp:Repeater>



