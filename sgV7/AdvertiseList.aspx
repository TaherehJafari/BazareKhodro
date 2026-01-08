<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AdvertiseList.aspx.cs" Inherits="AdvertiseList" %>
 
<%@ Register Src="~/Module/AdvertiseButton.ascx" TagPrefix="uc1" TagName="AdvertiseButton" %>
<%@ Register Src="~/Module/AdvertiseCategory_DropDown.ascx" TagPrefix="uc1" TagName="AdvertiseCategory_DropDown" %>
<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>
<%@ Register Src="~/Module/Advertise.ascx" TagPrefix="uc1" TagName="Advertise" %>
<%@ Register Src="~/Module/CategoryWithSubCategory.ascx" TagPrefix="uc1" TagName="CategoryWithSubCategory" %>
<%@ Register Src="~/Module/AdvertiseSearchParam.ascx" TagPrefix="uc1" TagName="AdvertiseSearchParam" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ListProduct.css")%>' rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="drpSortType" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="drpSort" EventName="SelectedIndexChanged" />
        </Triggers>
        <ContentTemplate>
            <div class="ListProduct-pg container fullPage">
                <div class="col-md-12 cl-sm-12 col-xs-12 noPad" style="margin-bottom: 10px; margin-top: 10px">
                    <uc1:AdvertiseButton runat="server" ID="AdvertiseButton" />
                </div>
                <div class="col-md-12 cl-sm-12 col-xs-12 noPad">
                    <uc1:AdvertiseCategory_DropDown runat="server" ID="AdvertiseCategory_DropDown" />
                </div>
                <div class="col-md-12 cl-sm-12 col-xs-12 hidden-lg hidden-md hidden-sm btn-bottom noPad">
                    <div class="col-xs-6 noPad">
                        <a class="btn btn-filter" data-popup-open="popup-1" href="#"><i class="glyphicon glyphicon-th-list" style="padding-left: 5px;"></i>دسته بندی</a>
                    </div>
                    <div class="col-xs-6 noPad test">
                        <a class="btn btn-filter" data-popup-open="popup-2" href="#"><i class="glyphicon glyphicon-search" style="padding-left: 5px;"></i>جستجو</a>
                    </div>
                </div>
                <div class="list-product-page col-md-12 col-sm-12 col-xs-12 noPad">
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <div class="LiteralDivBotoom col-md-12 col-sm-12 col-xs-12">
                            <div class="Sitemap col-md-12 col-sm-12 col-xs-12 noPad">
                                <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                            </div>
                            <div class="dcouter col-md-12 col-sm-12 col-xs-12">
                                <asp:Label ID="lblDescript" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                                <div class="paged1 col-md-4 col-sm-12 col-xs-12">
                                    <span class="pull-right"><%=Resources.Resource.Urgent %> </span>
                                    <asp:Button runat="server" ID="btnUrgent" Class="UnChecked" CommandArgument="UnChecked" OnClick="btnUrgent_Click" />
                                </div>
                                <div class="paged1 col-md-4 col-sm-12 col-xs-12">
                                    <span class="pull-right"><%=Resources.Resource.HasImage %> </span>
                                    <asp:Button runat="server" ID="btnHasImage" Class="UnChecked" CommandArgument="UnChecked" OnClick="HasImage_Click" />
                                </div>
                                <div class="paged2 col-md-4 col-sm-4 col-xs-12 noPad" style="margin-bottom: 5px; padding-right: 15px">
                                    <span><%=Resources.Resource.OrderBy %></span>
                                    <asp:DropDownList runat="server" ID="drpSortType" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>
                                    <asp:DropDownList runat="server" ID="drpSort" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                        <asp:ListItem Text="<%$Resources:Resource, Descending %>" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="<%$Resources:Resource, Ascending %>" Value="1"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div id="divProvince" runat="server" class=" col-md-4 col-sm-4 col-xs-12" style="margin-bottom: 5px">
                                <asp:Label ID="lblRegProvince" runat="server" Text=""></asp:Label>
                                <asp:DropDownList ID="drpProvince" AutoPostBack="true"
                                    CssClass="form-control" runat="server" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="-1"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div id="divCity" runat="server" class="col-md-4 col-sm-4 col-xs-12" style="margin-bottom: 5px">
                                <asp:Label ID="lblRegCity" runat="server" Text=""></asp:Label>
                                <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="drpCity_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="-1" Text=""></asp:ListItem>
                                </asp:DropDownList><br />
                            </div>
                            <div class="col-md-4 col-sm-4 col-xs-12">
                                <span>منطقه</span>
                                <asp:DropDownList ID="drpRegion" CssClass="form-control" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="drpRegion_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="-1" Text=""></asp:ListItem>
                                </asp:DropDownList><br />
                            </div>
                        </div>
                    </div>
                    <div id="ListPro" class="col-md-12 col-sm-12 col-xs-12 noPad">
                        <div id="rightside" class="rightside col-md-3 col-sm-4 col-xs-12 listCategory">
                            <div id="panel-listproduct" data-popup="popup-1">
                                <div>
                                    <uc1:AdvertiseSearchParam runat="server" ID="mdAdvSearchParam" />
                                </div>
                                <div class="panel panel-primary panel-listproduct" style="visibility: hidden">
                                    <a class="popup-close hidden-lg hidden-md hidden-sm" data-popup-close="popup-1" href="#">x</a>
                                    <div class="panel-heading"><%=Resources.Resource.AdvertiseCategory %></div>
                                    <div class="panel-body pdR-10">
                                        <uc1:CategoryWithSubCategory runat="server" ID="CategoryWithSubCategory" Type="5" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="listitems col-md-9 col-sm-8 col-xs-12 noPad">
                            <div class="innerlistitemss">
                                <div class="error-product">
                                    <asp:Label runat="server" ID="lblmsg"></asp:Label>
                                </div>
                                <asp:PlaceHolder ID="Plc_Product" runat="server"></asp:PlaceHolder>
                            </div>
                            <div class="col-md-12 col-sm-12 col-xs-12 noPad mt-10 text-center">
                                <uc1:PagingControl ID="PagingControl1" runat="server" PageSize="16" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
