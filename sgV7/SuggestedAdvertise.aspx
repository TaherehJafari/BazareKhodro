<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SuggestedAdvertise.aspx.cs" Inherits="SuggestedAdvertise" %>

<%@ Register Src="~/Module/Advertise.ascx" TagPrefix="uc1" TagName="Advertise" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ListProduct.css")%>' rel="stylesheet" />
    <style>
        .title-Menu {
            background: url(/Themes/Public/img/تیتر5.png);
            background-repeat: no-repeat;
            background-size: 100% 100%;
            height: 40px;
            margin-bottom: 15px;
            color: #3e3e3e;
            text-shadow: 3px 3px 2px silver;
        }

        .title-Menu h1 {
            font-size: 20px !important;
            margin-top: 7px;
        }

        .title-Menu h1 span {
            display: block;
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <div class="ListProduct-pg container fullPage">
        <div class="list-product-page col-md-12 col-sm-12 col-xs-12 noPad">
            <div class="title-Menu titr-pg col-md-12 col-sm-12 col-xs-12 noPad">
                <h1>
                    <span id="ctl00_ContentPlaceHolder2_lblTitle">آگهی های پیشنهاد شده به من</span>
                </h1>
            </div>
            <uc1:Advertise runat="server" ID="mdAdvertise" />
        </div>
    </div>
</asp:Content>
