<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductDetail.aspx.cs" Inherits="ProductDetail" %>

<%@ Register Src="~/Module/ProductDetail_TabMod.ascx" TagName="TabMod" TagPrefix="ProductDetail" %>
<%@ Register Src="~/Module/ProductDetail_Simple.ascx" TagName="Simple" TagPrefix="ProductDetail" %>
<%@ Register Src="~/Module/ProductDetail_TabImage.ascx" TagName="TabImage" TagPrefix="ProductDetail" %>
<%@ Register Src="~/Module/ProductDetail_FullPage.ascx" TagName="FullPage" TagPrefix="ProductDetail" %>
<%@ Register Src="~/Module/ProductDetail_LeftComment.ascx" TagName="LeftComment" TagPrefix="ProductDetail" %>
<%@ Register Src="~/Module/Image.ascx" TagName="Image" TagPrefix="Image" %>
<%@ Register Src="~/Module/ProductDetail_AllDetail.ascx" TagPrefix="Image" TagName="ProductDetail_AllDetail" %>
<%@ Register Src="~/Module/ProductDetail_FileMode.ascx" TagPrefix="FileMode" TagName="ProductDetail_FileMode" %>
<%@ Register Src="~/Module/ProductDetail_TabImageAndDetail.ascx" TagPrefix="FileMode" TagName="ProductDetail_TabImageAndDetail" %>
<%@ Register Src="~/Module/ProductDetail_SimpleVersion2.ascx" TagPrefix="Simple2" TagName="ProductDetail_SimpleVersion2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="ProductDetail-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 product-detail-page">
           
            <div class="productbanner theme-default col-md-12 col-sm-12 col-xs-12 mb-5">
                <div class=" col-md-12 col-sm-12 col-xs-12">
                    <div class="nivoSlider" id="slider">
                        <Image:Image runat="server" ID="img1" PublicId="26" />
                    </div> 
                </div>
            </div>
            <div runat="server" id="DivProduct"></div>
        </div>
    </div>
</asp:Content>


