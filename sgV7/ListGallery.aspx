<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListGallery.aspx.cs" Inherits="ListGallery" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<%@ Reference Control="~/Module/GalleryPopup.ascx" %>
<%@ Reference Control="~/Module/GallerySlid.ascx" %>
<%@ Reference Control="~/Module/GalleryZoomwall.ascx" %>
<%@ Reference Control="~/Module/GalleryWithZoomImage.ascx" %>
<%@ Reference Control="~/Module/GallerySlid113.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--for Temp222--%>
    <%--<link href="Themes/Temp222/css/bootstrap.min.css" rel="stylesheet" />--%>
    <%--<link class="lfr-css-file" href="Themes/Temp222/css/yazdedu-rsp.css" rel="stylesheet" type="text/css" />--%>
    
    <link href='<%=ResolveUrl("Themes/Public/Gallery/skins/tn3/tn3.css")%>' rel="stylesheet" />
    <link href='<%=ResolveUrl("Themes/Public/Paging/ListGallery.css")%>' rel="stylesheet" />
     
    <script type="text/javascript">
        $(document).ready(function () {
            $('.listgalleryTitle').css('margin-bottom', '0');
            $('.listgallery').css('float', 'none');
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="container gallery ListGallery-pg fullPage">
        <div class="col-md-12 main-gallery noPad">
            <div class="col-md-12 noPad">
                <h3 class="title-ListGallery titr-pg"><%=Resources.Resource.PhotoGallery %></h3>
            </div>
            <div id="Info1Gallery" class="col-md-12 mt-10">
                <Info:Info runat="server" ID="Info2" PublicId="12" />
            </div>
            <div class="col-md-12 mt-10">
                <asp:HyperLink ID="hfRoot" runat="server"></asp:HyperLink>
            </div>
            <asp:PlaceHolder ID="plcParent" runat="server">
                <div id="Gallery" class="col-md-12">
                    <asp:Repeater ID="dataList" runat="server" OnItemCommand="dataList_ItemCommand">
                        <ItemTemplate>
                                  <%# (Container.ItemIndex + 4) % 4 == 0 ? "<div class='row'>" : string.Empty %>
                            <div class="col-md-3 col-md-offset-0 col-xs-8 col-xs-offset-2 gallery-h">
                           
                                <asp:LinkButton ID="LinkButton2" CommandArgument='<%#Eval("Id") %>' CommandName="GalleryImage" runat="server" CssClass='<%#"link-gallery"+(Function.GetBooleanValue(Eval("Special"))==true?" sp-img":"")%>' >
                                    <div class="prImg">
                                        <asp:Image ID="Image2" runat="server" ImageUrl='<%#"~/Upload/Image/Small/"+Eval("Image") %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive center-block" />
                                    </div>
                                    <div class="prTitle">
                                        <%#Eval("Title")%>
                                    </div>
                                    <div class="prDescription">
                                        <%#Eval("Description")%>
                                    </div>
                                </asp:LinkButton>
                            </div>
                                <%# (Container.ItemIndex + 4) % 4 == 0 ? "</div>" : string.Empty %>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="plcGallery" runat="server"></asp:PlaceHolder>

             <asp:PlaceHolder ID="plcKeyword" runat="server">
                                        
                        <div class="keyword col-md-12 noPad">
                            <%=Resources.Resource.keywords %>:

<asp:Repeater ID="rpKeyword" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
    <ItemTemplate>
        <asp:HyperLink ID="HyperLink1" runat="server"  >
            <h4>
                <%#Eval("Title")%>
            </h4>
        </asp:HyperLink>
    </ItemTemplate>
</asp:Repeater>
                        </div>
  </asp:PlaceHolder>

        </div>
    </div>
</asp:Content>
<%--<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <div class="container gallery ListGallery-pg fullPage">
        <div class="col-md-12 main-gallery noPad">
            <div class="col-md-12 noPad">
                <h3 class="titr-pg"><%=Resources.Resource.PhotoGallery %></h3>
            </div>
            <div id="Info1GalleryHolder3" class="col-md-12 mt-10">
                <Info:Info runat="server" ID="Info1" PublicId="12" />
            </div>
            <div class="col-md-12 mt-10">
                <asp:HyperLink ID="hfRootHolder3" runat="server"></asp:HyperLink>
            </div>
            <asp:PlaceHolder ID="plcParentHolder3" runat="server">
                <div id="GalleryHolder3" class="col-md-12">
                    <asp:Repeater ID="dataListHolder3" runat="server" OnItemCommand="dataListHolder3_ItemCommand">
                        <ItemTemplate>
                                  <%# (Container.ItemIndex + 4) % 4 == 0 ? "<div class='row'>" : string.Empty %>
                            <div class="col-md-3 col-md-offset-0 col-xs-8 col-xs-offset-2 gallery-h"  >
                           
                                <asp:LinkButton ID="LinkButton1" CommandArgument='<%#Eval("Id") %>' CommandName="GalleryImage" runat="server" CssClass='<%#"link-gallery"+(Function.GetBooleanValue(Eval("Special"))==true?" sp-img":"")%>' >
                                    <div class="prImg">
                                        <asp:Image ID="Image1" runat="server" ImageUrl='<%#"~/Upload/Image/Small/"+Eval("Image") %>' AlternateText='<%#Eval("Title") %>' CssClass="img-responsive center-block" />
                                    </div>
                                    <div class="prTitle">
                                        <%#Eval("Title")%>
                                    </div>
                                    <div class="prDescription">
                                        <%#Eval("Description")%>
                                    </div>
                                </asp:LinkButton>
                            </div>
                                <%# (Container.ItemIndex + 4) % 4 == 3 ? "</div>" : string.Empty %>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="plcGalleryHolder3" runat="server"></asp:PlaceHolder>

             <asp:PlaceHolder ID="plcKeywordHolder3" runat="server" visible="false">
                                        
                        <div class="keyword col-md-12 noPad">
                            <%=Resources.Resource.keywords %>:

<asp:Repeater ID="rpKeywordHolder3" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
    <ItemTemplate>
        <asp:HyperLink ID="Url" runat="server"  >
            <h4>
                <%#Eval("Title")%>
            </h4>
        </asp:HyperLink>
    </ItemTemplate>
</asp:Repeater>
                        </div>
  </asp:PlaceHolder>

        </div>
    </div>
    </asp:content>--%>

