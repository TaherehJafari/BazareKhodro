<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="PurchasedFileList.aspx.cs" Inherits="PurchasedFileList" %>

<%@ Register Src="~/Module/PagingControl.ascx" TagName="PagingControl" TagPrefix="uc1" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <link href='<%= ResolveUrl("~/Themes/Public/Paging/ShoppingList.css")%>' rel="stylesheet" />
    <link href='<%= ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.9.1.custom.css")%>' rel="stylesheet" />
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/jquery.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Module/jquery-ui-1.8.24.custom.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Themes/Admin/Js/Grid.js")%>' type="text/javascript"></script>
    <style>
        .dc-impactdiv {
            margin-top: 11px
        }

        .mat {
            color: black
        }

        .item {
            border-bottom: unset !important;
            padding: 2px;
            margin-bottom: 16px;
        }

            .item:nth-child(3) {
                border-top: unset !important;
            }

        .colorss {
            list-style: circle !important;
            padding-right: 0px;
        }

        .border-title {
            margin-bottom: 13px;
        }

        .imageProduct {
            border-radius: 13px;
            border: solid 1px #7d857c;
        }

        .product_titlepr {
            margin-top: 8px;
            text-align: right;
            height: auto !important;
        }

        li {
            color: black !important;
        }

        .spn-title {
            font-size: 18px !important;
            margin-top: 5px;
            margin-bottom: 14px;
        }

        .product-link {
            height: auto !important;
            border-radius: 12px;
            margin-bottom: 14px;
            padding: 14px;
            background-color: #f0efed;
        }

        .spn-title::after {
            content: none !important;
            position: absolute;
        }

        .s {
            border: solid 1px green;
            color: green;
            width: 61%;
            margin-top: 108px;
        }

        .search2 {
            margin-bottom: 10px;
        }

        .searchinput, .serachbtn {
            min-width: unset !important;
        }

        .searchinnput {
            padding: 4px !important
        }
    </style>
    <script type="text/javascript">
        $(".block-img-product").removeClass("col-md-12");
        $(".block-img-product").addClass("col-md-4");
        function OpenFactor(Idb) {
            var Id = $("#" + Idb.toString().replace("btbOrderLine", "hdOrderLine")).val();
            $("#Add").empty();
            $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:100%;min-height:300px;padding: 10px; name="I1" src=Factor.aspx?Id=' + Id + '></iframe>');
            $("#Add").dialog('open');
        }
        $(document).ready(function () {
            $("#Add").dialog({
                autoOpen: false
                ,
                modal: true
            });
        });
        function pageLoad(sender, args) {
            if (args.get_isPartialLoad()) {
                $("#Add").dialog({
                    autoOpen: false,
                    modal: true
                });
            }
        }
    </script>
    <style>
        .ui-dialog {
            width: 70% !important;
            right: 15%;
        }

        @media(max-width:768px) {
            .ui-dialog {
                width: 100% !important;
                right: 0% !important;
            }

            .imageProduct {
                width: 100%
            }

            .s {
                margin-top: 0px !important
            }
        }

        .mat1 {
            color: green;
        }
    </style>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <div class="ShoppingList-pg container fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 noPad shopping-list">
            <asp:Panel ID="Panel1" runat="server">
                <div class="search2 col-md-12 col-sm-12 col-xs-12 noPad">
                    <div class="searchinput">
                        <span>کد پیگیری:</span>
                        <asp:TextBox ID="txtTrackingCode" Style="width: 200px" runat="server" CssClass="searchinnput"></asp:TextBox>
                    </div>
                    <div class="serachbtn">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success" runat="server" Text="جست و جو" OnClick="btnSubmit_Click" />
                    </div>
                </div>
				
				<div class="col-lg-12 col-xs-12 col-sm-12" style="padding-bottom: 10px;display:none;
border: solid 1px red;
text-align: center;
color: red;
padding-top: 10px;">
   شما تا به حال دوره ای را خریداری نکرده اید.</div>

                <asp:Repeater ID="repListProduct" OnItemDataBound="repListProduct_ItemDataBound" runat="server">
                    <ItemTemplate>
                        <div class="item">
                            <div class="col-md-12 col-sm-12 col-xs-12">
                                <div runat="server" class='product col-md-12 col-sm-12 col-xs-12 mb-15'>
                                    <div class="product-link col-md-12 col-sm-12 col-xs-12 noPad">
                                        <div class="alert alert-warning alert-dismissible" id='<%# Eval("ProductId") %>' data-url='<%# Eval("ProductId") %>' style="margin: 5px; padding: 5px 10px; display: none;">
                                            <strong><%=Resources.Resource.MaxToCompare %></strong>
                                        </div>
                                        
                                            <div class="sp2" style='<%#Convert.ToBoolean(Eval("IsSpecial"))==false?"display:none": "display:block" %>'>
                                                <span class="spicial"><%=Resources.Resource.Special %> </span>
                                            </div>
                                            <div class="col-md-12 col-sm-12 col-xs-12 block-img-product noPad">
                                                <asp:Image ID="imgProduct" runat="server" CssClass="img-responsive img-product imageProduct" alt='<%# Eval("Title") %>' />
                                            </div>
                                            <div class="col-md-12 col-sm-12 col-xs-12 noPad product-hide">
                                                <div class="product_titlepr col-md-12 col-sm-12 col-xs-12">
                                                    <asp:HyperLink runat="server" CssClass="col-md-12 col-sm-12 col-xs-12 noPad mat" ID="hfImg">
                                                    <span class="spn-title"><%# Eval("Title") %></span>  </asp:HyperLink>
                                                </div>
                                                 <div class="col-md-12 col-sm-12 col-xs-12">
                                            <div class="dc-impactdiv col-md-12 col-xs-12 col-sm-12">
                                                
                                                <div id="LeftSideProduct" class="col-md-6 col-xs-12 col-sm-8 noPad">
                                                    <ul class="colorss">
                                                        <asp:PlaceHolder ID="plcShowDetail" runat="server"></asp:PlaceHolder>
                                                    </ul>
                                                    <ul class="colorss">
                                                        <asp:Repeater ID="rpShowTopPage" runat="server">
                                                            <ItemTemplate>
                                                                <li class="border-title">
                                                                    <span class="prodt-tit"><%#Eval("Title") %>:</span>
                                                                    <span class="prodt-dc"><%#Eval("TextValue") %> </span>
                                                                </li>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </ul>
                                                </div>
                                                <div class="col-md-6 col-xs-12 col-sm-4 noPad">
                                                   <div class="btn s" ><asp:HyperLink runat="server" CssClass="col-md-12 col-sm-12 col-xs-12 noPad mat1" ID="hlShow">
                                               نمایش
                                                    </asp:HyperLink></div></div>
                                            </div>
                                        </div>
                                            </div>
                                      
                                       
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <div class="footer-data">
                    <asp:PlaceHolder ID="Pg" runat="server">
                        <uc1:PagingControl ID="PagingControl1" runat="server" PageSize="40" />
                    </asp:PlaceHolder>
                </div>
            </asp:Panel>
        </div>
    </div>
    <script>        $(".block-img-product").removeClass("col-md-12 col-sm-12 col-xs-12");
        $(".block-img-product").addClass("col-md-4 col-sm-4 col-xs-12");
        $(".product-hide").removeClass("col-md-12 col-sm-12 col-xs-12");
        $(".product-hide").addClass("col-md-8 col-sm-8 col-xs-12");
    </script>
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
</asp:content>
