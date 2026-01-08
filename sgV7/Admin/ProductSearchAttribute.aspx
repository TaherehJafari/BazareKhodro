<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductSearchAttribute.aspx.cs" Inherits="Admin_ProductSearchAttribute" %>

<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxTreeList.v15.2" Namespace="DevExpress.Web.ASPxTreeList" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>

<style>
    .dxeButtonEdit.combodevex {
        float: right !important;
    }

    body {
        font-family: B Yekan,Yekan !important;
        font-size: 13px;
        font-weight: normal;
    }

    .product_titlesearch {
        background: #297395;
        /*border-bottom: 1px dashed #164a6b;*/
        margin-top: 10px;
        padding: 0 5px;
        font-size: 18px;
    }

    .CategoryTypeLiteralDiv_ch {
        background: white;
        color: #000;
    }

    .divsearch {
        float: right;
    }

    .urll {
        color: #fff;
        float: right;
        font-size: 13px;
        padding: 10px;
        border: solid 1px;
        border-radius: 5px;
        box-shadow: 0 0 2px 0px #fff;
        background: #C0282F;
        margin-right: 10px;
    }


    .CategoryTypeLiteralDiv_ch tr {
        float: right;
        width: auto;
        min-width: 25%;
    }

    .CategoryTypeLiteralDiv_ch {
        width: 100%;
    }

    .divsearch {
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


    .undersearch td {
        padding: 0 !important;
        color: #333;
        border: 0;
    }


    .dxeEditArea.dxeEditAreaSys, .dxic, .dxeButtonEdit.combodevex, .undersearch, .dxic {
        outline: 0 none;
        border-radius: 4px;
        -o-border-radius: 4px;
        -ms-border-radius: 4px;
        -webkit-border-radius: 4px;
        -moz-border-radius: 4px;
        border: solid 0 !important;
    }

    .dx {
        float: right;
        width: 30px;
    }

    .dxeButtonEditButton, .dxeSpinIncButton, .dxeSpinDecButton, .dxeSpinLargeIncButton, .dxeSpinLargeDecButton {
        border-radius: 4px;
        -o-border-radius: 4px;
        -ms-border-radius: 4px;
        -webkit-border-radius: 4px;
        -moz-border-radius: 4px;
    }

    .dxeButtonEdit td.dxic {
        padding: 5px 2px 5px 1px !important;
    }

    .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonLeft.dxeButtonEditButton.dxeButtonEditButtonHover, .dxeButtonEditButton {
        border: none !important;
    }
</style>


<body>
    <form id="form1" runat="server">
        <div>
            <div>

                <div style="float: right; width: 100%;">
                    <span style="float: right; margin-left: 10px; color: #fff; font-family: B Yekan,Yekan !important; font-weight: normal; font-size: 18px;">دسته</span>
                    <dx:ASPxComboBox ID="drpCategory" Width="320px" RightToLeft="True" IncrementalFilteringMode="Contains" CssClass="combodevex" runat="server" ValueType="System.String" OnSelectedIndexChanged="drpCategory_SelectedIndexChanged" AutoPostBack="true"></dx:ASPxComboBox>
                </div>
                <div>
                    <asp:PlaceHolder ID="plcSearch" runat="server" Visible="false">

                        <div runat="server" id="dvUrl" style="padding: 40px;">
                            <asp:Label runat="server" ID="lblUrl" CssClass="urll"></asp:Label>
                            <br />
                            <br />
                            <span style="color: #FCDA31; float: right; direction: rtl; margin: 10px;">کاربر گرامی لینک فوق را کپی و در مکان موردنظر استفاده نمائید.</span>
                            <input type="button" class="divsearch" value="کپی لینک" onclick="copyToClipboard()" />

                        </div>
                        <asp:Repeater ID="repProductDetail" runat="server" OnItemDataBound="repProductDetail_ItemDataBound">
                            <HeaderTemplate>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="CategoryTypeLiteralDiv" style="float: right; width: 100%; color: #fff; text-align: right; direction: rtl;">
                                    <div class="product_titlesearch">
                                        <asp:CheckBox runat="server" ID="chbOneValue" Visible="false" />
                                        <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
                                    </div>
                                    <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                    <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                    <asp:CheckBoxList CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chboxValueList" Visible="false"></asp:CheckBoxList>
                                    <asp:DropDownList CssClass="form-control" runat="server" ID="drpValueList" Visible="false"></asp:DropDownList>
                                    <div class="details">
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:Button runat="server" CssClass="divsearch" ID="btnsearch" Text="ثبت" OnClick="btnsearch_Click" CommandName="Search" />
                    </asp:PlaceHolder>
                    <div>
                    </div>
                </div>
            </div>


        </div>
    </form>
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script type="text/javascript">               
        function copyToClipboard() {
            var aux = document.createElement("input");
            aux.setAttribute("value", $(".urll").text());
            document.body.appendChild(aux);
            aux.select();
            document.execCommand("copy");
            // Remove it from the body
            document.body.removeChild(aux);
        }
    </script>
</body>
</html>
