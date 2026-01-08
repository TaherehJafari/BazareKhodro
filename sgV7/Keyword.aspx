<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Keyword.aspx.cs" Inherits="ListNews" %>

<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="uc1" TagName="CategoryWithSubCategory" %>
<%@ Register Src="~/Module/Paging.ascx" TagName="Paging" TagPrefix="Paging" %>
<%@ Register Src="~/Module/News.ascx" TagPrefix="N" TagName="News" %>
<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/keyword.css")%>' rel="stylesheet" />
    <script src='<%= ResolveUrl("/Themes/Public/scripts-main/grids.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function ($) {
            $('.element').responsiveEqualHeightGrid();
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="keyword-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12">
            <div id="keyword" class="col-md-12 col-sm-12 col-xs-12" runat="server">
                <div class="col-md-12 col-sm-12 col-xs-12 listkeyword">
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <h3 class="title-keyword titr-pg">
                            <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label>
                        </h3>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad mb-10">
                        <asp:Label ID="lblDescription" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="wrapper col-md-12 col-sm-12 col-xs-12 noPad">
                        <asp:Repeater ID="rpList" OnItemDataBound="rpList_ItemDataBound" runat="server">
                            <ItemTemplate>
                              
                                <div class="col-md-6 col-sm-12 col-xs-12 element keyword-block">
                                    <asp:HyperLink ID="Url" runat="server">
                                          <asp:HiddenField id="HFId" Value=<%#Eval("Id")%> runat="server"></asp:HiddenField>
                                        <div class="col-md-3 col-sm-3 col-xs-12">
                                            <asp:Image ID="Img" runat="server" ImageUrl="~/Upload/Image/Defualt/0.png" CssClass="img-responsive-key" AlternateText='<%#Eval("Title") %>' />
                                        </div>
                                        <div class="col-md-9 col-sm-9 col-xs-12 pd-5">
                                            <p class="title1">
                                                <asp:Label ID="lblTitle" runat="server" Text='<%#Eval("Title")%>'></asp:Label>
                                            </p>
                                            <p>
                                                <asp:Label ID="lblSumery" runat="server" Text='<%#Eval("Sumery")%>'></asp:Label>
                                            </p>
                                        </div>
                                    </asp:HyperLink>
                                </div>

                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 text-center mt-15">
                        <uc1:PagingControl ID="PagingControl1" runat="server" PageSize="12" />
                    </div>
                    <asp:PlaceHolder ID="plcKeyword" runat="server">

                        <div class="keyword col-md-12 col-sm-12 col-xs-12 noPad">
                            <%=Resources.Resource.KeywordReleted %>:

                <asp:Repeater ID="rpKeyword" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
                    <ItemTemplate>
                        <asp:HyperLink ID="Url" runat="server">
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
        </div>

    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
</asp:Content>

