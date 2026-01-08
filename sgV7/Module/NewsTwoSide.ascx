<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewsTwoSide.ascx.cs" Inherits="Module_NewsTwoSide" %>

<div class="news-holder cf">
    <ul class="news-headlines col-md-5 col-sm-12 col-xs-12">
    </ul>
    <div class="news-preview col-md-7 hidden-sm hidden-xs">
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                <div class="news-content top-content">
                    <asp:HyperLink runat="server" ID="Url" CssClass="img-lnk" Target="_blank">
                        <asp:Image ID="Image1" runat="server" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                       
                    </asp:HyperLink>
                     <asp:HyperLink runat="server" ID="Url2" CssClass="txt-lnk" Target="_blank">
                       
                        <%#Eval("Title")%>

                    </asp:HyperLink>
                   <%#Eval("Summary")%>
                    </p>
                    <span><%#Helper.GetFarsiDate(Eval("CreatDate").ToString(),false)%></span>
                </div>
                
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>

<%--<div id="_101_INSTANCE_9QB3i3UrCkCF_vns" class="news-holder cf">
    <ul class="news-headlines col-md-5 col-sm-12 col-xs-12">
    </ul>
    <div class="news-preview col-md-7 hidden-sm hidden-xs">
        <asp:Repeater ID="RpNews" OnItemCreated="RpNews_ItemCreated" runat="server">
            <ItemTemplate>
                  <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? "<div class=\"news-content top-content\">" : "news-content" %>
              
                    <asp:HyperLink runat="server" ID="Url" CssClass="img-lnk" Target="_blank">
                        <asp:Image ID="Image1" runat="server" Visible='<%# Eval("Image").ToString()==""?false:true %>' ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/News/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title")%> '></asp:Image>
                       
                    </asp:HyperLink>
                    <asp:HyperLink runat="server" ID="Url2" CssClass="txt-lnk" Target="_blank">
                       
                        <%#Eval("Title")%>

                    </asp:HyperLink>
                  
                    <p>
                        <%#Eval("Summary")%>
                    </p>
                    <span><%#Eval("CreatDate")%></span>
                </div>

            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>--%>

