<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AdvertiseDetail.aspx.cs" Inherits="AdvertiseDetail" %>

<%@ Register Src="~/Module/Image.ascx" TagName="Image" TagPrefix="Image" %>
<%@ Register Src="~/Module/AdvertiseDetail_Simple.ascx" TagPrefix="uc" TagName="AdvertiseDetail_Simple" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div class="ProductDetail-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 product-detail-page">
            <div class="productbanner theme-default col-md-12 col-sm-12 col-xs-12 mb-5">
                <div class=" col-md-12 col-sm-12 col-xs-12">
                    <div class="nivoSlider" id="slider">
                       <%-- <Image:Image runat="server" ID="img1" PublicId="63" />--%>
                    </div>
                </div>
            </div>
            <div runat="server" id="DivAdvertise">
                <uc:AdvertiseDetail_Simple runat="server" id="AdvertiseDetail_Simple" />
            </div>
        </div>
    </div>
</asp:content>

