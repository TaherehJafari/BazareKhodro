<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="AdvertiseSearchPage.aspx.cs" Inherits="Admin_AdvertiseSearchPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>دریافت فیلتر جستو</title>
    <style type="text/css">
        #left {
            /*background: #fff;*/
            color: #fff;
            text-align: right;
            float: left;
            width: 100%;
            height: auto;
        }

        .urll {
            /*color: #fff;*/
            float: right;
            font-size: 13px;
            padding: 10px;
            border: solid 1px;
            border-radius: 5px;
            box-shadow: 0 0 2px 0px #fff;
            background: #a6d8da;
            margin-right: 10px;
            width: 93%;
            display: block;
        }

        .divsearch {
            float: right;
            background: #0078ae url("../Module/images/ui-bg_glass_45_0078ae_1x400.png") repeat-x scroll 50% 50%;
            border: 1px solid #77d5f7;
            border-radius: 5px;
            color: #ffffff;
            cursor: pointer;
            font-family: B Yekan,Yekan !important;
            font-size: 13px;
            font-weight: normal;
            line-height: 1.9;
            margin: 0.5em 0.4em 0.5em 0;
            padding: 1px 10px;
            width: 75px;
        }

        .w-90 {
            display: inline-block;
            width: 90px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:Panel ID="Panel3" GroupingText="دریافت فیلتر جستجو آگهی" Style="direction: rtl; font-family: Tahoma; float: right; width: 100%;"
        runat="server">
        <div class="col-md-12 col-sm-12 col-xs-12" style="padding-top: 15px;">
            <div id="divProvince" runat="server" class=" col-md-4 col-sm-4 span3" style="margin-bottom: 5px">
                <asp:Label ID="lblRegProvince" runat="server" Text="" CssClass="w-90"></asp:Label>
                <asp:DropDownList ID="drpProvince" AutoPostBack="true"
                    CssClass="form-control" runat="server" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
                    <asp:ListItem Selected="True" Value="-1"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div id="divCity" runat="server" class="col-md-4 col-sm-4 span3" style="margin-bottom: 5px">
                <asp:Label ID="lblRegCity" runat="server" Text="" CssClass="w-90"></asp:Label>
                <asp:DropDownList ID="drpCity" CssClass="form-control" runat="server" AutoPostBack="true"
                    OnSelectedIndexChanged="drpCity_SelectedIndexChanged">
                    <asp:ListItem Selected="True" Value="-1" Text=""></asp:ListItem>
                </asp:DropDownList><br />
            </div>
            <div class="col-md-4 col-sm-4 span3">
                <span class="w-90">منطقه</span>
                <asp:DropDownList ID="drpRegion" CssClass="form-control" runat="server" AutoPostBack="true">
                    <asp:ListItem Selected="True" Value="-1" Text=""></asp:ListItem>
                </asp:DropDownList><br />
            </div>
        </div>
        <div class="col-md-12 col-sm-12 span3">
            <span class="w-90">گروه بندی آگهی ها</span>
            <asp:DropDownList ID="drpCategory" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged">
            </asp:DropDownList><br />
        </div>
        <div class="col-md-12 col-sm-12 span12">
            <hr />
        </div>
        <div runat="server" id="dvUrl" style="padding: 40px;" visible="false">
            <asp:Label runat="server" ID="lblUrl" CssClass="urll"></asp:Label>
            <br />
            <br />
            <span style="color: #ff1313; float: right; direction: rtl; margin: 10px; font-weight: bold; font-size: 15px;">کاربر گرامی لینک فوق را کپی و در مکان موردنظر استفاده نمائید.</span>
            <br />
            <input type="button" class="divsearch" value="کپی لینک" onclick="copyToClipboard()" />
        </div>
        <div>
            <asp:PlaceHolder ID="plcSearch" runat="server" Visible="false">
                <asp:Repeater ID="repAdvertise" runat="server" OnItemDataBound="repAdvertise_ItemDataBound">
                    <HeaderTemplate>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <div class="CategoryTypeLiteralDiv" style="float: right; width: 100%; text-align: right; direction: rtl;">
                            <div class="product_titlesearch">
                                <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>' Style="font-weight: bold; padding-top: 15px; display: inline-block;"></asp:Label>
                            </div>
                            <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                            <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                            <asp:CheckBoxList CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chboxValueList" Visible="false"></asp:CheckBoxList>
                            <asp:DropDownList CssClass="form-control" runat="server" ID="drpValueList" Visible="false"></asp:DropDownList>
                            <div runat="server" id="divBoundry" visible="false" class="details">
                                <asp:Label ID="lblFrom" runat="server" Text="از : "></asp:Label>
                                <asp:TextBox ID="txtFrom" onkeyup="this.value=price(this.value);" runat="server"></asp:TextBox>
                                <asp:Label ID="lblTo" runat="server" Text="تا : "></asp:Label>
                                <asp:TextBox ID="txtTo" onkeyup="this.value=price(this.value);" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:PlaceHolder>
            <div>
            </div>
        </div>
        <asp:Button runat="server" CssClass="divsearch" ID="btnsearch" Text="ثبت" OnClick="btnsearch_Click" CommandName="Search" />
    </asp:Panel>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script type="text/javascript">
        function copyToClipboard() {
            var aux = document.createElement("input");
            aux.setAttribute("value", $(".urll").text());
            document.body.appendChild(aux);
            aux.select();
            document.execCommand("copy");
            document.body.removeChild(aux);
        }

        function price(p) {
            var re = new RegExp("[^\\d]", "g");
            p = p.replace(re, "");
            if (p == '')
                p2 = ''
            else {
                p = parseInt(p);
                p = '' + p
                var p2 = ''
                p = p.substr(0, 14)
                var j = 0
                for (var i = p.length - 1; i >= 0; i--) {
                    j++
                    p2 = p.charAt(i) + p2
                    if (j == 3 && i != 0) {
                        p2 = ',' + p2
                        j = 0
                    }
                }
            }
            return p2
        }
    </script>
</asp:Content>

