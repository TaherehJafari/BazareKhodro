<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Category.aspx.cs" Inherits="Category" %>

<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>
<%@ Register Src="~/Module/Image.ascx" TagName="Image" TagPrefix="Image" %>
<%@ Register Src="~/Module/Product.ascx" TagName="ProductsListOfCategories" TagPrefix="ProductsListOfCategories" %>
<%@ Register Src="~/Module/Category_SubCategory.ascx" TagName="SubCategory" TagPrefix="Category" %>
<%@ Register Src="~/Module/Category_SubCategoryWithChield.ascx" TagName="SubCategoryWithChield" TagPrefix="Category" %>
<%@ Register Src="~/Module/Category_SubCategoryChieldProduct.ascx" TagName="SubCategoryChieldProduct" TagPrefix="Category" %>
<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="uc1" TagName="CategoryWithSubCategory" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/Category.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/css/nivo-slider.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/slider/nivo-slider/default/default.css")%>' rel="stylesheet" />
    <%--  <link href='<%= ResolveUrl("~/Themes/Public/bootstrap/css/bootstrap-select.min.css.css")%>' rel="stylesheet" />--%>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="category-pg container fullPage">
        <%--baner--%> 
        <div class="categoryslider theme-default col-md-12 mb-5">
            <div class="categorybanner nivoSlider" id="slider">
                <Image:Image runat="server" ID="Banner" PublicId="22" FkId='<%# GetId() %>' Top="5" Visible="false" />
            </div>
        </div>
        <%--baner--%>
        <div class="rightside col-md-3 listCategory" runat="server" id="LeftBox">
            <div class="panel panel-primary" runat="server" visible="true" id="TreeBox">
                <div class="panel-heading">
                    <%=Resources.Resource.ProductsCategorization %>
       <%--             لیست دسته بندی محصولات--%>
                </div>
                <div class="panel-body">
                    <uc1:CategoryWithSubCategory runat="server" ID="MenuCategories" Type="1" Visible="false" />
                </div>
            </div>
            <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>

            <div class="searchattr" runat="server" id="SearchBox" visible="false">
                <asp:PlaceHolder ID="plcSearch" runat="server">
                    <div class="panel panel-primary">
                        <div class="panel-heading"><%=Resources.Resource.Search %></div>
                        <div class="panel-body">
                            <asp:UpdatePanel ID="updatePanelList" runat="server" EnableViewState="false" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:UpdateProgress ID="updateProgress" runat="server">
                                        <ProgressTemplate>
                                            <div class="divWaiting2" id="divWaiting">
                                                <div class="loadmtn">
                                                    <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="~/Themes/Admintheme/Image/ajax-loader.gif" />
                                                </div>
                                            </div>
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>

                                    <asp:Repeater ID="repProductDetail" runat="server" EnableViewState="false" OnItemDataBound="repProductDetail_ItemDataBound">
                                        <HeaderTemplate>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div class="CategoryTypeLiteralDiv">
                                                <div class="product_titlesearch">
                                                    <asp:CheckBox EnableViewState="true" runat="server" ID="chb" Visible="false" />
                                                    <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
                                                </div>
                                                <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                                <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                                <asp:HiddenField runat="server" ID="hfDependenceId" />
                                                <asp:CheckBoxList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chbl" Visible="false"></asp:CheckBoxList>
                                                <asp:DropDownList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch selectpicker form-control" runat="server" ID="drp" data-live-search="true" title="Nothing selected" Visible="false"></asp:DropDownList>

                                                <div class="details">
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </ContentTemplate>

                            </asp:UpdatePanel>
                            <asp:Button runat="server" CssClass="btn btn-success pull-left" ID="btnsearch" Text="<%$Resources:Resource, Search %>" OnClick="btnsearch_Click" CommandName="Search" />
                        </div>
                    </div>
                    <div>
                    </div>
                </asp:PlaceHolder>
            </div>
        </div>
        <div id="categories" class="col-md-9 padd" runat="server">
            <div class="col-md-12 listCategories">
                <%--advertisment--%>
                <div class="advertpic col-md-12 mb-5">
                    <div class="advertpicinner">
                        <Image:Image runat="server" ID="Tablighat" PublicId="23" Top="6" FkId='<%# GetId() %>' Visible="false" />
                    </div>
                </div>
                <%--advertisment--%>
                <%--description--%>
                <div class="dcouter col-md-12 mb-5">
                    <div class="dcinner">
                        <asp:Label ID="lblDescript" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <%--description--%>
                <asp:UpdatePanel ID="updatePanelCategorylist" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:UpdateProgress ID="updateProgress1" runat="server">
                            <ProgressTemplate>
                                <div class="divWaiting2" id="divWaiting">
                                    <div class="loadmtn">
                                        <asp:Image ID="imgWait" Width="65px" Height="65px" runat="server" ImageAlign="Middle" ImageUrl="~/Themes/Admintheme/Image/ajax-loader.gif" />
                                    </div>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <div class="categorylists col-md-12 noPad" runat="server" id="categorylists">
                            
                            <div class="col-md-12 noPad">
                                <asp:PlaceHolder ID="CategoryMain" runat="server"></asp:PlaceHolder>
                            </div>
                            <div class="col-md-12 noPad mb-15 text-center">
                                <uc1:PagingControl ID="PagingControl1" runat="server" PageSize="12" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div class="categorysliders col-md-12">
                    <asp:Panel runat="server" ID="pnlProduct">
                    </asp:Panel>
                </div>
            </div>
            
 <asp:PlaceHolder ID="plcKeyword" runat="server">
                                        
                        <div class="keyword col-md-12 noPad">
                            <%=Resources.Resource.keywords %>:

<asp:Repeater ID="rpKeyword" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
    <ItemTemplate>
        <asp:HyperLink ID="Url" runat="server"  >
            <%#Eval("Title")%>
        </asp:HyperLink>
    </ItemTemplate>
</asp:Repeater>
                        </div>
  </asp:PlaceHolder>

        </div>
    </div>

    <%-- <script src='<%= ResolveUrl("~/Themes/Public/bootstrap/scripts/bootstrap-select.min.js")%>' type="text/javascript"></script>--%>
    <script src='<%= ResolveUrl("~/Themes/slider/nivo-slider/scripts/jquery.nivo.slider.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        $(window).load(function () {
            if ($('#slider img').length > 0) {
                $('#slider').nivoSlider();
            }
        });
</script>
</asp:content>

