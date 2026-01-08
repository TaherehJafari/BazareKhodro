<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImageWithDescriptionCarousel.ascx.cs" Inherits="Module_ImageWithDescriptionCarousel" %>

<%--ماژول نمایش تصویر است--%>
<div id="myCarousel" class="carousel slide" data-ride="carousel">
    <div class="carousel-inner">
        <asp:Repeater ID="rpImage" runat="server" OnItemCreated="rpImage_ItemCreated">
            <ItemTemplate>
                <%# "<div class=\"item"+(Container.ItemIndex==0?" active":"")+"\">" %>
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%#Eval("Adress")  %>'>
                    <asp:Image ID="Image1" runat="server" Style="height: 100% !important" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Image/Large/"+ Eval("Image")) %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive img-box"></asp:Image>
                    <div
                        class="carousel-caption">
                        <h3
                            class="carousel-caption-txt"><%#Eval("Title")%></h3>
                        <p>
                            <%#Eval("Description")%>
                        </p>

                    </div>
                </asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <a class="right carousel-control" href="#myCarousel" data-slide="next">
        <span class="glyphicon glyphicon-chevron-left"></span>
        <span class="sr-only">Next</span>
    </a>
    <a class="left carousel-control" href="#myCarousel" data-slide="prev">
        <span class="glyphicon glyphicon-chevron-right"></span>
        <span class="sr-only">Previous</span>
    </a>
</div>
