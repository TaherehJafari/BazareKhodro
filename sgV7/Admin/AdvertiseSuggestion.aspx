<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdvertiseSuggestion.aspx.cs" Inherits="Admin_AdvertiseSuggestion" %>

<%@ Register Src="~/Module/AdvertiseSearchParam.ascx" TagPrefix="uc1" TagName="AdvertiseSearchParam" %>
<%@ Register Src="~/Module/Advertise.ascx" TagPrefix="uc1" TagName="Advertise" %>
<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../Themes/Public/Paging/ListProduct.css" rel="stylesheet" />
    <script src="../Themes/Public/scripts-main/jquery-1.11.1.js"></script>
    <script src="/Themes/Public/bootstrap/scripts/bootstrap.rtl.min.js" type="text/javascript"></script>
    <link href="../Themes/Public/bootstrap/css/bootstrap.rtl.min.css" rel="stylesheet" />
    <style>
        .product.col-xs-6 {
            width: 25%; 
        }

        .noPad {
            padding: 0
        }

        .listitems .product_titlepr, .product .details {
            background: #ffffff !important;
        }

        .product .details {
            padding: 0 4px !important;
            font-size: 13px !important;
        }

        .product-link a {
            color: #222;
        }

        .div-AdvertseSearsh .panel-body .form-group {
            width: 28%;
            float: right;
            margin: 0 15px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="drpSortType" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="drpSort" EventName="SelectedIndexChanged" />
            </Triggers>
            <ContentTemplate>
                <div class="col-md-12 col-sm-12 col-xs-12" style="padding-top: 15px;">
                    <asp:Label ID="lblCatTree" runat="server" Text="گروه بندی آگهی ها"></asp:Label>
                    <asp:DropDownList ID="drpCategory" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged">
                    </asp:DropDownList><br />

                    <uc1:AdvertiseSearchParam runat="server" ID="mdAdvSearchParam" />
                </div>
                <div class="col-md-12 col-sm-12 col-xs-12">
                    <div class="LiteralDivBotoom col-md-12 col-sm-12 col-xs-12">
                        <div class="Sitemap col-md-12 col-sm-12 col-xs-12 noPad">
                            <asp:PlaceHolder ID="PlcSiteMap" runat="server"></asp:PlaceHolder>
                        </div>
                        <div class="dcouter col-md-12 col-sm-12 col-xs-12">
                            <asp:Label ID="lblDescript" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad">
                            <div class="paged1 col-md-4 col-sm-12 col-xs-4">
                                <span class="pull-right"><%=Resources.Resource.Urgent %> </span>
                                <asp:Button runat="server" ID="btnUrgent" Class="UnChecked" CommandArgument="UnChecked" OnClick="btnUrgent_Click" />
                            </div>
                            <div class="paged1 col-md-4 col-sm-12 col-xs-4">
                                <span class="pull-right"><%=Resources.Resource.HasImage %> </span>
                                <asp:Button runat="server" ID="btnHasImage" Class="UnChecked" CommandArgument="UnChecked" OnClick="HasImage_Click" />
                            </div>
                            <div class="paged2 col-md-4 col-sm-4 col-xs-4 noPad" style="margin-bottom: 5px; padding-right: 15px">
                                <span><%=Resources.Resource.OrderBy %></span>
                                <asp:DropDownList runat="server" ID="drpSortType" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>
                                <asp:DropDownList runat="server" ID="drpSort" OnSelectedIndexChanged="drp_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                    <asp:ListItem Text="<%$Resources:Resource, Descending %>" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="<%$Resources:Resource, Ascending %>" Value="1"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div id="divProvince" runat="server" class=" col-md-4 col-sm-4 col-xs-4" style="margin-bottom: 5px">
                            <asp:Label ID="lblRegProvince" runat="server" Text=""></asp:Label>
                            <asp:DropDownList ID="drpProvince" AutoPostBack="true"
                                CssClass="form-control" runat="server" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div id="divCity" runat="server" class="col-md-4 col-sm-4 col-xs-4" style="margin-bottom: 5px">
                            <asp:Label ID="lblRegCity" runat="server" Text=""></asp:Label>
                            <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="drpCity_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="-1" Text=""></asp:ListItem>
                            </asp:DropDownList><br />
                        </div>
                        <div class="col-md-4 col-sm-4 col-xs-4">
                            <span>منطقه</span>
                            <asp:DropDownList ID="drpRegion" CssClass="form-control" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="drpRegion_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="-1" Text=""></asp:ListItem>
                            </asp:DropDownList><br />
                        </div>
                    </div>
                </div>
                <div class="listitems col-md-12 col-sm-12 col-xs-12 ">
                    <div class="innerlistitemss">
                        <div class="error-product">
                            <asp:Label runat="server" ID="lblmsg"></asp:Label>
                        </div>
                        <asp:PlaceHolder ID="Plc_Advertise" runat="server"></asp:PlaceHolder>
                    </div>
                    <div class="col-md-12 col-sm-12 col-xs-12 noPad mt-10 text-center">
                        <uc1:PagingControl ID="PagingControl1" runat="server" PageSize="16" />
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
